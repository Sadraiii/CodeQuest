## Built-ins call your dunder methods

`len(x)`, `print(x)` and `if x:` are answered by methods with double underscores. Define them and your object behaves like a built-in:

```python
class Bag:
    def __init__(self, *items):
        self.items = list(items)

    def __len__(self):
        return len(self.items)

    def __repr__(self):
        return f"Bag({self.items!r})"

print(Bag("map", "rope"))       # Bag(['map', 'rope'])
print(len(Bag("map")))          # 1
print(bool(Bag()))              # False
```

With no `__bool__`, truth falls back to `__len__`. A class with neither is always true.

?> What does this print?
```python
class Chest:
    def __len__(self):
        return 0

print("full" if Chest() else "empty")
```
- `full`
+ `empty`
- `0`
- A `TypeError`
look: 2
hint: There is no `__bool__`. What does Python ask next?
why: Without `__bool__`, Python uses `__len__`. A length of 0 counts as false.

## Equality and hashing go together

`__eq__` decides what `==` means. Objects that compare equal must have the same hash, so when you define `__eq__` alone, Python sets `__hash__` to `None`:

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

print(len({Rune("fire"), Rune("fire")}))   # 1
```

Return `NotImplemented` for types you don't know, so Python can ask the other object. Hash only values that never change: an object that changes while in a set gets lost.

?> Remove `__hash__` from `Rune`. What does `{Rune("fire")}` do?
- Makes a set with one rune
- Makes an empty set
+ Raises a `TypeError`
- Compares runes by identity again
hint: What does Python do to `__hash__` when a class defines only `__eq__`?
why: `__hash__` becomes `None`, so instances are unhashable and can't go into a set.

## Behaving like a collection

`__iter__` makes `for` work, and often it is the only method you need. `in` then works too, and so does everything that takes an iterable:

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

Add `__contains__` when you can answer faster than a scan, and `__getitem__` for `party[0]`. There is no need to implement what callers won't use.

?> `Party` defines only `__init__` and `__iter__`. What does `len(party)` do?
- Returns `2`
- Returns `0`
- Loops and counts the items
+ Raises a `TypeError`
hint: Is `len` part of iteration?
why: `len()` needs `__len__`. An iterable may be endless or usable only once, so Python doesn't count it for you.

## Operators, and where Python looks

`a + b` calls `type(a).__add__(a, b)`. Operators look the method up on the **class**, not on the instance:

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

`sum()` starts from `0` unless you give it a start value. Overload an operator only when its meaning is obvious. A method with a clear name beats a clever `>>`.

?> What does `sum(purse)` do with the class above?
- Returns `7`
+ Raises a `TypeError`
- Returns a `Coin` worth 7
- Returns `0`
hint: The first addition is `0 + Coin(2)`.
why: `int` can't add a `Coin`, and `Coin` has no `__radd__`, so the addition fails.

## Protocols: typing by shape

"Has the right methods" is called **duck typing**. `typing.Protocol` lets a type checker verify it, with no inheritance:

```python
from typing import Protocol, runtime_checkable

@runtime_checkable
class Speaker(Protocol):
    def speak(self) -> str: ...

class Parrot:                     # does not inherit from Speaker
    def speak(self) -> str:
        return "Hello"

def announce(who: Speaker) -> None:
    print(who.speak())

announce(Parrot())                      # Hello
print(isinstance(Parrot(), Speaker))    # True
```

`isinstance` needs `@runtime_checkable` and only checks that the methods **exist**, not their parameters or return types. Use an abstract base class instead when you want to share code or require explicit subclassing.

?> A class has `def speak(self, volume): return 42`. What does `isinstance(obj, Speaker)` give?
+ `True`
- `False`
- A `TypeError`
- `None`
hint: What does the runtime check actually look at?
why: Only the presence of `speak` is checked. A type checker would reject the signature, but `isinstance` does not.
