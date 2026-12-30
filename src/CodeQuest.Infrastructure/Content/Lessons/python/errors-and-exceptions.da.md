## Læs en traceback

Når noget går galt, stopper Python og udskriver en **traceback**. Læs den **nedefra og op**: den sidste linje viser, hvilken exception der er tale om, og giver en besked. Linjerne ovenover viser, hvor det skete.

```text
Traceback (most recent call last):
  File "main.py", line 4, in <module>
    print(share(100, 0))
  File "main.py", line 2, in share
    return gold / heroes
ZeroDivisionError: division by zero
```

Nyere versioner af Python markerer også den del af linjen, der fejlede, med `^`-tegn. Her er fejlen en `ZeroDivisionError`, der opstod på linje 2 i `share`, som blev kaldt fra linje 4. Andre almindelige exceptions er `NameError` (ukendt navn), `TypeError` (forkert type, for eksempel `"3" + 4`), `ValueError` (rigtig type, men ugyldig værdi, for eksempel `int("abc")`), `KeyError` og `IndexError`.

?> Hvilken exception udløser `"Niveau " + 3`?
+ `TypeError`
- `ValueError`
- `NameError`
- `SyntaxError`
hint: Python laver ikke automatisk et tal om til tekst, når du bruger `+`.
why: `+` kan ikke sætte en `str` og en `int` sammen. Problemet er typerne, så det er en `TypeError`. Brug `f"Niveau {3}"` eller `"Niveau " + str(3)`.

## Håndtér fejl med try/except

Læg kode, der kan fejle, i `try`, og håndtér en **bestemt** exception i `except`:

```python
text = input("Hvor mange eliksirer? ")
try:
    count = int(text)
except ValueError:
    print("Det er ikke et heltal. Du får 0 eliksirer.")
    count = 0
else:
    print("Modtaget.")         # kører kun, hvis der ikke opstod en exception
finally:
    print("Butikken lukker.")  # kører altid
```

Fang kun de exceptions, du forventer og kan håndtere. Et bart `except:` skjuler rigtige bugs, for eksempel slåfejl, der udløser en `NameError`.

?> Hvad udskriver koden?
```python
try:
    print("A")
    x = 1 / 0
    print("B")
except ZeroDivisionError:
    print("C")
finally:
    print("D")
```
- `A B D`
+ `A C D`
- `A C`
- `C D`
look: 3
hint: Linjen efter den, der fejler, bliver aldrig kørt.
why: `A` bliver udskrevet, og så udløser `1 / 0` en exception. `B` bliver sprunget over, `except`-blokken udskriver `C`, og `finally` udskriver altid `D`.

## Udløs dine egne fejl

Brug `raise`, når din kode får noget, den ikke kan arbejde med. Det er bedre at fejle tidligt og tydeligt end at fortsætte med dårlige data:

```python
def buy(item, gold, price):
    if price < 0:
        raise ValueError(f"prisen kan ikke være negativ: {price}")
    if gold < price:
        raise ValueError(f"ikke nok guld til {item}")
    return gold - price

try:
    buy("sværd", 20, 50)
except ValueError as error:
    print("Købet mislykkedes:", error)
```

`except ValueError as error` giver dig selve exception-objektet, og `print(error)` viser dets besked.

?> Hvad udskriver `except`-blokken?
```python
try:
    raise KeyError("kort")
except KeyError as e:
    print("Mangler", type(e).__name__)
```
- `Mangler kort`
+ `Mangler KeyError`
- `Mangler e`
- Ingenting: fejlen bliver ikke fanget
look: 4
hint: `type(e).__name__` er navnet på den klasse, din exception tilhører.
why: Den exception, der bliver udløst, er en `KeyError`, så den bliver fanget, og `type(e).__name__` er `"KeyError"`.
