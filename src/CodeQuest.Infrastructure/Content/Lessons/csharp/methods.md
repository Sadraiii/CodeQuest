## Declaring and calling methods

A **method** is a named block of code with typed parameters and a return type. In a top-level program you can declare **local functions** right next to the code that uses them; in a class they're methods:

```csharp
int Damage(int strength, int weaponBonus)
{
    return strength * 2 + weaponBonus;
}

Console.WriteLine(Damage(5, 3));   // 13
```

The return type comes first (`int`). A method that returns nothing uses `void`. The compiler checks every call: passing a `string` where an `int` is expected is a compile error, not a runtime surprise.

?> Which declaration matches a method that takes a name and returns nothing?
- `string Greet(void name)`
- `Greet(string name): void`
+ `void Greet(string name)`
- `void Greet(name: string)`
hint: In C#, the return type comes before the method name, and each parameter is `Type name`.
why: `void` says the method returns nothing, and `string name` declares a parameter called `name` of type `string`.

## Optional and named arguments

Parameters can have **default values**, and callers can pass arguments **by name**:

```csharp
string Attack(string target, int damage = 10, bool critical = false)
{
    var total = critical ? damage * 2 : damage;
    return $"{target} takes {total} damage";
}

Console.WriteLine(Attack("slime"));                 // slime takes 10 damage
Console.WriteLine(Attack("dragon", critical: true)); // dragon takes 20 damage
```

Optional parameters must come after the required ones. Named arguments like `critical: true` make calls with flags much easier to read.

?> What does `Attack("bat", 3, true)` return?
- `"bat takes 3 damage"`
+ `"bat takes 6 damage"`
- `"bat takes 20 damage"`
- It doesn't compile
hint: Positional arguments fill parameters in order.
why: `3` goes to `damage` and `true` to `critical`, so the total is `3 * 2 = 6`.

## Overloads and expression-bodied members

Two methods can share a name if their **parameter lists** differ. That's **overloading**. The compiler picks the best match from the argument types:

```csharp
Console.WriteLine(Format.Gold(1500));    // 1,500 gold
Console.WriteLine(Format.Gold(2.5m));    // 2.50 gold

// In a program with top-level statements, type declarations go after the statements.
static class Format
{
    public static string Gold(int amount) => $"{amount:N0} gold";
    public static string Gold(decimal amount) => $"{amount:N2} gold";
}
```

`=>` defines an **expression-bodied member**: a method whose body is a single expression. It's shorthand for `{ return ...; }`. (The exact separators in the output depend on the current culture.)

?> Which pair of methods can NOT both exist in the same class?
- `int Heal(int hp)` and `int Heal(int hp, int bonus)`
- `int Heal(int hp)` and `int Heal(double hp)`
+ `int Heal(int hp)` and `double Heal(int hp)`
- `void Heal()` and `void Heal(string potion)`
hint: What does the compiler use to tell overloads apart?
why: Overloads must differ in their parameters. Changing only the return type isn't enough, so the two `Heal(int hp)` methods clash.
