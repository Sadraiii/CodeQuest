## A context is a unit of work

**Entity Framework Core** maps classes to tables and turns LINQ into SQL. It is a NuGet package plus a database provider, here SQLite (`dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version "10.*"`). Keep the major version in step with your .NET version; on .NET 10, a newer provider will not install:

```csharp
using Microsoft.EntityFrameworkCore;

public class Guild
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<Hero> Heroes { get; } = [];
}

public class Hero
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int Level { get; set; }
    public int GuildId { get; set; }
}

public class GameDb(DbContextOptions<GameDb> options) : DbContext(options)
{
    public DbSet<Guild> Guilds => Set<Guild>();
    public DbSet<Hero> Heroes => Set<Hero>();
}
```

A query is only a description until you enumerate it with `ToListAsync`, `FirstOrDefaultAsync` or a `foreach`. Filter before that point, so the database does the filtering:

```csharp
var strong = db.Heroes.Where(h => h.Level > 5);   // nothing sent yet
var list = await strong.OrderBy(h => h.Name).ToListAsync();
```

Calling `ToList()` first and `Where` afterwards loads the whole table into memory.

?> When is the SQL for `db.Heroes.Where(h => h.Level > 5)` sent?
- As soon as `Where` is called
+ When the results are enumerated, for example by `ToListAsync`
- When the context is created
- Only when `SaveChanges` is called
hint: A LINQ query can be built up in several steps before anything runs.
why: LINQ over a `DbSet` is deferred. Operators add to the query, and executing it happens at enumeration.

## The change tracker

Entities returned by a query are **tracked**: the context remembers their original values. `SaveChangesAsync` compares and writes only what changed, in one transaction:

```csharp
var ada = await db.Heroes.SingleAsync(h => h.Name == "Ada");
ada.Level++;
await db.SaveChangesAsync();          // UPDATE of Level only
```

Loading the same row again in one context gives you the same object. For read-only screens, add `AsNoTracking()` to skip that bookkeeping. The mistake that follows is editing such an entity and expecting `SaveChanges` to notice. It won't.

?> You load a hero with `AsNoTracking()`, change `Level` and call `SaveChangesAsync()`. What is saved?
- The new level
- The whole row
+ Nothing
- It throws an exception
hint: What does the context know about an object it isn't tracking?
why: The context holds no entry for the object, so there is no change to detect.

## The N+1 query

Loading parents and then asking the database once per parent is the classic performance bug. Say you have 100 guilds:

```csharp
var guilds = await db.Guilds.ToListAsync();           // 1 query
foreach (var guild in guilds)
{
    int count = await db.Heroes                       // 100 more
        .CountAsync(h => h.GuildId == guild.Id);
}
```

Ask for everything you need at once. A projection fetches only the columns you use:

```csharp
var rows = await db.Guilds
    .Select(g => new { g.Name, Count = g.Heroes.Count })
    .ToListAsync();                                   // 1 query
```

When you need the entities themselves, use `Include(g => g.Heroes)`. Several collection includes in one JOIN multiply rows; `AsSplitQuery()` trades that for one query per collection. Turn on query logging and read the SQL instead of guessing.

?> A page shows 50 guild names and each guild's member count. What avoids 51 queries?
- Calling `ToListAsync` twice
+ A projection that selects the name and `Heroes.Count`
- Looping with `await` inside `foreach`
- Adding `AsNoTracking()` to the loop
hint: Can the database count while it lists the guilds?
why: The projection becomes a single SQL query with the count computed in the database. No-tracking does not reduce the number of round trips.

## Bulk updates bypass the tracker

`ExecuteUpdateAsync` and `ExecuteDeleteAsync` send one statement without loading entities:

```csharp
var ada = await db.Heroes.SingleAsync(h => h.Name == "Ada");   // Level 5

await db.Heroes.ExecuteUpdateAsync(set =>
    set.SetProperty(h => h.Level, h => h.Level + 1));

Console.WriteLine(ada.Level);   // still 5
```

Fast, but the tracked object is now stale, and a later `SaveChanges` can write old values over the update. Each call is also its own transaction; wrap several in `db.Database.BeginTransactionAsync()` and commit when all succeed.

?> After `ExecuteUpdateAsync`, what do already tracked entities contain?
- The new values
+ Their old values
- `null`
- They are removed from the context
hint: The statement goes straight to the database.
why: The bulk operation doesn't touch the change tracker, so objects loaded earlier keep the values they were loaded with.

## Lifetime, concurrency and tests

A `DbContext` is **not thread-safe** and is meant to be short-lived. In ASP.NET Core `AddDbContext` gives one per request. In Blazor Server, or for parallel work, use `IDbContextFactory<T>` and dispose what it creates. Never start a second operation before the first is awaited.

Two users can edit the same row. Mark a property as a **concurrency token** (`[Timestamp]` for a SQL Server `rowversion`, or `[ConcurrencyCheck]` on a value you change yourself), and the losing `SaveChanges` throws `DbUpdateConcurrencyException` instead of overwriting.

For tests, prefer the same database engine you run in production. The EF in-memory provider is not a relational database and Microsoft discourages it for testing.

EF is a poor fit for heavy reporting queries or mass data loads; plain SQL (`FromSql`, `ExecuteSql` or a lighter library) is fine there.

?> Why must two tasks not share one `DbContext` and run queries at the same time?
- Each query would be cached twice
+ A context is not thread-safe and allows one operation at a time
- The database only accepts one connection
- LINQ can't run inside tasks
hint: What does the context keep track of while a query runs?
why: The context's state is not built for concurrent use. EF usually detects it and throws `InvalidOperationException`, but it can also corrupt data.
