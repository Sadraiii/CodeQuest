## From a score to a probability

**Classification** means picking a category: spam or not, pass or fail. **Logistic regression** is a classification model, despite its name. It starts like linear regression, with a score:

`z = w * x + b`

The score can be any number, but a probability must be between 0 and 1. The **sigmoid** function squeezes the score into that range:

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

A large positive score gives a probability close to 1, a large negative score gives one close to 0, and a score of 0 gives exactly 0.5.

?> What is `sigmoid(0)`?
- `0`
+ `0.5`
- `1`
hint: `math.exp(0)` is `1`.
why: `1 / (1 + 1)` is `0.5`.

## Making a decision

Say a model estimates the chance of passing a test from hours studied, with `w = 1.5` and `b = -4`:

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

The **threshold** turns a probability into a decision. 0.5 is a common default, but you can move it. A spam filter might require 0.9 before it hides a mail, because losing a real mail is worse than seeing one spam.

?> A mail gets probability `0.7` of being spam, and the threshold is `0.9`. What happens?
+ It is kept, because `0.7` is below the threshold
- It is marked as spam, because `0.7` is above `0.5`
- Nothing can be decided
hint: Which number does the probability have to reach?
why: Only a probability of at least `0.9` counts as spam here.

## How it learns

Training looks for the `w` and `b` that give the true answers a high probability. The usual loss is **log loss**. For one example it is `-log(p)` when the answer is 1, and `-log(1 - p)` when it is 0:

```python
def log_loss(p, y):
    return -math.log(p) if y == 1 else -math.log(1 - p)

print(f"{log_loss(0.9, 1):.3f}")   # 0.105
print(f"{log_loss(0.1, 1):.3f}")   # 2.303
```

Being confidently wrong is expensive. To lower the average loss we use gradient descent. The gradients turn out to be simple: the average of `(p - y) * x` for `w`, and the average of `(p - y)` for `b`.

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

`-b / w` is where the score is 0, so the probability is 0.5. It is the **decision boundary**. After 1000 steps it sits at 3.3, between the last fail and the first pass, and with more training it creeps towards the middle, 3.5.

?> The true answer is 1. Which prediction gets the largest log loss?
- `0.9`
- `0.5`
+ `0.01`
hint: Which one is most sure of the wrong answer?
why: `0.01` says the answer is almost certainly 0, and it is 1.

## The same in scikit-learn

This snippet is not run in the app:

```python
from sklearn.linear_model import LogisticRegression

model = LogisticRegression()
model.fit([[1], [2], [3], [4], [5], [6]], [0, 0, 0, 1, 1, 1])
print(model.predict([[2], [5]]))                   # [0 1]
print(f"{model.predict_proba([[5]])[0][1]:.2f}")   # 0.84
```

`predict_proba` gives one probability per class, and `predict` picks the most likely one. scikit-learn applies **regularisation** by default, which holds the weights back, so its numbers differ from the loop above. A later lesson explains why that helps.

?> What does `predict_proba` return for one example here?
- Only the predicted class
+ One probability for class 0 and one for class 1
- The weight and the bias
hint: The snippet picks an item with `[0][1]`. What is left to pick from after `[0]`?
why: There is one row per example and one probability per class. `[0][1]` is the first example's probability of class 1.
