## Ask the neighbours

To classify a new example, find the known example that is most like it and copy its label. That is **nearest neighbours**, and "most like" means the shortest distance.

With two features, each example is a point. The straight-line distance between two points comes from Pythagoras, and Python has it built in as `math.dist`:

```python
import math

print(math.dist((0, 0), (3, 4)))   # 5.0
print(math.sqrt((3 - 0) ** 2 + (4 - 0) ** 2))   # 5.0
```

The same function works with three features or thirty.

?> What is `math.dist((1, 1), (4, 5))`?
- `7.0`
+ `5.0`
- `25.0`
hint: The differences are 3 and 4. Square them, add them, then take the square root.
why: 9 + 16 = 25, and the square root of 25 is 5.

## One neighbour

Here are some star sightings, each with two measurements and a kind:

```python
import math

known = [
    ((1.0, 1.0), "dwarf"),
    ((2.0, 1.5), "dwarf"),
    ((6.0, 7.0), "giant"),
    ((7.0, 6.0), "giant"),
]

def nearest(point):
    return min(known, key=lambda item: math.dist(point, item[0]))

print(nearest((6.5, 5.5)))   # ((7.0, 6.0), 'giant')
```

`min` with a `key` picks the item with the smallest distance. Notice there is no real training step: the model simply keeps the examples and does the work when you ask.

?> Where does nearest neighbours do most of its work?
- While training, when it computes a formula from the data
- It does no work, it guesses at random
+ While predicting, when it compares the new example with the stored ones
hint: Look at what `nearest` does each time you call it.
why: Every prediction measures the distance to the stored examples. With a lot of data this can be slow, and libraries use clever data structures to speed it up.

## k neighbours vote

One neighbour can mislead you: a single wrongly labelled example decides everything near it. So you ask the **k** closest ones and take the majority:

```python
import math
from collections import Counter

known = [
    ((1.0, 1.0), "dwarf"),
    ((2.0, 1.5), "dwarf"),
    ((3.0, 2.5), "giant"),   # an odd one out
    ((6.0, 7.0), "giant"),
    ((7.0, 6.0), "giant"),
]

def knn(point, k):
    closest = sorted(known, key=lambda item: math.dist(point, item[0]))[:k]
    votes = Counter(label for _, label in closest)
    return votes.most_common(1)[0][0]

print(knn((2.8, 2.2), 1))   # giant
print(knn((2.8, 2.2), 3))   # dwarf
```

A small k follows every bump in the data. A large k smooths them out, and with k equal to all the data you just get the most common label. Try several values of k on validation data. With two classes, an odd k avoids a tied vote.

?> Finish `knn`: take the `k` closest points and let them vote.
```fill
def knn(point, k):
    closest = «sorted»(known, key=lambda item: math.dist(point, item[0]))[:«k»]
    votes = Counter(label for _, label in closest)
    return votes.«most_common»(1)[0][0]
```
decoy: max
decoy: 1
decoy: sort
hint: Order by distance, cut the list, count the labels.
why: `sorted` puts the closest first, `[:k]` keeps k of them and `most_common(1)` picks the winning label.

## Scale your features

Distance adds up the features as they are. Suppose one feature is income (around 500,000) and another is age (around 40). A difference of 1,000 in income drowns a difference of 30 years, although 30 years may matter much more.

The fix is to put the features on a similar scale, for example between 0 and 1, using the smallest and largest value in the **training** data:

```python
ages = [20, 40, 60]
low, high = min(ages), max(ages)
print([(a - low) / (high - low) for a in ages])   # [0.0, 0.5, 1.0]
```

In scikit-learn the classifier is ready-made. It uses k = 5 unless you say otherwise. If the k-th closest example and the next one are equally far away but have different labels, the answer can depend on the order of the training data. This snippet is not run in the app:

```python
from sklearn.neighbors import KNeighborsClassifier

X = [[1.0, 1.0], [2.0, 1.5], [3.0, 2.5], [6.0, 7.0], [7.0, 6.0]]
y = ["dwarf", "dwarf", "giant", "giant", "giant"]

model = KNeighborsClassifier(n_neighbors=3)
model.fit(X, y)
print(model.predict([[2.8, 2.2]]))   # ['dwarf']
```

?> Why scale the features before using nearest neighbours?
+ So a feature with large numbers does not dominate the distance
- So the program uses less memory
- So the labels become numbers
hint: Think about income and age in the same distance.
why: The distance treats a step of 1 in any feature as equally big. Scaling makes the steps comparable.
