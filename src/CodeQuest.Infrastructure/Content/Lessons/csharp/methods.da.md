## Erklær og kald metoder

En **metode** er en navngiven kodeblok med typede parametre og en returtype. I et program med top-level statements kan du erklære **lokale funktioner** lige ved siden af den kode, der bruger dem. I en klasse hedder de metoder:

```csharp
int Damage(int strength, int weaponBonus)
{
    return strength * 2 + weaponBonus;
}

Console.WriteLine(Damage(5, 3));   // 13
```

Returtypen står først (`int`). En metode, der ikke returnerer noget, bruger `void`. Compileren tjekker hvert eneste kald: hvis du sender en `string`, hvor der forventes en `int`, får du en kompileringsfejl og ikke en overraskelse under kørslen.

?> Hvilken erklæring passer til en metode, der tager et navn og ikke returnerer noget?
- `string Greet(void name)`
- `Greet(string name): void`
+ `void Greet(string name)`
- `void Greet(name: string)`
hint: I C# står returtypen før metodens navn, og hver parameter skrives som `Type navn`.
why: `void` fortæller, at metoden ikke returnerer noget, og `string name` erklærer en parameter, der hedder `name` og har typen `string`.

## Valgfrie og navngivne argumenter

Parametre kan have **standardværdier**, og du kan angive argumenter **ved navn**, når du kalder metoden:

```csharp
string Attack(string target, int damage = 10, bool critical = false)
{
    var total = critical ? damage * 2 : damage;
    return $"{target} tager {total} i skade";
}

Console.WriteLine(Attack("Slimen"));                 // Slimen tager 10 i skade
Console.WriteLine(Attack("Dragen", critical: true)); // Dragen tager 20 i skade
```

Valgfrie parametre skal stå efter de påkrævede. Navngivne argumenter som `critical: true` gør kald med flag meget lettere at læse.

?> Hvad returnerer `Attack("Ulven", 3, true)`?
- `"Ulven tager 3 i skade"`
+ `"Ulven tager 6 i skade"`
- `"Ulven tager 20 i skade"`
- Det kan ikke kompileres
hint: Argumenter uden navn udfylder parametrene i rækkefølge.
why: `3` går til `damage` og `true` til `critical`, så den samlede skade er `3 * 2 = 6`.

## Overloads og expression-bodied members

To metoder kan have samme navn, hvis deres **parameterlister** er forskellige. Det kaldes **overloading**. Compileren vælger det bedste match ud fra argumenternes typer:

```csharp
Console.WriteLine(Format.Gold(1500));    // 1,500 guld
Console.WriteLine(Format.Gold(2.5m));    // 2.50 guld

// I et program med top-level statements står typeerklæringer efter resten af koden.
static class Format
{
    public static string Gold(int amount) => $"{amount:N0} guld";
    public static string Gold(decimal amount) => $"{amount:N2} guld";
}
```

`=>` definerer et **expression-bodied member**: en metode, hvis krop er ét enkelt udtryk. Det er en kort måde at skrive `{ return ...; }` på. (De præcise skilletegn i outputtet afhænger af den aktuelle kultur. Med dansk kultur får du `1.500 guld` og `2,50 guld`.)

?> Hvilke to metoder kan IKKE findes i den samme klasse?
- `int Heal(int hp)` og `int Heal(int hp, int bonus)`
- `int Heal(int hp)` og `int Heal(double hp)`
+ `int Heal(int hp)` og `double Heal(int hp)`
- `void Heal()` og `void Heal(string potion)`
hint: Hvad bruger compileren til at skelne overloads fra hinanden?
why: Overloads skal have forskellige parametre. Det er ikke nok at ændre returtypen, så de to `Heal(int hp)`-metoder kolliderer.
