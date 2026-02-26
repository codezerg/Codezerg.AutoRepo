namespace Codezerg.AutoRepo.Migration;

/// <summary>
/// Represents a database table column with its metadata.
/// </summary>
public class TableColumn
{
    public string ColumnName { get; }
    public string DataType { get; }
    public bool IsNullable { get; }

    public TableColumn(string columnName, string dataType, bool isNullable)
    {
        ColumnName = columnName ?? throw new ArgumentException("Column name is required.", nameof(columnName));
        DataType = dataType ?? throw new ArgumentException("Data type is required.", nameof(dataType));
        IsNullable = isNullable;
    }

    public override string ToString() => $"{ColumnName} {DataType} {(IsNullable ? "NULL" : "NOT NULL")}";
}
