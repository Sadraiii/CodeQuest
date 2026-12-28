## A line as a model

**Regression** means predicting a number: a price, a temperature, a test score. The simplest regression model is a straight line:

```python
def predict(x, slope, intercept):
    return slope * x + intercept

print(f"{predict(3, 4, 50):.1f}")   # 62.0
```

Here `x` is the feature (say, hours studied) and the result is the predicted label (the score). The **slope** says how much the prediction changes when `x` goes up by 1. The **intercept** is the prediction when `x` is 0. These two numbers are all the model knows. Training means choosing them.

?> With `slope = 5` and `intercept = 40`, what does the model predict for `x = 6`?
- `45`
+ `70`
- `270`
hint: Multiply first, then add.
why: `5 * 6 + 40` is `70`.

## How wrong is the line?

For each example, the **residual** is the true value minus the predicted value. To judge the whole line, square the residuals and take the average. This is the **mean squared error** (MSE).

```python
xs = [1, 2, 3, 4, 5]
ys = [52, 55, 61, 64, 68]

def mse(slope, intercept):
    errors = [y - (slope * x + intercept) for x, y in zip(xs, ys)]
    return sum(e * e for e in errors) / len(errors)

print(f"{mse(5, 45):.2f}")       # 2.00
print(f"{mse(4.1, 47.7):.2f}")   # 0.38
```

The second line has the smaller MSE, so it fits these points better. Squaring does two things: positive and negative misses can't cancel out, and one big miss costs much more than several small ones.

The square root of the MSE is the **RMSE**, which is in the same unit as `y`. An RMSE of 0.62 means the line is typically off by about 0.62 points.

?> Two residuals are `3` and `-3`. What is the MSE?
- `0`
- `3`
+ `9`
hint: Square each residual before you average.
why: Both squares are `9`, so their average is `9`.

## Finding the best line

For a line with one feature there is a formula for the slope and intercept with the lowest possible MSE. It is called **least squares**.

```python
def fit(xs, ys):
    mean_x = sum(xs) / len(xs)
    mean_y = sum(ys) / len(ys)
    top = sum((x - mean_x) * (y - mean_y) for x, y in zip(xs, ys))
    bottom = sum((x - mean_x) ** 2 for x in xs)
    slope = top / bottom
    intercept = mean_y - slope * mean_x
    return slope, intercept

slope, intercept = fit([1, 2, 3, 4, 5], [52, 55, 61, 64, 68])
print(f"{slope:.2f} {intercept:.2f}")   # 4.10 47.70
```

`top` is positive when `x` and `y` tend to rise together, and negative when one falls as the other rises. The last line of the maths makes sure the fitted line passes through the point of averages, `(mean_x, mean_y)`.

The formula needs at least two different `x` values. If they are all the same, `bottom` is zero.

?> When `x` goes up, `y` tends to go down. What sign does the slope get?
- Positive
+ Negative
- It is always zero
hint: Picture the line through the points.
why: A line that falls from left to right has a negative slope.

## The same in scikit-learn

Libraries do this for you, also with many features at once. This snippet is not run in the app, because the app has no scikit-learn:

```python
from sklearn.linear_model import LinearRegression

model = LinearRegression()
model.fit([[1], [2], [3], [4], [5]], [52, 55, 61, 64, 68])
print(f"{model.coef_[0]:.2f} {model.intercept_:.2f}")   # 4.10 47.70
print(f"{model.predict([[6]])[0]:.2f}")                 # 72.30
```

Each example is its own list of features, which is why `X` is a list of lists. Be careful with predictions far outside the training data: the line keeps going forever, even where real scores stop at 100.

?> Why is `X` written as `[[1], [2], [3], [4], [5]]` and not `[1, 2, 3, 4, 5]`?
+ Each example is a list of its features, even when there is only one
- The inner brackets make the numbers floats
- scikit-learn counts examples from the brackets and ignores the numbers
hint: What would one example look like if it had both hours studied and hours slept?
why: `X` has one row per example and one column per feature. With one feature, each row is a list with one number.
