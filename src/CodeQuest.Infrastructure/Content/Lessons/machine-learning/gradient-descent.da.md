## Gå ned ad bakke

Mindste kvadraters metode giver en linje de bedste tal på én gang. De fleste modeller har ikke sådan en formel. I stedet starter de med et gæt og forbedrer det igen og igen.

**Loss** er et tal, der siger, hvor forkert modellen er, for eksempel MSE. Tag modellen `y = w * x` med en enkelt **vægt** `w`:

```python
xs = [1, 2, 3]
ys = [2, 4, 6]

def loss(w):
    return sum((w * x - y) ** 2 for x, y in zip(xs, ys)) / len(xs)

for w in [0, 1, 2, 3]:
    print(w, f"{loss(w):.2f}")
# 0 18.67
# 1 4.67
# 2 0.00
# 3 4.67
```

Tegner du loss som funktion af `w`, får du en skål med bunden ved `w = 2`. **Gradient descent** finder bunden ved at mærke, hvilken vej jorden hælder, og tage et skridt den modsatte vej.

?> I dette eksempel er `w` lig med `1`. Hvilken vej skal den flytte sig for at få lavere loss?
+ Op mod `2`
- Ned mod `0`
- Den skal ikke flytte sig
hint: Sammenlign loss ved `0` og ved `2`.
why: Loss er 4.67 ved `1`, 0 ved `2` og 18.67 ved `0`, så et større `w` hjælper.

## Gradienten

Hældningen på loss ved det nuværende `w` kaldes **gradienten**. For MSE af `y = w * x` er den gennemsnittet af `2 * (forudsigelse - facit) * x`:

```python
def gradient(w):
    return sum(2 * (w * x - y) * x for x, y in zip(xs, ys)) / len(xs)

w = 0.0
for step in range(3):
    w = w - 0.1 * gradient(w)
    print(f"{w:.4f}")
# 1.8667
# 1.9911
# 1.9994
```

En negativ gradient betyder, at loss falder, når `w` vokser, så når du trækker den fra, bliver `w` større. En positiv gradient skubber `w` nedad. Tæt på bunden er gradienten lille, så skridtene bliver kortere af sig selv.

?> Sæt træningsløkken i rækkefølge: start i 0, tag tre skridt nedad, og vis hvert af dem.
```order
w = 0.0
for step in range(3):
    w = w - 0.1 * gradient(w)
    print(f"{w:.4f}")
```
hint: `w` skal have en værdi, før den kan ændres, og du vil se den nye værdi.
why: Startværdien sættes én gang, og hver runde går først imod gradienten og udskriver derefter, hvor den nåede til.

## Learning rate

Tallet `0.1` ovenfor er **learning rate**. Den skalerer hvert skridt, og du vælger den før træningen.

```python
for rate in [0.01, 0.25]:
    w = 0.0
    for step in range(3):
        w -= rate * gradient(w)
        print(rate, f"{w:.2f}")
# 0.01 0.19
# 0.01 0.36
# 0.01 0.51
# 0.25 4.67
# 0.25 -1.56
# 0.25 6.74
```

Med `0.01` bevæger modellen sig den rigtige vej, men langsomt. Med `0.25` springer hvert skridt forbi bunden og lander længere væk end før. Det kaldes at **divergere**. Vokser din loss under træningen, så prøv en mindre learning rate.

?> Træningen kører, og loss bliver større for hvert skridt. Hvad er det mest fornuftige at prøve?
- En større learning rate
+ En mindre learning rate
- Flere skridt med de samme indstillinger
hint: Hvad skete der med `0.25`?
why: For lange skridt skyder forbi bunden, og flere af dem fører dig kun længere væk.

## To tal på én gang

En linje har en vægt og en **bias** (skæringen). De får hver deres gradient, og begge opdateres samtidig:

```python
def step(w, b, xs, ys, rate):
    n = len(xs)
    errors = [w * x + b - y for x, y in zip(xs, ys)]
    grad_w = 2 * sum(e * x for e, x in zip(errors, xs)) / n
    grad_b = 2 * sum(errors) / n
    return w - rate * grad_w, b - rate * grad_b
```

Beregn begge gradienter ud fra de samme fejl, før du ændrer noget. Når hvert skridt bruger alle data, som her, kaldes det **batch** gradient descent. Med store datasæt bruger man ofte en lille tilfældig del (en **mini-batch**) til hvert skridt.

scikit-learn har den samme idé i `SGDRegressor`, hvor SGD står for stochastic gradient descent. Den bliver ikke kørt i appen. Den er følsom over for skalaen på dine features, så skalér dem først:

```python
from sklearn.linear_model import SGDRegressor
from sklearn.pipeline import make_pipeline
from sklearn.preprocessing import StandardScaler

model = make_pipeline(StandardScaler(), SGDRegressor(random_state=0))
model.fit([[1], [2], [3], [4], [5]], [52, 55, 61, 64, 68])
print(model.predict([[6]]))   # tæt på 72
```

?> Hvorfor beregnes begge gradienter, før `w` eller `b` ændres?
- Det gør loopet kortere
+ Så begge gradienter måles ved samme `w` og `b`
- Fordi Python ikke kan ændre to variabler i én funktion
hint: Hvis `w` blev flyttet først, hvilken linje ville gradienten for `b` så blive målt på?
why: Hver gradient fortæller, hvilken vej der går nedad fra de nuværende `w` og `b`. Ændrede du den ene først, ville den anden blive målt fra et andet punkt.
