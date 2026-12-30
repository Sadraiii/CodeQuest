## for-loops og range()

Et `for`-loop kører sin blok én gang for hvert element i en sekvens:

```python
for hero in ["Ada", "Linus", "Grace"]:
    print("Velkommen,", hero)
```

Vil du tælle, kan du loope over `range()`. `range(stop)` går fra 0 op til `stop`, men uden at tage `stop` med. `range(start, stop, step)` giver dig mere kontrol:

```python
for i in range(3):
    print(i)          # 0, 1, 2
for i in range(10, 0, -3):
    print(i)          # 10, 7, 4, 1
```

?> Hvor mange gange kører `for i in range(2, 8): ...` sin blok?
- 8
- 7
+ 6
- 5
hint: `stop` er ikke med. Skriv tallene op ét for ét.
why: Den giver 2, 3, 4, 5, 6 og 7, altså 6 tal. Når `b` er større end `a`, er længden af `range(a, b)` lig med `b - a`.

## while-loops

Et `while`-loop gentager sin blok, **så længe** betingelsen er sand. Brug det, når du ikke på forhånd ved, hvor mange runder der skal til:

```python
hp = 10
while hp > 0:
    print("Ramt! HP:", hp)
    hp -= 4
print("Slimen er besejret")
```

Noget i loopet skal på et tidspunkt gøre betingelsen falsk. Ellers kører det for evigt (her i appen bliver det dog stoppet af tidsgrænsen).

?> Hvad er den sidste linje, der bliver udskrevet før "Slimen er besejret"?
- `Ramt! HP: 0`
+ `Ramt! HP: 2`
- `Ramt! HP: 4`
- `Ramt! HP: -2`
hint: Hold øje med `hp`: først 10, så 6, så ...
why: Der bliver udskrevet ved 10, 6 og 2. Derefter bliver `hp` til -2, betingelsen `hp > 0` er falsk, og loopet stopper.

## break, continue og enumerate

`break` forlader loopet med det samme. `continue` springer videre til næste runde. `enumerate()` giver dig både positionen og elementet:

```python
loot = ["eliksir", "sten", "sværd", "fælde", "rubin"]
for i, item in enumerate(loot, start=1):
    if item == "sten":
        continue          # spring stenen over
    if item == "fælde":
        print("En fælde! Stop plyndringen.")
        break             # forlad loopet
    print(i, item)
```

Koden udskriver `1 eliksir`, `3 sværd` og til sidst beskeden om fælden. Den når aldrig frem til rubinen.

?> Hvad udskriver koden?
```
for n in range(5):
    if n == 3:
        break
    print(n, end=" ")
```
- `0 1 2 3`
+ `0 1 2`
- `0 1 2 4`
- `3`
look: 2
hint: Når `n` er 3, kommer `break` før `print`.
why: Loopet udskriver 0, 1 og 2. Når `n` er 3, afslutter `break` loopet, før der bliver udskrevet mere.
