## Exceptions er til det uventede

En exception ruller call stacken tilbage, indtil der findes en `catch`, der passer. Det er det rigtige værktøj, når en metode ikke kan holde sit løfte. Det er det forkerte værktøj til udfald, du forventer hver dag, for eksempel at en bruger skriver bogstaver, hvor der skal stå et tal:

```csharp
foreach (string text in new[] { "42", "forty" })
{
    if (int.TryParse(text, out int gold))
    {
        Console.WriteLine($"{gold} gold");
    }
    else
    {
        Console.WriteLine($"Not a number: {text}");
    }
}
```

`TryParse`, `TryGetValue` og deres venner returnerer `false` i stedet for at kaste. Når du skal kaste, så vælg den mest præcise type: `ArgumentNullException.ThrowIfNull(name)`, `ArgumentOutOfRangeException.ThrowIfNegative(amount)` eller `InvalidOperationException` til et kald, der er forkert i objektets nuværende tilstand.

?> Et opslag på spillernavn finder ofte intet, og det er normalt. Hvad passer bedst?
- Kast din egen exception hver gang
+ En `Try...`-metode, der returnerer `bool`
- Fang `Exception` omkring hvert opslag
- Returnér et exception-objekt i stedet for spilleren
hint: Hvordan lader `Dictionary` dig spørge efter en nøgle, der måske mangler?
why: At man ikke finder noget, er forventet og ikke exceptionelt. En `Try`-metode siger det tydeligt og undgår prisen og støjen ved at kaste.

## Fang snævert, filtrér med `when`

Fang kun det, du faktisk kan håndtere. `catch (Exception)` et tilfældigt sted nede i koden forvandler en fejl til forkerte data, uden at nogen opdager det. Et `when`-filter indsnævrer yderligere:

```csharp
foreach (int status in new[] { 404, 503 })
{
    try
    {
        throw new HttpRequestException("failed", null, (System.Net.HttpStatusCode)status);
    }
    catch (HttpRequestException e) when ((int?)e.StatusCode == 404)
    {
        Console.WriteLine("No such quest");
    }
    catch (HttpRequestException e)
    {
        Console.WriteLine($"Server trouble: {(int?)e.StatusCode}");
    }
}
// No such quest
// Server trouble: 503
```

Hvis filteret er `false`, springes `catch`-blokken over, som om den ikke var der, og søgningen fortsætter med stacken intakt.

?> Hvad sker der, når et `when`-filter bliver `false`?
- Exceptionen bliver slugt
- Programmet stopper med det samme
+ Den `catch` springes over, og den næste, der passer, overvejes
- `try`-blokken kører igen
hint: Filteret er med til at afgøre, om denne handler passer.
why: Et falsk filter betyder, at blokken ikke passer, så runtime leder videre i de næste blokke og derefter hos kalderne.

## Kast videre uden at miste sporet

```csharp
try
{
    LoadSave();
}
catch (FormatException)
{
    Console.WriteLine("Save file is damaged");
    throw;              // bevarer den oprindelige stack trace
}
```

`throw ex;` starter stack tracen forfra på den linje og skjuler, hvor fejlen begyndte. Når du vil tilføje betydning, så pak den oprindelige ind som inner exception:

```csharp
class SaveCorruptException(string message, Exception inner) : Exception(message, inner);

// inde i en catch (FormatException e)-blok:
throw new SaveCorruptException("Slot 1 cannot be read", e);
```

En egen exception er kun værd at skrive, hvis en kalder vil fange netop den. Et udgivet bibliotek bør også tilbyde de sædvanlige constructors `()`, `(string)` og `(string, Exception)`.

?> Inde i `catch (IOException ex)`: hvilken linje bevarer den oprindelige stack trace?
- `throw ex;`
+ `throw;`
- `throw new IOException(ex.Message);`
- `return ex;`
hint: Den nøgne form nævner intet exception-objekt.
why: `throw;` kaster den exception, der bliver håndteret, videre med sporet intakt. `throw ex;` nulstiller det, og en ny exception uden inner exception mister det helt.

## `using` og `IDisposable`

Garbage collectoren frigiver hukommelse, men den lukker ikke dine filhåndtag, sockets eller databaseforbindelser i tide. Typer, der ejer den slags, implementerer `IDisposable`, og `using` kalder `Dispose` for dig, også når en exception flyver forbi:

```csharp
void Raid()
{
    using var map = new Resource("map");
    using var torch = new Resource("torch");
    throw new InvalidOperationException("ambush");
}

try { Raid(); }
catch (InvalidOperationException e) { Console.WriteLine(e.Message); }
// closed torch
// closed map
// ambush

class Resource(string name) : IDisposable
{
    public void Dispose() => Console.WriteLine($"closed {name}");
}
```

Oprydningen sker i omvendt rækkefølge af erklæringerne, og den sker, før den ydre `catch`-blok kører.

?> Der laves to `using var`-erklæringer, først `a`, så `b`. Hvem bliver ryddet op først?
- `a`
+ `b`
- Begge på én gang i ingen fast rækkefølge
- Ingen af dem, før garbage collectoren kører
hint: Tænk på en stak: det, der kom øverst sidst, ryger af først.
why: `using`-erklæringer rydder op i omvendt rækkefølge, når scope slutter, så noget, der er bygget oven på en tidligere ressource, lukkes før den.

## `await using`, og hvad du ikke skal lukke

Hvis lukning betyder I/O, for eksempel at skrive en stream færdig til disk, kan typen implementere `IAsyncDisposable`. Brug `await using`, så tråden ikke blokeres:

```csharp
await using var file = new FileStream("log.txt", FileMode.Append);
await file.WriteAsync("quest done\n"u8.ToArray());
```

Ryd op efter det, **du** selv opretter og ejer. Kald ikke `Dispose` på en service, som DI-containeren har givet dig; det gør containeren. Og opret og luk ikke en `HttpClient` for hver request: forbindelser hænger ved, og du kan løbe tør for porte. Genbrug én, eller få den fra `IHttpClientFactory`.

?> En klasse får en `DbContext` gennem sin constructor fra DI-containeren. Hvem skal kalde `Dispose` på den?
- Klassen, i slutningen af hver metode
- Klassen, i en finalizer
+ Containeren, når scope slutter
- Ingen, contexts skal aldrig ryddes op
hint: Hvem oprettede den?
why: Containeren oprettede instansen og styrer dens levetid. Hvis du selv lukker den, ødelægger du det for andre i samme scope, der stadig bruger den.
