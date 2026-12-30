## Funktioner er værdier

Du kan gemme en funktion i en variabel, give den til en anden funktion og returnere den. En **decorator** er en funktion, der tager en funktion og returnerer en erstatning. Linjen med `@` er en genvej:

```python
def shout(func):
    def wrapper():
        return func().upper() + "!"
    return wrapper

@shout                  # det samme som: greet = shout(greet)
def greet():
    return "hej"

print(greet())          # HEJ!
```

Decoratoren kører én gang, når funktionen bliver defineret. Wrapperen kører, hver gang funktionen bliver kaldt.

?> Hvad udskriver koden?
```python
def announce(func):
    print("dekorerer")
    return func

@announce
def attack():
    print("sving")

print("klar")
```
+ `dekorerer` og derefter `klar`
- `klar` og derefter `dekorerer`
- `dekorerer`, `sving`, `klar`
- Kun `klar`
look: 5
hint: Hvornår bliver `announce` kaldt?
why: `@announce` kalder `announce(attack)`, så snart `attack` er defineret. Ingen kalder `attack`, så `sving` dukker aldrig op.

## Send argumenter videre, returnér resultatet

En brugbar wrapper virker med alle signaturer. Tag imod `*args` og `**kwargs`, send dem videre, og **returnér** det, funktionen returnerer:

```python
def logged(func):
    def wrapper(*args, **kwargs):
        print("kalder", func.__name__)
        result = func(*args, **kwargs)
        return result
    return wrapper

@logged
def add(a, b):
    return a + b

print(add(2, b=3))   # kalder add, derefter 5
```

Den mest almindelige fejl er at kalde `func` og glemme `return`. Så returnerer alle dekorerede funktioner stille og roligt `None`.

?> Hvad udskriver koden?
```python
def twice(func):
    def wrapper(*args):
        func(*args)
        func(*args)
    return wrapper

@twice
def double(n):
    return n * 2

print(double(4))
```
- `8`
- `16`
+ `None`
- `8 8`
look: 2
hint: Hvad returnerer `wrapper` selv?
why: `wrapper` kalder `double` to gange, men har ingen `return`, så den, der kalder, får `None`.

## Bevar identiteten med functools.wraps

Efter dekorering peger navnet på din wrapper, så `__name__` og docstring er wrapperens. Det gør tracebacks, logfiler og `help()` forvirrende. `functools.wraps` kopierer dem over:

```python
from functools import wraps

def logged(func):
    @wraps(func)
    def wrapper(*args, **kwargs):
        return func(*args, **kwargs)
    return wrapper

@logged
def heal(hp):
    """Gendan livspoint."""
    return hp + 10

print(heal.__name__)   # heal
print(heal.__doc__)    # Gendan livspoint.
```

Den sætter også `__wrapped__` til den oprindelige funktion, som tests kan kalde for at springe decoratoren over. Brug `wraps` på alle de wrappere, du skriver.

?> Hvad ville `heal.__name__` være uden `@wraps`?
- `heal`
- `logged`
- `None`
+ `wrapper`
hint: Hvilket funktionsobjekt er navnet `heal` bundet til efter dekorering?
why: `heal` er nu den indre funktion, og den hedder `wrapper`.

## Decorators med argumenter, og flere oven på hinanden

`@repeat(3)` kræver et lag mere: `repeat(3)` bliver kaldt først og **returnerer** decoratoren.

```python
from functools import wraps

def repeat(times):
    def decorate(func):
        @wraps(func)
        def wrapper(*args, **kwargs):
            for _ in range(times):
                result = func(*args, **kwargs)
            return result
        return wrapper
    return decorate

@repeat(3)
def cheer():
    print("hey")
```

Flere decorators oven på hinanden bliver anvendt nedefra og op. `@a` over `@b` betyder `f = a(b(f))`, så `a` er det yderste lag og kører først ved hvert kald.

?> Hvad udskriver koden?
```python
def tag(name):
    def decorate(func):
        def wrapper():
            return f"<{name}>{func()}</{name}>"
        return wrapper
    return decorate

@tag("b")
@tag("i")
def word():
    return "hej"

print(word())
```
- `<i><b>hej</b></i>`
+ `<b><i>hej</i></b>`
- `<b>hej</b>`
- `<i>hej</i>`
look: 8
hint: Læs det som `tag("b")(tag("i")(word))`.
why: Decoratoren nærmest funktionen bliver anvendt først, så `i` pakker ordet ind, og `b` pakker det ind igen.

## Caching, og hvornår du ikke skal dekorere

`functools.cache` husker resultater ud fra argumenterne, og det gør en langsom rekursion hurtig:

```python
from functools import cache

@cache
def paths(n):
    return 1 if n < 2 else paths(n - 1) + paths(n - 2)

print(paths(80))   # 37889062373143906
```

Argumenterne skal være hashable. Cachen glemmer aldrig noget (brug `lru_cache(maxsize=...)` for at sætte en grænse), og den giver alle, der kalder, det **samme** objekt, så cache ikke funktioner, der returnerer lister, som du bagefter ændrer. Cache ikke funktioner, der afhænger af tid, tilfældighed eller filer.

Decorators passer til noget, mange funktioner deler. Hvis kun én funktion har brug for adfærden, er almindelig kode inde i den nemmere at læse.

?> Hvad sker der her?
```python
from functools import cache

@cache
def total(items):
    return sum(items)

total([1, 2])
```
- Den returnerer `3` og cacher det
- Den returnerer `3`, men cacher ingenting
+ Den udløser en `TypeError`
- Den udløser en `ValueError`
look: 7
hint: Cachen gemmer resultater i en dictionary med argumenterne som nøgle.
why: En liste er ikke hashable, så den kan ikke indgå i en dictionary-nøgle. Send en tuple i stedet.
