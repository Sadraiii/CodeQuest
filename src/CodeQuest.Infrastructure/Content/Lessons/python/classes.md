## Defining a class

A **class** is a blueprint that bundles data (attributes) and behavior (methods). Each object you create from it is an **instance**:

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

`__init__` runs when you create an instance and sets up its attributes. Every method receives the instance as its first parameter, called `self` by convention. You don't pass it yourself: `ada.take_hit(30)` passes `ada` as `self`.

?> What does this print?
```python
a = Hero("Ada")
b = Hero("Linus")
a.take_hit(50)
print(b.hp)
```
- `50`
+ `100`
- `0`
- An error
look: 2
hint: Does hitting `a` change `b`?
why: Each instance has its own attributes. Only `a.hp` dropped to 50. `b.hp` is still the default, 100.

## Readable objects and inheritance

Define `__repr__` to control how an object looks when printed. A class can **inherit** from another, reusing its code and adding or changing behavior:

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
        return super().attack() + 15   # build on the parent's version

print(Mage("Ada"))         # Hero('Ada')
print(Mage("Ada").attack()) # 25
```

`super()` calls the parent class's method. Prefer small, focused classes, and don't create a class when a function or a dictionary would do.

?> What does `Mage("Ada").attack()` return if `Mage.attack` is removed?
- `25`
+ `10`
- `15`
- An error: `Mage` has no `attack`
hint: Where does Python look for a method that the class doesn't define?
why: `Mage` inherits from `Hero`, so without its own `attack` it uses `Hero.attack`, which returns 10.

## Dataclasses

When a class mainly holds data, `@dataclass` writes `__init__`, `__repr__` and `__eq__` for you, from the type-annotated fields:

```python
from dataclasses import dataclass, field

@dataclass
class Item:
    name: str
    price: int
    tags: list[str] = field(default_factory=list)

sword = Item("Sword", 50)
print(sword)                          # Item(name='Sword', price=50, tags=[])
print(sword == Item("Sword", 50))     # True: compares field by field
```

Use `field(default_factory=list)` for mutable defaults, so each instance gets its own list. Add `frozen=True` (`@dataclass(frozen=True)`) to make instances read-only.

?> Without `@dataclass` (a plain class with the same `__init__`), what would `Item("Sword", 50) == Item("Sword", 50)` be?
- `True`
+ `False`
- An error
- `None`
hint: By default, how does `==` compare two objects of a plain class?
why: A plain class inherits identity comparison, and these are two different objects, so the result is `False`. `@dataclass` generates an `__eq__` that compares fields.
