## Walking downhill

Least squares gives a line its best numbers in one go. Most models have no such formula. Instead they start with a guess and improve it again and again.

The **loss** is a number that says how wrong the model is, for example the MSE. Take the model `y = w * x`, with a single **weight** `w`:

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

Plotted against `w`, the loss forms a bowl with its bottom at `w = 2`. **Gradient descent** finds the bottom by feeling which way the ground slopes and stepping the other way.

?> In this example, `w` is `1`. Which way should it move to lower the loss?
+ Up, towards `2`
- Down, towards `0`
- It should not move
hint: Compare the loss at `0` and at `2`.
why: The loss is 4.67 at `1`, 0 at `2` and 18.67 at `0`, so a larger `w` helps.

## The gradient

The slope of the loss at the current `w` is called the **gradient**. For the MSE of `y = w * x` it is the average of `2 * (prediction - truth) * x`:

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

A negative gradient means the loss falls as `w` grows, so subtracting it makes `w` bigger. A positive gradient pushes `w` down. Near the bottom the gradient is small, so the steps shrink by themselves.

?> Put the training loop in order: start at 0, then take three steps downhill and show each one.
```order
w = 0.0
for step in range(3):
    w = w - 0.1 * gradient(w)
    print(f"{w:.4f}")
```
hint: `w` needs a value before it can be changed, and you want to see the new value.
why: The start comes once, and every round first moves against the gradient and then prints where it got to.

## The learning rate

The `0.1` above is the **learning rate**. It scales every step, and you choose it before training.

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

With `0.01` the model moves the right way, but slowly. With `0.25` every step jumps past the bottom and lands further away than before. This is called **diverging**. If your loss grows during training, try a smaller learning rate.

?> Training is running and the loss gets bigger on every step. What is the most sensible thing to try?
- A larger learning rate
+ A smaller learning rate
- More steps with the same settings
hint: What happened with `0.25`?
why: Steps that are too long overshoot the bottom, and more of them only take you further away.

## Two numbers at once

A line has a weight and a **bias** (the intercept). Each gets its own gradient, and both are updated together:

```python
def step(w, b, xs, ys, rate):
    n = len(xs)
    errors = [w * x + b - y for x, y in zip(xs, ys)]
    grad_w = 2 * sum(e * x for e, x in zip(errors, xs)) / n
    grad_b = 2 * sum(errors) / n
    return w - rate * grad_w, b - rate * grad_b
```

Compute both gradients from the same errors before you change anything. A full pass over all the data, as here, is called **batch** gradient descent. With large data sets it is common to use a small random part (a **mini-batch**) for each step instead.

scikit-learn has this idea in `SGDRegressor`, where SGD stands for stochastic gradient descent. It is not run in the app. It is sensitive to the scale of the features, so scale them first:

```python
from sklearn.linear_model import SGDRegressor
from sklearn.pipeline import make_pipeline
from sklearn.preprocessing import StandardScaler

model = make_pipeline(StandardScaler(), SGDRegressor(random_state=0))
model.fit([[1], [2], [3], [4], [5]], [52, 55, 61, 64, 68])
print(model.predict([[6]]))   # close to 72
```

?> Why are both gradients computed before `w` or `b` changes?
- It makes the loop shorter
+ So both gradients are measured at the same `w` and `b`
- Because Python cannot change two variables in one function
hint: If `w` moved first, which line would the gradient for `b` be measured on?
why: Each gradient says which way is downhill from the current `w` and `b`. Changing one first would measure the other from a different point.
