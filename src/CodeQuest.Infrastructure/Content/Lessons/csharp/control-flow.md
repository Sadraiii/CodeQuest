## if and else

`if` runs a block when a `bool` condition is `true`. The condition must really be a `bool`, so C# won't treat `0` or `""` as false the way some languages do:

```csharp
var health = 30;

if (health <= 0)
{
    Console.WriteLine("Defeated");
}
else if (health < 50)
{
    Console.WriteLine("Wounded");
}
else
{
    Console.WriteLine("Healthy");
}
```

Combine conditions with `&&` (and), `||` (or) and `!` (not). `&&` and `||` **short-circuit**: the right side isn't evaluated if the left side already decides the result.

?> With `var gold = 0;`, what does `if (gold) { ... }` do?
- Skips the block, because 0 is false
- Runs the block
+ Fails to compile, because `gold` isn't a `bool`
- Throws an exception at run time
hint: How strict is C# about what goes inside `if (...)`?
why: C# requires a `bool` condition and won't convert an `int`. Write `if (gold > 0)` instead.

## switch expressions

A **switch expression** picks a value based on patterns. Arms are checked from top to bottom, and `_` matches anything:

```csharp
var rank = level switch
{
    >= 50 => "Grandmaster",
    >= 20 => "Expert",
    >= 5  => "Adept",
    _     => "Novice",
};
```

`>= 50` is a **relational pattern**. You can combine patterns with `and`, `or` and `not`: `>= 1 and <= 4 => "Starter"`. If no arm matches at run time, it throws, so finish with `_` unless you've covered every case.

?> Put the arms in the order that gives every level the right rank.
```order
var rank = level switch
{
    >= 50 => "Grandmaster",
    >= 20 => "Expert",
    >= 5 => "Adept",
    _ => "Novice",
};
```
hint: The arms are tried from the top, and the first match wins. Which test must come before which?
why: The highest threshold comes first, otherwise `>= 5` would catch a level of 50. `_` matches anything, so it is last.

## Pattern matching

Patterns also work with `is`, to test a value's type or shape and pull data out of it at the same time:

```csharp
object loot = 42;

if (loot is int amount and > 0)
{
    Console.WriteLine($"Found {amount} gold");
}

var label = loot switch
{
    string name => $"Item: {name}",
    int n => $"{n} gold",
    null => "Nothing",
    _ => "Something strange",
};
```

`loot is int amount` checks the type **and** declares `amount` as an `int` when the check succeeds. `is null` and `is not null` are the clearest ways to test for `null`.

?> What does `label` hold when `loot` is `"Sword"`?
+ `"Item: Sword"`
- `"Sword gold"`
- `"Something strange"`
- `"Nothing"`
hint: Which arm's type matches a `string`?
why: The first arm is a type pattern for `string`. It matches and binds `name` to `"Sword"`.
