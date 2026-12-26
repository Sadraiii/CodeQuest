## Hvad er OpenAPI?

**OpenAPI** er en standard for at beskrive et HTTP API i et format, som maskiner kan læse: stier, metoder, parametre, bodyer i requests og svar samt statuskoder, skrevet som JSON eller YAML.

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

Ud fra ét dokument kan værktøjer vise interaktiv dokumentation, generere klientkode i andre sprog, køre kontrakttests og mocke API'et. Det er API'ets kontrakt, så det skal altid passe med det, koden faktisk gør.

?> Hvad kan værktøjer bruge et OpenAPI-dokument til?
- At gøre API'et hurtigere
+ At generere klientkode, der kalder API'et
- At kryptere API'ets trafik
- At erstatte API'ets database
hint: Dokumentet beskriver, hvad API'et tager imod og sender tilbage.
why: Dokumentet beskriver alle endpoints og modeller, så generatorer kan lave typestærke klienter, og andre værktøjer kan lave dokumentation, mocks og kontrakttests.

## Generér dokumentet i ASP.NET Core

Pakken `Microsoft.AspNetCore.OpenApi` bygger dokumentet ud fra dine endpoints, mens appen kører:

```csharp
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();          // udstiller /openapi/v1.json
}

app.MapGet("/heroes/{id:int}", Results<Ok<HeroResponse>, NotFound> (int id) =>
        id == 1 ? TypedResults.Ok(new HeroResponse(1, "Ada")) : TypedResults.NotFound())
    .WithSummary("Hent én helt")
    .WithTags("Heroes");

app.Run();

public record HeroResponse(int Id, string Name);
```

`AddOpenApi()` registrerer generatoren, og `MapOpenApi()` udstiller dokumentet, som standard på `/openapi/v1.json`. I .NET 10 genereres der som standard OpenAPI 3.1. Når du returnerer `TypedResults` og angiver returtypen `Results<...>`, kan generatoren se **alle** mulige svar, her 200 med en body og 404.

?> Hvor finder du dokumentet, når du bruger `AddOpenApi()` og `MapOpenApi()` med standardindstillingerne?
- `/swagger.json`
+ `/openapi/v1.json`
- `/api/docs`
- Det skrives til en fil og udstilles ikke
hint: Dokumentet hedder som standard `v1`.
why: `MapOpenApi()` udstiller dokumentet på `/openapi/{documentName}.json`, og standardnavnet er `v1`.

## Udforsk og beskriv API'et

Pakken laver dokumentet, men har ingen brugerflade. Vil du prøve requests af i en browser, kan du tilføje et separat værktøj som Scalar eller Swagger UI og pege det på `/openapi/v1.json`. CodeQuest udstiller sit eget dokument på `/openapi/v1.json` i Development, så du kan åbne det med det samme.

Gode beskrivelser gør dokumentet nyttigt:

- Brug `TypedResults`, så svartyper og statuskoder er kendte.
- Tilføj resuméer, beskrivelser og tags med `.WithSummary()`, `.WithDescription()` og `.WithTags()`.
- Beskriv også fejl: en 400 med valideringsfejl er en del af kontrakten.
- Udstil kun dokumentet, hvor der er brug for det. Mange teams viser det kun i Development eller beskytter det.

?> Et endpoint returnerer `Results.Ok(hero)` fra en lambda uden angivet returtype. Hvad får OpenAPI at vide om svarets body?
- Den præcise type og alle statuskoder
+ Meget lidt, fordi generatoren ikke kan se ind i `IResult`
- Ingenting, for endpointet er skjult
- Databasens skema
hint: `Results.Ok(...)` returnerer det generelle interface `IResult`.
why: `IResult` skjuler den konkrete type, så generatoren kan ikke beskrive bodyen. `TypedResults` (eller `.Produces<T>()`) gør svartypen synlig.
