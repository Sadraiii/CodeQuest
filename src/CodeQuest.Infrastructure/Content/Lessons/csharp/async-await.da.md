## Hvorfor async?

Noget arbejde består i at **vente**: at læse en fil, kalde et web-API eller hente data fra en database. Hvis en tråd bare sidder blokeret, mens den venter, kan den ikke lave andet. På en webserver begrænser det, hvor mange requests du kan håndtere, og i en brugerflade fryser skærmen.

Med `async` og `await` kan en metode **holde pause, mens den venter**, og give sin tråd fri. Den fortsætter, når resultatet er klar:

```csharp
using var http = new HttpClient();

string page = await http.GetStringAsync("https://example.com");
Console.WriteLine(page.Length);
```

`GetStringAsync` returnerer en `Task<string>`: et løfte om en streng på et senere tidspunkt. `await` venter på den uden at blokere tråden og giver dig derefter din `string`.

?> Hvorfor bør en webserver bruge async til et langsomt databasekald?
- Det får selve databasekaldet til at køre hurtigere
+ Tråden kan betjene andre requests, mens databasekaldet venter
- Det forhindrer databasekaldet i at fejle
- Det kører databasekaldet hos klienten i stedet
hint: Databasen laver arbejdet. Hvad laver serverens tråd imens?
why: Async gør ikke databasekaldet hurtigere, men tråden sidder ikke fast og venter, så den samme server kan håndtere flere requests på én gang.

## Skriv async-metoder

Markér en metode med `async`, og returnér `Task` (intet resultat) eller `Task<T>` (et resultat af typen `T`). Efter konventionen slutter navnet på `Async`:

```csharp
static async Task<int> LoadGoldAsync(string path)
{
    string text = await File.ReadAllTextAsync(path);
    return int.Parse(text);
}

int gold = await LoadGoldAsync("gold.txt");
```

Inde i metoden returnerer du en almindelig `int` med `return`, og compileren pakker den ind i en `Task<int>`. Async breder sig opad: en metode, der bruger `await`, skal selv være async. Undgå `async void` undtagen til event handlers, for den, der kalder metoden, kan hverken awaite den eller fange dens exceptions.

?> Hvilken returtype skal en async-metode have, hvis den giver en `string`?
- `string`
- `async string`
+ `Task<string>`
- `void`
hint: Den, der kalder metoden, får resultatet senere, ikke med det samme.
why: En async-metode, der giver en værdi, returnerer `Task<T>`, her `Task<string>`. Man bruger `await` på den for at få strengen.

## Kør flere ting på samme tid

Hvis du awaiter ét kald efter et andet, kører de efter hinanden. Vil du vente på flere uafhængige opgaver på én gang, så start dem alle, og brug `Task.WhenAll`:

```csharp
Task<string> woods = http.GetStringAsync("https://example.com/woods");
Task<string> citadel = http.GetStringAsync("https://example.com/citadel");

string[] pages = await Task.WhenAll(woods, citadel);   // de to downloads overlapper
```

Undgå at blokere på tasks med `.Result` eller `.Wait()`: det optager tråden og kan give deadlock i nogle apps. Send en `CancellationToken` med til langvarige opgaver, så de kan annulleres.

?> To uafhængige downloads tager hver cirka 1 sekund. Hvor lang tid tager `await Task.WhenAll(a, b)` omtrent, hvis begge tasks blev startet først?
- Cirka 2 sekunder
+ Cirka 1 sekund
- Cirka 0,5 sekund
- Det afhænger af, hvor mange CPU-kerner du har
hint: Venter de to downloads efter hinanden eller på samme tid?
why: Begge requests er i gang samtidig, så den samlede tid svarer nogenlunde til den langsomste af de to, cirka 1 sekund, og ikke til summen.
