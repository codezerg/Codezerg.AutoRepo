using Codezerg.AutoRepo;
using LinqToDB.Mapping;

const string connectionString = "Data Source=example.db";
const string provider = "SQLite.MS";

// --- Run demo ---

var repo = new Repository<TaskItem>(provider, connectionString);

Console.WriteLine("=== AutoRepo Example ===");
Console.WriteLine();

// Insert
var task1 = repo.Insert(new TaskItem { Title = "Buy groceries" });
Console.WriteLine($"Inserted: Id={task1.Id}, Title=\"{task1.Title}\"");

// InsertRange
var tasks = repo.InsertRange(new[]
{
    new TaskItem { Title = "Walk the dog" },
    new TaskItem { Title = "Write code", IsComplete = true },
    new TaskItem { Title = "Read a book" }
}).ToList();
Console.WriteLine($"InsertRange: added {tasks.Count} tasks (Ids: {string.Join(", ", tasks.Select(t => t.Id))})");
Console.WriteLine();

// GetAll
var all = repo.GetAll().ToList();
Console.WriteLine($"GetAll: {all.Count} tasks");
foreach (var t in all)
    Console.WriteLine($"  [{(t.IsComplete ? "x" : " ")}] {t.Id}: {t.Title}");
Console.WriteLine();

// Find
var incomplete = repo.Find(t => !t.IsComplete).ToList();
Console.WriteLine($"Find(incomplete): {incomplete.Count} tasks");
Console.WriteLine();

// FirstOrDefault
var first = repo.FirstOrDefault(t => t.Title == "Buy groceries");
Console.WriteLine($"FirstOrDefault(\"Buy groceries\"): {(first != null ? $"Id={first.Id}" : "not found")}");
Console.WriteLine();

// Update
task1.IsComplete = true;
var updated = repo.Update(task1);
Console.WriteLine($"Update: {updated} row(s) affected — \"Buy groceries\" marked complete");
Console.WriteLine();

// Count
Console.WriteLine($"Count: {repo.Count()} total");
Console.WriteLine($"Count(complete): {repo.Count(t => t.IsComplete)}");
Console.WriteLine();

// Exists
Console.WriteLine($"Exists(\"Walk the dog\"): {repo.Exists(t => t.Title == "Walk the dog")}");
Console.WriteLine($"Exists(\"Fly to Mars\"): {repo.Exists(t => t.Title == "Fly to Mars")}");
Console.WriteLine();

// Select
var titles = repo.Select(t => t.Title).ToList();
Console.WriteLine($"Select(titles): {string.Join(", ", titles.Select(t => $"\"{t}\""))}");
Console.WriteLine();

// Query (custom LINQ)
var completeTitles = repo.Query(q =>
    q.Where(t => t.IsComplete).Select(t => t.Title)).ToList();
Console.WriteLine($"Query(complete titles): {string.Join(", ", completeTitles.Select(t => $"\"{t}\""))}");
Console.WriteLine();

// Delete
var deleted = repo.Delete(task1);
Console.WriteLine($"Delete(\"Buy groceries\"): {deleted} row(s)");

// DeleteMany
var deletedMany = repo.DeleteMany(t => !t.IsComplete);
Console.WriteLine($"DeleteMany(incomplete): {deletedMany} row(s)");
Console.WriteLine();

// Final count
Console.WriteLine($"Final count: {repo.Count()}");
Console.WriteLine();
Console.WriteLine("=== Done ===");

// Cleanup
repo.Dispose();
File.Delete("example.db");
File.Delete("example.db-wal");
File.Delete("example.db-shm");

// --- Entity definition ---

[Table(Name = "Tasks")]
class TaskItem
{
    [PrimaryKey, Identity]
    public int Id { get; set; }

    [Column]
    public string Title { get; set; } = string.Empty;

    [Column]
    public bool IsComplete { get; set; }
}
