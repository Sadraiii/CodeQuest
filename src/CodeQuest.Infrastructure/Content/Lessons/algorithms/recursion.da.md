## En funktion, der kalder sig selv

**Rekursion** løser et problem ved hjælp af en mindre kopi af det samme problem. Den kræver to ting: et **basistilfælde**, der svarer med det samme, og et trin, der bevæger sig hen mod det.

```python
def total(n):
    if n == 0:
        return 0
    return n + total(n - 1)

print(total(4))   # 10
```

`total(4)` venter på `total(3)`, som venter på `total(2)`, helt ned til `total(0)`. Så kommer svarene tilbage op.

?> Hvad sker der uden et basistilfælde?
- Den returnerer 0
+ Kaldene hober sig op, indtil programmet fejler
- Den kører én gang
hint: Intet beder den stoppe.
why: Python udløser `RecursionError`, og et C#-program går ned med stack overflow.

## Kaldstakken

Hvert ufærdigt kald gemmes på **kaldstakken**, så rekursion i dybden n bruger O(n) hukommelse. Python stopper som standard ved cirka 1.000 kald i dybden. Til meget dybt arbejde skal du bruge et loop.

```python
import sys

print(sys.getrecursionlimit())   # 1000
```

?> Hvilket kald bliver først færdigt i `total(3)`?
- `total(3)`
- `total(2)`
+ `total(0)`
hint: De andre venter på et svar.
why: Basistilfældet returnerer først og derefter hvert ventende kald.

## Halvér problemet

Rekursion er stærk, når et problem deler sig pænt. For at opløfte et tal i en potens kan du sætte halvdelen i anden:

```python
def power(base, exp):
    if exp == 0:
        return 1
    half = power(base, exp // 2)
    if exp % 2 == 0:
        return half * half
    return half * half * base

print(power(2, 10))   # 1024
```

Det tager O(log n) kald i stedet for n. Merge sort og binær søgning bygger på samme idé.

?> Hvorfor gemme `half` i stedet for at kalde `power` to gange?
+ To kald ville gentage det samme arbejde igen og igen
- Python tillader ikke to kald
- Det giver et kortere navn
hint: Tæl kaldene, hvis hvert kald laver to.
why: To kald gør O(log n) til O(n) igen.
