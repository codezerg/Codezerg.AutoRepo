using Microsoft.Data.Sqlite;

namespace Codezerg.AutoRepo.Tests;

public abstract class SqliteTestBase : IDisposable
{
    protected string DbPath { get; }
    protected string ConnectionString { get; }
    protected const string ProviderName = "SQLite.MS";

    protected SqliteTestBase()
    {
        DbPath = Path.Combine(Path.GetTempPath(), $"autorepo_test_{Guid.NewGuid():N}.db");
        ConnectionString = $"Data Source={DbPath}";
    }

    protected Repository<T> CreateRepo<T>() where T : class, new()
        => new(ProviderName, ConnectionString);

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        TryDelete(DbPath);
        TryDelete(DbPath + "-wal");
        TryDelete(DbPath + "-shm");
    }

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); }
        catch { /* best-effort cleanup */ }
    }
}
