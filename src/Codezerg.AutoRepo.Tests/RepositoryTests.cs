using Xunit;

namespace Codezerg.AutoRepo.Tests;

public class RepositoryTests : SqliteTestBase
{
    // --- Insert ---

    [Fact]
    public void Insert_WithIdentity_SetsAutoIncrementId()
    {
        using var repo = CreateRepo<TestEntity>();
        var entity = repo.Insert(new TestEntity { Name = "Alice", IsActive = true });
        Assert.True(entity.Id > 0);
    }

    [Fact]
    public void Insert_WithIdentity_IncrementsIds()
    {
        using var repo = CreateRepo<TestEntity>();
        var e1 = repo.Insert(new TestEntity { Name = "Alice" });
        var e2 = repo.Insert(new TestEntity { Name = "Bob" });
        Assert.Equal(e1.Id + 1, e2.Id);
    }

    [Fact]
    public void Insert_WithoutIdentity_InsertsSuccessfully()
    {
        using var repo = CreateRepo<TestEntityNoIdentity>();
        var entity = repo.Insert(new TestEntityNoIdentity { Id = 10, Value = "test" });
        Assert.Equal(10, entity.Id);

        var all = repo.GetAll().ToList();
        Assert.Single(all);
        Assert.Equal("test", all[0].Value);
    }

    [Fact]
    public void InsertRange_ReturnsAllWithIds()
    {
        using var repo = CreateRepo<TestEntity>();
        var entities = repo.InsertRange(new[]
        {
            new TestEntity { Name = "A" },
            new TestEntity { Name = "B" },
            new TestEntity { Name = "C" }
        }).ToList();

        Assert.Equal(3, entities.Count);
        Assert.All(entities, e => Assert.True(e.Id > 0));
        Assert.Equal(3, entities.Select(e => e.Id).Distinct().Count());
    }

    // --- GetAll ---

    [Fact]
    public void GetAll_PopulatedTable_ReturnsAll()
    {
        using var repo = CreateRepo<TestEntity>();
        repo.Insert(new TestEntity { Name = "A" });
        repo.Insert(new TestEntity { Name = "B" });

        var all = repo.GetAll().ToList();
        Assert.Equal(2, all.Count);
    }

    [Fact]
    public void GetAll_EmptyTable_ReturnsEmpty()
    {
        using var repo = CreateRepo<TestEntity>();
        var all = repo.GetAll().ToList();
        Assert.Empty(all);
    }

    // --- Find ---

    [Fact]
    public void Find_WithPredicate_ReturnsMatchingEntities()
    {
        using var repo = CreateRepo<TestEntity>();
        repo.Insert(new TestEntity { Name = "Alice", IsActive = true });
        repo.Insert(new TestEntity { Name = "Bob", IsActive = false });
        repo.Insert(new TestEntity { Name = "Charlie", IsActive = true });

        var active = repo.Find(e => e.IsActive).ToList();
        Assert.Equal(2, active.Count);
        Assert.All(active, e => Assert.True(e.IsActive));
    }

    // --- FirstOrDefault ---

    [Fact]
    public void FirstOrDefault_WithMatch_ReturnsEntity()
    {
        using var repo = CreateRepo<TestEntity>();
        repo.Insert(new TestEntity { Name = "Alice" });

        var result = repo.FirstOrDefault(e => e.Name == "Alice");
        Assert.NotNull(result);
        Assert.Equal("Alice", result!.Name);
    }

    [Fact]
    public void FirstOrDefault_NoMatch_ReturnsNull()
    {
        using var repo = CreateRepo<TestEntity>();
        repo.Insert(new TestEntity { Name = "Alice" });

        var result = repo.FirstOrDefault(e => e.Name == "Nobody");
        Assert.Null(result);
    }

    // --- Select ---

    [Fact]
    public void Select_Projection_ReturnsProjectedValues()
    {
        using var repo = CreateRepo<TestEntity>();
        repo.Insert(new TestEntity { Name = "Alice" });
        repo.Insert(new TestEntity { Name = "Bob" });

        var names = repo.Select(e => e.Name).ToList();
        Assert.Equal(2, names.Count);
        Assert.Contains("Alice", names);
        Assert.Contains("Bob", names);
    }

    // --- Query ---

    [Fact]
    public void Query_CustomLinq_ReturnsExpectedResults()
    {
        using var repo = CreateRepo<TestEntity>();
        repo.Insert(new TestEntity { Name = "Alice", IsActive = true });
        repo.Insert(new TestEntity { Name = "Bob", IsActive = false });
        repo.Insert(new TestEntity { Name = "Charlie", IsActive = true });

        var result = repo.Query(q => q.Where(e => e.IsActive).OrderBy(e => e.Name).Select(e => e.Name)).ToList();
        Assert.Equal(2, result.Count);
        Assert.Equal("Alice", result[0]);
        Assert.Equal("Charlie", result[1]);
    }

    // --- Update ---

    [Fact]
    public void Update_ModifiesEntity()
    {
        using var repo = CreateRepo<TestEntity>();
        var entity = repo.Insert(new TestEntity { Name = "Alice", IsActive = false });

        entity.Name = "Updated";
        entity.IsActive = true;
        var affected = repo.Update(entity);

        Assert.Equal(1, affected);
        var fetched = repo.FirstOrDefault(e => e.Id == entity.Id);
        Assert.NotNull(fetched);
        Assert.Equal("Updated", fetched!.Name);
        Assert.True(fetched.IsActive);
    }

    [Fact]
    public void UpdateRange_ModifiesMultipleEntities()
    {
        using var repo = CreateRepo<TestEntity>();
        var e1 = repo.Insert(new TestEntity { Name = "A" });
        var e2 = repo.Insert(new TestEntity { Name = "B" });

        e1.Name = "A2";
        e2.Name = "B2";
        var affected = repo.UpdateRange(new[] { e1, e2 });

        Assert.Equal(2, affected);
        Assert.Equal("A2", repo.FirstOrDefault(e => e.Id == e1.Id)!.Name);
        Assert.Equal("B2", repo.FirstOrDefault(e => e.Id == e2.Id)!.Name);
    }

    // --- Delete ---

    [Fact]
    public void Delete_RemovesEntity()
    {
        using var repo = CreateRepo<TestEntity>();
        var entity = repo.Insert(new TestEntity { Name = "Alice" });

        var affected = repo.Delete(entity);
        Assert.Equal(1, affected);
        Assert.Empty(repo.GetAll());
    }

    [Fact]
    public void DeleteRange_RemovesMultipleEntities()
    {
        using var repo = CreateRepo<TestEntity>();
        var e1 = repo.Insert(new TestEntity { Name = "A" });
        var e2 = repo.Insert(new TestEntity { Name = "B" });
        repo.Insert(new TestEntity { Name = "C" });

        var affected = repo.DeleteRange(new[] { e1, e2 });
        Assert.Equal(2, affected);
        Assert.Single(repo.GetAll());
    }

    [Fact]
    public void DeleteMany_RemovesByPredicate()
    {
        using var repo = CreateRepo<TestEntity>();
        repo.Insert(new TestEntity { Name = "A", IsActive = true });
        repo.Insert(new TestEntity { Name = "B", IsActive = false });
        repo.Insert(new TestEntity { Name = "C", IsActive = true });

        var affected = repo.DeleteMany(e => e.IsActive);
        Assert.Equal(2, affected);

        var remaining = repo.GetAll().ToList();
        Assert.Single(remaining);
        Assert.Equal("B", remaining[0].Name);
    }

    // --- Count ---

    [Fact]
    public void Count_ReturnsTotal()
    {
        using var repo = CreateRepo<TestEntity>();
        repo.Insert(new TestEntity { Name = "A" });
        repo.Insert(new TestEntity { Name = "B" });

        Assert.Equal(2, repo.Count());
    }

    [Fact]
    public void Count_WithPredicate_ReturnsFilteredCount()
    {
        using var repo = CreateRepo<TestEntity>();
        repo.Insert(new TestEntity { Name = "A", IsActive = true });
        repo.Insert(new TestEntity { Name = "B", IsActive = false });
        repo.Insert(new TestEntity { Name = "C", IsActive = true });

        Assert.Equal(2, repo.Count(e => e.IsActive));
    }

    // --- Exists ---

    [Fact]
    public void Exists_WhenTrue_ReturnsTrue()
    {
        using var repo = CreateRepo<TestEntity>();
        repo.Insert(new TestEntity { Name = "Alice" });

        Assert.True(repo.Exists(e => e.Name == "Alice"));
    }

    [Fact]
    public void Exists_WhenFalse_ReturnsFalse()
    {
        using var repo = CreateRepo<TestEntity>();
        repo.Insert(new TestEntity { Name = "Alice" });

        Assert.False(repo.Exists(e => e.Name == "Nobody"));
    }

    [Fact]
    public void Exists_EmptyTable_ReturnsFalse()
    {
        using var repo = CreateRepo<TestEntity>();
        Assert.False(repo.Exists(e => e.Name == "Alice"));
    }

    // --- Enum round-trip ---

    [Fact]
    public void Insert_EnumProperty_RoundTrips()
    {
        using var repo = CreateRepo<TestEntityWithEnum>();
        var entity = repo.Insert(new TestEntityWithEnum { Name = "task", Status = TestStatus.Completed });

        var fetched = repo.FirstOrDefault(e => e.Id == entity.Id);
        Assert.NotNull(fetched);
        Assert.Equal(TestStatus.Completed, fetched!.Status);
    }

    // --- Nullable round-trip ---

    [Fact]
    public void Insert_NullableProperties_RoundTrips()
    {
        using var repo = CreateRepo<TestEntityWithNullables>();

        var withNulls = repo.Insert(new TestEntityWithNullables());
        var withValues = repo.Insert(new TestEntityWithNullables
        {
            NullableName = "test",
            NullableInt = 42,
            NullableDate = new DateTime(2024, 1, 15)
        });

        var fetchedNulls = repo.FirstOrDefault(e => e.Id == withNulls.Id)!;
        Assert.Null(fetchedNulls.NullableName);
        Assert.Null(fetchedNulls.NullableInt);
        Assert.Null(fetchedNulls.NullableDate);

        var fetchedValues = repo.FirstOrDefault(e => e.Id == withValues.Id)!;
        Assert.Equal("test", fetchedValues.NullableName);
        Assert.Equal(42, fetchedValues.NullableInt);
        Assert.Equal(new DateTime(2024, 1, 15), fetchedValues.NullableDate);
    }

    // --- Long ID ---

    [Fact]
    public void Insert_LongId_RoundTrips()
    {
        using var repo = CreateRepo<LongIdEntity>();
        var entity = repo.Insert(new LongIdEntity { Name = "long-test" });

        Assert.True(entity.Id > 0);
        var fetched = repo.FirstOrDefault(e => e.Id == entity.Id);
        Assert.NotNull(fetched);
        Assert.Equal("long-test", fetched!.Name);
    }

    // --- Convention entity ---

    [Fact]
    public void Insert_ConventionEntity_NoColumnAttributes_Works()
    {
        using var repo = CreateRepo<ConventionEntity>();
        var entity = repo.Insert(new ConventionEntity { Name = "conv", Score = 100, IsActive = true });

        Assert.True(entity.Id > 0);
        var fetched = repo.FirstOrDefault(e => e.Id == entity.Id)!;
        Assert.Equal("conv", fetched.Name);
        Assert.Equal(100, fetched.Score);
        Assert.True(fetched.IsActive);
    }

    // --- Multiple entity types sharing DB ---

    [Fact]
    public void MultipleEntityTypes_SameDatabase_WorkIndependently()
    {
        using var repo1 = CreateRepo<TestEntity>();
        using var repo2 = new Repository<TestEntityWithEnum>(ProviderName, ConnectionString);

        repo1.Insert(new TestEntity { Name = "test" });
        repo2.Insert(new TestEntityWithEnum { Name = "enum-test", Status = TestStatus.Active });

        Assert.Single(repo1.GetAll());
        Assert.Single(repo2.GetAll());
    }

    // --- Dispose ---

    [Fact]
    public void Dispose_DoesNotThrow()
    {
        var repo = CreateRepo<TestEntity>();
        repo.Dispose();
    }

    [Fact]
    public void Dispose_CalledTwice_DoesNotThrow()
    {
        var repo = CreateRepo<TestEntity>();
        repo.Dispose();
        repo.Dispose();
    }
}
