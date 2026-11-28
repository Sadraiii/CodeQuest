## Classes, fields and properties

A **class** groups data and behavior. Expose data through **properties**, and keep the rules that protect it inside the class:

```csharp
var ada = new Hero("Ada");
ada.TakeHit(30);
Console.WriteLine($"{ada.Name}: {ada.Hp}");   // Ada: 70

public class Hero
{
    public Hero(string name) => Name = name;

    public string Name { get; }          // read-only after construction
    public int Hp { get; private set; } = 100;

    public void TakeHit(int damage) => Hp = Math.Max(0, Hp - damage);
}
```

In a file with top-level statements, the statements come first and type declarations follow them.

`private set` means code outside the class can read `Hp` but can't set it directly, so HP can only change through `TakeHit`, which never lets it drop below 0. That's **encapsulation**.

?> With the class above, which line doesn't compile outside the class?
- `var hp = ada.Hp;`
+ `ada.Hp = 500;`
- `ada.TakeHit(10);`
- `Console.WriteLine(ada.Name);`
hint: Look at the access modifier on `Hp`'s setter.
why: The setter is `private`, so only code inside `Hero` can assign `Hp`. Reading it is fine, because the getter is public.

## Primary constructors

Since C# 12, a class can declare a **primary constructor** in its header. The parameters are available everywhere in the class body:

```csharp
public class Shop(string name, int stock)
{
    public string Name => name;

    public bool Sell(int amount)
    {
        if (amount > stock) { return false; }
        stock -= amount;
        return true;
    }
}
```

This removes boilerplate for simple classes. The parameters aren't public properties automatically; expose them with properties when callers need them.

?> In `class Shop(string name, int stock)`, how can outside code read the shop's name?
- `shop.name`
- `shop.Name` works automatically
+ Only through a member the class declares, like `public string Name => name;`
- It can't be read in any way
hint: Does a class's primary constructor create public properties by itself?
why: For a class, primary constructor parameters are only in scope inside the class. To expose one, declare a property or method that returns it.

## Records

A **record** is a type built for data. `record` gives you value-based equality, a readable `ToString()` and non-destructive copies with `with`:

```csharp
var sword = new Item("Sword", 50);
var sale = sword with { Price = 40 };   // a copy with one change

Console.WriteLine(sword);                          // Item { Name = Sword, Price = 50 }
Console.WriteLine(sword == new Item("Sword", 50)); // True: same values
Console.WriteLine(sale.Price);                     // 40

public record Item(string Name, int Price);
```

With positional syntax like this, the properties are `init`-only, so a record is effectively immutable. Use records for DTOs, messages and values; use classes for things with identity and behavior that changes over time.

?> After `var sale = sword with { Price = 40 };`, what is `sword.Price`?
+ `50`
- `40`
- `0`
- It doesn't compile, because records are immutable
hint: `with` is called non-destructive for a reason.
why: `with` creates a new record with the change applied. The original `sword` is untouched, so its price is still 50.
