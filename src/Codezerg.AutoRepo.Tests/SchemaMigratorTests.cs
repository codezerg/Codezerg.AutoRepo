using Codezerg.AutoRepo.Migration;
using LinqToDB.Data;
using Xunit;

namespace Codezerg.AutoRepo.Tests;

public class SchemaMigratorTests : SqliteTestBase
{
    private DataConnection CreateConnection()
        => new(ProviderName, ConnectionString, EntityMapping<TestEntity>.GetMappingSchema());

    [Fact]
    public void CreateTable_CreatesTable()
    {
        using var db = CreateConnection();
        var inspector = new SchemaInspector(db);
        var migrator = new SchemaMigrator(db, inspector);

        Assert.False(inspector.TableExists("TestEntities"));
        migrator.CreateTable<TestEntity>();
        Assert.True(inspector.TableExists("TestEntities"));
    }

    [Fact]
    public void AddColumn_NullableColumn_AddedSuccessfully()
    {
        using var repo = CreateRepo<TestEntity>();

        using var db = CreateConnection();
        var inspector = new SchemaInspector(db);
        var migrator = new SchemaMigrator(db, inspector);

        migrator.AddColumn("TestEntities", new TableColumn("Extra", "TEXT", isNullable: true));

        var columns = inspector.GetTableColumns("TestEntities").ToList();
        var extra = columns.FirstOrDefault(c => c.ColumnName == "Extra");
        Assert.NotNull(extra);
        Assert.True(extra!.IsNullable);
    }

    [Fact]
    public void AddColumn_NonNullable_AddedWithDefault()
    {
        using var repo = CreateRepo<TestEntity>();

        using var db = CreateConnection();
        var inspector = new SchemaInspector(db);
        var migrator = new SchemaMigrator(db, inspector);

        migrator.AddColumn("TestEntities", new TableColumn("Score", "INTEGER", isNullable: false));

        var columns = inspector.GetTableColumns("TestEntities").ToList();
        var score = columns.FirstOrDefault(c => c.ColumnName == "Score");
        Assert.NotNull(score);
        Assert.False(score!.IsNullable);
    }

    [Fact]
    public void AlterColumn_ChangesType_PreservesData()
    {
        // Create table and insert data
        using var repo = CreateRepo<TestEntity>();
        repo.Insert(new TestEntity { Name = "test", IsActive = true });

        using var db = CreateConnection();
        var inspector = new SchemaInspector(db);
        var migrator = new SchemaMigrator(db, inspector);

        // Change IsActive from INTEGER NOT NULL to TEXT NULL
        migrator.AlterColumn<TestEntity>("TestEntities", "IsActive",
            new TableColumn("IsActive", "TEXT", isNullable: true));

        // Verify data is preserved (SQLite will coerce 1 -> "1")
        var columns = inspector.GetTableColumns("TestEntities").ToList();
        var isActive = columns.First(c => c.ColumnName == "IsActive");
        Assert.Equal("TEXT", isActive.DataType);
        Assert.True(isActive.IsNullable);

        // Verify row still exists
        var rows = db.Query<TestEntity>("SELECT * FROM TestEntities").ToList();
        Assert.Single(rows);
        Assert.Equal("test", rows[0].Name);
    }
}
