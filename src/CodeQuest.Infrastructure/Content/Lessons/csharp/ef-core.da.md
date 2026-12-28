## En context er en unit of work

**Entity Framework Core** knytter klasser til tabeller og oversætter LINQ til SQL. Det er en NuGet-pakke plus en databaseprovider, her SQLite (`dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version "10.*"`). Hold hovedversionen i takt med din .NET-version; på .NET 10 kan en nyere provider ikke installeres:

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

En forespørgsel er kun en beskrivelse, indtil du gennemløber den med `ToListAsync`, `FirstOrDefaultAsync` eller en `foreach`. Filtrér før det punkt, så databasen udfører filtreringen:

```csharp
var strong = db.Heroes.Where(h => h.Level > 5);   // intet er sendt endnu
var list = await strong.OrderBy(h => h.Name).ToListAsync();
```

Kalder du `ToList()` først og `Where` bagefter, henter du hele tabellen ind i hukommelsen.

?> Hvornår sendes SQL'en for `db.Heroes.Where(h => h.Level > 5)`?
- Så snart `Where` kaldes
+ Når resultaterne gennemløbes, for eksempel med `ToListAsync`
- Når context'en oprettes
- Kun når `SaveChanges` kaldes
hint: En LINQ-forespørgsel kan bygges op i flere trin, før noget kører.
why: LINQ over et `DbSet` udføres udskudt. Operatorer bygger videre på forespørgslen, og den køres ved gennemløbet.

## Change trackeren

Entiteter fra en forespørgsel bliver **tracked**: context'en husker deres oprindelige værdier. `SaveChangesAsync` sammenligner og skriver kun det ændrede, i én transaktion:

```csharp
var ada = await db.Heroes.SingleAsync(h => h.Name == "Ada");
ada.Level++;
await db.SaveChangesAsync();          // UPDATE kun af Level
```

Henter du den samme række igen i samme context, får du det samme objekt. Til visninger, der kun læser, kan du tilføje `AsNoTracking()` og spare bogføringen. Den fejl, der så tit følger, er at rette sådan en entitet og forvente, at `SaveChanges` opdager det. Det gør den ikke.

?> Du henter en helt med `AsNoTracking()`, ændrer `Level` og kalder `SaveChangesAsync()`. Hvad gemmes?
- Det nye level
- Hele rækken
+ Ingenting
- Den kaster en exception
hint: Hvad ved context'en om et objekt, den ikke tracker?
why: Context'en har ingen post for objektet, så der er ingen ændring at opdage.

## N+1-forespørgslen

At hente forældrene og så spørge databasen én gang for hver forælder er den klassiske performancefejl. Forestil dig, at du har 100 guilds:

```csharp
var guilds = await db.Guilds.ToListAsync();           // 1 forespørgsel
foreach (var guild in guilds)
{
    int count = await db.Heroes                       // 100 til
        .CountAsync(h => h.GuildId == guild.Id);
}
```

Bed om alt, du skal bruge, på én gang. En projektion henter kun de kolonner, du bruger:

```csharp
var rows = await db.Guilds
    .Select(g => new { g.Name, Count = g.Heroes.Count })
    .ToListAsync();                                   // 1 forespørgsel
```

Når du har brug for selve entiteterne, så brug `Include(g => g.Heroes)`. Flere collection-includes i én JOIN mangedobler antallet af rækker; `AsSplitQuery()` bytter det for én forespørgsel pr. collection. Slå logning af forespørgsler til, og læs SQL'en i stedet for at gætte.

?> En side viser 50 guildnavne og antallet af medlemmer i hver. Hvad undgår 51 forespørgsler?
- At kalde `ToListAsync` to gange
+ En projektion, der vælger navnet og `Heroes.Count`
- Et loop med `await` inde i `foreach`
- At sætte `AsNoTracking()` på loopet
hint: Kan databasen tælle, mens den lister guildsene?
why: Projektionen bliver til én SQL-forespørgsel, hvor databasen tæller. No-tracking reducerer ikke antallet af ture til databasen.

## Bulkopdateringer går uden om trackeren

`ExecuteUpdateAsync` og `ExecuteDeleteAsync` sender én sætning uden at hente entiteter:

```csharp
var ada = await db.Heroes.SingleAsync(h => h.Name == "Ada");   // Level 5

await db.Heroes.ExecuteUpdateAsync(set =>
    set.SetProperty(h => h.Level, h => h.Level + 1));

Console.WriteLine(ada.Level);   // stadig 5
```

Det er hurtigt, men det tracked objekt er nu forældet, og en senere `SaveChanges` kan skrive gamle værdier oven i opdateringen. Hvert kald er også sin egen transaktion; pak flere ind i `db.Database.BeginTransactionAsync()`, og commit, når alle er lykkedes.

?> Hvad indeholder entiteter, der allerede er tracked, efter `ExecuteUpdateAsync`?
- De nye værdier
+ Deres gamle værdier
- `null`
- De fjernes fra context'en
hint: Sætningen går direkte til databasen.
why: Bulkoperationen rører ikke change trackeren, så objekter, der blev hentet tidligere, beholder de værdier, de blev hentet med.

## Levetid, samtidighed og tests

En `DbContext` er **ikke trådsikker** og skal have kort levetid. I ASP.NET Core giver `AddDbContext` én pr. request. I Blazor Server eller til parallelt arbejde skal du bruge `IDbContextFactory<T>` og selv rydde op efter det, den opretter. Start aldrig en ny operation, før den første er awaitet.

To brugere kan redigere den samme række. Markér en property som **concurrency token** (`[Timestamp]` til en SQL Server `rowversion` eller `[ConcurrencyCheck]` på en værdi, du selv ændrer), så kaster den tabende `SaveChanges` en `DbUpdateConcurrencyException` i stedet for at overskrive.

Test helst mod den samme databasemotor, som du kører i produktion. EF's in-memory-provider er ikke en relationsdatabase, og Microsoft fraråder den til tests.

EF passer dårligt til tunge rapportforespørgsler og masseindlæsning af data; der er almindelig SQL (`FromSql`, `ExecuteSql` eller et lettere bibliotek) helt fint.

?> Hvorfor må to tasks ikke dele én `DbContext` og køre forespørgsler samtidig?
- Hver forespørgsel ville blive cachet to gange
+ En context er ikke trådsikker og tillader én operation ad gangen
- Databasen accepterer kun én forbindelse
- LINQ kan ikke køre inde i tasks
hint: Hvad holder context'en styr på, mens en forespørgsel kører?
why: Context'ens tilstand er ikke lavet til samtidig brug. EF opdager det som regel og kaster `InvalidOperationException`, men det kan også ødelægge data.
