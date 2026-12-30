## One call, many behaviours

An **interface** is a contract: a list of members a type promises to provide. **Polymorphism** means code written against the contract runs whatever implementation it is handed:

```csharp
IAttack[] attacks = [new Sword(), new Fireball()];
foreach (IAttack attack in attacks)
{
    Console.WriteLine(attack.Damage(10));   // 15, then 30
}

interface IAttack { int Damage(int power); }

class Sword : IAttack { public int Damage(int power) => power + 5; }
class Fireball : IAttack { public int Damage(int power) => power * 3; }
```

The variable's type decides which members you may call. The object's type at run time decides which code runs. The loop never needs a `switch` over weapon kinds, so a new weapon is a new class and no change to the loop.

?> A method takes `IAttack attack` and is given a `Fireball`. Which `Damage` runs?
- None, because an interface has no code
+ The one in `Fireball`
- The one in the first class that implements `IAttack`
- It depends on the order of the `using` directives
hint: What kind of object is actually there when the program runs?
why: The call is dispatched on the runtime type of the object. The parameter type only limits which members the method can see.

## `override` replaces, `new` only hides

Class inheritance dispatches the same way for `virtual` members, as long as the derived class says `override`:

```csharp
Enemy foe = new Troll();
Console.WriteLine(foe.Roar());   // Grr!
Console.WriteLine(foe.Flee());   // Runs away

class Enemy
{
    public virtual string Roar() => "Hiss!";
    public string Flee() => "Runs away";
}

class Troll : Enemy
{
    public override string Roar() => "Grr!";
    public new string Flee() => "Stands firm";
}
```

`new` declares an unrelated member with the same name. Through a `Troll` variable you get `Stands firm`; through an `Enemy` variable you still get `Runs away`. The common mistake is reaching for `new` to silence the compiler warning about a hidden member, when the intent was to change behaviour.

?> What does this print?
```csharp
A item = new B();
Console.WriteLine(item.Name());

class A { public string Name() => "A"; }
class B : A { public new string Name() => "B"; }
```
+ `A`
- `B`
- `AB`
- It doesn't compile
look: 1
hint: Is `Name` virtual? Look at the variable's type.
why: A non-virtual member is chosen from the variable's compile-time type, `A`. `new` hides the member for `B` variables but does not override it.

## Interface or abstract class

Use an **abstract class** when related types share state, constructors or protected helpers. Use an **interface** when unrelated types need the same capability, or one type needs several. A class has at most one base class but any number of interfaces:

```csharp
abstract class Unit(string name)
{
    public string Name => name;
    public abstract int Upkeep();
    public string Bill() => $"{name}: {Upkeep()} gold";
}

interface IHealer { int Heal(); }

class Cleric(string name) : Unit(name), IHealer
{
    public override int Upkeep() => 12;
    public int Heal() => 8;
}
```

`Bill()` is written once and calls whatever `Upkeep()` the subclass provides. Code that only cares about healing can ask for it with a type pattern, `if (unit is IHealer healer)`, and ignore the hierarchy.

If you find yourself writing `if (unit is Cleric) ... else if (unit is Knight)` to pick behaviour, that behaviour probably belongs in a virtual member.

?> Several units need a shared `name` field and a shared constructor. What fits?
- An interface, because it can declare instance fields
+ An abstract base class
- Two interfaces
- A `static` class that the units inherit
hint: Which of the two can hold per-object state?
why: Interfaces can't declare instance fields or constructors. An abstract class can hold the shared state and still leave members abstract.

## Explicit implementation

When two interfaces ask for a member with the same name but a different meaning, implement them **explicitly**:

```csharp
var bridge = new Bridge(10);
Console.WriteLine(((IMetric)bridge).Length());    // 10
Console.WriteLine(((IImperial)bridge).Length());  // 32.8

interface IMetric { double Length(); }
interface IImperial { double Length(); }

class Bridge(double metres) : IMetric, IImperial
{
    double IMetric.Length() => metres;
    double IImperial.Length() => Math.Round(metres * 3.28084, 1);
}
```

An explicit member has no access modifier and can only be called through its interface. `bridge.Length()` does not compile.

?> `var bridge = new Bridge(10);` and `Length` is implemented only explicitly. What does `bridge.Length()` do?
- Calls the `IMetric` version
- Calls both versions
+ Fails to compile
- Throws at run time
hint: Through which type can an explicit member be reached?
why: Explicit members are not part of the class's own surface. You have to go through `IMetric` or `IImperial`, so the compiler rejects the direct call.

## Default members, and when to skip the interface

An interface member can have a body. Implementers inherit it unless they provide their own, which lets a published interface grow without breaking them:

```csharp
ILogger log = new ConsoleLog();
log.Warn("low mana");            // WARN low mana

interface ILogger
{
    void Write(string line);
    void Warn(string text) => Write($"WARN {text}");
}

class ConsoleLog : ILogger
{
    public void Write(string line) => Console.WriteLine(line);
}
```

`Warn` belongs to the interface, not the class: with `ConsoleLog log`, the call `log.Warn(...)` does not compile.

Don't create an interface for every class by habit. One implementation, no test double and no second caller means an extra file that only adds a hop. Add the interface when a real second implementation, or a boundary such as a clock or a network, shows up.

?> Why does adding a method with a body to an existing interface not break its implementers?
- The compiler copies the method into each class as a public member
+ Classes that don't implement it use the interface's default body
- Callers can no longer call the interface's other methods
- The method is never callable
hint: What do old classes get when they have no code for the new member?
why: The default implementation serves any class that doesn't supply its own. It is reachable through the interface type, not added to the class's public surface.
