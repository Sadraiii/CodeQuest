## Type hints er ikke tjek

Et type hint siger, hvad du har tænkt dig. Python gemmer det og håndhæver det **ikke**:

```python
def double(n: int) -> int:
    return n * 2

print(double("ha"))   # haha
```

Værdien af hints kommer fra værktøjer. En type checker som mypy eller pyright læser dem uden at køre dit program og melder det forkerte kald. Editorer bruger dem til kodeforslag. Data fra brugere, filer og netværket skal stadig valideres rigtigt, mens programmet kører.

?> Hvad sker der, når du kører `double("ha")` ovenfor med almindelig `python`?
- En `TypeError`, før funktionen kører
- En advarsel og derefter `None`
+ Den kører og returnerer `"haha"`
- En `SyntaxError`
hint: Kigger fortolkeren på annotationen, når du kalder?
why: Annotationer bliver ikke håndhævet, mens koden kører. At gange en streng med 2 er gyldig Python, så strengen bliver bare gentaget.

## None skal skrives ud

`int | None` betyder "en int eller ingenting". En checker tvinger dig så til at håndtere `None`, før du bruger værdien:

```python
def find_level(name: str, levels: dict[str, int]) -> int | None:
    return levels.get(name)

level = find_level("Ada", {"Ada": 0})
if level is None:
    print("ukendt helt")
else:
    print("level", level + 1)   # level 1
```

Den typiske fejl er `if not level:`. Den fanger også `0`, `""` og tomme lister, som er rigtige værdier. Brug `is None`, når du mener "mangler".

?> Hvad udskriver koden?
```python
score: int | None = 0
if score:
    print("scorede", score)
else:
    print("ingen score")
```
- `scorede 0`
+ `ingen score`
- `None`
- En `TypeError`
look: 2
hint: Er `0` truthy?
why: `0` er falsy, så `else`-grenen kører, selv om der er en score. `if score is not None:` ville udskrive `scorede 0`.

## Kræv lidt, lov meget

Annotér parametre med den løseste type, der virker, og returværdier med den præcise:

```python
from collections.abc import Iterable

def total_weight(weights: Iterable[float]) -> float:
    return sum(weights)

print(total_weight([1.5, 2.0]))   # 3.5
print(total_weight((4, 1)))       # 5
```

`Iterable[float]` tager imod lister, tupler, sets og generatorer. `list[float]` ville afvise de fleste af dem. En checker accepterer også en `int`, hvor der forventes en `float`.

`Any` slår tjekket fra for en værdi. `object` tager også imod alt, men lader dig kun gøre det, alle objekter kan, indtil du har indsnævret typen med `isinstance`.

?> En funktion får "en værdi af ukendt type", og du vil have checkeren til at tvinge dig til at tjekke den først. Hvilket hint?
- `Any`
- `None`
- `type`
+ `object`
hint: Et af dem får checkeren til at tie helt stille.
why: Med `object` afviser checkeren typespecifikke operationer, indtil du har indsnævret værdien. `Any` tillader alt, så fejl slipper igennem.

## Generics bevarer sammenhængen

`object` mister information: put en `str` ind, og checkeren ved ikke længere, at du får en `str` tilbage. En **typeparameter** kobler input og output sammen. Denne syntaks kræver Python 3.12 eller nyere:

```python
from collections.abc import Sequence

def first[T](items: Sequence[T]) -> T:
    return items[0]

type Position = tuple[int, int]     # et typealias

print(first(["axe", "bow"]))        # checkeren ved: str
print(first([(0, 1)]))              # checkeren ved: tuple[int, int]
```

Ældre kode skriver `T = TypeVar("T")` i stedet. Det betyder det samme. Tilføj ikke en typeparameter, der kun står ét sted i signaturen: den kobler ingenting.

?> Hvad fortæller `def first[T](items: Sequence[T]) -> T` en type checker?
+ Resultatet har samme type som elementerne
- Resultatet kan have en hvilken som helst type uden sammenhæng med elementerne
- Kun lister af strenge er tilladt
- Argumentet bliver konverteret til `T`, når funktionen kører
hint: Det samme bogstav står to steder.
why: `T` står for én type pr. kald, så en `list[str]` giver en `str` tilbage. Intet bliver konverteret, mens koden kører.

## Formen på data, og hvornår annotationer læses

Til dictionaries med faste nøgler, for eksempel fortolket JSON, giver `TypedDict` formen et navn. Når koden kører, er det en helt almindelig `dict`:

```python
from typing import TypedDict

class Hero(TypedDict):
    name: str
    hp: int

ada: Hero = {"name": "Ada", "hp": "fuld"}   # en checker brokker sig
print(type(ada).__name__)                   # dict
```

Hvis du selv styrer data, er en `@dataclass` som regel pænere. Siden Python 3.14 bliver annotationer først evalueret, når noget læser dem, så en klasse kan nævne sig selv uden anførselstegn.

Tving ikke hints ind i et engangsscript på ti linjer. De betaler sig i kode, som andre kalder.

?> Hvad udskriver den sidste linje i eksemplet?
- `Hero`
- `TypedDict`
+ `dict`
- Der kommer en fejl først
hint: `TypedDict` findes for type checkerens skyld.
why: Annotationen laver ingen ny type, mens koden kører, og tjekker ingenting. `ada` er en almindelig `dict`, forkert værdi og det hele.
