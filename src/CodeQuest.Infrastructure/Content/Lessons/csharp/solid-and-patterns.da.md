## Én grund til at ændre

**SOLID** er fem tommelfingerregler for design. Det er spørgsmål, du kan stille til kode, der gør ondt at ændre, ikke regler, du skal følge på forhånd. Den første, **single responsibility**, siger, at en klasse skal have én grund til at blive ændret:

```csharp
class Invoice
{
    public int Total(int[] prices) => prices.Sum();
    public string ToHtml(int total) => $"<b>{total}</b>";
    public void Save(string html) => File.WriteAllText("invoice.html", html);
}
```

En momsregel, et nyt layout og et skift til en database ville alle rette i den klasse. Del den efter de linjer: en beregner, en formatter, et lager. Så kan hver del testes alene.

Den modsatte fejl er at dele, indtil hver metode er sin egen klasse, og man skal åbne ni filer for at læse én funktion.

?> Hvilken ændring viser, at `Invoice` ovenfor har mere end ét ansvar?
- At omdøbe en lokal variabel
+ Både sidens layout og momsreglen tvinger en rettelse i den
- Den har tre metoder
- Den tager et array som parameter
hint: Tæl de forskellige grunde til at åbne filen, ikke metoderne.
why: Ansvar handler om grunde til ændring. Antallet af metoder siger ikke noget i sig selv.

## Åben for udvidelse: strategy-mønsteret

**Open/closed**: tilføj opførsel ved at tilføje kode, ikke ved at rette i kode, der virker. En voksende `switch` på en typestreng er det sædvanlige symptom. **Strategy**-mønsteret sætter hver regel bag ét interface:

```csharp
Dictionary<string, IToll> tolls = new()
{
    ["foot"] = new Flat(1),
    ["cart"] = new PerWheel(3),
};
Console.WriteLine(tolls["cart"].Price(4));   // 12

interface IToll { int Price(int wheels); }
class Flat(int fee) : IToll { public int Price(int wheels) => fee; }
class PerWheel(int rate) : IToll { public int Price(int wheels) => rate * wheels; }
```

En ny afgift er en ny klasse og én linje i dictionaryen. En strategi kan også bare være en `Func<int, int>`, når den ikke har tilstand og kun har én metode.

En `switch` over et lukket sæt, der sjældent ændrer sig, for eksempel ugedagene, er fin. Lad den være.

?> Hvad vinder du ved strategy-dictionaryen?
- Opslag bliver gratis
+ En ny regel tilføjes uden at rette i de eksisterende
- Interfaces bliver overflødige
- Compileren tjekker, at hver strengnøgle findes
hint: Hvor kommer den næste regel hen?
why: Hver regel er sin egen klasse, så en ny rører ikke de testede. En stavefejl i en nøgle opdages stadig først, når programmet kører.

## Erstatninger skal opføre sig ordentligt

**Liskov substitution**: kode, der bruger en basistype, skal blive ved med at virke med enhver undertype. Compileren tjekker signaturer, ikke løfter:

```csharp
class Chest
{
    protected readonly List<string> items = [];
    public virtual void Add(string item) => items.Add(item);
    public int Count => items.Count;
}

class SealedChest : Chest
{
    public override void Add(string item) =>
        throw new NotSupportedException();
}
```

Et loop, der fylder en hvilken som helst `Chest`, går nu ned på én slags kiste. Advarselstegnene er en override, der kaster, ikke gør noget eller kræver mere end basisklassen. Løsningen er typisk at modellere evnen for sig: et skrivebeskyttet interface, som `SealedChest` ærligt kan implementere.

?> Hvorfor bryder `SealedChest` Liskov substitution?
- Den arver et protected felt
+ Kode, der regner med, at `Chest.Add` virker, fejler, når den får en `SealedChest`
- Den overskriver en metode
- Den har ingen constructor
hint: Hvad gik kalderne af `Chest` ud fra?
why: Det er fint at overskrive, så længe basistypens løfte stadig holder. At kaste fra `Add` fjerner løftet.

## Små interfaces, ejet af kalderen

**Interface segregation**: tving ikke en type til at implementere medlemmer, den ikke skal bruge. **Dependency inversion**: kode på højt niveau afhænger af en abstraktion formet efter dens behov, og detaljen på lavt niveau implementerer den:

```csharp
interface IScoreReader { int Best(string player); }

class Leaderboard(IScoreReader scores)
{
    public string Line(string player) => $"{player}: {scores.Best(player)}";
}

class FileScores : IScoreReader
{
    public int Best(string player) =>
        int.Parse(File.ReadAllText($"{player}.txt"));
}
```

`Leaderboard` beder om én metode, så en falsk udgave til test fylder én linje, og et skift fra filer til en database ændrer intet ovenover. Et `IDataAccess` med tyve metoder ville tvinge hver falsk udgave og hver kalder til at slæbe rundt på alle tyve.

?> En test skal bruge en falsk udgave til en klasse, der kun læser scores. Hvilken afhængighed er det lettest at lave en falsk udgave af?
- `IDataAccess` med tyve medlemmer
+ `IScoreReader` med ét medlem
- Selve `FileScores`
- En `static` klasse
hint: Hvor meget skulle den falske udgave implementere?
why: Et smalt interface betyder, at den falske udgave implementerer præcis det, klassen under test bruger.

## Decorator: tilføj opførsel udefra

En **decorator** implementerer det samme interface som det, den pakker ind, og lægger noget omkring kaldet:

```csharp
IScoreReader reader = new Logged(new Fixed(90));
Console.WriteLine(reader.Best("Ada"));
// reading Ada
// 90

interface IScoreReader { int Best(string player); }
class Fixed(int score) : IScoreReader { public int Best(string player) => score; }

class Logged(IScoreReader inner) : IScoreReader
{
    public int Best(string player)
    {
        Console.WriteLine($"reading {player}");
        return inner.Best(player);
    }
}
```

Caching, nye forsøg og logning kan stables på den måde uden at røre klassen, der udfører arbejdet. Middleware i ASP.NET Core bygger på samme idé.

?> Hvad skal en decorator til `IScoreReader` gøre?
- Arve fra den konkrete klasse, den pakker ind
+ Implementere `IScoreReader` og holde en anden `IScoreReader`
- Registreres som singleton
- Ændre interfacets signatur
hint: Kalderen må ikke kunne kende den fra den ægte vare.
why: Samme interface udadtil, en anden implementering indeni: det er det, der gør, at decorators kan stables.

## Når mønsteret er problemet

Mønstre er navne på løsninger til problemer, du har. Uden problemet er de bare ekstra lag:

```csharp
// for meget til én slags sværd
interface ISwordFactory { Sword Create(); }
class SwordFactory : ISwordFactory { public Sword Create() => new(); }

// nok
var sword = new Sword();
```

Den håndskrevne **singleton** (`static Instance`) fortjener mest mistanke: den skjuler en afhængighed og bærer tilstand med fra test til test. Registrér hellere klassen med `AddSingleton`, og injicér den.

En god arbejdsrækkefølge: skriv den simple udgave, hold den dækket af tests, og refaktorér, når et tilfælde nummer to viser, hvad der faktisk varierer.

?> Hvorfor foretrække `AddSingleton` frem for en static `Instance`-property?
- En static property kan ikke holde et objekt
+ Afhængigheden kan ses i constructoren og udskiftes i en test
- `AddSingleton` opretter et nyt objekt pr. request
- Static medlemmer er langsommere at læse
hint: Hvordan skulle en test udskifte `Store.Instance`?
why: Injektion gør afhængigheden synlig og udskiftelig. Containeren opretter stadig kun én instans.
