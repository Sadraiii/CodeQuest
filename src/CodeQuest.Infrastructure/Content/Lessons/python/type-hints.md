## Hints are not checks

A type hint says what you intend. Python stores it and does **not** enforce it:

```python
def double(n: int) -> int:
    return n * 2

print(double("ha"))   # haha
```

The value of hints comes from tools. A type checker such as mypy or pyright reads them without running your program and reports the wrong call. Editors use them for completion. Data from users, files and the network still needs real validation at runtime.

?> What happens when you run `double("ha")` above with plain `python`?
- A `TypeError` before the function runs
- A warning, then `None`
+ It runs and returns `"haha"`
- A `SyntaxError`
hint: Does the interpreter look at the annotation when you call?
why: Annotations are not enforced at runtime. Multiplying a string by 2 is valid Python, so it simply repeats the string.

## None must be spelled out

`int | None` means "an int, or nothing". A checker then makes you handle `None` before using the value:

```python
def find_level(name: str, levels: dict[str, int]) -> int | None:
    return levels.get(name)

level = find_level("Ada", {"Ada": 0})
if level is None:
    print("unknown hero")
else:
    print("level", level + 1)   # level 1
```

The common mistake is `if not level:`. It also catches `0`, `""` and empty lists, which are real values. Use `is None` when you mean "missing".

?> What does this print?
```python
score: int | None = 0
if score:
    print("scored", score)
else:
    print("no score")
```
- `scored 0`
+ `no score`
- `None`
- A `TypeError`
look: 2
hint: Is `0` truthy?
why: `0` is falsy, so the `else` branch runs even though a score exists. `if score is not None:` would print `scored 0`.

## Ask for little, promise much

Annotate parameters with the loosest type that works, and returns with the exact one:

```python
from collections.abc import Iterable

def total_weight(weights: Iterable[float]) -> float:
    return sum(weights)

print(total_weight([1.5, 2.0]))   # 3.5
print(total_weight((4, 1)))       # 5
```

`Iterable[float]` accepts lists, tuples, sets and generators. `list[float]` would reject most of them. A checker also accepts an `int` where a `float` is expected.

`Any` switches checking off for a value. `object` also accepts anything, but only lets you do what every object can do until you narrow it with `isinstance`.

?> A function takes "some value of unknown type" and you want the checker to make you verify it first. Which hint?
- `Any`
- `None`
- `type`
+ `object`
hint: One of these silences the checker completely.
why: With `object` the checker rejects type-specific operations until you narrow the value. `Any` allows everything, so mistakes slip through.

## Generics keep the connection

`object` loses information: put a `str` in and the checker no longer knows you got a `str` back. A **type parameter** links input and output. This syntax needs Python 3.12 or newer:

```python
from collections.abc import Sequence

def first[T](items: Sequence[T]) -> T:
    return items[0]

type Position = tuple[int, int]     # a type alias

print(first(["axe", "bow"]))        # the checker knows: str
print(first([(0, 1)]))              # the checker knows: tuple[int, int]
```

Older code writes `T = TypeVar("T")` instead. It means the same. Don't add a type parameter that appears only once in the signature: it links nothing.

?> What does `def first[T](items: Sequence[T]) -> T` tell a type checker?
+ The result has the same type as the items
- The result may be any type, unrelated to the items
- Only lists of strings are allowed
- The argument is converted to `T` when the function runs
hint: The same letter appears twice.
why: `T` stands for one type per call, so a `list[str]` gives back a `str`. Nothing is converted at runtime.

## Shapes for data, and annotation timing

For dictionaries with fixed keys, such as parsed JSON, `TypedDict` names the shape. At runtime it is an ordinary `dict`:

```python
from typing import TypedDict

class Hero(TypedDict):
    name: str
    hp: int

ada: Hero = {"name": "Ada", "hp": "full"}   # a checker complains
print(type(ada).__name__)                   # dict
```

If you control the data, a `@dataclass` is usually nicer. Since Python 3.14, annotations are evaluated only when something reads them, so a class can name itself without quotes.

Don't force hints onto a ten-line throwaway script. They pay off in code that others call.

?> What does the last line of the example print?
- `Hero`
- `TypedDict`
+ `dict`
- It raises an error first
hint: `TypedDict` exists for the type checker.
why: The annotation creates no new runtime type and checks nothing. `ada` is a plain `dict`, wrong value and all.
