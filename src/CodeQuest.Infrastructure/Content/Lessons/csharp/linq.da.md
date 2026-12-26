## Where og Select

**LINQ** (Language-Integrated Query) giver alle collections et sæt metoder til forespørgsler. `Where` filtrerer, og `Select` omformer:

```csharp
int[] scores = [72, 45, 90, 58, 81];

var passed = scores.Where(s => s >= 60);           // 72, 90, 81
var doubled = scores.Select(s => s * 2);           // 144, 90, 180, 116, 162
var top = scores.Where(s => s >= 60).Select(s => $"{s}!");

Console.WriteLine(string.Join(", ", top));         // 72!, 90!, 81!
```

`s => s >= 60` er en **lambda**: en lille funktion, du skriver direkte i koden. Du kan kæde metoderne sammen, fordi hver af dem returnerer en ny sekvens. LINQ ændrer aldrig den oprindelige collection.

?> Hvad indeholder `new[] { "bue", "sværd", "ske" }.Where(w => w.Length == 3).Select(w => w.ToUpper())`?
- `BUE, SVÆRD, SKE`
+ `BUE, SKE`
- `bue, ske`
- `SVÆRD`
hint: Filtrér først, og omform derefter det, der er tilbage.
why: `Where` beholder ordene på tre bogstaver, `bue` og `ske`, og `Select` laver hvert af dem om til store bogstaver.

## Sortering, beregninger og enkelte elementer

LINQ har metoder til at sortere, opsummere og finde enkelte elementer:

```csharp
List<Hero> heroes =
[
    new("Ada", "Magiker", 7), new("Linus", "Ridder", 4), new("Grace", "Magiker", 9),
];

var byLevel = heroes.OrderByDescending(h => h.Level).Select(h => h.Name); // Grace, Ada, Linus
int total = heroes.Sum(h => h.Level);            // 20
double average = heroes.Average(h => h.Level);   // 6.666...
bool anyKnight = heroes.Any(h => h.Class == "Ridder");  // True
Hero? first = heroes.FirstOrDefault(h => h.Level > 10); // null: intet match

record Hero(string Name, string Class, int Level);
```

`First` kaster en exception, hvis intet matcher, mens `FirstOrDefault` i stedet returnerer standardværdien (her `null`). `Count()`, `Max()`, `Min()` og `All()` bruges på samme måde.

?> Hvad returnerer `heroes.Count(h => h.Class == "Magiker")` for listen ovenfor?
- 1
+ 2
- 3
- `True`
hint: Når du giver `Count` en lambda, tæller den de elementer, der matcher.
why: Ada og Grace har begge klassen `Magiker`, så to elementer opfylder betingelsen.

## GroupBy og deferred execution

`GroupBy` samler elementer, der har samme nøgle:

```csharp
foreach (var group in heroes.GroupBy(h => h.Class))
{
    Console.WriteLine($"{group.Key}: {group.Count()}");   // Magiker: 2, Ridder: 1
}
```

De fleste LINQ-metoder bruger **deferred execution** (udskudt kørsel): forespørgslen kører ikke, når du skriver den, men hver gang du løber den igennem. Kald `ToList()` eller `ToArray()` for at køre den én gang og gemme resultatet:

```csharp
var levels = new List<int> { 1, 2 };
var big = levels.Where(l => l > 1);   // ikke kørt endnu
levels.Add(5);
Console.WriteLine(big.Count());       // 2: forespørgslen ser 5-tallet
var snapshot = big.ToList();          // kører nu og gemmer resultatet
```

?> Hvad ville `big.Count()` udskrive i det andet eksempel, hvis linjen var `var big = levels.Where(l => l > 1).ToList();`?
+ `1`
- `2`
- `3`
- `0`
hint: Hvornår kører `ToList()` forespørgslen?
why: `ToList()` kører forespørgslen med det samme, mens listen kun indeholder 1 og 2. Kun 2-tallet matcher, og 5-tallet, der bliver tilføjet senere, kommer ikke med.
