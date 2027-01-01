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

?> Udfyld hullerne, så loopet rammer slimen, indtil dens `hp` er brugt op.
```fill
hp = 10
while hp «>» 0:
    print("Ramt! HP:", hp)
    hp «-=» 4
```
decoy: <
decoy: +=
hint: Loopet kører, så længe betingelsen er sand, og hver runde skal bringe `hp` tættere på 0.
why: Det gentager, så længe `hp > 0`, og `hp -= 4` trækker 4 fra i hver runde, så det slutter.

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

?> Sæt linjerne i rækkefølge, så programmet udskriver summen af 0 til 4.
```order
total = 0
for n in range(5):
    total += n
print(total)
```
hint: Hvad skal findes, før loopet kan lægge til, og hvad skal kun ske én gang til sidst?
why: `total` starter på 0, loopet lægger hvert tal til, og den ikke-indrykkede `print` kører én gang, når loopet er færdigt.
