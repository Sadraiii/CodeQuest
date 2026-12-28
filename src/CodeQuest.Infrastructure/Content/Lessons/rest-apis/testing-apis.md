## Test the HTTP contract

A unit test can prove that a price is calculated correctly. It can't tell you that the route is wrong, the JSON property is misspelled or authorization is missing. An **integration test** sends real requests through the whole pipeline.

`WebApplicationFactory<Program>`, from the `Microsoft.AspNetCore.Mvc.Testing` package, hosts your app in memory with no network port:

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

In .NET 10 the `Program` class of a top-level app is made public for you, so the old `public partial class Program { }` line is no longer needed. Keep logic with many branches in unit tests: they are faster and point straight at the fault.

?> Which bug can an integration test catch that a unit test of the handler method cannot?
- A wrong sum inside the method
+ A route template that doesn't match the URL clients call
- A typo in a local variable
- A missing `return`
hint: What sits between the client and your method?
why: Calling the method directly skips routing, binding, filters and authorization. An HTTP request goes through all of them.

## Replace what you don't control

Tests shouldn't send real email or charge a card. Swap the service after the app has registered its own:

```csharp
var client = factory.WithWebHostBuilder(host =>
    host.ConfigureTestServices(services =>
        services.AddSingleton<IMailer, FakeMailer>()))
    .CreateClient();
```

`ConfigureTestServices` runs after the app's registrations, and when a single service is resolved, the last registration wins. `IMailer` and `FakeMailer` are your own types. Don't fake the things you are trying to test: an API test with every layer replaced only proves that the fakes agree.

?> The app registers `SmtpMailer`, then the test adds `FakeMailer` for the same interface. Which one does an endpoint get?
- `SmtpMailer`, because it came first
+ `FakeMailer`, because it was registered last
- Both, in order
- Neither, startup fails
hint: What does the container do when one instance is asked for and two are registered?
why: Resolving a single service returns the last registration.

## A database that behaves like one

EF Core's in-memory provider is not a relational database: it has no real transactions and skips many constraints, so tests can pass for code that fails in production. Prefer the same database engine you ship, in a container. SQLite in-memory is a lighter middle ground.

With SQLite, the database lives only while the connection is open:

```csharp
var connection = new SqliteConnection("DataSource=:memory:");
connection.Open();                     // keep it open for the whole test
services.AddDbContext<GameDb>(options => options.UseSqlite(connection));
```

Remove the app's own database registration first, and create the schema before the first request. Each test should set up the data it needs, so the order of tests never matters.

?> A SQLite in-memory database loses its tables between two queries. What is the likely cause?
- SQLite in-memory has no tables
+ The connection was closed in between
- The queries ran too fast
- `EnsureCreated` can't be used with SQLite
hint: Where does an in-memory database live?
why: The database exists as long as its connection is open. Close it and the data is gone.

## Control time and identity

A test that waits an hour for a token to expire is useless, and one that reads the real clock fails at midnight. Inject `TimeProvider` instead of calling `DateTimeOffset.UtcNow`:

```csharp
public class Invites(TimeProvider clock)
{
    public bool Expired(DateTimeOffset createdAt) =>
        clock.GetUtcNow() - createdAt >= TimeSpan.FromHours(1);
}
```

The app registers `TimeProvider.System`. Tests register a `FakeTimeProvider`, from `Microsoft.Extensions.TimeProvider.Testing`, and call `Advance(TimeSpan.FromHours(2))`.

For protected endpoints, register a test authentication handler with its own scheme that returns the user you want. Also write the test where nobody is signed in: forgetting `RequireAuthorization` is the bug that matters.

?> Why inject `TimeProvider` rather than use `DateTimeOffset.UtcNow`?
- It is more precise
+ A test can set and advance the time
- `UtcNow` is obsolete
- It converts to local time for you
hint: What would a test need to do about expiry?
why: With an injected clock the test decides what time it is, so expiry can be tested instantly and repeatably.
