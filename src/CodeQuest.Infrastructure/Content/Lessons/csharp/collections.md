## List<T>

`List<T>` is a resizable list of items of type `T`. It's the collection you'll use most:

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

The `<string>` part is a **type argument**: the list only accepts strings, and reading an item gives you a `string` without casting.

?> What happens with `List<int> xp = [10, 20]; xp.Add("30");`?
- The list becomes `[10, 20, 30]`
- It throws an exception when the line runs
+ It doesn't compile
- `"30"` is stored as a string
hint: When does C# check types: while compiling or while running?
why: The list's element type is `int`, so passing a `string` to `Add` is a compile-time error.

## Dictionary<TKey, TValue>

A **dictionary** maps unique keys to values, with fast lookup by key:

```csharp
var prices = new Dictionary<string, int>
{
    ["sword"] = 50,
    ["bow"] = 35,
};

prices["axe"] = 45;                      // add or replace
Console.WriteLine(prices["sword"]);      // 50

if (prices.TryGetValue("shield", out var price))
{
    Console.WriteLine(price);
}
else
{
    Console.WriteLine("Not for sale");
}
```

Reading a missing key with the indexer (`prices["shield"]`) throws `KeyNotFoundException`. `TryGetValue` checks and reads in one step, without exceptions.

?> What happens with `prices.Add("sword", 60)` when `"sword"` is already a key?
- The price becomes 60
- Nothing: the call is ignored
+ It throws `ArgumentException`
- A second `"sword"` entry is added
hint: Compare `Add` with the indexer `prices["sword"] = 60`.
why: `Add` refuses duplicate keys and throws `ArgumentException`. The indexer setter adds or replaces, so use that to overwrite.

## Choosing a collection

Pick the collection that matches how you use the data:

| You need | Use |
|---|---|
| An ordered list you add to and loop over | `List<T>` |
| Lookups by a key | `Dictionary<TKey, TValue>` |
| Unique items and fast "is it in there?" checks | `HashSet<T>` |
| First in, first out | `Queue<T>` |
| Last in, first out | `Stack<T>` |
| A fixed size that never changes | an array, `T[]` |

When a method only needs to read or loop, accept the most general type, like `IEnumerable<T>` or `IReadOnlyList<T>`. Callers can then pass any matching collection, and the signature promises not to change it.

?> You need to record which regions a hero has visited and often ask "has the hero been here?". Which fits best?
- `List<string>`
+ `HashSet<string>`
- `Queue<string>`
- `string[]`
hint: Duplicates are meaningless here, and the main operation is a membership check.
why: A `HashSet<T>` stores each value once and answers `Contains` quickly, without searching the whole collection like a list does.
