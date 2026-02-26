using LinqToDB.Mapping;

namespace Codezerg.AutoRepo.Tests;

[Table("TestEntities")]
public class TestEntity
{
    [PrimaryKey, Identity]
    public int Id { get; set; }

    [Column]
    public string Name { get; set; } = "";

    [Column]
    public bool IsActive { get; set; }
}

[Table("TestEntitiesNoIdentity")]
public class TestEntityNoIdentity
{
    [PrimaryKey]
    public int Id { get; set; }

    [Column]
    public string Value { get; set; } = "";
}

[Table("TestEntitiesNoPk")]
public class TestEntityNoPk
{
    [Column]
    public string Name { get; set; } = "";

    [Column]
    public int Score { get; set; }
}

public enum TestStatus
{
    Pending,
    Active,
    Completed
}

[Table("TestEntitiesWithEnum")]
public class TestEntityWithEnum
{
    [PrimaryKey, Identity]
    public int Id { get; set; }

    [Column]
    public string Name { get; set; } = "";

    [Column(DataType = LinqToDB.DataType.Int32)]
    public TestStatus Status { get; set; }
}

[Table("TestEntitiesWithNullables")]
public class TestEntityWithNullables
{
    [PrimaryKey, Identity]
    public int Id { get; set; }

    [Column]
    public string? NullableName { get; set; }

    [Column]
    public int? NullableInt { get; set; }

    [Column]
    public DateTime? NullableDate { get; set; }
}

[Table("ConventionEntities")]
public class ConventionEntity
{
    [PrimaryKey, Identity]
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public int Score { get; set; }

    public bool IsActive { get; set; }
}

public class NoTableAttributeEntity
{
    [PrimaryKey, Identity]
    public int Id { get; set; }

    [Column]
    public string Value { get; set; } = "";
}

[Table("ExclusionEntities")]
public class ExclusionEntity
{
    [PrimaryKey, Identity]
    public int Id { get; set; }

    [Column]
    public string Name { get; set; } = "";

    [NotColumn]
    public string Ignored { get; set; } = "";

    public List<string> Tags { get; set; } = new();

    public int[] Numbers { get; set; } = Array.Empty<int>();
}

[Table("EvolvingEntities")]
public class EvolvingEntityV1
{
    [PrimaryKey]
    public int Id { get; set; }

    [Column]
    public string Name { get; set; } = "";
}

[Table("EvolvingEntities")]
public class EvolvingEntityV2
{
    [PrimaryKey]
    public int Id { get; set; }

    [Column]
    public string Name { get; set; } = "";

    [Column]
    public string? Description { get; set; }
}

[Table("LongIdEntities")]
public class LongIdEntity
{
    [PrimaryKey, Identity, Column(DbType = "INTEGER")]
    public long Id { get; set; }

    [Column]
    public string Name { get; set; } = "";
}

[Table("NullableEnumEntities")]
public class NullableEnumEntity
{
    [PrimaryKey, Identity]
    public int Id { get; set; }

    [Column(DataType = LinqToDB.DataType.Int32)]
    public TestStatus? Status { get; set; }
}
