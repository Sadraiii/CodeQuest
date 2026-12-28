## Én neuron

Et neuralt netværk er bygget af små enheder, der kaldes **neuroner** (eller knuder). En neuron ganger hvert input med en **vægt**, lægger dem sammen og lægger en **bias** til:

```python
def neuron(inputs, weights, bias):
    return sum(x * w for x, w in zip(inputs, weights)) + bias

print(f"{neuron([2.0, 3.0], [0.5, -1.0], 1.0):.1f}")   # -1.0
```

Det er den samme vægtede sum, du mødte i lineær og logistisk regression. Vægtene og bias er det, træningen justerer.

?> Hvad er output for inputs `[1, 4]`, vægte `[3, 0.5]` og bias `-2`?
- `5`
- `7`
+ `3`
- `1`
hint: Gang parvis, læg sammen, og læg så bias til.
why: 1 * 3 + 4 * 0.5 = 5, og 5 + (-2) = 3.

## Aktiveringsfunktioner

Efter summen sender en neuron resultatet gennem en **aktiveringsfunktion**. To almindelige:

- **ReLU**: `max(0, z)`. Negative værdier bliver 0, positive værdier går uændret igennem.
- **Sigmoid**: `1 / (1 + e^-z)`. Klemmer ethvert tal ind mellem 0 og 1.

```python
import math

def relu(z):
    return max(0.0, z)

def sigmoid(z):
    return 1 / (1 + math.exp(-z))

print(relu(-3), relu(2.5))           # 0.0 2.5
print(f"{sigmoid(0):.2f} {sigmoid(2):.2f}")   # 0.50 0.88
```

Hvorfor gøre det? En vægtet sum af vægtede summer er stadig bare en vægtet sum. Uden en aktivering imellem kunne hundrede lag kun tegne de samme lige grænser som ét.

?> Hvad er `relu(-7)`?
+ `0`
- `-7`
- `7`
- `0.5`
hint: ReLU er `max(0, z)`.
why: `max(0, -7)` er 0.

## Lag og forward pass

Neuroner er ordnet i **lag**. Hver neuron i et lag læser outputtene fra laget før. Lagene mellem input og output kaldes **skjulte lag**. At beregne output ud fra input, lag for lag, kaldes et **forward pass**.

"Præcis én af to kontakter er tændt" (XOR) kan ikke skilles med én lige linje. Et skjult lag med to neuroner løser det. Her er vægtene valgt i hånden:

```python
def relu(z):
    return max(0, z)

def network(a, b):
    h1 = relu(a + b)          # hvor mange er tændt
    h2 = relu(a + b - 1)      # slår kun ud, hvis begge er tændt
    return h1 - 2 * h2

for a, b in [(0, 0), (0, 1), (1, 0), (1, 1)]:
    print(a, b, "->", network(a, b))
```

Outputtene er 0, 1, 1 og 0. De skjulte neuroner laver nye features, som output-neuronen kan kombinere.

?> Hvad er `h1` og `h2` i netværket ovenfor, når `a = 1` og `b = 1`?
- `h1 = 1`, `h2 = 1`
+ `h1 = 2`, `h2 = 1`
- `h1 = 2`, `h2 = 0`
- `h1 = 0`, `h2 = 2`
hint: Sæt 1 og 1 ind i begge formler.
why: h1 = relu(2) = 2 og h2 = relu(1) = 1, så outputtet er 2 - 2 * 1 = 0.

## Sådan læres vægtene

Rigtige netværk bliver ikke sat i hånden. Træningen starter med tilfældige vægte, kører et forward pass og måler **loss** (hvor forkert outputtet er). **Backpropagation** regner så ud, fra output tilbage mod input, hvor meget hver vægt bidrog til det loss. Gradient descent skubber hver vægt et lille skridt ned ad bakke. Gentag mange gange.

I scikit-learn (køres ikke i appen):

```python
from sklearn.neural_network import MLPClassifier

X = [[0, 0], [0, 1], [1, 0], [1, 1]]
y = [0, 1, 1, 0]
model = MLPClassifier(hidden_layer_sizes=(8,), solver="lbfgs", random_state=1)
model.fit(X, y)
print(model.predict(X))   # [0 1 1 0]
```

Netværk brillerer på store mængder data som billeder, lyd og tekst. Til en lille tabel er en lineær model eller et træ ofte lige så god og nemmere at forklare. Skalér også dine features her.

?> Hvad beregner backpropagation?
- Labels til testdata
- Hvor mange lag netværket skal have
+ Hvordan hver vægt påvirker loss
- Et tilfældigt startpunkt
hint: Gradient descent skal vide, hvilken vej der går ned ad bakke for hver vægt.
why: Den giver gradienten af loss med hensyn til hver vægt, og den bruger gradient descent til at opdatere dem.
