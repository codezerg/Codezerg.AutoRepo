using LinqToDB.Data;

namespace Codezerg.AutoRepo.Migration;

/// <summary>
/// Inspects database schema to query tables and columns.
/// </summary>
internal class SchemaInspector
{
    private readonly DataConnection _connection;

    public SchemaInspector(DataConnection connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
    }

    public bool TableExists(string tableName)
    {
        try
        {
            var query = $"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{tableName}'";
            return _connection.Execute<int>(query) > 0;
        }
        catch
        {
            return false;
        }
    }

    public IEnumerable<TableColumn> GetTableColumns(string tableName)
    {
        try
        {
            var query = $"PRAGMA table_info({tableName})";
            var result = _connection.Query<SqliteColumnInfo>(query);

            return result.Select(row => new TableColumn(
                columnName: row.name,
                dataType: row.type,
                isNullable: row.notnull == 0
            )).ToList();
        }
        catch
        {
            return [];
        }
    }

    private class SqliteColumnInfo
    {
        public int cid { get; set; }
        public string name { get; set; } = "";
        public string type { get; set; } = "";
        public int notnull { get; set; }
        public string? dflt_value { get; set; }
        public int pk { get; set; }
    }
}
