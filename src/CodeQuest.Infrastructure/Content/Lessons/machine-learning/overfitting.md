## Memorising is not learning

A model can score perfectly on its training data by simply storing it. This one predicts a new point by copying the answer of the closest training point:

```python
train = [(1, 2.5), (2, 3.5), (3, 6.5), (4, 7.5), (5, 10.5)]

def memoriser(x):
    nearest = min(train, key=lambda point: abs(point[0] - x))
    return nearest[1]

def line(x):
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

Each row is training error, then error on new data, both as mean squared error. The memoriser is perfect on what it has seen and poor on everything else. It learned the noise along with the pattern. That is **overfitting**.

?> Which model would you use?
- The memoriser, since its training error is 0
+ The line, since its error on new data is lower
- Either, the errors don't matter
- Neither, a training error above 0 means a broken model
hint: The point of a model is to answer questions it has not seen.
why: Only the error on unseen data says how the model will do in use. A training error above 0 is normal with noisy data.

## Spotting it

Hold some data back as a **validation set** and compare the two errors:

| Training error | Validation error | Diagnosis |
|---|---|---|
| high | high | underfitting: too simple |
| low | much higher | overfitting: memorising |
| low | about as low | a good fit |

A model that always answers the average is the opposite problem: too simple to see any pattern, so it is bad everywhere.

```python
ys = [2.5, 3.5, 6.5, 7.5, 10.5]
average = sum(ys) / len(ys)
print(f"{sum((y - average) ** 2 for y in ys) / len(ys):.2f}")    # 8.24
```

More flexibility (more features, more weights, smaller k) usually lowers the training error. The validation error falls for a while and then turns upwards.

?> Training error is 0.01 and validation error is 4.30. What is going on?
- Underfitting
+ Overfitting
- A good fit
- The data has no noise
hint: Look at the gap between the two.
why: Very low training error with a far higher validation error means the model has learned details that don't carry over.

## Regularisation

One way to rein a model in is to make big weights cost something. **L2 regularisation** adds the squared weights to the error that training minimises:

`sum of squared errors + lambda * (w1² + w2² + ...)`

`lambda` sets how strict the penalty is. For a line `y = w * x` the best `w` has a simple formula, with `lambda` in the denominator:

```python
xs = [1, 2, 3]
ys = [3, 5, 6.5]    # noisy: the real rule is y = 2x

for lam in (0, 2, 20):
    w = sum(x * y for x, y in zip(xs, ys)) / (sum(x * x for x in xs) + lam)
    print(lam, f"{w:.2f}")
```

```text
0 2.32
2 2.03
20 0.96
```

With no penalty the noise drags `w` up to 2.32. A small penalty pulls it back near 2. A large one crushes it and the model underfits. Penalties like this matter most when a model has many weights and little data.

?> What happens to the weights when lambda gets very large?
- They grow without limit
+ They shrink towards 0
- They stay the same
- They all become 1
hint: Big weights are what the penalty charges for.
why: The penalty outweighs the errors, so small weights win. The model then ignores much of the data and underfits.

## Choosing lambda

No formula gives you the right `lambda`. Try several, **train on the training data**, and keep the one with the lowest validation error. Keep the test set for one final, honest measurement.

Other ways to fight overfitting are more training data, a simpler model, and **early stopping**: ending gradient descent when the validation error starts to rise.

In scikit-learn, `Ridge` is linear regression with an L2 penalty, and `alpha` is our lambda (this is not run in the app):

```python
from sklearn.linear_model import Ridge

model = Ridge(alpha=2, fit_intercept=False)    # a line through (0, 0), like ours
model.fit([[1], [2], [3]], [3, 5, 6.5])
print(f"{model.coef_[0]:.2f}")    # 2.03
```

?> Which data should you use to pick lambda?
- The training set
+ The validation set
- The test set
- Any set, the answer is the same
hint: One set is for fitting weights, and one is saved for the very end.
why: The training set would favour no penalty at all. Picking by the test set would make the final score too optimistic.
