## What OpenAPI is

**OpenAPI** is a standard, machine-readable description of an HTTP API: its paths, methods, parameters, request and response bodies, and status codes, written as JSON or YAML.

```json
{
  "openapi": "3.1.1",
  "paths": {
    "/heroes/{id}": {
      "get": {
        "parameters": [{ "name": "id", "in": "path", "required": true, "schema": { "type": "integer" } }],
        "responses": { "200": { "description": "OK" }, "404": { "description": "Not Found" } }
      }
    }
  }
}
```

From one document, tools can show interactive docs, generate client code in other languages, run contract tests and mock the API. It's the API's contract, so it should always match what the code actually does.

?> Which of these can tools do with an OpenAPI document?
- Make the API run faster
+ Generate client code that calls the API
- Encrypt the API's traffic
- Replace the API's database
hint: The document describes the API's inputs and outputs.
why: Because the document describes every endpoint and model, generators can produce typed clients, and other tools can build docs, mocks and contract tests.

## Generating it in ASP.NET Core

The `Microsoft.AspNetCore.OpenApi` package builds the document from your endpoints at runtime:

```csharp
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();          // serves /openapi/v1.json
}

app.MapGet("/heroes/{id:int}", Results<Ok<HeroResponse>, NotFound> (int id) =>
        id == 1 ? TypedResults.Ok(new HeroResponse(1, "Ada")) : TypedResults.NotFound())
    .WithSummary("Get one hero")
    .WithTags("Heroes");

app.Run();

public record HeroResponse(int Id, string Name);
```

`AddOpenApi()` registers the generator and `MapOpenApi()` serves the document, by default at `/openapi/v1.json`. In .NET 10 it generates OpenAPI 3.1 by default. Returning `TypedResults` with a `Results<...>` return type lets the generator see **every** possible response, here 200 with a body and 404.

?> With `AddOpenApi()` and `MapOpenApi()` and the defaults, where is the document served?
- `/swagger.json`
+ `/openapi/v1.json`
- `/api/docs`
- It's written to a file, not served
hint: The default document name is `v1`.
why: `MapOpenApi()` serves the document at `/openapi/{documentName}.json`, and the default name is `v1`.

## Exploring and describing the API

The package produces the document but no UI. To try requests in a browser, add a separate viewer such as Scalar or Swagger UI and point it at `/openapi/v1.json`. CodeQuest serves its document at `/openapi/v1.json` in Development, so you can open it right now.

Good descriptions make the document useful:

- Use `TypedResults` so response types and status codes are known.
- Add summaries, descriptions and tags with `.WithSummary()`, `.WithDescription()` and `.WithTags()`.
- Describe errors too: a 400 with validation problems is part of the contract.
- Serve the document only where it's wanted. Many teams expose it only in Development, or protect it.

?> An endpoint returns `Results.Ok(hero)` from a lambda with no declared return type. What does OpenAPI learn about the response body?
- Its exact type and every status code
+ Very little, because the generator can't see inside the `IResult`
- Nothing; the endpoint is hidden
- The database schema
hint: `Results.Ok(...)` returns the general `IResult` interface.
why: `IResult` hides the concrete type, so the generator can't describe the body. `TypedResults` (or `.Produces<T>()`) makes the response type visible.
