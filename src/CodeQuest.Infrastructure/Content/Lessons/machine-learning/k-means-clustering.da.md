## Grupper uden labels

Indtil nu havde hvert eksempel en **label**, altså det rigtige svar. Ofte har du kun features: for hver helt, hvor meget guld der er brugt, og hvor mange quests der er klaret, og ingen har sagt, hvilken "type" helten er. At finde grupper i den slags data kaldes **clustering**.

**k-means** er en klassisk måde at gøre det på. Du vælger `k`, antallet af grupper. Hver gruppe har et midtpunkt, der kaldes en **centroid**. Start med k centroider, og giv så hvert punkt til den nærmeste:

```python
import math

points = [(1, 1), (2, 1), (1, 2), (8, 8), (9, 8), (8, 9)]
centroids = [(1, 1), (2, 1)]

def nearest(p):
    return min(range(len(centroids)), key=lambda i: math.dist(p, centroids[i]))

print([nearest(p) for p in points])   # [0, 1, 0, 1, 1, 1]
```

`math.dist` er afstanden i fugleflugt. Tallene er nummeret på en cluster, ikke labels med en betydning: cluster 0 er bare "gruppen omkring centroid 0".

?> Centroiderne ligger i `(0, 0)` og `(10, 0)`. Hvilken cluster får punktet `(4, 0)`?
+ Den ved `(0, 0)`
- Den ved `(10, 0)`
- Begge, halvt til hver
- Ingen af dem, det skal have en label først
hint: Sammenlign de to afstande.
why: Punktet er 4 væk fra `(0, 0)` og 6 væk fra `(10, 0)`, så det kommer med i den første cluster.

## Flyt centroiderne, og gentag

Den første inddeling ovenfor er dårlig, fordi begge startcentroider lå i samme hjørne. Løsningen er anden halvdel af k-means: flyt hver centroid til **gennemsnittet** af sine punkter, og fordel så alle punkter igen. Gentag, indtil intet ændrer sig.

```python
import math

points = [(1, 1), (2, 1), (1, 2), (8, 8), (9, 8), (8, 9)]
centroids = [(1, 1), (2, 1)]

while True:
    groups = [[] for _ in centroids]
    for p in points:
        i = min(range(len(centroids)), key=lambda i: math.dist(p, centroids[i]))
        groups[i].append(p)
    new = [(sum(x for x, y in g) / len(g), sum(y for x, y in g) / len(g))
           for g in groups]
    if new == centroids:
        break
    centroids = new

for x, y in centroids:
    print(f"{x:.2f} {y:.2f}")
```

Programmet udskriver `1.33 1.33` og `8.33 8.33`, én centroid i hver klump. (Hvis en gruppe kunne ende tom, skulle du håndtere det, for eksempel ved at beholde dens gamle centroid.)

?> En cluster indeholder punkterne `(2, 4)`, `(4, 4)` og `(6, 1)`. Hvor flytter dens centroid hen?
- `(4, 4)`
+ `(4, 3)`
- `(12, 9)`
- `(6, 4)`
hint: Tag gennemsnittet af x-værdierne og y-værdierne hver for sig.
why: Gennemsnittet af x er (2 + 4 + 6) / 3 = 4, og gennemsnittet af y er (4 + 4 + 1) / 3 = 3.

## Hvor godt, og hvor mange?

For at give et resultat en score lægger du den kvadrerede afstand fra hvert punkt til dets egen centroid sammen. Det kaldes **inertia**. Lavere betyder tættere clusters.

k-means falder altid til ro, men ikke altid på det bedste svar: resultatet afhænger af, hvor centroiderne starter. Derfor vælger biblioteker startpunkter, der ligger spredt (**k-means++**), eller kører flere gange og beholder den laveste inertia.

Inertia kan heller ikke vælge `k` for dig. Flere clusters sænker den næsten altid, og med én cluster pr. punkt er den nul. Et almindeligt trick er at tegne inertia for k = 1, 2, 3, ... og lede efter **albuen**, hvor flere clusters holder op med at hjælpe ret meget. For de seks punkter ovenfor:

| k | inertia |
|---|---------|
| 1 | 149.67 |
| 2 | 2.67 |
| 3 | 1.83 |

Det store fald er fra 1 til 2, så 2 er et fornuftigt valg.

?> Hvorfor er "vælg det k med lavest inertia" en dårlig regel?
- Inertia kan kun beregnes for k = 2
+ Den foretrækker så mange clusters som muligt
- Lavere inertia betyder løsere clusters
- k-means bliver aldrig færdig for store k
hint: Hvad er inertia, når hvert punkt er sin egen cluster?
why: Inertia bliver ved med at falde, når k vokser, og når nul med én cluster pr. punkt, og det fortæller intet om data.

## Pas på enhederne, og scikit-learn

k-means arbejder med afstande, så en feature med store tal overdøver de andre. Hvis guld går fra 0 til 10000 og level fra 1 til 10, bestemmer guldet næsten alt. Skalér features først, for eksempel ved at trække hver features gennemsnit fra og dividere med dens standardafvigelse.

Metoden virker også bedst på nogenlunde runde, kompakte grupper. Lange eller buede former kan blive delt mærkelige steder. Og den giver dig `k` clusters, selv om data slet ingen grupper har, så kig på resultatet.

I scikit-learn ser den samme idé sådan ud (køres ikke i appen):

```python
from sklearn.cluster import KMeans

points = [(1, 1), (2, 1), (1, 2), (8, 8), (9, 8), (8, 9)]
model = KMeans(n_clusters=2, n_init=10, random_state=0).fit(points)
print(model.labels_)          # hvilken cluster hvert punkt fik
print(model.cluster_centers_) # centroiderne
print(f"{model.inertia_:.2f}")  # 2.67
```

?> Du clusterer helte efter guld (0 til 10000) og level (1 til 10) uden at skalere. Hvad sker der?
- Level dominerer afstandene
- Begge features tæller lige meget
+ Guld dominerer afstandene
- k-means kaster en fejl
hint: Hvilken feature kan variere med flere tusinde?
why: En forskel på flere tusinde i guld er langt større end nogen forskel i level, så det er næsten kun guldet, der bestemmer clusterne.
