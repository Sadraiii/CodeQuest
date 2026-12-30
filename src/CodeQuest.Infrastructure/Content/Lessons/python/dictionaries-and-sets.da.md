## Dictionaries

En **dictionary** knytter nøgler (*keys*) til værdier (*values*). Du slår ting op med en nøgle i stedet for en position:

```python
hero = {"name": "Ada", "level": 5, "gold": 120}
print(hero["name"])          # Ada
hero["gold"] += 30           # opdatér en værdi
hero["title"] = "Hydratæmmer"  # tilføj en ny nøgle
print(len(hero))             # 4
print("level" in hero)       # True: `in` tjekker nøglerne
```

Nøgler skal være immutable (strenge, tal og tupler er almindelige), og hver nøgle findes kun én gang. Siden Python 3.7 husker dictionaries den rækkefølge, nøglerne blev indsat i.

?> Hvad giver `prices["bue"]`?
```python
prices = {"sværd": 50, "bue": 35}
prices["bue"] = 40
prices["økse"] = 45
```
- `35`
+ `40`
- `45`
- En `KeyError`
look: 2
hint: Når du tildeler til en nøgle, der allerede findes, bliver dens værdi erstattet.
why: `"bue"` var allerede en nøgle, så `prices["bue"] = 40` erstattede 35 med 40.

## Sikre opslag og loops

Læser du en nøgle, der ikke findes, med `d[key]`, får du en `KeyError`. `.get()` returnerer en standardværdi i stedet:

```python
inventory = {"eliksir": 3}
print(inventory.get("eliksir", 0))   # 3
print(inventory.get("amulet", 0))    # 0, ingen fejl

for item, count in inventory.items():
    print(f"{item}: {count}")
```

`.keys()`, `.values()` og `.items()` giver dig noget at loope over. Det er også almindeligt at tælle med `.get()`:

```python
counts = {}
for word in "at være eller ikke at være".split():
    counts[word] = counts.get(word, 0) + 1
print(counts)   # {'at': 2, 'være': 2, 'eller': 1, 'ikke': 1}
```

?> Hvad returnerer `stock.get("rubin", 1) + stock.get("malm", 1)`, når `stock = {"malm": 4}`?
- `2`
+ `5`
- `4`
- En `KeyError`
hint: `.get` returnerer den gemte værdi, hvis nøglen findes, og ellers standardværdien.
why: `"rubin"` findes ikke, så det opslag giver standardværdien 1. `"malm"` findes og giver 4. Summen er 5.

## Sets

Et **set** er en samling af **unikke** værdier uden en bestemt rækkefølge. Tilføjer du en værdi, der allerede er der, sker der ingenting. Med et set kan du hurtigt tjekke, om en værdi er med, og du kan bruge mængdeoperationer som i matematik:

```python
visited = {"skov", "borg"}
visited.add("skov")              # er der allerede: ingen ændring
print(len(visited))              # 2

mage = {"python", "sql"}
knight = {"csharp", "sql"}
print(mage & knight)             # {'sql'}: i begge
print(mage | knight)             # alle tre færdigheder
print(mage - knight)             # {'python'}: kun i mage
print(set([3, 1, 3, 2]))         # {1, 2, 3}: dubletter er fjernet
```

Et tomt set skrives `set()`, for `{}` er en tom **dictionary**.

?> Hvad er `{"skov", "borg"} & {"borg", "smedje"}`?
- `{"skov", "borg", "smedje"}`
+ `{"borg"}`
- `{"skov", "smedje"}`
- En fejl: sets kan ikke kombineres
hint: `&` beholder det, der findes i begge sets.
why: `&` giver fællesmængden, så kun `"borg"`, der findes i begge sets, er tilbage. `|` ville give alle tre.
