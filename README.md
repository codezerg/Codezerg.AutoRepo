# Codezerg.AutoRepo

A generic repository for LINQ2DB with automatic schema migration. Define your entities — tables are created, columns are added, and types are altered automatically at runtime.

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

## Installation

```bash
dotnet add package Codezerg.AutoRepo
```

Requires a LINQ2DB data provider for your database. For SQLite:

```bash
dotnet add package linq2db.SQLite
```

## Quick Start

Define an entity and start using it — no manual migrations needed:

```csharp
using Codezerg.AutoRepo;
using LinqToDB.Mapping;

[Table("users")]
public class User
{
    [PrimaryKey, Identity]
    public int Id { get; set; }

    [Column]
    public string Name { get; set; } = "";

    [Column]
    public string Email { get; set; } = "";

    [Column]
    public bool IsActive { get; set; }
}

using var repo = new Repository<User>(
    "SQLite.MS",
    "Data Source=app.db");

// The "users" table is created automatically on first use.

var user = repo.Insert(new User { Name = "Alice", Email = "alice@example.com", IsActive = true });
Console.WriteLine(user.Id); // Auto-generated identity is set on the entity.
```

## API

`Repository<T>` implements `IRepository<T>` and provides the following operations:

### Create

```csharp
T Insert(T entity);
IEnumerable<T> InsertRange(IEnumerable<T> entities);
```

When the entity has a `[PrimaryKey, Identity]` property, `Insert` writes the generated ID back onto the entity.

### Read

```csharp
IEnumerable<T> GetAll();
IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
T? FirstOrDefault(Expression<Func<T, bool>> predicate);
IEnumerable<TResult> Select<TResult>(Expression<Func<T, TResult>> selector);
IEnumerable<TResult> Query<TResult>(Func<IQueryable<T>, IEnumerable<TResult>> query);
```

### Update

```csharp
int Update(T entity);
int UpdateRange(IEnumerable<T> entities);
```

### Delete

```csharp
int Delete(T entity);
int DeleteRange(IEnumerable<T> entities);
int DeleteMany(Expression<Func<T, bool>> predicate);
```

### Query Helpers

```csharp
int Count();
int Count(Expression<Func<T, bool>> predicate);
bool Exists(Expression<Func<T, bool>> predicate);
```

## Entity Mapping

Entities are mapped using LINQ2DB attributes:

| Attribute | Purpose |
|---|---|
| `[Table("name")]` | Sets the table name. Defaults to the class name if omitted. |
| `[Column]` | Maps a property to a column. |
| `[PrimaryKey]` | Marks the primary key. |
| `[Identity]` | Marks auto-increment. Use with `[PrimaryKey]`. |

```csharp
[Table("orders")]
public class Order
{
    [PrimaryKey, Identity]
    public long Id { get; set; }

    [Column]
    public int UserId { get; set; }

    [Column]
    public decimal Amount { get; set; }

    [Column]
    public DateTime CreatedAt { get; set; }

    [Column]
    public OrderStatus Status { get; set; } // Enums are stored as integers.
}
```

Properties that are collections, arrays, or lack a getter/setter are automatically excluded from mapping.

## Automatic Migration

Schema migration runs once per entity type per connection string, on first `Repository<T>` construction. It is thread-safe and performs the following:

1. **Table missing** — creates it with all mapped columns.
2. **New columns** — adds them via `ALTER TABLE ADD COLUMN`.
3. **Column type changed** — recreates the table preserving existing data (SQLite).

Migration is additive — columns are never dropped. Add a property to your entity, restart, and the column appears.

## Usage Examples

### Filtering and projection

```csharp
var activeUsers = repo.Find(u => u.IsActive);

var names = repo.Select(u => u.Name);

var topOrders = repo.Query(q =>
    q.Where(o => o.Amount > 100)
     .OrderByDescending(o => o.Amount)
     .Take(10));
```

### Bulk operations

```csharp
var users = repo.InsertRange(new[]
{
    new User { Name = "Bob", Email = "bob@example.com" },
    new User { Name = "Carol", Email = "carol@example.com" },
});
// Each entity has its Id populated after insert.

repo.DeleteMany(u => !u.IsActive);
```

### Evolving the schema

```csharp
// v1
public class Product
{
    [PrimaryKey, Identity]
    public int Id { get; set; }

    [Column]
    public string Name { get; set; } = "";
}

// v2 — just add the property. The column is created automatically.
public class Product
{
    [PrimaryKey, Identity]
    public int Id { get; set; }

    [Column]
    public string Name { get; set; } = "";

    [Column]
    public decimal Price { get; set; }
}
```

## Requirements

- .NET Standard 2.0 compatible runtime (.NET Framework 4.6.1+, .NET Core 2.0+, .NET 5+)
- [linq2db](https://www.nuget.org/packages/linq2db) v5.4.1+

Currently SQLite-specific (uses `PRAGMA` for schema inspection and SQLite DDL conventions for migrations).

## License

MIT
