## if, elif og else

En `if`-sætning kører kun sin blok, når betingelsen er sand. Blokken er de **indrykkede** linjer under kolonet:

```python
hp = 30
if hp <= 0:
    print("Besejret")
elif hp < 50:
    print("Såret")
else:
    print("I topform")
```

Python tjekker betingelserne oppefra og ned og kører **kun den første** gren, hvis betingelse er sand. Både `elif` (en forkortelse af "else if") og `else` kan udelades. Her bliver der udskrevet `Såret`.

?> Hvad udskriver koden, når `gold = 120`?
```
if gold > 100:
    print("rig")
elif gold > 50:
    print("velstående")
else:
    print("fattig")
```
- `rig` og `velstående`
+ `rig`
- `velstående`
- `fattig`
look: 1
hint: Hvor mange grene i den samme if/elif/else-kæde kan blive kørt?
why: `gold > 100` er sandt, så den første gren bliver kørt, og resten bliver sprunget over, selvom `gold > 50` også er sandt.

## Sammenligninger og kombinerede betingelser

Sammenligninger giver en `bool`: `==` (lig med), `!=` (ikke lig med), `<`, `<=`, `>` og `>=`. Du kan kombinere dem med ordene `and`, `or` og `not`:

```python
level, has_key = 7, True
if level >= 5 and has_key:
    print("Porten åbner")
if not has_key or level < 3:
    print("Kom tilbage senere")
print(3 <= level <= 10)   # True: sammenligninger kan kædes sammen
```

`and` er kun sandt, hvis begge sider er sande. `or` er sandt, hvis mindst én af dem er. Læg mærke til forskellen på `=` (tildeling) og `==` (sammenligning).

?> Hvilken betingelse er sand, når `level = 4` og `has_key = False`?
- `level > 5 and has_key`
- `has_key`
+ `level > 5 or not has_key`
- `not level == 4`
hint: Se på hver side for sig. Hvad er `not has_key`?
why: `level > 5` er False, men `not has_key` er True, og `or` kræver kun, at den ene side er sand.

## Sande og falske værdier, og valg på én linje

En betingelse behøver ikke at være en `bool`. Python regner **tomme værdier og nul** for falske: `0`, `0.0`, `""`, `[]`, `{}` og `None`. Stort set alt andet er sandt. Man siger, at værdierne er *falsy* og *truthy*:

```python
inventory = []
if not inventory:
    print("Din taske er tom")

name = input("Navn? ")
greeting = f"Hej {name}" if name else "Hej, fremmede"
```

Den sidste linje er et **betinget udtryk**: `a if condition else b` vælger en af to værdier på en enkelt linje. Brug det til korte valg og en almindelig `if`-sætning til alt, der er længere.

?> Hvad viser `print("ja" if "0" else "nej")`?
+ `ja`
- `nej`
- `0`
- En fejl
hint: Er `"0"` tallet nul eller noget andet?
why: `"0"` er en streng, der ikke er tom, så den er truthy. Tallet `0` og den tomme streng `""` er derimod falsy.
