using LinqToDB;
using LinqToDB.Data;

namespace Codezerg.AutoRepo.Migration;

/// <summary>
/// Applies schema changes: CREATE TABLE, ADD COLUMN, ALTER COLUMN (via table recreation for SQLite).
/// </summary>
internal class SchemaMigrator
{
    private readonly DataConnection _connection;
    private readonly SchemaInspector _inspector;

    public SchemaMigrator(DataConnection connection, SchemaInspector inspector)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        _inspector = inspector ?? throw new ArgumentNullException(nameof(inspector));
    }

    public void CreateTable<T>() where T : class
    {
        _connection.CreateTable<T>(tableOptions: TableOptions.CreateIfNotExists);
    }

    public void AddColumn(string tableName, TableColumn column)
    {
        var nullable = column.IsNullable ? "NULL" : "NOT NULL";
        var defaultValue = column.IsNullable ? "" : GetDefaultValueForType(column.DataType);
        var sql = $"ALTER TABLE [{tableName}] ADD COLUMN [{column.ColumnName}] {column.DataType} {nullable}{defaultValue}";
        _connection.Execute(sql);
    }

    public void AlterColumn<T>(string tableName, string columnName, TableColumn newColumn) where T : class
    {
        var tempTableName = $"{tableName}_temp_{Guid.NewGuid():N}";
        var columns = _inspector.GetTableColumns(tableName).ToList();
        var columnIndex = columns.FindIndex(c =>
            string.Equals(c.ColumnName, columnName, StringComparison.OrdinalIgnoreCase));

        if (columnIndex < 0)
            throw new InvalidOperationException($"Column {columnName} not found in table {tableName}");

        columns[columnIndex] = new TableColumn(
            columnName: columns[columnIndex].ColumnName,
            dataType: newColumn.DataType,
            isNullable: newColumn.IsNullable
        );

        var columnDefinitions = columns.Select(c =>
            $"[{c.ColumnName}] {c.DataType} {(c.IsNullable ? "NULL" : "NOT NULL")}");
        var createTableSql = $"CREATE TABLE [{tempTableName}] ({string.Join(", ", columnDefinitions)})";

        try
        {
            _connection.Execute(createTableSql);

            var columnNames = string.Join(", ", columns.Select(c => $"[{c.ColumnName}]"));
            _connection.Execute($"INSERT INTO [{tempTableName}] ({columnNames}) SELECT {columnNames} FROM [{tableName}]");
            _connection.Execute($"DROP TABLE [{tableName}]");
            _connection.Execute($"ALTER TABLE [{tempTableName}] RENAME TO [{tableName}]");
        }
        catch
        {
            try { _connection.Execute($"DROP TABLE IF EXISTS [{tempTableName}]"); } catch { }
            throw;
        }
    }

    private static string GetDefaultValueForType(string dataType)
    {
        var upper = (dataType ?? "").ToUpperInvariant();

        if (upper.Contains("INT") || upper.Contains("NUMERIC") || upper.Contains("REAL") ||
            upper.Contains("FLOAT") || upper.Contains("DOUBLE") || upper.Contains("DECIMAL"))
            return " DEFAULT 0";

        if (upper.Contains("TEXT") || upper.Contains("CHAR") || upper.Contains("CLOB") ||
            upper.Contains("VARCHAR") || upper.Contains("NVARCHAR"))
            return " DEFAULT ''";

        if (upper.Contains("BLOB"))
            return " DEFAULT X''";

        if (upper.Contains("BOOL"))
            return " DEFAULT 0";

        return " DEFAULT ''";
    }
}
