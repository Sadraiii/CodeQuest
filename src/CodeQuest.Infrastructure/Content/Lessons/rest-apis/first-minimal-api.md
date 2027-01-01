## A whole API in a few lines

ASP.NET Core **minimal APIs** map URLs straight to handler functions. Create one with `dotnet new web`, and `Program.cs` is all you need:

```csharp
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Welcome, adventurer!");

app.Run();
```

`CreateBuilder` sets up configuration, logging and dependency injection. `Build` creates the app, the `Map...` calls register **endpoints**, and `Run` starts the web server. `dotnet run` prints the URL it listens on.

?> Put the program in order so it starts and answers at `/`.
```order
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", () => "Welcome, adventurer!");
app.Run();
```
hint: `app` has to exist before it can be given routes, and `Run` doesn't return until the server stops.
why: The builder builds the app, routes are added to it, and `Run` starts listening, so it comes last.

## Route parameters and return values

Handlers can take parameters. A name that matches a `{route}` segment is filled from the URL, and constraints like `:int` restrict the match:

```csharp
var heroes = new List<string> { "Ada", "Grace" };

app.MapGet("/heroes", () => heroes);

app.MapGet("/heroes/{id:int}", (int id) =>
    id >= 0 && id < heroes.Count
        ? Results.Ok(heroes[id])
        : Results.NotFound());
```

What you return decides the response. A `string` becomes `text/plain`. Other objects are serialized to **JSON** with status `200`. `Results.Ok`, `Results.NotFound`, `Results.Created` and their friends let you choose the status code yourself. (`TypedResults` does the same, with types that OpenAPI can describe.)

?> What does `GET /heroes/5` return with the code above?
- `200` with an empty body
+ `404 Not Found`
- `500 Internal Server Error`
- `400 Bad Request`
hint: There are only two heroes. Which branch runs?
why: `5` passes the `:int` constraint, but it's not a valid index, so the handler returns `Results.NotFound()`, a `404`.

## Accepting data with POST

For `POST` and `PUT`, a parameter of a complex type is read from the **JSON body**. Return `201 Created` with the new resource's location:

```csharp
app.MapPost("/heroes", (NewHero hero) =>
{
    heroes.Add(hero.Name);
    var id = heroes.Count - 1;
    return Results.Created($"/heroes/{id}", hero);
});

record NewHero(string Name);
```

Try it from a terminal:

```bash
curl -X POST http://localhost:5000/heroes \
  -H "Content-Type: application/json" \
  -d '{"name":"Linus"}'
```

JSON property names match case-insensitively, so `"name"` fills `Name`. If the body isn't valid JSON for `NewHero`, ASP.NET Core rejects the request with `400 Bad Request` before your handler runs.

?> What status code does `Results.Created(...)` send?
- `200 OK`
+ `201 Created`
- `202 Accepted`
- `204 No Content`
hint: The method name is a strong clue.
why: `Results.Created` responds with `201` and sets the `Location` header to the URL you pass.
