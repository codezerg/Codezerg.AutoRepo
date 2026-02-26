using Codezerg.AutoRepo.Migration;
using LinqToDB.Data;
using Xunit;

namespace Codezerg.AutoRepo.Tests;

public class SchemaMigrationTests : SqliteTestBase
{
    [Fact]
    public void TableCreated_OnFirstRepoUse()
    {
        using var repo = CreateRepo<TestEntity>();

        using var db = new DataConnection(ProviderName, ConnectionString, EntityMapping<TestEntity>.GetMappingSchema());
        var inspector = new SchemaInspector(db);
        Assert.True(inspector.TableExists("TestEntities"));
    }

    [Fact]
    public void Constructor_IsIdempotent_PreservesData()
    {
        using var repo1 = CreateRepo<TestEntity>();
        repo1.Insert(new TestEntity { Name = "persist" });

        SchemaManager<TestEntity>.ResetForTesting();
        using var repo2 = CreateRepo<TestEntity>();

        var all = repo2.GetAll().ToList();
        Assert.Single(all);
        Assert.Equal("persist", all[0].Name);
    }

    [Fact]
    public void NewColumn_AddedWhenEntityEvolves()
    {
        // Create table with V1 schema
        using var repo1 = CreateRepo<EvolvingEntityV1>();
        repo1.Insert(new EvolvingEntityV1 { Id = 1, Name = "original" });

        // Reset migration cache so V2 is inspected
        SchemaManager<EvolvingEntityV2>.ResetForTesting();

        // Open V2 — should add Description column
        using var repo2 = new Repository<EvolvingEntityV2>(ProviderName, ConnectionString);
        var entity = repo2.FirstOrDefault(e => e.Name == "original");
        Assert.NotNull(entity);
        Assert.Null(entity!.Description);

        // Insert V2 with the new column
        repo2.Insert(new EvolvingEntityV2 { Id = 2, Name = "evolved", Description = "new col" });
        var evolved = repo2.FirstOrDefault(e => e.Name == "evolved");
        Assert.NotNull(evolved);
        Assert.Equal("new col", evolved!.Description);
    }

    [Fact]
    public void ResetForTesting_AllowsReInspection()
    {
        using var repo1 = CreateRepo<TestEntity>();
        repo1.Insert(new TestEntity { Name = "data" });

        SchemaManager<TestEntity>.ResetForTesting();

        // Re-creating repo should re-run migration without errors
        using var repo2 = CreateRepo<TestEntity>();
        Assert.Equal(1, repo2.Count());
    }
}
