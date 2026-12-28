## En første test

xUnit.net er et udbredt testframework til .NET. Den nuværende pakkeserie hedder `xunit.v3`, og nye projekter laves fra dens skabeloner:

```bash
dotnet new install xunit.v3.templates
dotnet new xunit3 -o Game.Tests
dotnet test
```

En `[Fact]` er én test. Gør objekterne klar (arrange), udfør én handling (act), og tjek resultatet (assert):

```csharp
public class Purse
{
    public int Gold { get; private set; }
    public void Earn(int amount) => Gold += amount;
}

public class PurseTests
{
    [Fact]
    public void Earning_adds_to_the_balance()
    {
        var purse = new Purse();

        purse.Earn(5);
        purse.Earn(7);

        Assert.Equal(12, purse.Gold);
    }
}
```

Den forventede værdi står først i `Assert.Equal`. Bytter du om, lyver fejlbeskeden for dig. Navngiv testen efter opførslen, så en rød test forklarer sig selv.

?> Hvad er `12` i `Assert.Equal(12, purse.Gold)`?
- Den faktiske værdi
+ Den forventede værdi
- En tolerance
- Antallet af nye forsøg
hint: Rækkefølgen betyder noget for fejlbeskeden.
why: xUnits signatur er `Assert.Equal(expected, actual)`. Bytter du om, består eller fejler testen på samme måde, men værdierne rapporteres omvendt.

## Theories: én test, mange rækker

En `[Theory]` kører én gang for hver `[InlineData]`-række, og hver række består eller fejler for sig:

```csharp
public class DamageTests
{
    [Theory]
    [InlineData(10, 3, 7)]
    [InlineData(5, 5, 0)]
    [InlineData(2, 9, 0)]
    public void Armour_never_heals(int hit, int armour, int expected) =>
        Assert.Equal(expected, Math.Max(0, hit - armour));
}
```

Vælg rækker ved kanterne: ens værdier, nul, én forbi grænsen. Ti rækker fra midten af intervallet tester den samme vej ti gange. Beregn ikke `expected` med den samme formel som koden under test, for så er testen enig med fejlen.

?> En theory har tre `[InlineData]`-rækker, og den anden fejler. Hvad rapporteres?
- Hele theorien fejler, og række 3 springes over
+ Række 1 og 3 består, række 2 fejler
- Kun den første række kører
- Det kan ikke kompileres
hint: Er hver række sin egen testcase?
why: Hver datarække er en selvstændig testcase, så én fejl stopper ikke de andre.

## Frisk tilstand til hver test

xUnit opretter en **ny instans af testklassen til hver test**. Constructoren er din opsætning; implementér `IDisposable` eller `IAsyncLifetime` til oprydning. Felter deles aldrig ved et uheld:

```csharp
public class QueueTests
{
    private readonly Queue<string> quests = new(["rats"]);

    [Fact]
    public void Dequeue_empties_it() { quests.Dequeue(); Assert.Empty(quests); }

    [Fact]
    public void Starts_with_one_quest() => Assert.Single(quests);
}
```

Begge består, uanset rækkefølgen. Når opsætningen er dyr, for eksempel at starte en database, kan du dele den med `IClassFixture<T>`. Så er det dit ansvar, at testene ikke efterlader data.

?> Test A tømmer et listefelt, som test B læser. Begge er instansfelter, der sættes i constructoren. Påvirker A B?
- Ja, hvis A kører først
+ Nej, hver test får sin egen instans
- Kun når de ligger i samme fil
- Ja, felter er static i testklasser
hint: Hvor mange objekter af testklassen oprettes der til to tests?
why: Hver test kører på en frisk instans, så constructoren bygger felterne op igen hver gang.

## Exceptions og async

```csharp
static void Spend(int amount) =>
    ArgumentOutOfRangeException.ThrowIfNegative(amount);

[Fact]
public void Negative_amounts_are_rejected() =>
    Assert.Throws<ArgumentOutOfRangeException>(() => Spend(-1));

[Fact]
public async Task Loading_a_missing_file_fails() =>
    await Assert.ThrowsAsync<FileNotFoundException>(
        () => File.ReadAllTextAsync("missing.sav", TestContext.Current.CancellationToken));
```

`Assert.Throws<T>` vil have præcis `T`; en underklasse får den til at fejle. Brug `Assert.ThrowsAny<T>` for også at godtage afledte typer. Async-tests returnerer `Task`, og `ThrowsAsync` skal awaites, ellers kan testen bestå, før tjekket er kørt. `TestContext.Current.CancellationToken` lader en afbrudt kørsel eller en timeout stoppe dit arbejde.

?> Koden kaster `ArgumentNullException`. Hvad gør `Assert.Throws<ArgumentException>`?
- Består, fordi det er en underklasse
+ Fejler, fordi typen ikke er præcis `ArgumentException`
- Kan ikke kompileres
- Består med en advarsel
hint: `Throws` og `ThrowsAny` adskiller sig på én ting.
why: `Throws` tjekker den præcise type. `ThrowsAny<ArgumentException>` ville godtage den afledte `ArgumentNullException`.

## Styr det, du ikke kan styre

En test, der læser det rigtige ur eller netværket, fejler nogle morgener og andre ikke. Afhæng af en abstraktion, og giv testen en falsk udgave. Til tid har .NET `TimeProvider`:

```csharp
class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}

class Shop(TimeProvider clock)
{
    public bool IsWeekend() =>
        clock.GetUtcNow().DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
}
```

I appen giver du `TimeProvider.System`, i en test `new FixedClock(...)`.

Lav ikke mocks af alting. Almindelige beregninger og records skal bruges, som de er. En test, der kun tjekker, hvilken intern metode der blev kaldt, går i stykker ved hver refaktorering og beviser ikke meget.

?> Hvorfor injicere `TimeProvider` i stedet for at læse `DateTime.UtcNow`?
- Den er mere præcis
+ En test kan fastlåse tiden og få samme resultat hver gang
- `DateTime.UtcNow` er forældet
- Koden kører hurtigere
hint: Hvad sker der med et weekendtjek, når testen kører en tirsdag?
why: Et ur, der kan udskiftes, gør tiden til et input, så opførslen på ethvert tidspunkt kan testes deterministisk.
