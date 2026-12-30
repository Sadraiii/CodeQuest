## Hvad et for-loop egentlig gør

Et `for`-loop beder objektet om en **iterator** med `iter()` og kalder derefter `next()` på den, indtil den udløser `StopIteration`. Du kan gøre det samme i hånden:

```python
potions = ["rød", "blå"]
it = iter(potions)
print(next(it))   # rød
print(next(it))   # blå
next(it)          # udløser StopIteration
```

En liste er **iterable**: den kan give dig lige så mange nye iteratorer, du beder om. En **iterator** er det, der husker, hvor du er. Den går kun fremad.

?> Hvad udskriver koden?
```python
it = iter([1, 2, 3])
next(it)
print(list(it))
```
- `[1, 2, 3]`
+ `[2, 3]`
- `[1]`
- `[3]`
look: 2
hint: Iteratoren husker, hvad der allerede er taget.
why: `next(it)` brugte `1`. `list(it)` kan kun samle det, der er tilbage, så den får `[2, 3]`.

## Generatorer holder pause ved yield

En funktion med `yield` i er en **generatorfunktion**. Når du kalder den, kører intet af dens krop. Den returnerer en generator, og hvert `next()` kører kroppen frem til næste `yield` og holder så pause med alle lokale variabler bevaret.

```python
def countdown(n):
    print("starter")
    while n > 0:
        yield n
        n -= 1

steps = countdown(2)   # udskriver ingenting
print(next(steps))     # starter, derefter 2
print(next(steps))     # 1
```

Det, der tit overrasker: fejl inde i en generator venter også. Et forkert argument bliver ikke meldt, hvor du kalder funktionen, men senere, hvor du første gang looper over den.

?> Hvad udskriver koden?
```python
def gen():
    print("A")
    yield 1

g = gen()
print("B")
next(g)
```
- `A` og derefter `B`
- Kun `B`
- Kun `A`
+ `B` og derefter `A`
look: 5
hint: Hvornår begynder kroppen at køre?
why: `gen()` opretter kun generatoren. `B` bliver udskrevet først, og `A` kommer, når `next(g)` kører kroppen frem til `yield`.

## Kun ét gennemløb

En generator er sin egen iterator, så når den er brugt op, forbliver den tom. Ingen fejl, bare ingenting:

```python
squares = (n * n for n in range(4))   # et generatorudtryk
print(sum(squares))   # 14
print(sum(squares))   # 0
```

Det går galt, når en funktion looper over sit argument to gange. Det virker med en liste og giver stille og roligt forkerte resultater med en generator. Har du brug for to gennemløb, så gem værdierne først med `list()`.

?> Hvad udskriver koden?
```python
evens = (n for n in [1, 2, 3, 4] if n % 2 == 0)
print(2 in evens, 2 in evens)
```
+ `True False`
- `True True`
- `False False`
- En `TypeError`
look: 1
hint: `in` læser fra generatoren, indtil den finder et match.
why: Den første test bruger værdier frem til `2`. Den anden leder i resten (`4`), finder ikke `2` og bruger generatoren op.

## Kæder, der ikke fylder hukommelsen

Generatorer kan kædes sammen. Hver værdi går hele vejen gennem kæden, før den næste bliver læst, så en kæmpe fil kræver næsten ingen hukommelse:

```python
from itertools import islice

def naturals():
    n = 1
    while True:        # uendelig, og det er helt fint
        yield n
        n += 1

thirds = (n for n in naturals() if n % 3 == 0)
print(list(islice(thirds, 4)))   # [3, 6, 9, 12]
```

`itertools.islice` tager et begrænset antal elementer. Du kan ikke slice en generator med `[:4]`. Kald aldrig `list()` eller `sum()` på en uendelig generator: de bliver aldrig færdige.

?> Hvorfor bliver eksemplet ovenfor færdigt, selv om `naturals()` aldrig slutter?
- Python stopper alle loops efter et fast antal runder
- Generatorudtrykket bygger listen i baggrunden
+ Værdierne bliver først lavet, når `islice` beder om dem
- `yield` afslutter funktionen efter den første værdi
hint: Hvem bestemmer, hvor mange gange `next()` bliver kaldt?
why: Alt er dovent. `islice` beder om fire elementer og holder så op med at spørge, så det uendelige loop bliver stående på pause.

## yield from, og hvornår du skal bruge en liste

`yield from` sender alle værdier fra en anden iterable videre, og det holder rekursive generatorer korte:

```python
def flatten(items):
    for item in items:
        if isinstance(item, list):
            yield from flatten(item)
        else:
            yield item

print(list(flatten([1, [2, [3, 4]], 5])))   # [1, 2, 3, 4, 5]
```

Brug ikke en generator, bare fordi du kan. Returnér en liste, når den, der kalder, har brug for `len()`, indeksering eller flere gennemløb, eller når der kun er få data, og du vil have fejlene med det samme.

?> Hvilken opgave passer bedst til en generator?
- At gemme point, som du vil sortere og slå op i igen og igen
+ At læse en stor logfil linje for linje og kun beholde fejlene
- At returnere tre faste indstillinger
- At slå en spiller op efter navn mange gange
hint: Tænk på data, du kun skal se én gang.
why: En generator håndterer én linje ad gangen uden at indlæse hele filen. De andre opgaver kræver direkte opslag eller gentagen brug, og det klarer en liste eller dictionary godt.
