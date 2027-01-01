## Spørg naboerne

Vil du klassificere et nyt eksempel, kan du finde det kendte eksempel, der ligner mest, og kopiere dets label. Det er **nearest neighbours** (nærmeste naboer), og "ligner mest" betyder kortest afstand.

Med to features er hvert eksempel et punkt. Afstanden i lige linje mellem to punkter kommer fra Pythagoras, og Python har den indbygget som `math.dist`:

```python
import math

print(math.dist((0, 0), (3, 4)))   # 5.0
print(math.sqrt((3 - 0) ** 2 + (4 - 0) ** 2))   # 5.0
```

Den samme funktion virker med tre features eller tredive.

?> Hvad er `math.dist((1, 1), (4, 5))`?
- `7.0`
+ `5.0`
- `25.0`
hint: Forskellene er 3 og 4. Sæt dem i anden, læg dem sammen, og tag så kvadratroden.
why: 9 + 16 = 25, og kvadratroden af 25 er 5.

## Én nabo

Her er nogle observationer af stjerner, hver med to målinger og en slags:

```python
import math

known = [
    ((1.0, 1.0), "dwarf"),
    ((2.0, 1.5), "dwarf"),
    ((6.0, 7.0), "giant"),
    ((7.0, 6.0), "giant"),
]

def nearest(point):
    return min(known, key=lambda item: math.dist(point, item[0]))

print(nearest((6.5, 5.5)))   # ((7.0, 6.0), 'giant')
```

`min` med en `key` vælger det element, der har den mindste afstand. Læg mærke til, at der ikke er noget rigtigt træningstrin: modellen gemmer bare eksemplerne og laver arbejdet, når du spørger.

?> Hvornår laver nearest neighbours det meste af sit arbejde?
- Under træningen, hvor den beregner en formel ud fra dataene
- Den laver intet arbejde, den gætter tilfældigt
+ Når den forudsiger, hvor den sammenligner det nye eksempel med de gemte
hint: Se på, hvad `nearest` gør, hver gang du kalder den.
why: Hver forudsigelse måler afstanden til de gemte eksempler. Med mange data kan det være langsomt, og biblioteker bruger smarte datastrukturer til at gøre det hurtigere.

## k naboer stemmer

Én nabo kan narre dig: et enkelt eksempel med forkert label bestemmer alt i sin nærhed. Derfor spørger du de **k** nærmeste og lader flertallet bestemme:

```python
import math
from collections import Counter

known = [
    ((1.0, 1.0), "dwarf"),
    ((2.0, 1.5), "dwarf"),
    ((3.0, 2.5), "giant"),   # an odd one out
    ((6.0, 7.0), "giant"),
    ((7.0, 6.0), "giant"),
]

def knn(point, k):
    closest = sorted(known, key=lambda item: math.dist(point, item[0]))[:k]
    votes = Counter(label for _, label in closest)
    return votes.most_common(1)[0][0]

print(knn((2.8, 2.2), 1))   # giant
print(knn((2.8, 2.2), 3))   # dwarf
```

Et lille k følger hvert lille bump i dataene. Et stort k glatter dem ud, og hvis k er lig med alle eksemplerne, får du bare den mest almindelige label. Prøv flere værdier af k på valideringsdata. Med to klasser undgår et ulige k, at afstemningen ender uafgjort.

?> Gør `knn` færdig: tag de `k` nærmeste punkter, og lad dem stemme.
```fill
def knn(point, k):
    closest = «sorted»(known, key=lambda item: math.dist(point, item[0]))[:«k»]
    votes = Counter(label for _, label in closest)
    return votes.«most_common»(1)[0][0]
```
decoy: max
decoy: 1
decoy: sort
hint: Sortér efter afstand, skær listen til, og tæl etiketterne.
why: `sorted` sætter de nærmeste først, `[:k]` beholder k af dem, og `most_common(1)` vælger vinderetiketten.

## Skalér dine features

Afstanden lægger features sammen, som de er. Sig, at én feature er indkomst (omkring 500.000), og en anden er alder (omkring 40). En forskel på 1.000 i indkomst drukner en forskel på 30 år, selv om 30 år måske betyder langt mere.

Løsningen er at få features på en lignende skala, for eksempel mellem 0 og 1, ved hjælp af den mindste og største værdi i **træningsdataene**:

```python
ages = [20, 40, 60]
low, high = min(ages), max(ages)
print([(a - low) / (high - low) for a in ages])   # [0.0, 0.5, 1.0]
```

I scikit-learn er klassifikatoren lavet på forhånd. Den bruger k = 5, medmindre du siger andet. Hvis det k'te nærmeste eksempel og det næste ligger lige langt væk, men har forskellige labels, kan svaret afhænge af rækkefølgen i træningsdataene. Denne kodestump bliver ikke kørt i appen:

```python
from sklearn.neighbors import KNeighborsClassifier

X = [[1.0, 1.0], [2.0, 1.5], [3.0, 2.5], [6.0, 7.0], [7.0, 6.0]]
y = ["dwarf", "dwarf", "giant", "giant", "giant"]

model = KNeighborsClassifier(n_neighbors=3)
model.fit(X, y)
print(model.predict([[2.8, 2.2]]))   # ['dwarf']
```

?> Hvorfor skalere features, før du bruger nearest neighbours?
+ Så en feature med store tal ikke dominerer afstanden
- Så programmet bruger mindre hukommelse
- Så labels bliver til tal
hint: Tænk på indkomst og alder i den samme afstand.
why: Afstanden regner et skridt på 1 i enhver feature for lige stort. Skalering gør skridtene sammenlignelige.
