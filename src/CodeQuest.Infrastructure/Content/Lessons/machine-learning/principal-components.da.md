## For mange kolonner

Data med mange features er svære at tegne og langsomme at lære af. Ofte følges features ad, som højde og armlængde, så få tal kan bære det meste af informationen.

?> Hvilket par er nemmest at erstatte med ét tal?
+ Temperatur i celsius og i fahrenheit
- Skostørrelse og yndlingsfarve
- To tilfældige terninger
hint: Hvilket par følges helt ad?
why: Det ene beregnes ud fra det andet, så den anden kolonne tilføjer intet nyt.

## Retningen med mest spredning

**Principal component analysis** (PCA) finder den retning, hvor dataene varierer mest, og derefter den næste retning vinkelret på den. Træk først gennemsnittet af hver feature fra.

```python
xs = [1, 2, 3]
ys = [2, 4, 6]
mx, my = sum(xs) / 3, sum(ys) / 3
print([(x - mx, y - my) for x, y in zip(xs, ys)])
```

Punkterne ligger på en linje, så én retning forklarer det hele.

?> Hvorfor trække gennemsnittet fra først?
- For at gøre alle værdier positive
+ Så retningerne beskriver, hvordan punkterne varierer omkring deres midte
- For at fjerne outliers
hint: PCA handler om spredning, ikke om placering.
why: Uden centrering ville den første retning mest pege derhen, hvor dataene ligger.

## Scorer og det, der går tabt

Hvert punkt **projiceres** ned på retningen og får én score. Den andel af variansen, retningen beholder, viser, hvor meget der udelades.

```python
points = [(-1, -2), (0, 0), (1, 2)]
dx, dy = 1 / 5**0.5, 2 / 5**0.5
print([round(x * dx + y * dy, 2) for x, y in points])   # [-2.24, 0.0, 2.24]
```

?> Den første komponent forklarer 98 % af variansen i to features. Hvad følger deraf?
- Modellen er 98 % præcis
+ Ét tal beholder det meste af spredningen, og 2 % smides væk
- Den ene feature kan slettes uden forskel
hint: Varians er spredning, ikke præcision.
why: Komponenten blander begge features. Den beholder det meste af variationen, men lover intet om forudsigelser.

## Skalér først, og scikit-learn

En feature, der måles i store tal, har stor varians og tager over. Standardisér, når enhederne er forskellige. Tilpas kun PCA til træningsdataene.

```python
from sklearn.decomposition import PCA

X = [[1, 2], [2, 4], [3, 6]]
pca = PCA(n_components=1).fit(X)
print(pca.explained_variance_ratio_.round(2))   # [1.]
```

Det køres ikke i appen.

?> To nogenlunde lige store længder gemmes, den ene i millimeter og den anden i kilometer. Hvad sker der uden skalering?
+ Millimeterfeaturen dominerer den første komponent
- Begge tæller lige meget
- PCA nægter at køre
hint: Hvilken har de største tal?
why: Den samme længde skrevet i millimeter har en varians, der er en million millioner gange større.
