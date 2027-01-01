## Et helt API på få linjer

Med **minimal API'er** i ASP.NET Core kobler du URL'er direkte til funktioner, der håndterer dem, de såkaldte *handlere*. Opret et projekt med `dotnet new web`, så er `Program.cs` alt, hvad du behøver:

```csharp
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Velkommen, eventyrer!");

app.Run();
```

`CreateBuilder` sætter konfiguration, logging og dependency injection op. `Build` opretter appen, `Map...`-kaldene registrerer **endpoints**, og `Run` starter webserveren. `dotnet run` skriver den URL, som serveren lytter på.

?> Sæt programmet i rækkefølge, så det starter og svarer på `/`.
```order
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", () => "Welcome, adventurer!");
app.Run();
```
hint: `app` skal findes, før den kan få ruter, og `Run` vender ikke tilbage, før serveren stopper.
why: Builderen bygger appen, ruter føjes til den, og `Run` begynder at lytte, så den kommer til sidst.

## Ruteparametre og returværdier

Handlere kan tage parametre. Hvis et parameternavn matcher et `{route}`-segment, hentes værdien fra URL'en, og med constraints som `:int` styrer du, hvad der må matche:

```csharp
var heroes = new List<string> { "Ada", "Grace" };

app.MapGet("/heroes", () => heroes);

app.MapGet("/heroes/{id:int}", (int id) =>
    id >= 0 && id < heroes.Count
        ? Results.Ok(heroes[id])
        : Results.NotFound());
```

Det, du returnerer, bestemmer svaret. En `string` bliver til `text/plain`. Andre objekter bliver serialiseret til **JSON** med status `200`. Med `Results.Ok`, `Results.NotFound`, `Results.Created` og de andre `Results`-metoder vælger du selv statuskoden. (`TypedResults` gør det samme, men med typer, som OpenAPI kan beskrive.)

?> Hvad returnerer `GET /heroes/5` med koden ovenfor?
- `200` med en tom body
+ `404 Not Found`
- `500 Internal Server Error`
- `400 Bad Request`
hint: Der er kun to helte. Hvilken gren af koden kører?
why: `5` opfylder `:int`, men er ikke et gyldigt indeks, så handleren returnerer `Results.NotFound()`, altså `404`.

## Modtag data med POST

Ved `POST` og `PUT` bliver en parameter af en kompleks type læst fra **JSON-bodyen**. Returnér `201 Created` med adressen på den nye ressource:

```csharp
app.MapPost("/heroes", (NewHero hero) =>
{
    heroes.Add(hero.Name);
    var id = heroes.Count - 1;
    return Results.Created($"/heroes/{id}", hero);
});

record NewHero(string Name);
```

Prøv det fra en terminal:

```bash
curl -X POST http://localhost:5000/heroes \
  -H "Content-Type: application/json" \
  -d '{"name":"Linus"}'
```

Der skelnes ikke mellem store og små bogstaver i navnene på JSON-properties, så `"name"` udfylder `Name`. Hvis bodyen ikke er gyldig JSON til `NewHero`, afviser ASP.NET Core requesten med `400 Bad Request`, før din handler kører.

?> Hvilken statuskode sender `Results.Created(...)`?
- `200 OK`
+ `201 Created`
- `202 Accepted`
- `204 No Content`
hint: Metodens navn er et godt spor.
why: `Results.Created` svarer med `201` og sætter `Location`-headeren til den URL, du angiver.
