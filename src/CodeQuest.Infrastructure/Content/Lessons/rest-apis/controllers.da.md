## Hvornår en controller gør sig fortjent

En **controller** er en klasse, der samler endpoints, som hører sammen. Hver offentlig metode, der håndterer en request, er en **action**.

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();          // uden denne findes der ingen ruter til controllere
app.Run();
```

Til et nyt projekt anbefaler Microsoft minimal APIs. Controllere kan stadig betale sig, når du har brug for MVC-funktioner som egne model binders, application parts eller OData, eller når en stor kodebase og dens team allerede arbejder sådan. Lav ikke et minimal API, der virker, om bare for at få klasser: route groups organiserer allerede endpoints.

?> Du kalder `AddControllers()`, men glemmer `MapControllers()`. Hvad returnerer `GET /heroes` for en `HeroesController`?
- `200 OK`
+ `404 Not Found`
- `405 Method Not Allowed`
- Appen kan ikke bygges
hint: At registrere services og at tilføje ruter er to forskellige opgaver.
why: `AddControllers()` registrerer kun services. `MapControllers()` tilføjer ruterne, så uden den er der intet, der matcher URL'en.

## Ruter og resultater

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

Arv fra `ControllerBase` og ikke fra `Controller`: den sidste tilføjer understøttelse af views. Med `ActionResult<Hero>` kan en action returnere enten en `Hero` (sendt som `200`) eller et resultat som `NotFound()`. `CreatedAtAction` svarer `201` med en `Location`-header, der peger på den navngivne action.

En typisk fejl er at kalde en action `GetByIdAsync`. MVC fjerner som standard endelsen `Async` fra navnet på en action, så `CreatedAtAction(nameof(GetByIdAsync), ...)` finder ingen rute og kaster en exception.

?> En action er erklæret som `public async Task<ActionResult<Hero>> FindAsync(int id)`. Hvad hedder den som action, når intet er ændret?
- `FindAsync`
+ `Find`
- `HeroesController.FindAsync`
- `Get`
hint: MVC skærer noget af metodenavne.
why: `SuppressAsyncSuffixInActionNames` er `true` som standard, så den pågældende action hedder `Find`. Brug det navn, når du linker til den.

## Hvor parametrene kommer fra

Med `[ApiController]` udleder MVC kilden til hver parameter i en action:

| Parameter | Udledt kilde |
|---|---|
| Navnet står i rutens skabelon | ruten |
| Typen er registreret i DI | services |
| `IFormFile` | form |
| Anden sammensat type | requestens body (JSON) |
| Alt andet, f.eks. `int` eller `string` | query string |

`CancellationToken` er speciel: den kommer fra requesten og læses aldrig fra bodyen. En request har kun én body, så to parametre, der begge udledes til den, får appen til at kaste en exception. Skriv `[FromQuery]`, `[FromHeader]` og lignende, når kilden ikke er tydelig for den, der læser koden.

?> Hvor kommer `id` og `notify` fra?
```csharp
[HttpPut("{id:int}")]
public IActionResult Update(int id, HeroChanges changes, bool notify)
```
- Begge fra requestens body
+ `id` fra ruten, `notify` fra query string
- `id` fra query string, `notify` fra bodyen
- Begge fra ruten
hint: Kun det ene af de to navne står i rutens skabelon.
why: `id` matcher `{id:int}`. `notify` er en simpel type, som ikke står i skabelonen, så den kommer fra query string. `changes` er bodyen.

## Den automatiske 400

Med `[ApiController]` når en request med en ugyldig model aldrig frem til din action. MVC svarer `400` med et validation problem, der viser fejlene felt for felt:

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

Derfor er et tjek med `if (!ModelState.IsValid)` i en action død kode. Fælden er value types: en almindelig `int Level`, som klienten udelader, er bare `0`, og `[Required]` på den fejler aldrig. Brug `int?`, når "mangler" skal være noget andet end nul. Omvendt bliver en non-nullable reference type, f.eks. `string Name` uden en standardværdi, behandlet som påkrævet, når nullable reference types er slået til.

Til regler, der kræver databasen, f.eks. "navnet er taget", tilføjer du selv fejlen og returnerer `ValidationProblem(ModelState)`, så bodyen får samme form.

?> Din property er `[Required] public int Level { get; set; }`, og JSON-bodyen er `{}`. Hvad melder `[Required]`?
+ Ingenting, `Level` er `0`
- At `Level` er påkrævet
- En fejl i fortolkningen af JSON
- At `Level` er `null`
hint: Hvilke værdier kan en `int` indeholde?
why: En `int` kan ikke være `null`, så en manglende værdi bliver til `0`, og `[Required]` er opfyldt. Brug `int?` for at opdage en manglende værdi.
