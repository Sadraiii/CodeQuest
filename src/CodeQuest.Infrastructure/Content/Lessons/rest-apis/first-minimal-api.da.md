## Et helt API på få linjer

Med **minimal APIs** i ASP.NET Core kobler du URL'er direkte til funktioner, der håndterer dem, de såkaldte *handlere*. Opret et projekt med `dotnet new web`, så er `Program.cs` alt, hvad du behøver:

```csharp
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Velkommen, eventyrer!");

app.Run();
```

`CreateBuilder` sætter konfiguration, logging og dependency injection op. `Build` opretter appen, `Map...`-kaldene registrerer **endpoints**, og `Run` starter webserveren. `dotnet run` skriver den URL, som serveren lytter på.

?> Hvad gør `app.MapGet("/", ...)`?
- Sender en GET-request til `/`
+ Registrerer en handler til GET-requests til `/`
- Omdirigerer `/` til en anden side
- Starter serveren
hint: Map betyder her "kobl denne route til denne kode".
why: `MapGet` tilføjer et endpoint: Når der kommer en GET-request til `/`, kører handleren. Der sker ikke noget, før `app.Run()` starter serveren.

## Route-parametre og returværdier

Handlere kan tage parametre. Hvis et parameternavn matcher et `{route}`-segment, hentes værdien fra URL'en, og med begrænsninger (*constraints*) som `:int` styrer du, hvad der må matche:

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

Ved `POST` og `PUT` bliver en parameter af en kompleks type læst fra **JSON-bodyen**. Returner `201 Created` med adressen på den nye ressource:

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

Der skelnes ikke mellem store og små bogstaver i JSON-egenskabernes navne, så `"name"` udfylder `Name`. Hvis bodyen ikke er gyldig JSON til `NewHero`, afviser ASP.NET Core requesten med `400 Bad Request`, før din handler kører.

?> Hvilken statuskode sender `Results.Created(...)`?
- `200 OK`
+ `201 Created`
- `202 Accepted`
- `204 No Content`
hint: Metodens navn er et godt spor.
why: `Results.Created` svarer med `201` og sætter `Location`-headeren til den URL, du angiver.
