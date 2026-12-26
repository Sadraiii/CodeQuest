## Navne til værdier

En **variabel** er et navn, der henviser til en værdi. Du opretter den med `=`, som betyder "tildel" og ikke "er lig med":

```python
hero = "Ada"
level = 3
level = level + 1   # tag den nuværende værdi, læg 1 til, og gem den igen
print(hero, level)  # Ada 4
```

Navne kan bestå af bogstaver, tal og understreger, men må ikke starte med et tal. I Python bruger man normalt `snake_case`: `max_health`, ikke `maxHealth`. Der er forskel på store og små bogstaver, så `level` og `Level` er to forskellige variabler.

?> Hvad er `gold`, når du har kørt `gold = 10`, så `gold = gold * 2` og til sidst `gold = gold - 5`?
- `10`
- `20`
+ `15`
- `-5`
hint: Følg koden linje for linje. Hver linje bruger værdien fra linjen før.
why: `gold` starter på 10, bliver til 20 og derefter 15. Højre side bliver beregnet først, og resultatet bliver så gemt under navnet.

## De fire grundlæggende typer

Alle værdier har en **type**. Disse fire kommer du til at bruge hele tiden:

| Type | Eksempel | Hvad det er |
|---|---|---|
| `int` | `42`, `-7` | Heltal i alle størrelser |
| `float` | `3.14`, `2.0` | Decimaltal (skrives med punktum) |
| `str` | `"Ada"`, `'hej'` | Tekst |
| `bool` | `True`, `False` | Sandt eller falsk |

`type()` fortæller dig, hvilken type du har med at gøre:

```python
print(type(42))      # <class 'int'>
print(type(2.0))     # <class 'float'>
print(type("42"))    # <class 'str'>
```

En variabel har ikke en fast type. Det har *værdien*, og et navn kan senere henvise til en værdi af en anden type. Det kaldes **dynamisk typning**.

?> Hvilken type har `"7"`?
- `int`
- `float`
+ `str`
- `bool`
hint: Se godt efter, hvad der står rundt om 7-tallet.
why: Alt i anførselstegn er en streng, også selvom det ligner et tal. `"7" + "7"` giver `"77"`, ikke `14`.

## Konvertering mellem typer

Python gætter ikke for dig: `"7" + 3` giver en `TypeError`. Du skal selv konvertere med `int()`, `float()`, `str()` eller `bool()`:

```python
age = int("7") + 3        # 10
label = "Niveau " + str(5) # 'Niveau 5'
ratio = float(3)          # 3.0
```

Bruger du `int()` på en float, bliver decimalerne **skåret af**: `int(3.9)` er `3`. Og `input()`, der læser det, brugeren skriver, returnerer altid en `str`, så du får tit brug for at konvertere resultatet.

?> Hvad giver `int("12") + int(2.7)`?
- `14.7`
+ `14`
- `15`
- `"122"`
hint: Konvertér hver side først. Hvad gør `int()` ved `.7`?
why: `int("12")` er `12`, og `int(2.7)` skærer decimalerne af og giver `2` (der bliver ikke rundet op). `12 + 2` er `14`.
