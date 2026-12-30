## Metoder som værdier

En **delegate** er en type, der holder en reference til en metode med en matchende signatur. Du erklærer sjældent dine egne, for `Action<...>` (returnerer ingenting) og `Func<..., TResult>` (returnerer den sidste type) dækker det meste:

```csharp
Func<int, int, int> combine = Math.Max;
Action<string> shout = text => Console.WriteLine(text.ToUpper());

Console.WriteLine(combine(3, 8));   // 8
combine = (a, b) => a + b;
Console.WriteLine(combine(3, 8));   // 11
shout("ready");                     // READY
```

Det lader dig sende opførsel ind i en metode, og det er præcis det, `Where` og `Select` gør med dine lambdaer. En delegate er ofte nok, hvor et interface med én metode ville være ren ceremoni.

?> Hvad er `Func<string, int, bool>`?
- En metode, der tager en `string` og returnerer en `int` og en `bool`
+ En metode, der tager en `string` og en `int` og returnerer en `bool`
- En metode, der tager en `bool` og returnerer en `string`
- En metode, der tager tre argumenter og ikke returnerer noget
hint: Hvilket typeargument i en `Func` er returtypen?
why: Det sidste typeargument i `Func` er resultatet. Dem før det er parametrene.

## Closures fanger variabler

En lambda, der bruger en lokal variabel fra metoden udenom, **fanger selve variablen**, ikke en kopi af værdien. Det overrasker mange i `for`-loops:

```csharp
var byFor = new List<Func<int>>();
for (int i = 0; i < 3; i++) { byFor.Add(() => i); }
Console.WriteLine(string.Join(",", byFor.Select(f => f())));       // 3,3,3

var byForeach = new List<Func<int>>();
foreach (int n in new[] { 0, 1, 2 }) { byForeach.Add(() => n); }
Console.WriteLine(string.Join(",", byForeach.Select(f => f())));   // 0,1,2
```

Et `for`-loop har ét `i` til hele loopet, og det ender på 3. `foreach` giver hvert gennemløb sin egen variabel. I et `for`-loop skal du kopiere først: `int copy = i;` og fange `copy`.

?> Hvad udskriver det her?
```csharp
int gold = 10;
Func<int> read = () => gold;
gold = 25;
Console.WriteLine(read());
```
- `10`
+ `25`
- `0`
- Det kan ikke kompileres
look: 2
hint: Husker lambdaen værdien 10 eller variablen `gold`?
why: Lambdaen fanger variablen, så den læser det, `gold` indeholder, når den bliver kaldt.

## Multicast delegates

`+=` føjer endnu en metode til en delegate. Når du kalder den, kører de alle i den rækkefølge, de blev tilføjet:

```csharp
Action<string> announce = s => Console.WriteLine($"Scribe: {s}");
announce += s => Console.WriteLine($"Bard: {s}");
announce("dragon!");
// Scribe: dragon!
// Bard: dragon!
```

To begrænsninger betyder noget. En multicast delegate med en returværdi giver kun det **sidste** resultat tilbage. Og hvis én metode kaster en exception, bliver de efterfølgende ikke kaldt. Hvis alle lyttere skal køre, må du loope over `GetInvocationList()` og selv fange fejl for hvert kald.

?> Tre metoder er tilmeldt, og den anden kaster en exception. Hvad sker der med den tredje?
- Den kører, og bagefter når exceptionen kalderen
+ Den kører ikke
- Den kører to gange
- Exceptionen bliver slugt, og alle tre kører
hint: Metoderne kører efter hinanden på den samme call stack.
why: Exceptionen forlader delegate-kaldet med det samme, så metoder senere i listen nås aldrig.

## Events

Et `event` er en delegate med et hegn omkring. Kode udefra kan kun bruge `+=` og `-=`, og kun klassen, der erklærer det, kan udløse det eller udskifte listen:

```csharp
var gate = new Gate();
gate.Opened += (sender, e) => Console.WriteLine($"{e.Who} entered");
gate.Open("Ada");   // Ada entered

class OpenedEventArgs(string who) : EventArgs
{
    public string Who => who;
}

class Gate
{
    public event EventHandler<OpenedEventArgs>? Opened;

    public void Open(string who) => Opened?.Invoke(this, new OpenedEventArgs(who));
}
```

`?.Invoke` er vigtig: et event uden tilmeldte er `null`. Med et almindeligt public delegate-felt kunne enhver kalder skrive `gate.Opened = null;` og stille og roligt smide alle andre af.

?> Hvilken af disse afviser compileren uden for `Gate`?
- `gate.Opened += OnOpened;`
- `gate.Opened -= OnOpened;`
+ `gate.Opened = null;`
- `gate.Open("Ada");`
hint: Et event viser kun to operatorer frem for omverdenen.
why: Uden for klassen, der erklærer det, tillader et event kun `+=` og `-=`. Tildeling og udløsning tilhører ejeren.

## Afmelding og lækager

En publisher holder en reference til hver tilmeldt handler. Hvis publisheren lever længere end abonnenten (et static event eller en singleton-service), bliver abonnenten aldrig ryddet op af garbage collectoren og bliver ved med at reagere. Meld fra, når du er færdig, typisk i `Dispose`.

```csharp
Action? tick = null;
tick += () => Console.WriteLine("tick");
tick -= () => Console.WriteLine("tick");   // en anden instans: fjerner intet
tick?.Invoke();                            // tick

Action stop = () => Console.WriteLine("tock");
tick += stop;
tick -= stop;                              // samme instans: fjernet
```

For at kunne fjerne en lambda skal du gemme den i en variabel og give den samme variabel til `-=`.

Brug ikke et event, når afsenderen skal have et svar eller vide, at netop én har håndteret det. Et metodekald eller et interface siger det tydeligt. Og undgå `async`-lambdaer som handlere, medmindre de selv fanger deres exceptions: de bliver til `async void`.

?> Hvorfor kan en publisher med lang levetid give en memory leak?
- Events reserverer unmanaged hukommelse
+ Den holder en reference til hver tilmeldt handler og dermed til abonnenten
- Garbage collectoren ignorerer klasser med events
- Hver udløsning laver en ny kopi af abonnenten
hint: Hvad skal publisheren huske for at kunne kalde dig senere?
why: En handler til en instansmetode refererer til sit objekt. Så længe publisheren kan nås, kan alle abonnenter, der aldrig meldte fra, også nås.
