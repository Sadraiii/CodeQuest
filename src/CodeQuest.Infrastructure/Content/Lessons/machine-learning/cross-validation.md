## One split can mislead

A single test set is a small sample. A lucky or unlucky split moves the score, most of all when data is scarce.

```python
scores = [0.70, 0.90, 0.80, 0.60, 0.75]     # five different splits
print(round(sum(scores) / len(scores), 2))  # 0.75
print(round(max(scores) - min(scores), 2))  # 0.3
```

?> Two splits of the same data give 60% and 90%. What does that tell you?
- The model improved between runs
+ One split is too noisy to judge the model by
- The test set should be used for training
hint: Nothing changed except which rows were held back.
why: A large spread between splits means a single number can easily mislead.

## k folds

**k-fold cross-validation** cuts the data into k parts. Each part takes a turn as the test set while the others train. You report the mean of the k scores.

```python
data = list(range(6))
k = 3
for i in range(k):
    test = data[i::k]
    train = [x for x in data if x not in test]
    print(train, test)
```

?> With 5 folds, how many times is each row used for testing?
- Five times
- Never
+ Exactly once
hint: Each part takes one turn.
why: Every row sits in one fold, and that fold is the test set once. It trains in the other four rounds.

## Choosing settings

Settings such as k in nearest neighbours are chosen with cross-validation on the training data. Keep a final test set that you look at once. If you choose settings by the test score, the test no longer measures new data.

?> You try 20 settings and keep the one with the best test score. Why is that score too hopeful?
+ The choice was fitted to the test set
- 20 is too few settings
- Test scores are always random
hint: What did you use the test set for?
why: Picking the winner by test score lets the test set guide the model, which is leakage.

## In scikit-learn

The library does the rounds for you (not run in the app). Put scaling in a pipeline, so it is learned again inside every fold.

```python
from sklearn.model_selection import cross_val_score
from sklearn.neighbors import KNeighborsClassifier

X = [[i] for i in range(10)]
y = [0, 0, 0, 0, 0, 1, 1, 1, 1, 1]
scores = cross_val_score(KNeighborsClassifier(n_neighbors=3), X, y, cv=5)
print(len(scores))    # 5
```

?> Why learn the scaling inside each fold?
- It runs faster
+ So the fold being tested does not influence the scaling
- Folds need different units
hint: The test fold should be unseen.
why: Scaling fitted on all data carries information from the test fold into training.
