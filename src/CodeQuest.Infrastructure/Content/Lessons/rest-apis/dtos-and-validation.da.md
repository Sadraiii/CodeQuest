## Hvorfor DTO'er?

En **DTO** (data transfer object) er en lille type, der beskriver præcis, hvad der sendes ind i eller ud af dit API. Den er som regel en `record` og holdes adskilt fra dine databaseentiteter:

```csharp
public class Hero                       // entitet: gemmes i databasen
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public bool IsAdmin { get; set; }
}

public record CreateHeroRequest(string Name, string Class);   // det, klienten sender
public record HeroResponse(int Id, string Name, string Class); // det, klienten får tilbage
```

Hvis et endpoint tog imod entiteten direkte, kunne en klient sende `"isAdmin": true` og gøre sig selv til administrator. Det kaldes **over-posting**. Hvis det returnerede entiteten, ville det lække `PasswordHash`. DTO'er gør kontrakten tydelig, og de lader dig ændre databasen uden at ødelægge noget for klienterne.

?> Et endpoint returnerer entiteten `Hero` ovenfor som JSON. Hvad er den største risiko?
- Svaret bliver langsommere
+ Det afslører felter som `PasswordHash`, som klienter aldrig bør se
- JSON kan ikke repræsentere en `bool`
- Klienter kan ikke læse `Id`
hint: Hvad gør JSON-serializeren med hver eneste public property?
why: Når en entitet serialiseres, bliver alle dens public properties sendt med, også de følsomme. En DTO til svaret indeholder kun de felter, du har tænkt dig at dele.

## Validering af input

I .NET 10 kan minimal API'er validere DTO'er i en request med data annotations. Slå det til med `AddValidation()`:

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

Hvis en request bryder en regel, svarer frameworket **400 Bad Request** med en body i formatet *problem details*, der viser hver fejl, og din handler kører aldrig. Valideringen dækker også parametre fra query string og headere.

?> Hvilken body bliver afvist med reglerne ovenfor?
- `{ "name": "Ada", "class": "Mage" }`
+ `{ "name": "Ada Lovelace the Tireless", "class": "Mage" }`
- `{ "name": "Al", "class": "Knight" }`
- `{ "name": "Grace", "class": "Ranger" }`
hint: Hold hvert navn op mod `StringLength(20, MinimumLength = 2)`.
why: "Ada Lovelace the Tireless" er på 25 tegn, og grænsen er 20. "Al" er på præcis 2 tegn, og det er nok til at opfylde minimumskravet.

## Mapping mellem entiteter og DTO'er

Hold din mapping enkel og tydelig. En lille extension method eller en `Select` i databaseforespørgslen er som regel nok:

```csharp
app.MapGet("/heroes", async (GameDb db) =>
    await db.Heroes
        .Select(h => new HeroResponse(h.Id, h.Name, h.Class))   // kun disse kolonner læses
        .ToListAsync());

static class HeroMapping
{
    public static HeroResponse ToResponse(this Hero hero) =>
        new(hero.Id, hero.Name, hero.Class);
}
```

Når du med `Select` går direkte til DTO'en, henter Entity Framework Core kun de kolonner, du returnerer. Almindelig mapping-kode er nem at læse og debugge, og compileren tjekker den.

?> Hvad er en fordel ved `.Select(h => new HeroResponse(...))` i en EF Core-forespørgsel frem for at hente entiteterne og mappe dem bagefter?
- Den springer valideringen over
+ Databasen returnerer kun de kolonner, som DTO'en har brug for
- Den cacher resultaterne for evigt
- Den får endpointet til at returnere XML
hint: EF Core laver `Select` om til SQL.
why: EF Core oversætter udtrykket til en SQL-`SELECT` med netop de kolonner, så der læses mindre data, og følsomme kolonner aldrig forlader databasen.
