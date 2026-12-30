## Indbyggede funktioner kalder dine dunder-metoder

`len(x)`, `print(x)` og `if x:` bliver besvaret af metoder med dobbelte understregninger. Definér dem, og dit objekt opfører sig som et indbygget:

```python
class Bag:
    def __init__(self, *items):
        self.items = list(items)

    def __len__(self):
        return len(self.items)

    def __repr__(self):
        return f"Bag({self.items!r})"

print(Bag("kort", "reb"))       # Bag(['kort', 'reb'])
print(len(Bag("kort")))         # 1
print(bool(Bag()))              # False
```

Uden `__bool__` bruger Python `__len__` til at afgøre sandhedsværdien. En klasse uden nogen af dem er altid sand.

?> Hvad udskriver koden?
```python
class Chest:
    def __len__(self):
        return 0

print("fuld" if Chest() else "tom")
```
- `fuld`
+ `tom`
- `0`
- En `TypeError`
look: 2
hint: Der er ingen `__bool__`. Hvad spørger Python så om?
why: Uden `__bool__` bruger Python `__len__`. En længde på 0 tæller som falsk.

## Lighed og hashing hører sammen

`__eq__` bestemmer, hvad `==` betyder. Objekter, der er lig hinanden, skal have samme hash, så hvis du kun definerer `__eq__`, sætter Python `__hash__` til `None`:

```python
class Rune:
    def __init__(self, name):
        self.name = name

    def __eq__(self, other):
        if not isinstance(other, Rune):
            return NotImplemented
        return self.name == other.name

    def __hash__(self):
        return hash(self.name)

print(len({Rune("ild"), Rune("ild")}))   # 1
```

Returnér `NotImplemented` for typer, du ikke kender, så Python kan spørge det andet objekt. Lav kun hash ud fra værdier, der aldrig ændrer sig: et objekt, der ændrer sig, mens det ligger i et set, bliver væk.

?> Fjern `__hash__` fra `Rune`. Hvad gør `{Rune("ild")}` så?
- Laver et set med én rune
- Laver et tomt set
+ Udløser en `TypeError`
- Sammenligner runer på identitet igen
hint: Hvad gør Python ved `__hash__`, når en klasse kun definerer `__eq__`?
why: `__hash__` bliver til `None`, så instanserne ikke er hashable og ikke kan komme i et set.

## At opføre sig som en samling

`__iter__` får `for` til at virke, og tit er det den eneste metode, du har brug for. Så virker `in` også, og det gør alt, der tager imod en iterable:

```python
class Party:
    def __init__(self, names):
        self.names = names

    def __iter__(self):
        yield from self.names

party = Party(["Ada", "Linus"])
print("Ada" in party)     # True
print(sorted(party))      # ['Ada', 'Linus']
print(max(party))         # Linus
```

Tilføj `__contains__`, når du kan svare hurtigere end ved at lede det hele igennem, og `__getitem__` til `party[0]`. Du behøver ikke implementere det, ingen kommer til at bruge.

?> `Party` definerer kun `__init__` og `__iter__`. Hvad gør `len(party)`?
- Returnerer `2`
- Returnerer `0`
- Looper og tæller elementerne
+ Udløser en `TypeError`
hint: Er `len` en del af iteration?
why: `len()` kræver `__len__`. En iterable kan være uendelig eller kun kunne bruges én gang, så Python tæller den ikke for dig.

## Operatorer, og hvor Python leder

`a + b` kalder `type(a).__add__(a, b)`. Operatorer slår metoden op på **klassen**, ikke på instansen:

```python
class Coin:
    def __init__(self, value):
        self.value = value

    def __add__(self, other):
        if not isinstance(other, Coin):
            return NotImplemented
        return Coin(self.value + other.value)

purse = [Coin(2), Coin(5)]
print(sum(purse, Coin(0)).value)   # 7
```

`sum()` starter fra `0`, medmindre du giver den en startværdi. Overload kun en operator, når betydningen er indlysende. En metode med et klart navn er bedre end en smart `>>`.

?> Hvad gør `sum(purse)` med klassen ovenfor?
- Returnerer `7`
+ Udløser en `TypeError`
- Returnerer en `Coin` med værdien 7
- Returnerer `0`
hint: Den første addition er `0 + Coin(2)`.
why: `int` kan ikke lægge en `Coin` til, og `Coin` har ingen `__radd__`, så additionen fejler.

## Protocols: typer ud fra formen

"Har de rigtige metoder" kaldes **duck typing**. `typing.Protocol` lader en type checker kontrollere det, helt uden nedarvning:

```python
from typing import Protocol, runtime_checkable

@runtime_checkable
class Speaker(Protocol):
    def speak(self) -> str: ...

class Parrot:                     # arver ikke fra Speaker
    def speak(self) -> str:
        return "Hej"

def announce(who: Speaker) -> None:
    print(who.speak())

announce(Parrot())                      # Hej
print(isinstance(Parrot(), Speaker))    # True
```

`isinstance` kræver `@runtime_checkable` og tjekker kun, at metoderne **findes**, ikke deres parametre eller returtyper. Brug en abstrakt basisklasse i stedet, når du vil dele kode eller kræve, at man arver udtrykkeligt.

?> En klasse har `def speak(self, volume): return 42`. Hvad giver `isinstance(obj, Speaker)`?
+ `True`
- `False`
- En `TypeError`
- `None`
hint: Hvad kigger tjekket under kørslen egentlig på?
why: Kun tilstedeværelsen af `speak` bliver tjekket. En type checker ville afvise signaturen, men det gør `isinstance` ikke.
