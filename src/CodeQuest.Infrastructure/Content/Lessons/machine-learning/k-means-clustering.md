## Groups without labels

So far every example came with a **label**, the right answer. Often you only have features: for each hero, gold spent and quests finished, and nobody has said which "type" they are. Finding groups in such data is called **clustering**.

**k-means** is a classic way to do it. You choose `k`, the number of groups. Each group has a centre, called a **centroid**. Start with k centroids, then give every point to the nearest one:

```python
import math

points = [(1, 1), (2, 1), (1, 2), (8, 8), (9, 8), (8, 9)]
centroids = [(1, 1), (2, 1)]

def nearest(p):
    return min(range(len(centroids)), key=lambda i: math.dist(p, centroids[i]))

print([nearest(p) for p in points])   # [0, 1, 0, 1, 1, 1]
```

`math.dist` is the straight-line distance. The numbers are cluster indexes, not labels with a meaning: cluster 0 is just "the group around centroid 0".

?> Centroids are at `(0, 0)` and `(10, 0)`. Which cluster gets the point `(4, 0)`?
+ The one at `(0, 0)`
- The one at `(10, 0)`
- Both, half each
- Neither, it needs a label first
hint: Compare the two distances.
why: The point is 4 away from `(0, 0)` and 6 away from `(10, 0)`, so it joins the first cluster.

## Move the centroids, then repeat

The first grouping above is poor, because both starting centroids sat in the same corner. The fix is the second half of k-means: move each centroid to the **mean** of its points, then assign all points again. Repeat until nothing changes.

```python
import math

points = [(1, 1), (2, 1), (1, 2), (8, 8), (9, 8), (8, 9)]
centroids = [(1, 1), (2, 1)]

while True:
    groups = [[] for _ in centroids]
    for p in points:
        i = min(range(len(centroids)), key=lambda i: math.dist(p, centroids[i]))
        groups[i].append(p)
    new = [(sum(x for x, y in g) / len(g), sum(y for x, y in g) / len(g))
           for g in groups]
    if new == centroids:
        break
    centroids = new

for x, y in centroids:
    print(f"{x:.2f} {y:.2f}")
```

It prints `1.33 1.33` and `8.33 8.33`, one centroid in each clump. (If a group could end up empty, you would need to handle that, for example by keeping its old centroid.)

?> A cluster holds the points `(2, 4)`, `(4, 4)` and `(6, 1)`. Where does its centroid move?
- `(4, 4)`
+ `(4, 3)`
- `(12, 9)`
- `(6, 4)`
hint: Average the x values and the y values separately.
why: The x mean is (2 + 4 + 6) / 3 = 4 and the y mean is (4 + 4 + 1) / 3 = 3.

## How good, and how many?

To score a result, add up the squared distance from every point to its own centroid. This is called **inertia**. Lower means tighter clusters.

k-means always settles, but not always on the best answer: the result depends on where the centroids start. So libraries choose spread-out starting points (**k-means++**) or run several times and keep the lowest inertia.

Inertia also cannot pick `k` for you. More clusters almost always lower it, and with one cluster per point it is zero. A common trick is to plot inertia for k = 1, 2, 3, ... and look for the **elbow**, where adding clusters stops helping much. For the six points above:

| k | inertia |
|---|---------|
| 1 | 149.67 |
| 2 | 2.67 |
| 3 | 1.83 |

The big drop is from 1 to 2, so 2 is a sensible choice.

?> Why is "pick the k with the lowest inertia" a bad rule?
- Inertia can only be computed for k = 2
+ It favours as many clusters as possible
- Lower inertia means looser clusters
- k-means never finishes for large k
hint: What is the inertia when every point is its own cluster?
why: Inertia keeps falling as k grows and reaches zero with one cluster per point, which tells you nothing about the data.

## Watch the units, and scikit-learn

k-means works with distances, so a feature with big numbers drowns the others. If gold runs from 0 to 10000 and level from 1 to 10, gold decides almost everything. Scale the features first, for example by subtracting each feature's mean and dividing by its standard deviation.

It also works best on roughly round, compact groups. Long or curved shapes can be split in odd places. And it will return `k` clusters even if the data has no groups at all, so look at the result.

In scikit-learn the same idea looks like this (not run in the app):

```python
from sklearn.cluster import KMeans

points = [(1, 1), (2, 1), (1, 2), (8, 8), (9, 8), (8, 9)]
model = KMeans(n_clusters=2, n_init=10, random_state=0).fit(points)
print(model.labels_)          # which cluster each point got
print(model.cluster_centers_) # the centroids
print(f"{model.inertia_:.2f}")  # 2.67
```

?> You cluster heroes by gold (0 to 10000) and level (1 to 10) without scaling. What happens?
- Level dominates the distances
- Both features count equally
+ Gold dominates the distances
- k-means raises an error
hint: Which feature can differ by thousands?
why: A difference of thousands in gold is far larger than any difference in level, so the clusters are decided almost entirely by gold.
