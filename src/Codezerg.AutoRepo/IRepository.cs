using System.Linq.Expressions;

namespace Codezerg.AutoRepo;

public interface IRepository<T> where T : class
{
    T Insert(T entity);
    IEnumerable<T> InsertRange(IEnumerable<T> entities);

    IEnumerable<T> GetAll();
    IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
    T? FirstOrDefault(Expression<Func<T, bool>> predicate);
    IEnumerable<TResult> Select<TResult>(Expression<Func<T, TResult>> selector);
    IEnumerable<TResult> Query<TResult>(Func<IQueryable<T>, IEnumerable<TResult>> query);

    int Update(T entity);
    int UpdateRange(IEnumerable<T> entities);

    int Delete(T entity);
    int DeleteRange(IEnumerable<T> entities);
    int DeleteMany(Expression<Func<T, bool>> predicate);

    int Count();
    int Count(Expression<Func<T, bool>> predicate);

    bool Exists(Expression<Func<T, bool>> predicate);
}
