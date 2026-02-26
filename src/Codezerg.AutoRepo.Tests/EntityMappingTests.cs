using LinqToDB.Mapping;
using Xunit;

namespace Codezerg.AutoRepo.Tests;

public class EntityMappingTests
{
    [Fact]
    public void GetTableName_WithTableAttribute_ReturnsAttributeName()
    {
        var name = EntityMapping<TestEntity>.GetTableName();
        Assert.Equal("TestEntities", name);
    }

    [Fact]
    public void GetTableName_WithoutTableAttribute_ReturnsClassName()
    {
        var name = EntityMapping<NoTableAttributeEntity>.GetTableName();
        Assert.Equal("NoTableAttributeEntity", name);
    }

    [Fact]
    public void GetMappingSchema_ReturnsNonNull()
    {
        var schema = EntityMapping<TestEntity>.GetMappingSchema();
        Assert.NotNull(schema);
    }

    [Fact]
    public void GetMappingSchema_ReturnsSameInstanceOnRepeatCall()
    {
        var schema1 = EntityMapping<TestEntity>.GetMappingSchema();
        var schema2 = EntityMapping<TestEntity>.GetMappingSchema();
        Assert.Same(schema1, schema2);
    }

    [Fact]
    public void GetMappingSchema_ConventionEntity_AutoMapsUndecoratedProperties()
    {
        var schema = EntityMapping<ConventionEntity>.GetMappingSchema();
        var descriptor = schema.GetEntityDescriptor(typeof(ConventionEntity));
        var columnNames = descriptor.Columns.Select(c => c.ColumnName).ToList();

        Assert.Contains("Id", columnNames);
        Assert.Contains("Name", columnNames);
        Assert.Contains("Score", columnNames);
        Assert.Contains("IsActive", columnNames);
    }

    [Fact]
    public void GetMappingSchema_ExclusionEntity_ExcludesNotColumnAndCollections()
    {
        var schema = EntityMapping<ExclusionEntity>.GetMappingSchema();
        var descriptor = schema.GetEntityDescriptor(typeof(ExclusionEntity));
        var columnNames = descriptor.Columns.Select(c => c.ColumnName).ToList();

        Assert.Contains("Id", columnNames);
        Assert.Contains("Name", columnNames);
        Assert.DoesNotContain("Ignored", columnNames);
        Assert.DoesNotContain("Tags", columnNames);
        Assert.DoesNotContain("Numbers", columnNames);
    }

    [Fact]
    public void GetMappingSchema_EnumProperty_MappedAsInt32()
    {
        var schema = EntityMapping<TestEntityWithEnum>.GetMappingSchema();
        var descriptor = schema.GetEntityDescriptor(typeof(TestEntityWithEnum));
        var statusColumn = descriptor.Columns.First(c => c.ColumnName == "Status");

        Assert.Equal(LinqToDB.DataType.Int32, statusColumn.DataType);
    }

    [Fact]
    public void GetMappingSchema_NullableEnumProperty_MappedAsInt32()
    {
        var schema = EntityMapping<NullableEnumEntity>.GetMappingSchema();
        var descriptor = schema.GetEntityDescriptor(typeof(NullableEnumEntity));
        var statusColumn = descriptor.Columns.First(c => c.ColumnName == "Status");

        Assert.Equal(LinqToDB.DataType.Int32, statusColumn.DataType);
    }

    [Fact]
    public void GetMappingSchema_NullableTypes_MarkedCanBeNull()
    {
        var schema = EntityMapping<TestEntityWithNullables>.GetMappingSchema();
        var descriptor = schema.GetEntityDescriptor(typeof(TestEntityWithNullables));

        var nullableName = descriptor.Columns.First(c => c.ColumnName == "NullableName");
        var nullableInt = descriptor.Columns.First(c => c.ColumnName == "NullableInt");
        var nullableDate = descriptor.Columns.First(c => c.ColumnName == "NullableDate");

        Assert.True(nullableName.CanBeNull);
        Assert.True(nullableInt.CanBeNull);
        Assert.True(nullableDate.CanBeNull);
    }

    [Fact]
    public void GetMappingSchema_ValueTypes_MarkedNotNullable()
    {
        var schema = EntityMapping<TestEntity>.GetMappingSchema();
        var descriptor = schema.GetEntityDescriptor(typeof(TestEntity));

        var isActive = descriptor.Columns.First(c => c.ColumnName == "IsActive");
        Assert.False(isActive.CanBeNull);
    }

    [Fact]
    public void ResetForTesting_AllowsSchemaRegeneration()
    {
        var schema1 = EntityMapping<ConventionEntity>.GetMappingSchema();
        EntityMapping<ConventionEntity>.ResetForTesting();
        var schema2 = EntityMapping<ConventionEntity>.GetMappingSchema();

        Assert.NotSame(schema1, schema2);
    }
}
