## List comprehensions

En **list comprehension** bygger en liste ud fra en anden sekvens i ét udtryk:

```python
levels = [1, 2, 3, 4]
xp = [level * 100 for level in levels]
print(xp)   # [100, 200, 300, 400]
```

Den kan læses som en sætning: "`level * 100` for hvert `level` i `levels`". Den gør det samme som dette loop, bare med mindre kode:

```python
xp = []
for level in levels:
    xp.append(level * 100)
```

?> Hvad er `[len(w) for w in ["ko", "quest", "a"]]`?
- `["ko", "quest", "a"]`
+ `[2, 5, 1]`
- `8`
- `[3]`
hint: Udtrykket før `for` bliver brugt på hvert element.
why: `len` bliver kaldt på hvert ord: `"ko"` har 2 tegn, `"quest"` har 5, og `"a"` har 1.

## Filtrér med if

Sæt et `if` til sidst for kun at beholde nogle af elementerne:

```python
scores = [72, 45, 90, 58, 81]
passed = [s for s in scores if s >= 60]
print(passed)                      # [72, 90, 81]

names = ["ada", "", "linus", ""]
clean = [n.title() for n in names if n]
print(clean)                       # ['Ada', 'Linus']
```

Vil du vælge mellem to værdier for **hvert** element, skal du i stedet sætte et betinget udtryk forrest: `["bestået" if s >= 60 else "dumpet" for s in scores]`.

?> Hvad er `[s for s in [72, 45, 90, 30] if s < 60]`?
- `[72, 90]`
+ `[45, 30]`
- `[True, False, True, False]`
- `[False, True, False, True]`
hint: `if` afgør, hvilke elementer der kommer med. Udtrykket før `for` er det, der bliver gemt.
why: Kun 45 og 30 er under 60, og udtrykket er bare `s`, så det er selve elementerne, der bliver gemt.

## Dict og set comprehensions

Den samme idé virker til dictionaries (med `key: value`) og sets (med krøllede parenteser og et enkelt udtryk):

```python
heroes = ["Ada", "Linus", "Grace"]
name_lengths = {name: len(name) for name in heroes}
print(name_lengths)        # {'Ada': 3, 'Linus': 5, 'Grace': 5}

initials = {name[0] for name in heroes}
print(initials)            # {'A', 'L', 'G'} (rækkefølgen kan variere)

prices = {"sværd": 50, "bue": 35, "økse": 45}
cheap = {item: p for item, p in prices.items() if p < 50}
```

Hold dine comprehensions korte. Kræver en af dem flere betingelser eller indlejrede loops, er et almindeligt `for`-loop lettere at læse.

?> Hvad giver `{w: w.upper() for w in ["a", "b"]}`?
- `["A", "B"]`
- `{"A", "B"}`
+ `{"a": "A", "b": "B"}`
- `{"A": "a", "B": "b"}`
hint: Det, der står før kolonet, er nøglen.
why: Det er en dict comprehension: hvert ord er en nøgle, og værdien er det samme ord med store bogstaver.
