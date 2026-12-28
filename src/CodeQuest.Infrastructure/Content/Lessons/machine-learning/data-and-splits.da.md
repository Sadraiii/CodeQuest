## Hvorfor holde data tilbage

Forestil dig en elev, der får eksamensspørgsmålene med svar ugen før. En topkarakter siger så intet om, hvad eleven har forstået. En model kan snyde på samme måde:

```python
train = {95: "lemon", 110: "lemon", 150: "orange", 170: "orange"}

def memoriser(weight):
    return train.get(weight, "lemon")

correct = sum(memoriser(w) == fruit for w, fruit in train.items())
print(correct / len(train))   # 1.0
```

Den scorer 100 % på de eksempler, den har set, men en ny appelsin på 160 gram bliver kaldt en citron. Det, du går op i, er, hvor godt en model klarer sig på data, den **ikke** har set. Derfor lægger du nogle eksempler til side før træningen og bruger dem kun til at måle.

?> En model får alle eksemplerne i træningsdataene rigtige. Hvad ved du om nye data?
- Den får også alle dem rigtige
- Den får alle dem forkerte
+ Ikke ret meget, før du tester den på eksempler, den ikke har trænet på
hint: Tænk på modellen, der bare lærte udenad.
why: En perfekt score på træningsdata kan komme af udenadslære. Kun nye eksempler viser, om modellen har lært noget, der også gælder dem.

## Træningsdata og testdata

**Træningsdata** er det, modellen lærer af. **Testdata** er det, du måler den på. Bland først, så en fil, der er sorteret efter label, ikke ender med kun én slags i testdataene:

```python
import random

data = list(range(1, 11))        # ten examples
random.Random(42).shuffle(data)  # a fixed seed gives the same order every run

cut = int(len(data) * 0.8)
train, test = data[:cut], data[cut:]
print(len(train), len(test))     # 8 2
```

En opdeling på 80/20 er almindelig, men det er en vane og ikke en naturlov. Når du prøver mange indstillinger af, gemmer du også en tredje del, **valideringsdata**, til at vælge mellem dem. Testdataene forbliver så urørte lige til det sidste.

I scikit-learn er opdelingen ét kald. Denne kodestump bliver ikke kørt i appen:

```python
from sklearn.model_selection import train_test_split

X = [[i] for i in range(10)]
y = [0, 1] * 5

X_train, X_test, y_train, y_test = train_test_split(
    X, y, test_size=0.2, random_state=42)
print(len(X_train), len(X_test))   # 8 2
```

?> En fil har 80 citroner først og derefter 20 appelsiner. Du tager de sidste 20 rækker som testdata uden at blande. Hvad går galt?
+ Testdataene indeholder kun appelsiner, og modellen har kun trænet på citroner
- Testdataene er for store
- Ingenting: rækkefølgen af rækker betyder aldrig noget
hint: Hvilke rækker ender på hver side af snittet?
why: Alle appelsinerne havner i testdataene, så modellen ser aldrig en under træningen. Blander du først, kommer begge slags med i begge dele.

## Leakage

**Data leakage** er, når træningen bruger information, som modellen ikke vil have i virkeligheden, for eksempel noget fra testdataene. Så ser scoren bedre ud end det, du får i virkeligheden.

Et lumsk tilfælde er at forberede dataene, før du deler dem. Her bliver værdierne centreret omkring deres gennemsnit:

```python
values = [10, 20, 30, 40, 100]
train, test = values[:4], values[4:]

mean = sum(train) / len(train)    # from the training data only
print([v - mean for v in train])  # [-15.0, -5.0, 5.0, 15.0]
print([v - mean for v in test])   # [75.0]
```

Havde du brugt `sum(values) / len(values)`, ville testværdien 100 have været med til at forme træningsdataene. Reglen er: **del først**, beregn alt det, du har brug for, kun ud fra træningsdataene, og brug præcis det samme trin på testdataene.

?> Du skalerer dine features med den største værdi i dataene. Hvilken største værdi skal du bruge?
- Den største i hele datasættet
+ Den største i træningsdataene
- Den største i testdataene
hint: Hvad må modellen vide om testdataene?
why: Alt, der er beregnet ud fra data, er en del af modellen. Det skal komme fra træningsdataene, også selv om en testværdi så ender over 1.

## Andre måder at lække på

Leakage kan ske på andre måder end i forberedelsen:

- **Dubletter.** Hvis den samme række er i begge dele, har modellen allerede set svaret.
- **Features fra fremtiden.** Vil du forudsige, om en kunde opsiger, afslører en feature som "datoen, kontoen blev lukket" svaret. Den har du ikke, når du skal forudsige.
- **At kigge igen og igen.** Hvis du bliver ved med at ændre modellen, til testscoren stiger, tilpasser du den langsomt til testdataene. Justér på valideringsdata.

Du kan fjerne dubletter, før du deler:

```python
rows = [(95, "lemon"), (150, "orange"), (95, "lemon")]
unique = list(dict.fromkeys(rows))   # keeps the first of each, in order
print(unique)   # [(95, 'lemon'), (150, 'orange')]
```

?> Hvilken feature lækker svaret, når du vil forudsige, om en patient bliver indlagt på hospitalet i næste uge?
- Patientens alder
- Antal besøg sidste år
+ Afdelingen, patienten blev indlagt på i næste uge
hint: Hvilken af dem kender du ikke endnu, når du laver forudsigelsen?
why: Afdelingen findes først, når patienten er blevet indlagt, så den indeholder svaret.
