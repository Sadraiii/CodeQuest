## Definér en klasse

En **klasse** er en skabelon, der samler data (attributter) og adfærd (metoder). Hvert objekt, du opretter ud fra den, er en **instans**:

```python
class Hero:
    def __init__(self, name, hp=100):
        self.name = name
        self.hp = hp

    def take_hit(self, damage):
        self.hp = max(0, self.hp - damage)
        return self.hp

ada = Hero("Ada")
ada.take_hit(30)
print(ada.name, ada.hp)   # Ada 70
```

`__init__` kører, når du opretter en instans, og sætter dens attributter. Metoderne her får instansen som deres første parameter, som man normalt kalder `self`. Du sender den ikke selv med: `ada.take_hit(30)` sender `ada` med som `self`.

?> Hvad udskriver koden?
```python
a = Hero("Ada")
b = Hero("Linus")
a.take_hit(50)
print(b.hp)
```
- `50`
+ `100`
- `0`
- En fejl
look: 2
hint: Ændrer det `b`, at `a` bliver ramt?
why: Hver instans har sine egne attributter. Kun `a.hp` faldt til 50. `b.hp` er stadig standardværdien, 100.

## Læsbare objekter og nedarvning

Definér `__repr__` for at bestemme, hvordan et objekt ser ud, når det bliver udskrevet. En klasse kan **arve** fra en anden, så den genbruger dens kode og kan tilføje eller ændre adfærd:

```python
class Hero:
    def __init__(self, name):
        self.name = name

    def attack(self):
        return 10

    def __repr__(self):
        return f"Hero({self.name!r})"

class Mage(Hero):
    def attack(self):
        return super().attack() + 15   # byg videre på superklassens version

print(Mage("Ada"))         # Hero('Ada')
print(Mage("Ada").attack()) # 25
```

`super()` giver dig adgang til superklassens metoder. Hold klasser små og fokuserede, og lad være med at oprette en klasse, når en funktion eller en dictionary er nok.

?> Hvad returnerer `Mage("Ada").attack()`, hvis `Mage.attack` bliver fjernet?
- `25`
+ `10`
- `15`
- En fejl: `Mage` har ingen `attack`
hint: Hvor leder Python efter en metode, som klassen ikke selv definerer?
why: `Mage` arver fra `Hero`, så uden sin egen `attack` bruger den `Hero.attack`, der returnerer 10.

## Dataclasses

Når en klasse mest indeholder data, kan `@dataclass` skrive `__init__`, `__repr__` og `__eq__` for dig ud fra felterne og deres typeannotationer:

```python
from dataclasses import dataclass, field

@dataclass
class Item:
    name: str
    price: int
    tags: list[str] = field(default_factory=list)

sword = Item("Sværd", 50)
print(sword)                          # Item(name='Sværd', price=50, tags=[])
print(sword == Item("Sværd", 50))     # True: sammenligner felt for felt
```

Brug `field(default_factory=list)` til standardværdier, der er mutable, så hver instans får sin egen liste. Tilføj `frozen=True` (`@dataclass(frozen=True)`), hvis felterne ikke skal kunne ændres bagefter.

?> Hvad ville `Item("Sværd", 50) == Item("Sværd", 50)` være uden `@dataclass` (en almindelig klasse med samme `__init__`)?
- `True`
+ `False`
- En fejl
- `None`
hint: Hvordan sammenligner `==` som udgangspunkt to objekter af en almindelig klasse?
why: En almindelig klasse sammenligner på identitet, og her er der to forskellige objekter, så resultatet er `False`. `@dataclass` genererer en `__eq__`, der sammenligner felterne.
