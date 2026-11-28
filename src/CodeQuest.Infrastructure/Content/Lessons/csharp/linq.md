## Where and Select

**LINQ** (Language-Integrated Query) gives every collection a set of query methods. `Where` filters and `Select` transforms:

```csharp
int[] scores = [72, 45, 90, 58, 81];

var passed = scores.Where(s => s >= 60);           // 72, 90, 81
var doubled = scores.Select(s => s * 2);           // 144, 90, 180, 116, 162
var top = scores.Where(s => s >= 60).Select(s => $"{s}!");

Console.WriteLine(string.Join(", ", top));         // 72!, 90!, 81!
```

`s => s >= 60` is a **lambda**: a small inline function. You can chain query methods because each one returns a new sequence. LINQ never changes the original collection.

?> What does `new[] { "bow", "sword", "axe" }.Where(w => w.Length == 3).Select(w => w.ToUpper())` contain?
- `BOW, SWORD, AXE`
+ `BOW, AXE`
- `bow, axe`
- `SWORD`
hint: Filter first, then transform what's left.
why: `Where` keeps the three-letter words, `bow` and `axe`, and `Select` upper-cases each one.

## Ordering, aggregates and single items

LINQ has methods for sorting, summarising and picking items:

```csharp
List<Hero> heroes =
[
    new("Ada", "Mage", 7), new("Linus", "Knight", 4), new("Grace", "Mage", 9),
];

var byLevel = heroes.OrderByDescending(h => h.Level).Select(h => h.Name); // Grace, Ada, Linus
int total = heroes.Sum(h => h.Level);            // 20
double average = heroes.Average(h => h.Level);   // 6.666...
bool anyKnight = heroes.Any(h => h.Class == "Knight");  // True
Hero? first = heroes.FirstOrDefault(h => h.Level > 10); // null: no match

record Hero(string Name, string Class, int Level);
```

`First` throws if nothing matches; `FirstOrDefault` returns the default (`null` here) instead. `Count()`, `Max()`, `Min()` and `All()` work the same way.

?> What does `heroes.Count(h => h.Class == "Mage")` return for the list above?
- 1
+ 2
- 3
- `True`
hint: The overload of `Count` with a lambda counts the items that match.
why: Ada and Grace are mages, so two items match the condition.

## GroupBy and deferred execution

`GroupBy` collects items that share a key:

```csharp
foreach (var group in heroes.GroupBy(h => h.Class))
{
    Console.WriteLine($"{group.Key}: {group.Count()}");   // Mage: 2, Knight: 1
}
```

Most LINQ methods are **deferred**: building the query doesn't run it. It runs each time you loop over it. Call `ToList()` or `ToArray()` to run it once and keep the results:

```csharp
var levels = new List<int> { 1, 2 };
var big = levels.Where(l => l > 1);   // not run yet
levels.Add(5);
Console.WriteLine(big.Count());       // 2: the query sees the 5
var snapshot = big.ToList();          // runs now and stores the result
```

?> In the second example, what would `big.Count()` print if the line were `var big = levels.Where(l => l > 1).ToList();`?
+ `1`
- `2`
- `3`
- `0`
hint: When does `ToList()` run the query?
why: `ToList()` runs the query immediately, when the list holds only 1 and 2. Only the 2 matches, and the 5 added later isn't seen.
