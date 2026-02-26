using Xunit;

namespace Codezerg.AutoRepo.Tests;

public class IdentityPropertyTests
{
    [Fact]
    public void Exists_WithIdentityAttribute_ReturnsTrue()
    {
        Assert.True(IdentityProperty<TestEntity>.Exists);
    }

    [Fact]
    public void Exists_WithPrimaryKeyOnly_ReturnsFalse()
    {
        Assert.False(IdentityProperty<TestEntityNoIdentity>.Exists);
    }

    [Fact]
    public void Exists_WithNoPrimaryKey_ReturnsFalse()
    {
        Assert.False(IdentityProperty<TestEntityNoPk>.Exists);
    }

    [Fact]
    public void Info_ReturnsCorrectPropertyName()
    {
        var info = IdentityProperty<TestEntity>.Info;
        Assert.NotNull(info);
        Assert.Equal("Id", info!.Name);
    }

    [Fact]
    public void Info_ReturnsCorrectPropertyType()
    {
        var info = IdentityProperty<TestEntity>.Info;
        Assert.NotNull(info);
        Assert.Equal(typeof(int), info!.PropertyType);
    }

    [Fact]
    public void Info_NoPrimaryKey_ReturnsNull()
    {
        Assert.Null(IdentityProperty<TestEntityNoPk>.Info);
    }

    [Fact]
    public void SetAndGet_RoundTrip()
    {
        var entity = new TestEntity();
        IdentityProperty<TestEntity>.Set(entity, 42);
        var value = IdentityProperty<TestEntity>.Get(entity);
        Assert.Equal(42, value);
    }

    [Fact]
    public void Set_TypeConversion_LongToInt()
    {
        var entity = new TestEntity();
        IdentityProperty<TestEntity>.Set(entity, (long)99);
        Assert.Equal(99, entity.Id);
    }

    [Fact]
    public void LongIdEntity_IdentityDetected()
    {
        Assert.True(IdentityProperty<LongIdEntity>.Exists);
        var info = IdentityProperty<LongIdEntity>.Info;
        Assert.NotNull(info);
        Assert.Equal(typeof(long), info!.PropertyType);
    }

    [Fact]
    public void Set_LongIdEntity_RoundTrip()
    {
        var entity = new LongIdEntity();
        IdentityProperty<LongIdEntity>.Set(entity, (long)123456789);
        var value = IdentityProperty<LongIdEntity>.Get(entity);
        Assert.Equal(123456789L, value);
    }
}
