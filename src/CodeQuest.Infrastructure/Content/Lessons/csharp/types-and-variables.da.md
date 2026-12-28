## Erklær variabler

Alle variabler i C# har en **type**, som ligger fast, når koden kompileres. Du kan skrive typen selv eller bruge `var` og lade compileren udlede den af værdien:

```csharp
int level = 3;
string hero = "Ada";
var gold = 120;          // int
var ratio = 0.75;        // double
var isBoss = false;      // bool
```

`var` er stadig stærkt typet: `gold` er og bliver en `int`, og `gold = "masser";` kan ikke kompileres. `var` kræver en startværdi, så compileren kan finde ud af typen.

?> Hvad sker der ved `var score = 10;` efterfulgt af `score = 9.5;`?
- `score` bliver en `double`
+ Det kan ikke kompileres: `score` er en `int`
- `score` bliver `9`
- `score` bliver `10`
hint: `var` fastlægger typen én gang ud fra den første værdi.
why: `var score = 10` gør `score` til en `int`. En `double` kan ikke konverteres implicit til `int`, så tildelingen er en kompileringsfejl.

## Indbyggede typer

Dem, du får mest brug for:

| Type | Eksempel | Bemærkning |
|---|---|---|
| `int` | `42` | 32-bit heltal |
| `long` | `42L` | 64-bit heltal |
| `double` | `3.14` | 64-bit kommatal (floating point) |
| `decimal` | `9.99m` | Præcist i titalssystemet, velegnet til penge |
| `bool` | `true` | `true` eller `false` |
| `char` | `'A'` | Ét UTF-16-tegn i enkelte anførselstegn |
| `string` | `"Ada"` | Tekst i dobbelte anførselstegn |

Heltalsdivision smider resten væk: `7 / 2` er `3`, men `7 / 2.0` er `3.5`.

?> Hvad er værdien af `7 / 2` i C#?
- `3.5`
+ `3`
- `4`
- Det kan ikke kompileres
hint: Begge tal er af typen `int`. Hvilken type får resultatet?
why: Når du dividerer to `int`-værdier, får du en `int`, og decimalerne bliver smidt væk. Gør den ene side til en `double` (`7 / 2.0`) for at få `3.5`.

## Værdityper og referencetyper

Der er to slags typer i C#:

- **Værdityper** (`int`, `double`, `bool`, `char`, `decimal` og alle `struct`- og `enum`-typer) indeholder selv deres data. Når du tildeler en af dem, bliver **værdien** kopieret.
- **Referencetyper** (`string`, arrays, `List<T>` og alle `class`-typer) indeholder en reference til et objekt. Når du tildeler en af dem, bliver **referencen** kopieret, så begge variabler peger på det samme objekt.

```csharp
int a = 1;
int b = a;
b = 2;            // a er stadig 1

int[] first = [1, 2];
int[] second = first;
second[0] = 99;   // nu er first[0] også 99
```

`string` er en referencetype, men den er **immutable** (kan ikke ændres), så i praksis opfører den sig som en værdi.

?> Hvad er `first[0]` efter array-eksemplet ovenfor?
- `1`
+ `99`
- `2`
- Der bliver kastet en exception
hint: Arrays er referencetyper. Hvor mange arrays findes der?
why: `second = first` kopierer referencen, ikke arrayet. Begge navne peger på det samme array, så når du ændrer `second[0]`, ændrer du også `first[0]`.

## Nullable referencetyper

Projektskabelonerne slår **nullable referencetyper** (på engelsk *nullable reference types*) til (`<Nullable>enable</Nullable>` i `.csproj`-filen). En almindelig `string` forventes aldrig at være `null`, og du tilføjer `?`, når `null` er tilladt:

```csharp
string name = "Ada";
string? title = null;          // tilladt: må være null

Console.WriteLine(title.Length);        // advarsel CS8602: kan være null
Console.WriteLine(title?.Length);       // null-conditional: null i stedet for et nedbrud
Console.WriteLine(title ?? "Ingen titel"); // null-coalescing: reserveværdi
```

Det er **advarsler** fra compileren, ikke tjek under kørslen, men de fanger det mest almindelige .NET-nedbrud, `NullReferenceException`, før dit program kører. Værdityper bruger også `?`: en `int?` kan være et tal eller `null`.

?> Hvad giver `title ?? "Uden titel"`, når `string? title = null;`?
- `null`
+ `"Uden titel"`
- En tom streng
- Der bliver kastet en `NullReferenceException`
hint: `??` giver dig højresiden i præcis én situation.
why: `??` returnerer venstresiden, medmindre den er `null`. I så fald returnerer den højresiden.
