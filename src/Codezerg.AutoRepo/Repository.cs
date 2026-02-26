using System.Linq.Expressions;
using Codezerg.AutoRepo.Migration;
using LinqToDB;
using LinqToDB.Data;
using LinqToDB.Mapping;

namespace Codezerg.AutoRepo;

/// <summary>
/// Generic repository with automatic schema migration.
/// Creates tables, adds columns, and alters types automatically on first use.
/// </summary>
public class Repository<T> : IRepository<T>, IDisposable where T : class, new()
{
    private readonly string _providerName;
    private readonly string _connectionString;
    private readonly MappingSchema _mappingSchema;

    public Repository(string providerName, string connectionString)
    {
        _providerName = providerName ?? throw new ArgumentNullException(nameof(providerName));
        _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        _mappingSchema = EntityMapping<T>.GetMappingSchema();

        using var db = CreateConnection();
        SchemaManager<T>.EnsureSchema(db, _mappingSchema);
    }

    internal DataConnection CreateConnection()
    {
        var db = new DataConnection(_providerName, _connectionString, _mappingSchema);
        if (db.DataProvider.Name.ToLowerInvariant().Contains("sqlite"))
        {
            db.Execute("pragma journal_mode = WAL;");
        }
        return db;
    }

    public T Insert(T entity)
    {
        using var db = CreateConnection();
        if (IdentityProperty<T>.Exists)
        {
            IdentityProperty<T>.Set(entity, db.InsertWithIdentity(entity));
        }
        else
        {
            db.Insert(entity);
        }
        return entity;
    }

    public IEnumerable<T> InsertRange(IEnumerable<T> entities)
    {
        using var db = CreateConnection();
        var list = entities.ToList();
        foreach (var entity in list)
        {
            if (IdentityProperty<T>.Exists)
            {
                IdentityProperty<T>.Set(entity, db.InsertWithIdentity(entity));
            }
            else
            {
                db.Insert(entity);
            }
        }
        return list;
    }

    public IEnumerable<T> GetAll()
    {
        using var db = CreateConnection();
        return db.GetTable<T>().ToList();
    }

    public IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
    {
        using var db = CreateConnection();
        return db.GetTable<T>().Where(predicate).ToList();
    }

    public T? FirstOrDefault(Expression<Func<T, bool>> predicate)
    {
        using var db = CreateConnection();
        return db.GetTable<T>().FirstOrDefault(predicate);
    }

    public IEnumerable<TResult> Select<TResult>(Expression<Func<T, TResult>> selector)
    {
        using var db = CreateConnection();
        return db.GetTable<T>().Select(selector).ToList();
    }

    public IEnumerable<TResult> Query<TResult>(Func<IQueryable<T>, IEnumerable<TResult>> query)
    {
        using var db = CreateConnection();
        return query(db.GetTable<T>()).ToList();
    }

    public int Update(T entity)
    {
        using var db = CreateConnection();
        return db.Update(entity);
    }

    public int UpdateRange(IEnumerable<T> entities)
    {
        using var db = CreateConnection();
        var count = 0;
        foreach (var entity in entities)
        {
            count += db.Update(entity);
        }
        return count;
    }

    public int Delete(T entity)
    {
        using var db = CreateConnection();
        return db.Delete(entity);
    }

    public int DeleteRange(IEnumerable<T> entities)
    {
        using var db = CreateConnection();
        var count = 0;
        foreach (var entity in entities)
        {
            count += db.Delete(entity);
        }
        return count;
    }

    public int DeleteMany(Expression<Func<T, bool>> predicate)
    {
        using var db = CreateConnection();
        return db.GetTable<T>().Where(predicate).Delete();
    }

    public int Count()
    {
        using var db = CreateConnection();
        return db.GetTable<T>().Count();
    }

    public int Count(Expression<Func<T, bool>> predicate)
    {
        using var db = CreateConnection();
        return db.GetTable<T>().Count(predicate);
    }

    public bool Exists(Expression<Func<T, bool>> predicate)
    {
        using var db = CreateConnection();
        return db.GetTable<T>().Any(predicate);
    }

    public void Dispose()
    {
        try
        {
            var sqliteConnectionType = Type.GetType("Microsoft.Data.Sqlite.SqliteConnection, Microsoft.Data.Sqlite");
            if (sqliteConnectionType != null)
            {
                var clearMethod = sqliteConnectionType.GetMethod("ClearAllPools",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                clearMethod?.Invoke(null, null);
            }
        }
        catch
        {
            // Best-effort pool cleanup
        }
    }
}
