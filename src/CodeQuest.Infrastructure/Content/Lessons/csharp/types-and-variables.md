## Declaring variables

Every C# variable has a **type** that's fixed at compile time. You can write it out, or use `var` and let the compiler infer it from the value:

```csharp
int level = 3;
string hero = "Ada";
var gold = 120;          // int
var ratio = 0.75;        // double
var isBoss = false;      // bool
```

`var` is still strongly typed: `gold` is an `int` forever, and `gold = "lots";` won't compile. `var` needs an initial value so the compiler can work out the type.

?> What happens with `var score = 10;` followed by `score = 9.5;`?
- `score` becomes a `double`
+ It doesn't compile: `score` is an `int`
- `score` becomes `9`
- `score` becomes `10`
hint: `var` decides the type once, from the first value.
why: `var score = 10` makes `score` an `int`. A `double` can't be implicitly converted to `int`, so the assignment is a compile error.

## Built-in types

The ones you'll use most:

| Type | Example | Notes |
|---|---|---|
| `int` | `42` | 32-bit whole number |
| `long` | `42L` | 64-bit whole number |
| `double` | `3.14` | 64-bit floating point |
| `decimal` | `9.99m` | Exact base-10, good for money |
| `bool` | `true` | `true` or `false` |
| `char` | `'A'` | One UTF-16 character, single quotes |
| `string` | `"Ada"` | Text, double quotes |

Integer division drops the remainder: `7 / 2` is `3`, but `7 / 2.0` is `3.5`.

?> What is the value of `7 / 2` in C#?
- `3.5`
+ `3`
- `4`
- It doesn't compile
hint: Both operands are `int`. What type does the result have?
why: Dividing two `int`s gives an `int`, and the fractional part is discarded. Make one side a `double` (`7 / 2.0`) to get `3.5`.

## Value types and reference types

C# types come in two kinds:

- **Value types** (`int`, `double`, `bool`, `char`, `decimal`, and any `struct` or `enum`) hold their data directly. Assigning one **copies** the value.
- **Reference types** (`string`, arrays, `List<T>`, and any `class`) hold a reference to an object. Assigning one copies the **reference**, so both variables point at the same object.

```csharp
int a = 1;
int b = a;
b = 2;            // a is still 1

int[] first = [1, 2];
int[] second = first;
second[0] = 99;   // first[0] is now 99 too
```

`string` is a reference type, but it's **immutable**, so it behaves like a value in practice.

?> After the array example above, what is `first[0]`?
- `1`
+ `99`
- `2`
- It throws an exception
hint: Arrays are reference types. How many arrays exist?
why: `second = first` copies the reference, not the array. Both names point to the same array, so changing `second[0]` changes `first[0]`.

## Nullable reference types

The project templates switch on **nullable reference types** (`<Nullable>enable</Nullable>` in the `.csproj`). A plain `string` is expected never to be `null`, and you add `?` when `null` is allowed:

```csharp
string name = "Ada";
string? title = null;          // allowed: may be null

Console.WriteLine(title.Length);        // warning CS8602: possible null
Console.WriteLine(title?.Length);       // null-conditional: null instead of a crash
Console.WriteLine(title ?? "No title"); // null-coalescing: fallback value
```

These are compiler **warnings**, not runtime checks, but they catch the most common .NET crash, the `NullReferenceException`, before your program runs. Value types use `?` too: `int?` can be a number or `null`.

?> With `string? title = null;`, what does `title ?? "Untitled"` evaluate to?
- `null`
+ `"Untitled"`
- An empty string
- It throws a `NullReferenceException`
hint: `??` gives you its right-hand side in exactly one situation.
why: `??` returns the left side unless it's `null`, in which case it returns the right side.
