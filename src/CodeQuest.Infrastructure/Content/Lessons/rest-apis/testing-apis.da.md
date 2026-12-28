## Test HTTP-kontrakten

En unit test kan bevise, at en pris bliver regnet rigtigt ud. Den kan ikke fortælle dig, at ruten er forkert, at en JSON-property er stavet forkert, eller at autorisationen mangler. En **integrationstest** sender rigtige requests gennem hele pipelinen.

`WebApplicationFactory<Program>` fra pakken `Microsoft.AspNetCore.Mvc.Testing` hoster din app i hukommelsen uden en netværksport:

```csharp
public class HeroTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Missing_hero_is_404()
    {
        HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync("/heroes/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
```

I .NET 10 bliver klassen `Program` i en app med top-level statements gjort offentlig for dig, så den gamle linje `public partial class Program { }` er ikke længere nødvendig. Logik med mange forgreninger hører til i unit tests: de er hurtigere og peger direkte på fejlen.

?> Hvilken bug kan en integrationstest fange, som en unit test af handlermetoden ikke kan?
- En forkert sum inde i metoden
+ En rute, der ikke matcher den URL, klienterne kalder
- En tastefejl i en lokal variabel
- Et manglende `return`
hint: Hvad ligger mellem klienten og din metode?
why: Når du kalder metoden direkte, springer du routing, binding, filtre og autorisation over. En HTTP-request går igennem det hele.

## Udskift det, du ikke styrer

Tests bør ikke sende rigtige mails eller trække penge på et kort. Udskift den pågældende service, efter at appen har registreret sine egne:

```csharp
var client = factory.WithWebHostBuilder(host =>
    host.ConfigureTestServices(services =>
        services.AddSingleton<IMailer, FakeMailer>()))
    .CreateClient();
```

`ConfigureTestServices` kører efter appens registreringer, og når der hentes en enkelt service, vinder den sidste registrering. `IMailer` og `FakeMailer` er dine egne typer. Fake ikke det, du prøver at teste: en API-test, hvor alle lag er udskiftet, beviser kun, at dine fakes er enige med hinanden.

?> Appen registrerer `SmtpMailer`, og derefter tilføjer testen `FakeMailer` for samme interface. Hvilken får et endpoint?
- `SmtpMailer`, fordi den kom først
+ `FakeMailer`, fordi den blev registreret sidst
- Begge, i rækkefølge
- Ingen af dem, opstarten fejler
hint: Hvad gør containeren, når der bedes om én instans, og to er registreret?
why: Når en enkelt service hentes, får man den sidste registrering.

## En database, der opfører sig som en database

EF Cores in-memory-provider er ikke en relationsdatabase: den har ingen rigtige transaktioner og springer mange constraints over, så tests kan bestå, selv om koden fejler i produktion. Brug helst den samme databasemotor, du kører i produktion, i en container. SQLite i hukommelsen er en lettere mellemvej.

Med SQLite lever databasen kun, så længe forbindelsen er åben:

```csharp
var connection = new SqliteConnection("DataSource=:memory:");
connection.Open();                     // hold den åben under hele testen
services.AddDbContext<GameDb>(options => options.UseSqlite(connection));
```

Fjern først appens egen registrering af databasen, og opret skemaet før den første request. Hver test bør selv oprette de data, den skal bruge, så rækkefølgen af tests aldrig betyder noget.

?> En SQLite-database i hukommelsen mister sine tabeller mellem to forespørgsler. Hvad er den sandsynlige årsag?
- SQLite i hukommelsen har ingen tabeller
+ Forbindelsen blev lukket imellem
- Forespørgslerne kørte for hurtigt
- `EnsureCreated` kan ikke bruges med SQLite
hint: Hvor bor en database i hukommelsen?
why: Databasen findes, så længe dens forbindelse er åben. Lukker du den, er dine data væk.

## Styr tid og identitet

En test, der venter en time på, at et token udløber, er ubrugelig, og en, der læser det rigtige ur, fejler ved midnat. Injicér `TimeProvider` i stedet for at kalde `DateTimeOffset.UtcNow`:

```csharp
public class Invites(TimeProvider clock)
{
    public bool Expired(DateTimeOffset createdAt) =>
        clock.GetUtcNow() - createdAt >= TimeSpan.FromHours(1);
}
```

Appen registrerer `TimeProvider.System`. Tests registrerer en `FakeTimeProvider` fra `Microsoft.Extensions.TimeProvider.Testing` og kalder `Advance(TimeSpan.FromHours(2))`.

Til beskyttede endpoints registrerer du en authentication handler til test med sit eget scheme, som returnerer den bruger, du ønsker. Skriv også testen, hvor ingen er logget ind: at glemme `RequireAuthorization` er den bug, der tæller.

?> Hvorfor injicere `TimeProvider` i stedet for at bruge `DateTimeOffset.UtcNow`?
- Den er mere præcis
+ En test kan sætte tiden og spole den frem
- `UtcNow` er forældet
- Den omregner til lokal tid for dig
hint: Hvad ville en test have brug for at gøre ved udløb?
why: Med et injiceret ur bestemmer testen, hvad klokken er, så udløb kan testes med det samme og kan gentages.
