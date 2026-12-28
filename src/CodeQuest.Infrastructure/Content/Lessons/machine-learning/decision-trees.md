## A tree of questions

A **decision tree** predicts by asking yes/no questions until it reaches an answer. You have already written one, as nested `if` statements:

```python
def predict(hours_studied, hours_slept):
    if hours_studied <= 3.5:
        return "fail"
    if hours_slept <= 4.5:
        return "fail"
    return "pass"

print(predict(6, 8))    # pass
print(predict(6, 3))    # fail
```

Each question is a **node**, and each final answer is a **leaf**. The difference in machine learning is that the computer picks the questions and thresholds from the training data.

?> What does `predict(2, 9)` return?
- `"pass"`
+ `"fail"`
- `None`
- `9`
hint: Start at the first question.
why: 2 is at most 3.5, so the first `if` returns "fail" and sleep is never asked about.

## Gini impurity

A good question splits the data into groups that are each mostly one class. **Gini impurity** measures how mixed a group is: take 1 and subtract the square of each class's share.

```python
def gini(labels):
    total = len(labels)
    return 1 - sum((labels.count(c) / total) ** 2 for c in set(labels))

print(f"{gini(['pass', 'pass', 'pass', 'pass']):.3f}")    # 0.000
print(f"{gini(['pass', 'pass', 'pass', 'fail']):.3f}")    # 0.375
print(f"{gini(['pass', 'pass', 'fail', 'fail']):.3f}")    # 0.500
```

0 means **pure**: everyone has the same label. With two classes, the most mixed group scores 0.5.

?> Which group has the lowest Gini impurity?
- 5 pass, 5 fail
+ 9 pass, 1 fail
- 6 pass, 4 fail
- 7 pass, 3 fail
hint: Which group is closest to being all one class?
why: 9 to 1 gives 1 - 0.81 - 0.01 = 0.18, the lowest of the four.

## Finding the best split

For a number feature, try a threshold halfway between each pair of neighbouring values. Score each split by the impurity of the two sides, weighted by their size, and keep the lowest.

```python
def gini(labels):
    total = len(labels)
    return 1 - sum((labels.count(c) / total) ** 2 for c in set(labels))

hours = [1, 2, 3, 4, 5, 6]
result = ["fail", "fail", "fail", "pass", "fail", "pass"]

for i in range(1, len(hours)):
    threshold = (hours[i - 1] + hours[i]) / 2
    left, right = result[:i], result[i:]
    score = (len(left) * gini(left) + len(right) * gini(right)) / len(result)
    print(threshold, f"{score:.3f}")
```

```text
1.5 0.400
2.5 0.333
3.5 0.222
4.5 0.417
5.5 0.267
```

The winner is `hours <= 3.5`. This short loop works because the values are already sorted and all different. With several features, the tree tries every feature and takes the best split of all.

?> Why weight each side by its size?
- To make the numbers bigger
+ So a tiny pure group can't outweigh a large mixed one
- Because Gini only works on large groups
- To sort the data
hint: Think of a split that puts one example alone on one side.
why: A single example is always pure. Weighting by size stops that from counting as much as a large group.

## Growing and stopping

The tree then repeats the search inside each side, until a group is pure or a rule says stop. Left alone, it can keep splitting until it has memorised the training data, noise and all.

The usual brakes are a **maximum depth** (how many questions in a row) and a **minimum number of examples per leaf**. Choose them with validation data.

In scikit-learn (this is not run in the app):

```python
from sklearn.tree import DecisionTreeClassifier, export_text

hours = [[1], [2], [3], [4], [5], [6]]
result = ["fail", "fail", "fail", "pass", "fail", "pass"]

tree = DecisionTreeClassifier(max_depth=1, random_state=0)
tree.fit(hours, result)
print(export_text(tree, feature_names=["hours"]))
```

```text
|--- hours <= 3.50
|   |--- class: fail
|--- hours >  3.50
|   |--- class: pass
```

A single tree is easy to read. A **random forest** trains many different trees and combines their answers, which usually predicts better.

?> A tree with no depth limit scores 100% on training data and 70% on validation data. What should you try?
- Let it grow even deeper
+ Limit the depth or require more examples per leaf
- Remove the validation data
- Add the validation data to the accuracy
hint: The gap between the two scores is a familiar problem.
why: The tree is overfitting. Smaller trees have less room to memorise noise.
