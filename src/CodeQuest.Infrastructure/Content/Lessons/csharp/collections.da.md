## List<T>

`List<T>` er en liste med elementer af typen `T`, som kan vokse og skrumpe. Det er den collection, du kommer til at bruge mest:

```csharp
List<string> party = ["Ada", "Linus"];   // collection expression (C# 12)
party.Add("Grace");
party.Insert(0, "Anders");
party.Remove("Linus");

Console.WriteLine(party.Count);          // 3
Console.WriteLine(party[0]);             // Anders
Console.WriteLine(party.Contains("Ada")); // True

foreach (var hero in party)
{
    Console.WriteLine(hero);
}
```

`<string>` er et **typeargument**: listen tager kun imod strenge, og når du læser et element, får du en `string` uden at skulle caste.

?> Hvad sker der ved `List<int> xp = [10, 20]; xp.Add("30");`?
- Listen bliver til `[10, 20, 30]`
- Der bliver kastet en exception, når linjen kører
+ Det kan ikke kompileres
- `"30"` bliver gemt som en streng
hint: Hvornår tjekker C# typer: når koden kompileres, eller når den kører?
why: Listens elementer har typen `int`, så det er en kompileringsfejl at give `Add` en `string`.

## Dictionary<TKey, TValue>

En **dictionary** knytter unikke nøgler til værdier og kan hurtigt slå op på en nøgle:

```csharp
var prices = new Dictionary<string, int>
{
    ["sværd"] = 50,
    ["bue"] = 35,
};

prices["økse"] = 45;                     // tilføj eller erstat
Console.WriteLine(prices["sværd"]);      // 50

if (prices.TryGetValue("skjold", out var price))
{
    Console.WriteLine(price);
}
else
{
    Console.WriteLine("Ikke til salg");
}
```

Hvis du læser en nøgle, der ikke findes, med indexeren (`prices["skjold"]`), bliver der kastet en `KeyNotFoundException`. `TryGetValue` tjekker og læser i ét trin uden exceptions.

?> Hvad sker der ved `prices.Add("sværd", 60)`, når `"sværd"` allerede findes som nøgle?
- Prisen bliver 60
- Ingenting: kaldet bliver ignoreret
+ Der bliver kastet en `ArgumentException`
- Der bliver tilføjet endnu en `"sværd"`
hint: Sammenlign `Add` med indexeren `prices["sværd"] = 60`.
why: `Add` afviser nøgler, der allerede findes, og kaster en `ArgumentException`. Indexeren tilføjer eller erstatter, så brug den, når du vil overskrive.

## Vælg den rigtige collection

Vælg den collection, der passer til den måde, du bruger dine data på:

| Du har brug for | Brug |
|---|---|
| En ordnet liste, du føjer til og løber igennem | `List<T>` |
| Opslag på en nøgle | `Dictionary<TKey, TValue>` |
| Unikke elementer og hurtige "findes den?"-tjek | `HashSet<T>` |
| Først ind, først ud | `Queue<T>` |
| Sidst ind, først ud | `Stack<T>` |
| En fast størrelse, der aldrig ændrer sig | et array, `T[]` |

Når en metode kun skal læse eller løbe data igennem, så tag imod den mest generelle type, for eksempel `IEnumerable<T>` eller `IReadOnlyList<T>`. Så kan den kaldes med enhver collection, der passer, og signaturen lover ikke at ændre den.

?> Du skal registrere, hvilke områder en helt har besøgt, og ofte spørge "har helten været her?". Hvad passer bedst?
- `List<string>`
+ `HashSet<string>`
- `Queue<string>`
- `string[]`
hint: Dubletter giver ingen mening her, og det vigtigste er at tjekke, om noget findes.
why: Et `HashSet<T>` gemmer hver værdi én gang og svarer hurtigt på `Contains` uden at gennemsøge hele samlingen, som en liste gør.
