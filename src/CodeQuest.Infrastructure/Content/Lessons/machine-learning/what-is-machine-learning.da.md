## Regler du skriver, og regler der læres

I almindelig programmering skriver du selv reglen. Lad os sige, at du sorterer frugt efter vægt:

```python
def guess(weight):
    if weight > 120:
        return "orange"
    return "lemon"

print(guess(100))   # lemon
```

Det var dig, der valgte tallet 120. **Machine learning** vender det om: du giver programmet eksempler med de rigtige svar, og så finder det selv tallet (eller en meget større samling af tal) ud fra dem.

Det hjælper, når ingen kan skrive reglen i hånden. Prøv at skrive præcise regler for at finde en kat på et foto. Det er langt lettere at samle fotos og sige, hvilke der viser en kat.

?> Hvilket af disse er machine learning?
- Et program, der lægger 25 % moms på en pris med en formel, du har skrevet
+ Et program, der ser på tusindvis af mails mærket spam eller ikke spam og finder ud af, hvordan nye skal sorteres
- Et program, der sorterer en liste af navne alfabetisk
hint: Hvor kommer reglen fra: fra en programmør eller fra eksempler?
why: Spamfilteret får sin regel fra eksempler med svar. I de to andre har et menneske allerede bestemt præcis, hvad der skal beregnes.

## Eksempler, features og labels

De data, et program lærer af, er en samling **eksempler**, ligesom rækker i en tabel:

```python
examples = [
    # weight in grams, peel thickness in mm, fruit
    (95, 3, "lemon"),
    (110, 4, "lemon"),
    (150, 5, "orange"),
    (170, 6, "orange"),
]

for weight, peel, fruit in examples:
    features = [weight, peel]
    label = fruit
    print(features, "->", label)
```

**Features** er de input, du kender: her vægt og skrællens tykkelse. **Labelen** er det svar, du vil forudsige: hvilken slags frugt det er.

Hvis labelen er en kategori (citron eller appelsin), kaldes opgaven **klassifikation**. Hvis den er et tal (frugtens pris), kaldes den **regression**. Begge lærer af eksempler med svar, og det kaldes **supervised learning**.

?> Du vil forudsige temperaturen i morgen i grader ud fra luftfugtigheden og lufttrykket i dag. Hvad er labelen?
- Luftfugtigheden i dag
- Lufttrykket i dag
+ Temperaturen i morgen
hint: Labelen er det, du vil have programmet til at fortælle dig.
why: Luftfugtighed og lufttryk er features. Temperaturen er svaret, der skal forudsiges, og da det er et tal, er det regression.

## At lære en regel

Her er nok den mindste lærende algoritme, der findes. Den finder gennemsnitsvægten for hver frugt og sætter grænsen midt imellem:

```python
lemons = [95, 110, 101]
oranges = [150, 170, 160]

def mean(values):
    return sum(values) / len(values)

threshold = (mean(lemons) + mean(oranges)) / 2
print(f"{threshold:.1f}")   # 131.0

def predict(weight):
    return "orange" if weight > threshold else "lemon"

print(predict(120))   # lemon
```

Ingen har skrevet 131. Tallet kom fra dataene, og andre eksempler ville give et andet tal. Den lærte værdi sammen med måden, den bruges på, kaldes **modellen**.

?> Med den samme kode, hvad er grænsen, hvis `lemons = [100, 100]` og `oranges = [140, 160]`?
- `120.0`
+ `125.0`
- `150.0`
hint: Regn hvert gennemsnit ud først, og tag så tallet midt imellem.
why: Gennemsnittene er 100 og 150. Midt imellem dem ligger 125.

## Træning og forudsigelse

Machine learning foregår i to faser. **Træning** bruger eksempler med labels til at bygge modellen. **Forudsigelse** (også kaldet inference) bruger den færdige model på nye eksempler uden label.

Det populære bibliotek **scikit-learn** følger samme mønster med `fit` og `predict`. Denne kodestump bliver ikke kørt i appen:

```python
from sklearn.tree import DecisionTreeClassifier

X = [[95], [110], [101], [150], [170], [160]]   # features
y = ["lemon", "lemon", "lemon", "orange", "orange", "orange"]

model = DecisionTreeClassifier()
model.fit(X, y)                          # training
print(model.predict([[120], [155]]))     # ['lemon' 'orange']
```

En model er kun så god som sine eksempler. Hvis alle de citroner, du trænede på, var små, vil en kæmpe citron sandsynligvis blive kaldt en appelsin. Modellen ved intet om frugt ud over de tal, du har vist den.

?> Hvilken linje i kodestumpen er selve træningen?
+ `model.fit(X, y)`
- `model = DecisionTreeClassifier()`
- `model.predict([[120], [155]])`
hint: Træning er det trin, hvor modellen ser både features og labels.
why: `fit` lærer af `X` og `y`. Linjen før opretter bare en tom model, og `predict` bruger den trænede.
