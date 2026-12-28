## Afhæng af abstraktioner

**Dependency injection (DI)** betyder, at en klasse får de ting, den har brug for (dens *dependencies*, altså afhængigheder), udefra i stedet for selv at oprette dem:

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

`BattleService` ved ikke, hvilken terningkaster den får. I spillet får den `RandomDiceRoller`, og i en test kan du give den en, der altid slår 10, så resultatet er forudsigeligt.

?> Hvorfor er `BattleService` lettere at teste end en version, der kalder `Random.Shared` direkte?
- Den kører hurtigere
+ En test kan give den en falsk terningkaster med et kendt resultat
- Den behøver ikke et interface
- Tilfældige tal kan ikke bruges i tests
hint: Hvad kan en test styre, når terningkasteren kommer udefra?
why: Fordi afhængigheden kommer udefra, kan en test bruge en falsk `IDiceRoller`, der returnerer et fast tal. Så er resultatet af angrebet forudsigeligt.

## Service-containeren

.NET har en indbygget container i `Microsoft.Extensions.DependencyInjection`. Du **registrerer** services, og containeren **opretter** dem og giver dem deres afhængigheder:

```csharp
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddSingleton<IDiceRoller, RandomDiceRoller>();
services.AddTransient<BattleService>();

using var provider = services.BuildServiceProvider();
var battle = provider.GetRequiredService<BattleService>();
Console.WriteLine(battle.Attack(3));
```

I en almindelig konsolapp skal du først tilføje pakken `Microsoft.Extensions.DependencyInjection`. ASP.NET Core-apps har den allerede. Containeren kan se, at `BattleService` har brug for en `IDiceRoller`, og giver den den registrerede `RandomDiceRoller`. ASP.NET Core- og Blazor-apps bruger den samme container gennem `builder.Services`.

?> Hvad sker der, hvis du beder containeren om `BattleService`, men der ikke er registreret nogen `IDiceRoller`?
- Containeren opretter en standard-`IDiceRoller`
- `dice` er `null`
+ Der bliver kastet en exception, når containeren skal oprette `BattleService`
- Det kan ikke kompileres
hint: Kan containeren oprette `BattleService` uden alle argumenterne til dens constructor?
why: Containeren kan ikke give constructoren det, den kræver, så `GetRequiredService` kaster en `InvalidOperationException`, der fortæller, hvilken service der mangler.

## Levetider

Hver registrering har en **levetid** (lifetime), der styrer, hvor ofte der bliver oprettet en ny instans:

| Levetid | Én instans pr. | Typisk brug |
|---|---|---|
| `AddTransient` | gang, der bliver bedt om den | små services uden tilstand |
| `AddScoped` | scope (i ASP.NET Core hver HTTP-request) | arbejde pr. request, for eksempel en `DbContext` i EF Core |
| `AddSingleton` | app | delte, trådsikre services og caches |

En service må ikke afhænge af en service med en **kortere** levetid. En singleton, der holder fast i en scoped `DbContext`, ville holde den samme context i live for evigt og dele den mellem requests. I Development-miljøet tjekker ASP.NET Core for det og kaster en exception, når appen starter.

?> Hvilken registrering er forkert i en webapp?
- En transient service, der afhænger af en singleton
- En scoped service, der afhænger af en singleton
+ En singleton, der afhænger af en scoped service
- En scoped service, der afhænger af en transient service
hint: Hvilken instans ville leve længere end den, den holder fast i?
why: En singleton lever lige så længe som appen, så den ville holde fast i én scoped instans og genbruge den på tværs af requests. Det er fint at afhænge af en service, der lever længere, men ikke af en, der lever kortere.
