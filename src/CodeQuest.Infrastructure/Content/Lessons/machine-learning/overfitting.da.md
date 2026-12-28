## At huske er ikke at lære

En model kan få et perfekt resultat på sine træningsdata ved bare at gemme dem. Denne her forudsiger et nyt punkt ved at kopiere svaret fra det nærmeste punkt i træningsdata:

```python
train = [(1, 2.5), (2, 3.5), (3, 6.5), (4, 7.5), (5, 10.5)]

def memoriser(x):    # husker alt udenad
    nearest = min(train, key=lambda point: abs(point[0] - x))
    return nearest[1]

def line(x):    # en ret linje
    return 2 * x

def mse(model, data):
    return sum((y - model(x)) ** 2 for x, y in data) / len(data)

new = [(1.4, 2.8), (2.6, 5.2), (3.4, 6.8), (4.6, 9.2)]
for model in (memoriser, line):
    print(f"{mse(model, train):.2f} {mse(model, new):.2f}")
```

```text
0.00 0.89
0.25 0.00
```

Hver række viser fejlen på træningsdata og derefter fejlen på nye data, begge som mean squared error. Den, der husker udenad, er perfekt på det, den har set, og dårlig på alt andet. Den har lært støjen med sammen med mønsteret. Det kaldes **overfitting**.

?> Hvilken model vil du bruge?
- Den, der husker udenad, for dens træningsfejl er 0
+ Linjen, for dens fejl på nye data er lavest
- Lige meget, fejlene betyder ikke noget
- Ingen af dem, en træningsfejl over 0 betyder, at modellen er i stykker
hint: En model skal kunne svare på noget, den ikke har set.
why: Kun fejlen på usete data siger, hvordan modellen klarer sig i brug. En træningsfejl over 0 er helt normal, når der er støj i data.

## Sådan opdager du det

Hold noget data tilbage som **valideringsdata**, og sammenlign de to fejl:

| Træningsfejl | Valideringsfejl | Diagnose |
|---|---|---|
| høj | høj | underfitting: for simpel |
| lav | meget højere | overfitting: husker udenad |
| lav | omtrent lige så lav | et godt fit |

En model, der altid svarer med gennemsnittet, har det modsatte problem: den er for simpel til at se et mønster, så den er dårlig overalt.

```python
ys = [2.5, 3.5, 6.5, 7.5, 10.5]
average = sum(ys) / len(ys)    # gennemsnittet
print(f"{sum((y - average) ** 2 for y in ys) / len(ys):.2f}")    # 8.24
```

Mere fleksibilitet (flere features, flere vægte, mindre k) giver som regel en lavere træningsfejl. Valideringsfejlen falder et stykke tid og begynder så at stige.

?> Træningsfejlen er 0,01, og valideringsfejlen er 4,30. Hvad sker der?
- Underfitting
+ Overfitting
- Et godt fit
- Data har ingen støj
hint: Se på afstanden mellem de to.
why: En meget lav træningsfejl og en langt højere valideringsfejl betyder, at modellen har lært detaljer, som ikke gælder for nye data.

## Regularisering

Du kan holde en model i ave ved at lade store vægte koste noget. **L2-regularisering** lægger de kvadrerede vægte til den fejl, som træningen gør mindst mulig:

`summen af de kvadrerede fejl + lambda * (w1² + w2² + ...)`

`lambda` bestemmer, hvor hård straffen er. For en linje `y = w * x` har det bedste `w` en simpel formel med `lambda` i nævneren:

```python
xs = [1, 2, 3]
ys = [3, 5, 6.5]    # støj: den rigtige regel er y = 2x

for lam in (0, 2, 20):
    w = sum(x * y for x, y in zip(xs, ys)) / (sum(x * x for x in xs) + lam)
    print(lam, f"{w:.2f}")
```

```text
0 2.32
2 2.03
20 0.96
```

Uden straf trækker støjen `w` op på 2,32. En lille straf trækker den tilbage tæt på 2. En stor straf maser den ned, og så underfitter modellen. Den slags straf betyder mest, når en model har mange vægte og kun lidt data.

?> Hvad sker der med vægtene, når lambda bliver meget stor?
- De vokser uden grænse
+ De skrumper ned mod 0
- De ændrer sig ikke
- De bliver alle til 1
hint: Det er store vægte, straffen tager betaling for.
why: Straffen vejer tungere end fejlene, så små vægte vinder. Så ignorerer modellen en stor del af data og underfitter.

## Valg af lambda

Ingen formel giver dig den rigtige `lambda`. Prøv flere, **træn på træningsdata**, og behold den, der giver den laveste valideringsfejl. Gem testdata til én sidste, ærlig måling.

Du kan også bekæmpe overfitting med mere træningsdata, en simplere model og **early stopping**: du stopper gradient descent, når valideringsfejlen begynder at stige.

I scikit-learn er `Ridge` lineær regression med en L2-straf, og `alpha` er vores lambda (det køres ikke i appen):

```python
from sklearn.linear_model import Ridge

model = Ridge(alpha=2, fit_intercept=False)    # en linje gennem (0, 0), ligesom vores
model.fit([[1], [2], [3]], [3, 5, 6.5])
print(f"{model.coef_[0]:.2f}")    # 2.03
```

?> Hvilke data skal du bruge til at vælge lambda?
- Træningsdata
+ Valideringsdata
- Testdata
- Lige meget, svaret bliver det samme
hint: Ét datasæt bruges til at tilpasse vægtene, og ét gemmes til allersidst.
why: Træningsdata ville altid foretrække slet ingen straf. Vælger du efter testdata, bliver den endelige score for optimistisk.
