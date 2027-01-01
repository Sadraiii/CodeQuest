## Too many columns

Data with many features is hard to draw and slow to learn from. Often the features move together, such as height and arm length, so a few numbers can carry most of the information.

?> Which pair is the easiest to replace with one number?
+ Temperature in Celsius and in Fahrenheit
- Shoe size and favourite colour
- Two random dice
hint: Which pair moves together perfectly?
why: One is computed from the other, so the second column adds nothing new.

## The direction of most spread

**Principal component analysis** (PCA) finds the direction in which the data varies the most, then the next direction at right angles to it. First subtract the mean of each feature.

```python
xs = [1, 2, 3]
ys = [2, 4, 6]
mx, my = sum(xs) / 3, sum(ys) / 3
print([(x - mx, y - my) for x, y in zip(xs, ys)])
```

These points lie on one line, so a single direction explains everything.

?> Why subtract the mean first?
- To make all values positive
+ So the directions describe how points vary around their centre
- To remove outliers
hint: PCA is about spread, not position.
why: Without centring, the first direction would mostly point at where the data sits.

## Scores and what is lost

Each point is **projected** onto the direction, giving one score. The share of variance that the direction keeps tells how much is left out.

```python
points = [(-1, -2), (0, 0), (1, 2)]
dx, dy = 1 / 5**0.5, 2 / 5**0.5
print([round(x * dx + y * dy, 2) for x, y in points])   # [-2.24, 0.0, 2.24]
```

?> The first component explains 98% of the variance in two features. What follows?
- The model is 98% accurate
+ One number keeps most of the spread, and 2% is dropped
- One feature can be deleted unchanged
hint: Variance is spread, not accuracy.
why: The component mixes both features. It keeps most of the variation, not a promise about predictions.

## Scale first, and scikit-learn

A feature measured in large units has a large variance and takes over. Standardise when units differ. Fit PCA on the training data only.

```python
from sklearn.decomposition import PCA

X = [[1, 2], [2, 4], [3, 6]]
pca = PCA(n_components=1).fit(X)
print(pca.explained_variance_ratio_.round(2))   # [1.]
```

This is not run in the app.

?> Two similar lengths are stored, one in millimetres and one in kilometres. What happens without scaling?
+ The millimetre feature dominates the first component
- Both count equally
- PCA refuses to run
hint: Which one has the bigger numbers?
why: The same length written in millimetres has a variance a million million times larger.
