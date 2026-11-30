## Depend on abstractions

**Dependency injection (DI)** means a class receives the things it needs (its *dependencies*) instead of creating them itself:

```csharp
public interface IDiceRoller
{
    int Roll(int sides);
}

public class RandomDiceRoller : IDiceRoller
{
    public int Roll(int sides) => Random.Shared.Next(1, sides + 1);
}

public class BattleService(IDiceRoller dice)
{
    public int Attack(int bonus) => dice.Roll(20) + bonus;
}
```

`BattleService` doesn't know which roller it gets. In the game it gets `RandomDiceRoller`; in a test you can pass a roller that always returns 10, so the result is predictable.

?> Why is `BattleService` easier to test than a version that calls `Random.Shared` directly?
- It runs faster
+ A test can pass in a fake roller with a known result
- It doesn't need an interface
- Random numbers can't be used in tests
hint: What can a test control when the roller comes from outside?
why: Because the dependency is passed in, a test can supply a fake `IDiceRoller` that returns a fixed number, making the attack result predictable.

## The service container

.NET has a built-in container in `Microsoft.Extensions.DependencyInjection`. You **register** services, and the container **creates** them, passing in their dependencies:

```csharp
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddSingleton<IDiceRoller, RandomDiceRoller>();
services.AddTransient<BattleService>();

using var provider = services.BuildServiceProvider();
var battle = provider.GetRequiredService<BattleService>();
Console.WriteLine(battle.Attack(3));
```

In a plain console app, add the `Microsoft.Extensions.DependencyInjection` package first; ASP.NET Core apps already have it. The container sees that `BattleService` needs an `IDiceRoller` and supplies the registered `RandomDiceRoller`. ASP.NET Core and Blazor apps use this same container through `builder.Services`.

?> What happens if `BattleService` is resolved but no `IDiceRoller` was registered?
- The container creates a default `IDiceRoller`
- `dice` is `null`
+ Resolving `BattleService` throws an exception
- It doesn't compile
hint: Can the container build `BattleService` without all of its constructor arguments?
why: The container can't satisfy the constructor, so `GetRequiredService` throws an `InvalidOperationException` explaining which service is missing.

## Lifetimes

Each registration has a **lifetime** that controls how often a new instance is created:

| Lifetime | One instance per | Typical use |
|---|---|---|
| `AddTransient` | every time it's requested | small, stateless services |
| `AddScoped` | scope (in ASP.NET Core, each HTTP request) | per-request work, like an EF Core `DbContext` |
| `AddSingleton` | the whole app | shared, thread-safe services and caches |

A service must not depend on one with a **shorter** lifetime. A singleton holding a scoped `DbContext` would keep one context alive forever and share it between requests. In Development, ASP.NET Core checks for this and throws when the app starts.

?> Which registration is wrong in a web app?
- A transient service that depends on a singleton
- A scoped service that depends on a singleton
+ A singleton service that depends on a scoped service
- A scoped service that depends on a transient
hint: Which instance would outlive the one it holds?
why: The singleton lives for the whole app, so it would capture one scoped instance and reuse it across requests. Depending on a longer-lived service is fine; depending on a shorter-lived one isn't.
