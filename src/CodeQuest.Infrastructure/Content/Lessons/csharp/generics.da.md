## Generiske typer

Med **generics** kan du skrive en type eller metode én gang og bruge den med mange typer, uden at miste typesikkerheden. `List<T>` er generisk, og du kan også skrive dine egne:

```csharp
var gems = new Chest<string>();
gems.Put("Rubin");
string first = gems.Take(0);     // ingen cast nødvendig

var coins = new Chest<int>();
coins.Put(50);

public class Chest<T>
{
    private readonly List<T> items = [];

    public void Put(T item) => items.Add(item);
    public T Take(int index) => items[index];
    public int Count => items.Count;
}
```

`T` er en **typeparameter**. Når du skriver `Chest<string>`, bliver hvert `T` til `string`, og compileren forhindrer dig i at lægge en `int` i den kiste.

?> Hvorfor er `Chest<T>` bedre end en `Chest`, der gemmer `object`?
- Den kører uden en compiler
- Den kan indeholde flere typer i samme kiste
+ Compileren tjekker elementets type, og du behøver ikke caste
- Den bruger altid mindre hukommelse
hint: Hvad skal du gøre ved et `object`, når du tager det ud?
why: Med `object` skal du caste, når du tager noget ud, og du kan komme til at lægge en forkert type i. Generics bevarer den præcise type, så den slags fejl bliver kompileringsfejl.

## Generiske metoder

Metoder kan have deres egne typeparametre. Compileren kan som regel **udlede** dem af argumenterne:

```csharp
static T Pick<T>(IReadOnlyList<T> options, Random random) =>
    options[random.Next(options.Count)];

var loot = Pick(["Sværd", "Bue", "Stav"], Random.Shared);  // T er string
var roll = Pick([1, 2, 3, 4, 5, 6], Random.Shared);          // T er int

static void Swap<T>(ref T a, ref T b) => (a, b) = (b, a);
```

Du kan altid skrive typen selv, som i `Pick<string>(...)`, men kaldene bliver kortere, når compileren udleder den.

?> Hvilken type har `x` i `var x = Pick(new[] { 2.5, 3.5 }, Random.Shared);`?
- `object`
- `int`
+ `double`
- `T`
hint: Hvilken type har elementerne i arrayet?
why: Arrayet er en `double[]`, så compileren udleder, at `T` er `double`, og `Pick` returnerer en `double`.

## Constraints

En **constraint** begrænser, hvilke typer der kan bruges som `T`, så du kan regne med det, de tilbyder:

```csharp
Console.WriteLine(Strongest([new Hero("Ada", 7), new Hero("Grace", 9)]).Name);  // Grace
Console.WriteLine(Largest(3, 7));                                               // 7

static T Strongest<T>(IEnumerable<T> items) where T : IHasLevel =>
    items.MaxBy(i => i.Level)!;

static T Largest<T>(T a, T b) where T : IComparable<T> =>
    a.CompareTo(b) >= 0 ? a : b;

public interface IHasLevel
{
    int Level { get; }
}

public record Hero(string Name, int Level) : IHasLevel;
```

Uden `where T : IHasLevel` ville compileren ikke lade dig læse `i.Level`, for det er ikke alle typer, der har den. Andre almindelige constraints er `class`, `struct`, `notnull` og `new()` (har en constructor uden parametre).

?> Hvilket kald kan ikke kompileres med `static T Largest<T>(T a, T b) where T : IComparable<T>`?
- `Largest(3, 7)`
- `Largest("bi", "myre")`
+ `Largest(new object(), new object())`
- `Largest(2.5, 1.5)`
hint: Hvilke af typerne implementerer `IComparable<T>`?
why: `int`, `string` og `double` implementerer `IComparable<T>`, men det gør `object` ikke. Derfor overholder den ikke constrainten, og kaldet er en kompileringsfejl.
