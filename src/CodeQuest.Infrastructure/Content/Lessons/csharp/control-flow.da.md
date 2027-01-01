## if og else

`if` kører en blok, når en `bool`-betingelse er `true`. Betingelsen skal faktisk være en `bool`, så C# opfatter ikke `0` eller `""` som falsk, sådan som nogle andre sprog gør:

```csharp
var health = 30;

if (health <= 0)
{
    Console.WriteLine("Besejret");
}
else if (health < 50)
{
    Console.WriteLine("Såret");
}
else
{
    Console.WriteLine("I topform");
}
```

Kombinér betingelser med `&&` (og), `||` (eller) og `!` (ikke). `&&` og `||` **kortslutter** (short-circuit): højresiden bliver ikke evalueret, hvis venstresiden allerede afgør resultatet.

?> Hvad gør `if (gold) { ... }`, når `var gold = 0;`?
- Springer blokken over, fordi 0 er falsk
- Kører blokken
+ Det kan ikke kompileres, fordi `gold` ikke er en `bool`
- Kaster en exception under kørslen
hint: Hvor streng er C# med, hvad der må stå i `if (...)`?
why: C# kræver en betingelse af typen `bool` og konverterer ikke en `int`. Skriv `if (gold > 0)` i stedet.

## switch-udtryk

Et **switch-udtryk** (*switch expression*) vælger en værdi ud fra patterns (mønstre). Grenene bliver tjekket oppefra og ned, og `_` matcher alt:

```csharp
var rank = level switch
{
    >= 50 => "Stormester",
    >= 20 => "Ekspert",
    >= 5  => "Kyndig",
    _     => "Nybegynder",
};
```

`>= 50` er et **relationelt pattern**. Du kan kombinere patterns med `and`, `or` og `not`: `>= 1 and <= 4 => "Begynder"`. Hvis ingen gren matcher under kørslen, bliver der kastet en exception, så slut af med `_`, medmindre du har dækket alle tilfælde.

?> Sæt grenene i den rækkefølge, der giver hvert niveau den rigtige rang.
```order
var rank = level switch
{
    >= 50 => "Stormester",
    >= 20 => "Ekspert",
    >= 5 => "Kyndig",
    _ => "Nybegynder",
};
```
hint: Grenene prøves oppefra, og det første match vinder. Hvilken test skal stå før hvilken?
why: Den højeste grænse står først, ellers ville `>= 5` fange niveau 50. `_` matcher alt, så den står sidst.

## Pattern matching

Patterns virker også sammen med `is`, så du kan teste en værdis type eller form og trække data ud af den på samme tid:

```csharp
object loot = 42;

if (loot is int amount and > 0)
{
    Console.WriteLine($"Fandt {amount} guld");
}

var label = loot switch
{
    string name => $"Genstand: {name}",
    int n => $"{n} guld",
    null => "Ingenting",
    _ => "Noget mærkeligt",
};
```

`loot is int amount` tjekker typen **og** erklærer `amount` som en `int`, når tjekket lykkes. `is null` og `is not null` er de tydeligste måder at teste for `null` på.

?> Hvad indeholder `label`, når `loot` er `"Sværd"`?
+ `"Genstand: Sværd"`
- `"Sværd guld"`
- `"Noget mærkeligt"`
- `"Ingenting"`
hint: Hvilken gren har en type, der matcher en `string`?
why: Den første gren er et type pattern for `string`. Den matcher og sætter `name` til `"Sværd"`.
