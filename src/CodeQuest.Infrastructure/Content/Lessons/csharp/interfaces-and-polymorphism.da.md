## Ét kald, flere opførsler

Et **interface** er en kontrakt: en liste over medlemmer, som en type lover at have. **Polymorfi** betyder, at kode skrevet mod kontrakten kører den implementering, den får udleveret:

```csharp
IAttack[] attacks = [new Sword(), new Fireball()];
foreach (IAttack attack in attacks)
{
    Console.WriteLine(attack.Damage(10));   // 15, derefter 30
}

interface IAttack { int Damage(int power); }

class Sword : IAttack { public int Damage(int power) => power + 5; }
class Fireball : IAttack { public int Damage(int power) => power * 3; }
```

Variablens type bestemmer, hvilke medlemmer du må kalde. Objektets type på kørselstidspunktet bestemmer, hvilken kode der kører. Loopet har aldrig brug for en `switch` over våbentyper, så et nyt våben er en ny klasse og ingen ændring i loopet.

?> En metode tager `IAttack attack` og får en `Fireball`. Hvilken `Damage` kører?
- Ingen, for et interface har ingen kode
+ Den i `Fireball`
- Den i den første klasse, der implementerer `IAttack`
- Det afhænger af rækkefølgen på `using`-direktiverne
hint: Hvilken slags objekt står der faktisk, når programmet kører?
why: Kaldet afgøres af objektets type på kørselstidspunktet. Parameterens type begrænser kun, hvilke medlemmer metoden kan se.

## `override` erstatter, `new` skjuler kun

Nedarvning mellem klasser virker på samme måde for `virtual` medlemmer, så længe den afledte klasse skriver `override`:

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

`new` erklærer et helt andet medlem med samme navn. Gennem en `Troll`-variabel får du `Stands firm`, men gennem en `Enemy`-variabel får du stadig `Runs away`. Den typiske fejl er at gribe til `new` for at få compilerens advarsel om et skjult medlem til at tie, når meningen var at ændre opførslen.

?> Hvad udskriver det her?
```csharp
A item = new B();
Console.WriteLine(item.Name());

class A { public string Name() => "A"; }
class B : A { public new string Name() => "B"; }
```
+ `A`
- `B`
- `AB`
- Det kan ikke kompileres
look: 1
hint: Er `Name` virtual? Se på variablens type.
why: Et medlem, der ikke er virtual, vælges ud fra variablens type ved kompilering, `A`. `new` skjuler medlemmet for `B`-variabler, men overskriver det ikke.

## Interface eller abstrakt klasse

Brug en **abstrakt klasse**, når beslægtede typer deler tilstand, constructors eller protected hjælpemetoder. Brug et **interface**, når typer uden slægtskab skal kunne det samme, eller når én type skal kunne flere ting. En klasse har højst én basisklasse, men så mange interfaces, den vil:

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

`Bill()` skrives én gang og kalder den `Upkeep()`, som underklassen leverer. Kode, der kun interesserer sig for healing, kan spørge med et typemønster, `if (unit is IHealer healer)`, og se bort fra hierarkiet.

Hvis du sidder og skriver `if (unit is Cleric) ... else if (unit is Knight)` for at vælge opførsel, hører opførslen sandsynligvis hjemme i et virtual medlem.

?> Flere enheder skal dele et `name`-felt og en constructor. Hvad passer?
- Et interface, fordi det kan erklære instansfelter
+ En abstrakt basisklasse
- To interfaces
- En `static` klasse, som enhederne arver fra
hint: Hvilken af de to kan holde tilstand pr. objekt?
why: Interfaces kan ikke erklære instansfelter eller constructors. En abstrakt klasse kan holde den fælles tilstand og stadig lade medlemmer være abstrakte.

## Eksplicit implementering

Når to interfaces beder om et medlem med samme navn, men med forskellig betydning, kan du implementere dem **eksplicit**:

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

Et eksplicit medlem har ingen access modifier og kan kun kaldes gennem sit interface. `bridge.Length()` kan ikke kompileres.

?> `var bridge = new Bridge(10);`, og `Length` er kun implementeret eksplicit. Hvad gør `bridge.Length()`?
- Kalder `IMetric`-versionen
- Kalder begge versioner
+ Kan ikke kompileres
- Kaster en exception, når programmet kører
hint: Gennem hvilken type kan man nå et eksplicit medlem?
why: Eksplicitte medlemmer er ikke en del af klassens egen overflade. Du skal gennem `IMetric` eller `IImperial`, så compileren afviser det direkte kald.

## Standardmedlemmer, og hvornår du skal droppe interfacet

Et medlem i et interface kan have en krop. Klasser, der implementerer det, arver den, medmindre de skriver deres egen, så et udgivet interface kan vokse uden at ødelægge dem:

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

`Warn` hører til interfacet, ikke til klassen: med `ConsoleLog log` kan kaldet `log.Warn(...)` ikke kompileres.

Lav ikke et interface til hver klasse af vane. Én implementering, ingen test double og ingen anden bruger giver bare en ekstra fil og et ekstra spring. Tilføj interfacet, når der dukker en rigtig implementering nummer to op, eller en grænse som et ur eller et netværk.

?> Hvorfor ødelægger det ikke de klasser, der implementerer et interface, når du tilføjer en metode med krop?
- Compileren kopierer metoden ind i hver klasse som et public medlem
+ Klasser, der ikke implementerer den, bruger interfacets standardkrop
- Kalderne kan ikke længere bruge interfacets andre metoder
- Metoden kan aldrig kaldes
hint: Hvad får gamle klasser, når de ikke har kode til det nye medlem?
why: Standardimplementeringen dækker alle klasser, der ikke leverer deres egen. Den nås gennem interfacetypen og bliver ikke en del af klassens public overflade.
