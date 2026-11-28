## Generic types

**Generics** let you write a type or method once and use it with many types, while keeping full type safety. `List<T>` is generic; you can write your own:

```csharp
var gems = new Chest<string>();
gems.Put("Ruby");
string first = gems.Take(0);     // no cast needed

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

`T` is a **type parameter**. When you write `Chest<string>`, every `T` becomes `string`, and the compiler stops you from putting an `int` into that chest.

?> Why is `Chest<T>` better than a `Chest` that stores `object`?
- It runs without a compiler
- It can hold several types in one chest
+ The compiler checks the item type, and you don't need casts
- It uses less memory in every case
hint: What would you have to do with an `object` when you take it out?
why: With `object` you'd cast on the way out and could put the wrong type in by mistake. Generics keep the exact type, so mistakes are compile errors.

## Generic methods

Methods can have their own type parameters. The compiler usually **infers** them from the arguments:

```csharp
static T Pick<T>(IReadOnlyList<T> options, Random random) =>
    options[random.Next(options.Count)];

var loot = Pick(["Sword", "Bow", "Staff"], Random.Shared);  // T is string
var roll = Pick([1, 2, 3, 4, 5, 6], Random.Shared);          // T is int

static void Swap<T>(ref T a, ref T b) => (a, b) = (b, a);
```

You can always write the type explicitly, like `Pick<string>(...)`, but inference keeps calls short.

?> In `var x = Pick(new[] { 2.5, 3.5 }, Random.Shared);`, what is the type of `x`?
- `object`
- `int`
+ `double`
- `T`
hint: What type are the elements of the array?
why: The array is a `double[]`, so the compiler infers `T` as `double`, and `Pick` returns a `double`.

## Constraints

A **constraint** limits which types can be used for `T`, so you can rely on what they offer:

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

Without `where T : IHasLevel`, the compiler wouldn't let you read `i.Level`, because not every type has it. Other common constraints are `class`, `struct`, `notnull` and `new()` (has a parameterless constructor).

?> With `static T Largest<T>(T a, T b) where T : IComparable<T>`, which call doesn't compile?
- `Largest(3, 7)`
- `Largest("ant", "bee")`
+ `Largest(new object(), new object())`
- `Largest(2.5, 1.5)`
hint: Which of these types implements `IComparable<T>`?
why: `int`, `string` and `double` implement `IComparable<T>`, but `object` doesn't, so it breaks the constraint and the call is a compile error.
