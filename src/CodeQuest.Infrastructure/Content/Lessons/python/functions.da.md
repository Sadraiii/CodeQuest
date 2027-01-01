## Definér og kald funktioner

En **funktion** samler et stykke arbejde under et navn. Du definerer den med `def` og kalder den med parenteser:

```python
def greet(name):
    return f"Velkommen, {name}!"

message = greet("Ada")
print(message)   # Velkommen, Ada!
```

`name` er en **parameter**, og `"Ada"` er det **argument**, du sender med. `return` sender en værdi tilbage til det sted, hvor funktionen blev kaldt. En funktion uden `return` giver `None` tilbage.

?> Udfyld hullerne, så koden udskriver `8`.
```fill
def double(n):
    «return» n * 2

print(«double»(4))
```
decoy: print
decoy: def
hint: Funktionen skal sende resultatet tilbage, og den sidste linje skal kalde den.
why: `return` giver `n * 2` tilbage til den, der kaldte, og `double(4)` kalder funktionen med 4.

## Standardværdier og navngivne argumenter

En parameter kan have en **standardværdi**, som bliver brugt, når argumentet udelades i kaldet. Du kan også angive argumenter **ved navn** og i den rækkefølge, du vil. De kaldes *keyword arguments*:

```python
def attack(target, damage=10, critical=False):
    total = damage * 2 if critical else damage
    return f"{target} tager {total} i skade"

print(attack("Slimen"))                      # Slimen tager 10 i skade
print(attack("Orken", 15))                   # Orken tager 15 i skade
print(attack("Dragen", critical=True))       # Dragen tager 20 i skade
```

Navngivne argumenter gør kald lettere at læse, især ved flag som `critical=True`.

?> Hvad returnerer `attack("Ulven", critical=True, damage=3)`?
- `"Ulven tager 3 i skade"`
+ `"Ulven tager 6 i skade"`
- `"Ulven tager 20 i skade"`
- En fejl: navngivne argumenter skal stå i samme rækkefølge som i definitionen
hint: Navngivne argumenter bliver matchet på navn, ikke på position.
why: `damage` er 3, og `critical` er True, så resultatet er `3 * 2 = 6`. Rækkefølgen er ligegyldig for navngivne argumenter.

## Scope og flere returværdier

Variabler, der bliver oprettet inde i en funktion, er **lokale**: de findes kun, mens kaldet kører, og kan ikke ses udefra. Det område, hvor et navn er synligt, kaldes dets *scope*. Skal du have resultater ud, skal du returnere dem. Returnerer du flere værdier adskilt af kommaer, får du en tuple, som du kan pakke ud:

```python
def split_loot(gold, heroes):
    share = gold // heroes
    left_over = gold % heroes
    return share, left_over

each, rest = split_loot(100, 3)
print(each, rest)   # 33 1
```

Send helst værdier ind og returnér værdier ud i stedet for at ændre globale variabler. Den slags funktioner er lettere at teste og genbruge.

?> Hvad gør `print(score)` i denne kode?
```
def level_up():
    score = 100

level_up()
print(score)
```
- Udskriver `100`
- Udskriver `0`
+ Udløser en `NameError`
- Udskriver `None`
look: 2
hint: Hvor findes `score`?
why: `score` er lokal i `level_up`. Uden for funktionen er der ingen variabel, der hedder `score`, så Python udløser en `NameError`.
