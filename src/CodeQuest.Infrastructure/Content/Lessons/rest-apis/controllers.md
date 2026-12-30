## When a controller earns its place

A **controller** is a class that groups related endpoints. Each public method that handles a request is an **action**.

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();          // without this, no controller route exists
app.Run();
```

For a new project, Microsoft recommends minimal APIs. Controllers still pay off when you need MVC features such as custom model binders, application parts or OData, or when a large codebase and its team already work that way. Don't convert a working minimal API just to get classes: route groups already organize endpoints.

?> You call `AddControllers()` but forget `MapControllers()`. What does `GET /heroes` return for a `HeroesController`?
- `200 OK`
+ `404 Not Found`
- `405 Method Not Allowed`
- The app fails to build
hint: Registering services and adding routes are two separate jobs.
why: `AddControllers()` only registers services. `MapControllers()` adds the routes, so without it nothing matches the URL.

## Routes and results

```csharp
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("heroes")]
public class HeroesController(HeroStore store) : ControllerBase
{
    [HttpGet("{id:int}")]
    public ActionResult<Hero> GetById(int id)
    {
        Hero? hero = store.Find(id);
        return hero is null ? NotFound() : hero;
    }

    [HttpPost]
    public ActionResult<Hero> Create(NewHero input)
    {
        Hero hero = store.Add(input.Name);
        return CreatedAtAction(nameof(GetById), new { id = hero.Id }, hero);
    }
}
```

Derive from `ControllerBase`, not `Controller`: the latter adds support for views. `ActionResult<Hero>` lets an action return either a `Hero` (sent as `200`) or a result such as `NotFound()`. `CreatedAtAction` answers `201` with a `Location` header that points at the named action.

A common mistake: naming the action `GetByIdAsync`. MVC drops the `Async` suffix from action names by default, so `CreatedAtAction(nameof(GetByIdAsync), ...)` finds no route and throws.

?> An action is declared `public async Task<ActionResult<Hero>> FindAsync(int id)`. By default, what is its action name?
- `FindAsync`
+ `Find`
- `HeroesController.FindAsync`
- `Get`
hint: MVC trims something from method names.
why: `SuppressAsyncSuffixInActionNames` is `true` by default, so the action is called `Find`. Link to it by that name.

## Where parameters come from

`[ApiController]` lets MVC infer the source of each action parameter:

| Parameter | Inferred source |
|---|---|
| Type registered in DI | services |
| Name appears in the route template | route |
| `IFormFile` | form |
| Other complex type | request body (JSON) |
| Anything else, such as `int` or `string` | query string |

`CancellationToken` is special: it is supplied by the request and never read from the body. A request has one body, so two parameters inferred from it make the app throw. Write `[FromQuery]`, `[FromHeader]` and friends when the source isn't obvious to a reader.

?> Where do `id` and `notify` come from?
```csharp
[HttpPut("{id:int}")]
public IActionResult Update(int id, HeroChanges changes, bool notify)
```
- Both from the request body
+ `id` from the route, `notify` from the query string
- `id` from the query string, `notify` from the body
- Both from the route
look: 1
hint: Only one of the two names is in the route template.
why: `id` matches `{id:int}`. `notify` is a simple type that isn't in the template, so it comes from the query string. `changes` is the body.

## The automatic 400

With `[ApiController]`, a request whose model is invalid never reaches your action. MVC answers `400` with a validation problem that lists the errors per field:

```csharp
using System.ComponentModel.DataAnnotations;

public class NewHero
{
    [StringLength(20, MinimumLength = 2)]
    public string Name { get; set; } = "";

    [Required, Range(1, 99)]
    public int? Level { get; set; }
}
```

So an `if (!ModelState.IsValid)` check in the action is dead code. The trap is value types: a plain `int Level` that the client leaves out is simply `0`, and `[Required]` on it never fails. Make it `int?` when "missing" must differ from zero. In the other direction, a non-nullable reference type such as `string Name` without a default is treated as required when nullable reference types are on.

For rules that need the database, such as "name is taken", add the error yourself and return `ValidationProblem(ModelState)` so the body has the same shape.

?> The property is `[Required] public int Level { get; set; }` and the JSON body is `{}`. What does `[Required]` report?
+ Nothing, `Level` is `0`
- That `Level` is required
- A JSON parse error
- That `Level` is `null`
hint: Which values can an `int` hold?
why: An `int` can't be `null`, so a missing value becomes `0` and `[Required]` is satisfied. Use `int?` to detect a missing value.
