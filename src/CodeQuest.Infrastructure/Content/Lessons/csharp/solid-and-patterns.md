## One reason to change

**SOLID** is five design heuristics. They are questions to ask of code that hurts to change, not rules to apply up front. The first, **single responsibility**, says a class should have one reason to change:

```csharp
class Invoice
{
    public int Total(int[] prices) => prices.Sum();
    public string ToHtml(int total) => $"<b>{total}</b>";
    public void Save(string html) => File.WriteAllText("invoice.html", html);
}
```

A tax rule, a new layout and a move to a database would all edit this class. Split it along those lines: a calculator, a formatter, a store. Then each can be tested alone.

The opposite mistake is splitting until every method is its own class and reading one feature means opening nine files.

?> Which change shows that `Invoice` above has more than one responsibility?
- Renaming a local variable
+ Both the page layout and the tax rule force an edit to it
- It has three methods
- It takes an array parameter
hint: Count the separate reasons someone would open the file, not the methods.
why: Responsibility is about reasons to change. Method count alone says nothing.

## Open to extension: the strategy pattern

**Open/closed**: add behaviour by adding code, not by editing code that works. A growing `switch` on a type string is the usual symptom. The **strategy** pattern puts each rule behind one interface:

```csharp
Dictionary<string, IToll> tolls = new()
{
    ["foot"] = new Flat(1),
    ["cart"] = new PerWheel(3),
};
Console.WriteLine(tolls["cart"].Price(4));   // 12

interface IToll { int Price(int wheels); }
class Flat(int fee) : IToll { public int Price(int wheels) => fee; }
class PerWheel(int rate) : IToll { public int Price(int wheels) => rate * wheels; }
```

A new toll is a new class and one dictionary entry. A strategy can also be just a `Func<int, int>`, when it has no state and one method.

A `switch` over a closed set that rarely changes, such as the days of the week, is fine. Leave it.

?> What is the gain from the strategy dictionary?
- Lookups become free
+ A new rule is added without editing the existing rules
- Interfaces are no longer needed
- The compiler checks that every string key exists
hint: Where does the next rule go?
why: Each rule is its own class, so adding one leaves the tested ones untouched. A misspelled key is still only found at run time.

## Substitutes must behave

**Liskov substitution**: code using a base type must keep working with any subtype. The compiler checks signatures, not promises:

```csharp
class Chest
{
    protected readonly List<string> items = [];
    public virtual void Add(string item) => items.Add(item);
    public int Count => items.Count;
}

class SealedChest : Chest
{
    public override void Add(string item) =>
        throw new NotSupportedException();
}
```

A loop that fills any `Chest` now crashes on one kind of chest. The warning signs are an override that throws, does nothing, or demands more than the base did. The fix is usually to model the capability separately: a read-only interface that `SealedChest` can honestly implement.

?> Why does `SealedChest` break Liskov substitution?
- It inherits a protected field
+ Code that relies on `Chest.Add` working fails when handed a `SealedChest`
- It overrides a method
- It has no constructor
hint: What did callers of `Chest` assume?
why: Overriding is fine as long as the base type's promise still holds. Throwing from `Add` removes it.

## Small interfaces, owned by the caller

**Interface segregation**: don't force a type to implement members it has no use for. **Dependency inversion**: high-level code depends on an abstraction shaped by what it needs, and the low-level detail implements it:

```csharp
interface IScoreReader { int Best(string player); }

class Leaderboard(IScoreReader scores)
{
    public string Line(string player) => $"{player}: {scores.Best(player)}";
}

class FileScores : IScoreReader
{
    public int Best(string player) =>
        int.Parse(File.ReadAllText($"{player}.txt"));
}
```

`Leaderboard` asks for one method, so a test fake is one line, and switching from files to a database changes nothing above it. A twenty-method `IDataAccess` would make every fake and every caller carry all twenty.

?> A test needs a fake for a class that only reads scores. Which dependency is easiest to fake?
- `IDataAccess` with twenty members
+ `IScoreReader` with one member
- `FileScores` itself
- A `static` class
hint: How much would the fake have to implement?
why: A narrow interface means the fake implements exactly what the class under test uses.

## Decorator: add behaviour from outside

A **decorator** implements the same interface as the thing it wraps, and adds something around the call:

```csharp
IScoreReader reader = new Logged(new Fixed(90));
Console.WriteLine(reader.Best("Ada"));
// reading Ada
// 90

interface IScoreReader { int Best(string player); }
class Fixed(int score) : IScoreReader { public int Best(string player) => score; }

class Logged(IScoreReader inner) : IScoreReader
{
    public int Best(string player)
    {
        Console.WriteLine($"reading {player}");
        return inner.Best(player);
    }
}
```

Caching, retries and logging stack this way without touching the class that does the work. ASP.NET Core middleware follows the same idea.

?> What must a decorator for `IScoreReader` do?
- Inherit from the concrete class it wraps
+ Implement `IScoreReader` and hold another `IScoreReader`
- Be registered as a singleton
- Change the interface's signature
hint: The caller shouldn't be able to tell it apart from the real thing.
why: Same interface outside, another implementation inside: that is what lets decorators stack.

## When a pattern is the problem

Patterns name solutions to problems you have. Without the problem they are just indirection:

```csharp
// too much for one kind of sword
interface ISwordFactory { Sword Create(); }
class SwordFactory : ISwordFactory { public Sword Create() => new(); }

// enough
var sword = new Sword();
```

The hand-written **singleton** (`static Instance`) deserves the most suspicion: it hides a dependency and carries state between tests. Register the class with `AddSingleton` and inject it instead.

A good order of work: write the simple version, keep it covered by tests, and refactor when a second case shows what actually varies.

?> Why prefer `AddSingleton` over a static `Instance` property?
- A static property can't hold an object
+ The dependency is visible in the constructor and can be replaced in a test
- `AddSingleton` creates a new object per request
- Static members are slower to read
hint: How would a test swap out `Store.Instance`?
why: Injection makes the dependency explicit and replaceable. The container still creates only one instance.
