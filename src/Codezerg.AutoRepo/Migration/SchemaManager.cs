using System.Text;
using LinqToDB.Data;
using LinqToDB.Mapping;
using LinqToDB.SqlQuery;

namespace Codezerg.AutoRepo.Migration;

/// <summary>
/// Automatic schema migration. On first use per connection string, ensures the database
/// schema matches the entity definition — creating tables, adding columns, and altering
/// column types/nullability as needed.
/// </summary>
internal static class SchemaManager<T> where T : class
{
    private static readonly object _lock = new();
    private static readonly HashSet<string> _ensuredConnections = new(StringComparer.OrdinalIgnoreCase);

    public static void EnsureSchema(DataConnection connection, MappingSchema mappingSchema)
    {
        var connectionKey = connection.ConnectionString ?? string.Empty;

        if (_ensuredConnections.Contains(connectionKey))
            return;

        lock (_lock)
        {
            if (_ensuredConnections.Contains(connectionKey))
                return;

            var inspector = new SchemaInspector(connection);
            var migrator = new SchemaMigrator(connection, inspector);
            var tableName = EntityMapping<T>.GetTableName();

            if (!inspector.TableExists(tableName))
            {
                migrator.CreateTable<T>();
                _ensuredConnections.Add(connectionKey);
                return;
            }

            var entityColumns = GetEntityColumns(connection, mappingSchema);
            var tableColumns = inspector.GetTableColumns(tableName).ToList();

            foreach (var entityColumn in entityColumns)
            {
                var tableColumn = tableColumns.FirstOrDefault(c =>
                    string.Equals(c.ColumnName, entityColumn.ColumnName, StringComparison.OrdinalIgnoreCase));

                if (tableColumn == null)
                {
                    migrator.AddColumn(tableName, entityColumn);
                }
                else if (!AreColumnsEqual(tableColumn, entityColumn))
                {
                    migrator.AlterColumn<T>(tableName, entityColumn.ColumnName, entityColumn);
                }
            }

            _ensuredConnections.Add(connectionKey);
        }
    }

    private static IEnumerable<TableColumn> GetEntityColumns(DataConnection connection, MappingSchema mappingSchema)
    {
        var descriptor = mappingSchema.GetEntityDescriptor(typeof(T));

        return descriptor.Columns
            .Select(c => new TableColumn(
                columnName: c.ColumnName,
                dataType: GetColumnDbType(connection, mappingSchema, c),
                isNullable: c.CanBeNull
            ))
            .ToList();
    }

    private static string GetColumnDbType(DataConnection connection, MappingSchema mappingSchema, ColumnDescriptor column)
    {
        try
        {
            var sqlBuilder = connection.DataProvider.CreateSqlBuilder(mappingSchema, connection.Options);
            if (sqlBuilder != null)
            {
                var sqlDataType = new SqlDataType(column.GetDbDataType(true));
                return sqlBuilder.BuildDataType(new StringBuilder(), sqlDataType).ToString();
            }
        }
        catch
        {
            // Fall through
        }

        return column.DataType.ToString();
    }

    private static bool AreColumnsEqual(TableColumn tableColumn, TableColumn entityColumn)
    {
        var tableType = (tableColumn.DataType ?? "").Trim().ToUpperInvariant();
        var entityType = (entityColumn.DataType ?? "").Trim().ToUpperInvariant();

        return string.Equals(tableType, entityType, StringComparison.OrdinalIgnoreCase) &&
               tableColumn.IsNullable == entityColumn.IsNullable;
    }

    internal static void ResetForTesting()
    {
        lock (_lock)
        {
            _ensuredConnections.Clear();
        }
    }
}
