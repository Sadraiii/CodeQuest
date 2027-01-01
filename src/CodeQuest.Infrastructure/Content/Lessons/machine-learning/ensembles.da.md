## Mange meninger

Et **ensemble** kombinerer flere modeller. Laver de forskellige fejl, har flertallet oftere ret end én model alene.

```python
from collections import Counter

votes = ["spam", "ham", "spam"]
print(Counter(votes).most_common(1)[0][0])   # spam
```

?> Hvornår hjælper afstemning mest?
- Når alle modellerne er kopier af hinanden
+ Når modellerne er rimelige og laver forskellige fejl
- Når modellerne er dårligere end at gætte
hint: Hvad sker der, hvis de alle fejler på den samme række?
why: Kopier gentager den samme fejl. Forskellige fejl bliver stemt ned.

## Random forests

En **random forest** træner mange beslutningstræer. Hvert træ får en tilfældig stikprøve af rækkerne, trukket med tilbagelægning, og hver opdeling ser på en tilfældig del af features. Træerne stemmer, eller deres tal bliver til et gennemsnit.

```python
import random

random.seed(1)
rows = [1, 2, 3, 4, 5]
sample = random.choices(rows, k=len(rows))
print(len(sample), len(set(sample)) <= 5)    # 5 True
```

?> Hvorfor give hvert træ sin egen stikprøve og tilfældige features?
- For at gøre hvert træ så godt som muligt alene
+ Så træerne bliver forskellige, og deres fejl delvist ophæver hinanden
- For at bruge mindre hukommelse
hint: Tænk på, hvad en afstemning kræver.
why: Tilfældigheden får træerne til at være uenige på en nyttig måde, og det mindsker udsvingene i skovens forudsigelser.

## Boosting

**Boosting** bygger små modeller efter hinanden. Hver ny model arbejder på det, de tidligere tog fejl af.

```python
y = [10, 20, 30]
pred = [20, 20, 20]                       # start with the mean
errors = [t - p for t, p in zip(y, pred)]
print(errors)                             # [-10, 0, 10]
pred = [p + 0.5 * e for p, e in zip(pred, errors)]
print(pred)                               # [15.0, 20.0, 25.0]
```

Her forestiller vi os, at den næste lille model rammer fejlene præcist. Dens svar lægges til i små skridt.

?> Hvad lærer det næste træ i gradient boosting ved kvadreret fejl?
- De samme målværdier igen
+ De fejl, der er tilbage
- Tilfældige labels
hint: Se på den anden liste.
why: Ved kvadreret fejl viser de resterende forskelle, hvilken vej modellen skal forbedres.

## Prisen

Ensembler er ofte stærke på tabeldata, men langsommere og sværere at forklare end ét træ. For mange boostingrunder kan give overfitting. Tjek med krydsvalidering.

?> En boostet model bliver bedre på træningsdata og dårligere på valideringsdata for hver ny runde. Hvad sker der?
+ Overfitting, så stop tidligere
- Dataene er for rene
- Stemmerne står lige
hint: De to scorer bevæger sig væk fra hinanden.
why: De sene runder tilpasser sig støj. Det hjælper at stoppe tidligere eller tage mindre skridt.
