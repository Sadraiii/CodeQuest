## Why DTOs?

A **DTO** (data transfer object) is a small type that describes exactly what goes into or out of your API. It's usually a `record`, separate from your database entities:

```csharp
public class Hero                       // entity: stored in the database
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public bool IsAdmin { get; set; }
}

public record CreateHeroRequest(string Name, string Class);   // what clients send
public record HeroResponse(int Id, string Name, string Class); // what clients get back
```

If an endpoint accepted the entity directly, a client could send `"isAdmin": true` and promote itself. That's called **over-posting**. If it returned the entity, it would leak `PasswordHash`. DTOs make the contract explicit, and they let you change the database without breaking clients.

?> An endpoint returns the `Hero` entity above as JSON. What's the main risk?
- The response is slower
+ It exposes fields like `PasswordHash` that clients should never see
- JSON can't represent a `bool`
- Clients can't read the `Id`
hint: What does the JSON serializer do with every public property?
why: Serializing an entity sends all its public properties, including sensitive ones. A response DTO lists only the fields you mean to share.

## Validating input

In .NET 10, minimal APIs can validate request DTOs with data annotations. Turn it on with `AddValidation()`:

```csharp
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddValidation();
var app = builder.Build();

app.MapPost("/heroes", (CreateHeroRequest request) =>
    TypedResults.Created($"/heroes/1", new HeroResponse(1, request.Name, request.Class)));

app.Run();

public record CreateHeroRequest(
    [Required, StringLength(20, MinimumLength = 2)] string Name,
    [Required] string Class);

public record HeroResponse(int Id, string Name, string Class);
```

If a request breaks a rule, the framework answers **400 Bad Request** with a *problem details* body listing each error, and your handler never runs. Validation also covers query string and header parameters.

?> With the rules above, which request body is rejected?
- `{ "name": "Ada", "class": "Mage" }`
+ `{ "name": "Ada Lovelace the Tireless", "class": "Mage" }`
- `{ "name": "Al", "class": "Knight" }`
- `{ "name": "Grace", "class": "Ranger" }`
hint: Check each name against `StringLength(20, MinimumLength = 2)`.
why: "Ada Lovelace the Tireless" has 25 characters, over the 20 maximum. "Al" is exactly 2, which the minimum allows.

## Mapping between entities and DTOs

Keep mapping simple and explicit. A small extension method or a `Select` in the database query is usually all you need:

```csharp
app.MapGet("/heroes", async (GameDb db) =>
    await db.Heroes
        .Select(h => new HeroResponse(h.Id, h.Name, h.Class))   // only these columns are read
        .ToListAsync());

static class HeroMapping
{
    public static HeroResponse ToResponse(this Hero hero) =>
        new(hero.Id, hero.Name, hero.Class);
}
```

Projecting with `Select` straight into the DTO means Entity Framework Core only queries the columns you return. Plain mapping code is easy to read and debug, and the compiler checks it.

?> What's a benefit of `.Select(h => new HeroResponse(...))` in an EF Core query, compared with loading the entities and mapping afterwards?
- It skips validation
+ The database only returns the columns the DTO needs
- It caches the results forever
- It makes the endpoint return XML
hint: EF Core turns the `Select` into SQL.
why: EF Core translates the projection into a SQL `SELECT` with just those columns, so less data is read and sensitive columns never leave the database.
