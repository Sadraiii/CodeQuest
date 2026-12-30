## Lister

En **liste** indeholder værdier i en bestemt rækkefølge mellem firkantede parenteser. Du bruger indeksering og slicing på samme måde som med strenge, men i modsætning til strenge er lister **mutable**: du kan ændre dem direkte.

```python
party = ["Ada", "Linus"]
party.append("Grace")        # tilføj til sidst
party.insert(0, "Guido")     # indsæt på en bestemt position
party[1] = "Ada L."          # udskift et element
print(party)                 # ['Guido', 'Ada L.', 'Linus', 'Grace']
print(len(party), party[-1]) # 4 Grace
```

`.remove(x)` sletter det første `x`, `.pop()` fjerner og returnerer det sidste element, og `x in party` tjekker, om `x` er i listen.

?> Hvad er `items`, når koden har kørt?
```python
items = ["sværd", "skjold"]
items.append("eliksir")
items.pop(0)
```
- `["sværd", "skjold"]`
+ `["skjold", "eliksir"]`
- `["sværd", "eliksir"]`
- `["eliksir"]`
look: 3
hint: `pop(0)` fjerner elementet på position 0.
why: Efter `append` er listen `["sværd", "skjold", "eliksir"]`. `pop(0)` fjerner `"sværd"`, så `["skjold", "eliksir"]` er tilbage.

## Sortering, og navne der deler en liste

`sorted()` returnerer en **ny** sorteret liste. Metoden `.sort()` sorterer selve listen (*in place*) og returnerer `None`:

```python
scores = [40, 10, 30]
print(sorted(scores))                 # [10, 30, 40]; scores er uændret
scores.sort(reverse=True)             # scores er nu [40, 30, 10]
print(sorted(["bue", "Amulet", "dolk"], key=str.lower))  # ['Amulet', 'bue', 'dolk']
```

Når du giver en liste endnu et navn, bliver den **ikke** kopieret. Begge navne peger på den samme liste:

```python
a = [1, 2]
b = a
b.append(3)
print(a)          # [1, 2, 3]
c = a.copy()      # en rigtig (overfladisk) kopi
```

?> Hvad viser `print(result)`?
```python
nums = [3, 1, 2]
result = nums.sort()
```
- `[1, 2, 3]`
- `[3, 1, 2]`
+ `None`
- En fejl
look: 2
hint: Hvilken af dem returnerer den sorterede liste: `sorted(nums)` eller `nums.sort()`?
why: `.sort()` ændrer selve `nums` og returnerer `None`. Brug `sorted(nums)`, når du vil have den sorterede liste som en værdi.

## Tupler og udpakning

En **tuple** minder om en liste, der ikke kan ændres. Du skriver den med parenteser (eller bare kommaer). Brug tupler til små, faste grupper af værdier, for eksempel et koordinat eller en funktion, der returnerer to resultater:

```python
position = (3, 7)
x, y = position              # udpakning
print(f"x={x}, y={y}")

hero = ("Ada", "Kodetroldmand", 5)
name, hero_class, level = hero

a, b = 1, 2
a, b = b, a                  # byt om uden en midlertidig variabel
```

`position[0] = 9` udløser en `TypeError`, fordi tupler er immutable. En tuple med ét element skal have et komma til sidst: `(5,)`.

?> Hvad er `a` og `b` efter `a, b = 1, 2` og derefter `a, b = b, a`?
- `a = 1`, `b = 2`
+ `a = 2`, `b = 1`
- `a = 2`, `b = 2`
- En fejl: du skal bruge en midlertidig variabel
hint: Højre side bliver samlet til en tuple, før noget bliver tildelt.
why: `b, a` bliver først til tuplen `(2, 1)`, som derefter bliver pakket ud i `a` og `b`. Derfor bytter værdierne plads.
