using Codezerg.AutoRepo.Migration;
using LinqToDB.Data;
using Xunit;

namespace Codezerg.AutoRepo.Tests;

public class SchemaInspectorTests : SqliteTestBase
{
    private DataConnection CreateConnection()
        => new(ProviderName, ConnectionString, EntityMapping<TestEntity>.GetMappingSchema());

    [Fact]
    public void TableExists_ReturnsFalse_WhenTableDoesNotExist()
    {
        using var db = CreateConnection();
        var inspector = new SchemaInspector(db);
        Assert.False(inspector.TableExists("NonExistentTable"));
    }

    [Fact]
    public void TableExists_ReturnsTrue_AfterTableCreated()
    {
        using var repo = CreateRepo<TestEntity>();

        using var db = CreateConnection();
        var inspector = new SchemaInspector(db);
        Assert.True(inspector.TableExists("TestEntities"));
    }

    [Fact]
    public void GetTableColumns_ReturnsCorrectColumns()
    {
        using var repo = CreateRepo<TestEntity>();

        using var db = CreateConnection();
        var inspector = new SchemaInspector(db);
        var columns = inspector.GetTableColumns("TestEntities").ToList();

        var columnNames = columns.Select(c => c.ColumnName).ToList();
        Assert.Contains("Id", columnNames);
        Assert.Contains("Name", columnNames);
        Assert.Contains("IsActive", columnNames);
        Assert.Equal(3, columns.Count);
    }

    [Fact]
    public void GetTableColumns_NonExistentTable_ReturnsEmpty()
    {
        using var db = CreateConnection();
        var inspector = new SchemaInspector(db);
        var columns = inspector.GetTableColumns("NoSuchTable").ToList();
        Assert.Empty(columns);
    }

    [Fact]
    public void GetTableColumns_NullabilityReportedCorrectly()
    {
        using var repo = CreateRepo<TestEntityWithNullables>();

        using var db = new DataConnection(ProviderName, ConnectionString,
            EntityMapping<TestEntityWithNullables>.GetMappingSchema());
        var inspector = new SchemaInspector(db);
        var columns = inspector.GetTableColumns("TestEntitiesWithNullables").ToList();

        var idCol = columns.First(c => c.ColumnName == "Id");
        var nullableNameCol = columns.First(c => c.ColumnName == "NullableName");
        var nullableIntCol = columns.First(c => c.ColumnName == "NullableInt");

        Assert.False(idCol.IsNullable);
        Assert.True(nullableNameCol.IsNullable);
        Assert.True(nullableIntCol.IsNullable);
    }
}
