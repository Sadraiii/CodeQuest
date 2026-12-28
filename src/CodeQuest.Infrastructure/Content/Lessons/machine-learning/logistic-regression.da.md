## Fra score til sandsynlighed

**Klassifikation** betyder, at man vælger en kategori: spam eller ej, bestået eller dumpet. **Logistisk regression** er en model til klassifikation, trods navnet. Den starter ligesom lineær regression, med en score:

`z = w * x + b`

Scoren kan være et hvilket som helst tal, men en sandsynlighed skal ligge mellem 0 og 1. **Sigmoid**-funktionen presser scoren ind i det interval:

```python
import math

def sigmoid(z):
    return 1 / (1 + math.exp(-z))

for z in [-4, 0, 4]:
    print(z, f"{sigmoid(z):.3f}")
# -4 0.018
# 0 0.500
# 4 0.982
```

En stor positiv score giver en sandsynlighed tæt på 1, en stor negativ score giver en tæt på 0, og en score på 0 giver præcis 0,5.

?> Hvad er `sigmoid(0)`?
- `0`
+ `0.5`
- `1`
hint: `math.exp(0)` er `1`.
why: `1 / (1 + 1)` giver `0.5`.

## Træf en beslutning

Lad os sige, at en model vurderer chancen for at bestå en prøve ud fra antal læste timer, med `w = 1.5` og `b = -4`:

```python
def probability(hours):
    return sigmoid(1.5 * hours - 4)

for hours in [2, 3, 4]:
    p = probability(hours)
    label = "pass" if p >= 0.5 else "fail"
    print(hours, f"{p:.2f}", label)
# 2 0.27 fail
# 3 0.62 pass
# 4 0.88 pass
```

**Tærsklen** (threshold) laver en sandsynlighed om til en beslutning. 0,5 er et almindeligt udgangspunkt, men du kan flytte den. Et spamfilter kunne kræve 0,9, før det skjuler en mail, fordi det er værre at miste en rigtig mail end at se en spammail.

?> En mail får sandsynligheden `0.7` for at være spam, og tærsklen er `0.9`. Hvad sker der?
+ Den beholdes, fordi `0.7` er under tærsklen
- Den markeres som spam, fordi `0.7` er over `0.5`
- Man kan ikke afgøre noget
hint: Hvilket tal skal sandsynligheden nå op på?
why: Her tæller kun en sandsynlighed på mindst `0.9` som spam.

## Sådan lærer den

Træningen leder efter de `w` og `b`, der giver de rigtige svar en høj sandsynlighed. Den sædvanlige loss hedder **log loss**. For ét eksempel er den `-log(p)`, når svaret er 1, og `-log(1 - p)`, når det er 0:

```python
def log_loss(p, y):
    return -math.log(p) if y == 1 else -math.log(1 - p)

print(f"{log_loss(0.9, 1):.3f}")   # 0.105
print(f"{log_loss(0.1, 1):.3f}")   # 2.303
```

Det er dyrt at tage fejl og være sikker i sin sag. Vi sænker den gennemsnitlige loss med gradient descent. Gradienterne viser sig at være enkle: gennemsnittet af `(p - y) * x` for `w` og gennemsnittet af `(p - y)` for `b`.

```python
xs = [1, 2, 3, 4, 5, 6]
ys = [0, 0, 0, 1, 1, 1]
w, b = 0.0, 0.0
for _ in range(1000):
    errors = [sigmoid(w * x + b) - y for x, y in zip(xs, ys)]
    w -= 0.1 * sum(e * x for e, x in zip(errors, xs)) / len(xs)
    b -= 0.1 * sum(errors) / len(xs)
print(f"{-b / w:.1f}")   # 3.3
```

`-b / w` er der, hvor scoren er 0, så sandsynligheden er 0,5. Det er **beslutningsgrænsen**. Efter 1000 skridt ligger den ved 3,3, mellem den sidste dumpede og den første beståede, og med mere træning kryber den ind mod midten, 3,5.

?> Det rigtige svar er 1. Hvilken forudsigelse får den største log loss?
- `0.9`
- `0.5`
+ `0.01`
hint: Hvilken af dem er mest sikker på det forkerte svar?
why: `0.01` siger, at svaret næsten helt sikkert er 0, og det er 1.

## Det samme i scikit-learn

Dette eksempel bliver ikke kørt i appen:

```python
from sklearn.linear_model import LogisticRegression

model = LogisticRegression()
model.fit([[1], [2], [3], [4], [5], [6]], [0, 0, 0, 1, 1, 1])
print(model.predict([[2], [5]]))                   # [0 1]
print(f"{model.predict_proba([[5]])[0][1]:.2f}")   # 0.84
```

`predict_proba` giver en sandsynlighed for hver klasse, og `predict` vælger den mest sandsynlige. scikit-learn bruger **regularisering** som standard, hvilket holder vægtene tilbage, så tallene er anderledes end i loopet ovenfor. En senere lektion forklarer, hvorfor det hjælper.

?> Hvad returnerer `predict_proba` for ét eksempel her?
- Kun den forudsagte klasse
+ En sandsynlighed for klasse 0 og en for klasse 1
- Vægten og bias
hint: Koden vælger et element med `[0][1]`. Hvad er der at vælge imellem efter `[0]`?
why: Der er én række pr. eksempel og én sandsynlighed pr. klasse. `[0][1]` er det første eksempels sandsynlighed for klasse 1.
