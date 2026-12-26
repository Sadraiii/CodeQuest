## Klasser, felter og properties

En **klasse** samler data og adfærd. Giv adgang til data gennem **properties**, og hold de regler, der beskytter dem, inde i klassen:

```csharp
var ada = new Hero("Ada");
ada.TakeHit(30);
Console.WriteLine($"{ada.Name}: {ada.Hp}");   // Ada: 70

public class Hero
{
    public Hero(string name) => Name = name;

    public string Name { get; }          // kan kun læses, når objektet er oprettet
    public int Hp { get; private set; } = 100;

    public void TakeHit(int damage) => Hp = Math.Max(0, Hp - damage);
}
```

I en fil med top-level statements står de først, og typeerklæringerne kommer bagefter.

`private set` betyder, at kode uden for klassen kan læse `Hp`, men ikke sætte den direkte. HP kan altså kun ændres gennem `TakeHit`, som aldrig lader den komme under 0. Det kaldes **indkapsling** (encapsulation).

?> Hvilken linje kan ikke kompileres uden for klassen ovenfor?
- `var hp = ada.Hp;`
+ `ada.Hp = 500;`
- `ada.TakeHit(10);`
- `Console.WriteLine(ada.Name);`
hint: Se på access modifieren på setteren til `Hp`.
why: Setteren er `private`, så kun kode inde i `Hero` kan ændre `Hp`. Det er fint at læse den, for getteren er public.

## Primary constructors

Siden C# 12 har en klasse kunnet erklære en **primary constructor** direkte i sin første linje. Parametrene kan bruges overalt i klassen:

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

Det sparer dig for en masse standardkode i simple klasser. Parametrene bliver ikke automatisk til offentlige properties, så lav selv properties til dem, når andre har brug for dem.

?> Hvordan kan kode udenfor læse butikkens navn i `class Shop(string name, int stock)`?
- `shop.name`
- `shop.Name` virker automatisk
+ Kun gennem et medlem, som klassen selv erklærer, for eksempel `public string Name => name;`
- Det kan slet ikke læses
hint: Laver en klasses primary constructor selv offentlige properties?
why: I en klasse kan parametrene til en primary constructor kun bruges inde i klassen. Vil du give adgang til en af dem, skal du erklære en property eller metode, der returnerer den.

## Records

En **record** er en type, der er lavet til data. `record` giver dig sammenligning på værdier, en læsbar `ToString()` og kopier med ændringer via `with`, uden at originalen bliver rørt:

```csharp
var sword = new Item("Sword", 50);
var sale = sword with { Price = 40 };   // en kopi med én ændring

Console.WriteLine(sword);                          // Item { Name = Sword, Price = 50 }
Console.WriteLine(sword == new Item("Sword", 50)); // True: samme værdier
Console.WriteLine(sale.Price);                     // 40

public record Item(string Name, int Price);
```

Med denne korte syntaks kan properties kun sættes, når objektet bliver oprettet (`init`), så en record er i praksis immutable. Brug records til DTO'er, beskeder og værdier, og brug klasser til ting med identitet og adfærd, der ændrer sig over tid.

?> Hvad er `sword.Price` efter `var sale = sword with { Price = 40 };`?
+ `50`
- `40`
- `0`
- Det kan ikke kompileres, fordi records er immutable
hint: Hvad sker der med originalen, når `with` laver en kopi?
why: `with` opretter en ny record med ændringen. Den oprindelige `sword` er uændret, så prisen er stadig 50.
