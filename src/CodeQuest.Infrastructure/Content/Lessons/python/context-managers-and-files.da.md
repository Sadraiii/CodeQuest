## with lukker filen for dig

Et filobjekt holder på en ressource i styresystemet. `with` lukker den, når blokken slutter, også hvis der bliver udløst en exception indeni:

```python
with open("quest.txt", "w", encoding="utf-8") as f:
    f.write("find nøglen\n")

with open("quest.txt", encoding="utf-8") as f:
    for line in f:                # en linje ad gangen
        print(line.rstrip())      # find nøglen

print(f.closed)                   # True
```

Angiv altid `encoding`. Før Python 3.15 afhænger standarden af systemets sprogindstillinger, så en fil, der læses fint på din maskine, kan gå i stykker på en anden.

?> Hvad sker der, hvis der bliver udløst en exception inde i en `with open(...)`-blok?
- Filen forbliver åben, indtil programmet slutter
- Exceptionen bliver ignoreret
+ Filen bliver lukket, og exceptionen fortsætter opad
- Filen bliver slettet
hint: `with` rydder op. Håndterer den også fejlen?
why: En fils context manager lukker filen og lader exceptionen sive videre. Du skal stadig bruge `try`/`except`, hvis du vil håndtere den.

## Tilstande, der sletter, og tilstande, der ikke gør

Tilstanden bestemmer, hvad der sker med en eksisterende fil:

| Tilstand | Virkning |
|---|---|
| `"r"` | Læs. Fejler, hvis filen mangler. |
| `"w"` | **Tømmer** filen først og skriver så. |
| `"a"` | Skriver til sidst i filen. |
| `"x"` | Opretter en ny fil. Fejler, hvis den findes. |

```python
with open("log.txt", "w", encoding="utf-8") as f:
    f.write("et")
    f.write("to")
with open("log.txt", encoding="utf-8") as f:
    print(f.read())   # etto
```

`write()` tilføjer ikke linjeskift. Til en lille fil kan `pathlib.Path("log.txt").read_text(encoding="utf-8")` åbne, læse og lukke i ét kald uden `with`.

?> En fil indeholder `abc`. Hvad indeholder den efter dette?
```python
with open("data.txt", "w", encoding="utf-8") as f:
    pass
```
- `abc`
+ Ingenting
- `abcabc`
- Filen er væk
look: 1
hint: Hvornår tømmer tilstanden `"w"` filen: ved første skrivning eller ved åbning?
why: Når du åbner med `"w"`, bliver filen tømt med det samme, også selv om du aldrig skriver til den.

## Din egen context manager

Ethvert objekt med `__enter__` og `__exit__` virker sammen med `with`. `__enter__` returnerer den værdi, `as` binder. `__exit__` kører på vej ud og får exceptionen eller tre gange `None`:

```python
class Torch:
    def __enter__(self):
        print("tændt")
        return self

    def __exit__(self, exc_type, exc, tb):
        print("slukket", exc_type.__name__ if exc_type else "uden fejl")
        return False          # slug ikke exceptions

with Torch():
    print("udforsker")
# tændt, udforsker, slukket uden fejl
```

Hvis `__exit__` returnerer en sand værdi, bliver exceptionen **undertrykt**. At returnere `True` af vane skjuler fejl. Og hvis selve `__enter__` udløser en exception, bliver `__exit__` aldrig kaldt.

?> Hvad udskriver koden?
```python
class Quiet:
    def __enter__(self):
        return self
    def __exit__(self, *exc):
        return True

with Quiet():
    print("a")
    raise ValueError
    print("b")
print("c")
```
- `a`, `b`, `c`
- `a` og derefter en traceback
+ `a`, `c`
- Kun `c`
look: 9
hint: At undertrykke en exception hopper ikke tilbage ind i blokken.
why: Resten af blokken (`b`) bliver sprunget over, `__exit__` sluger fejlen, og kørslen fortsætter efter `with`.

## contextlib.contextmanager

En generator er tit kortere end en klasse. Koden før `yield` er opsætningen, koden efter er oprydningen:

```python
from contextlib import contextmanager

@contextmanager
def section(name):
    print("ind i", name)
    try:
        yield name.upper()
    finally:
        print("ud af", name)

with section("hulen") as label:
    print(label)
# ind i hulen, HULEN, ud af hulen
```

En exception i blokken bliver udløst **ved `yield`**. Uden `try`/`finally` bliver din oprydning sprunget over, netop når du har brug for den. Hvis du fanger exceptionen der og ikke udløser den igen, bliver den undertrykt.

?> `try`/`finally` bliver fjernet, og blokken udløser en exception. Hvad sker der med linjen efter `yield`?
+ Den bliver sprunget over
- Den kører som normalt
- Den kører to gange
- Den kører før blokken
hint: En exception dukker op på linjen med `yield`, ligesom når en anden linje fejler.
why: Exceptionen forlader generatoren ved `yield`, så sætningerne efter den kører aldrig.

## Fælden med doven læsning, og færdige hjælpere

Filen bliver lukket, når blokken slutter, så alt dovent skal bruges op inde i den:

```python
def bad_lines(path):
    with open(path, encoding="utf-8") as f:
        return (line.rstrip() for line in f)   # filen lukkes ved return
```

Looper du over resultatet, får du `ValueError: I/O operation on closed file`. Returnér en liste, eller gør selve funktionen til en generator, så `with` forbliver åben, mens den giver værdier.

`contextlib.suppress(FileNotFoundError)` erstatter `try`/`except`/`pass`. Hold den snæver. Du har ikke brug for en context manager, når der ikke er noget at frigive.

?> Hvilken udgave lader den, der kalder, loope sikkert over linjerne?
- `return f` inde fra `with`-blokken
- `return (line for line in f)` inde fra `with`-blokken
- `return iter(f)` inde fra `with`-blokken
+ `yield from f` inde i `with`-blokken
hint: Er filen stadig åben i hver udgave, når den, der kalder, læser?
why: `yield from f` gør funktionen til en generator. Den står på pause inde i `with`, så filen er åben, mens den, der kalder, læser.
