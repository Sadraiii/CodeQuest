## Many opinions

An **ensemble** combines several models. If their mistakes differ, the majority is right more often than one alone.

```python
from collections import Counter

votes = ["spam", "ham", "spam"]
print(Counter(votes).most_common(1)[0][0])   # spam
```

?> When does voting help the most?
- When all models are copies of each other
+ When the models are decent and make different mistakes
- When the models are worse than guessing
hint: What happens if they all err on the same row?
why: Copies repeat the same error. Different errors get outvoted.

## Random forests

A **random forest** trains many decision trees. Each tree gets a random sample of the rows, drawn with replacement, and each split looks at a random part of the features. The trees vote, or their numbers are averaged.

```python
import random

random.seed(1)
rows = [1, 2, 3, 4, 5]
sample = random.choices(rows, k=len(rows))
print(len(sample), len(set(sample)) <= 5)    # 5 True
```

?> Why give each tree a different sample and random features?
- To make each tree as good as possible alone
+ So the trees differ and their errors partly cancel
- To use less memory
hint: Think about what voting needs.
why: Randomness makes the trees disagree in useful ways, which lowers the spread of the forest's predictions.

## Boosting

**Boosting** builds small models one after another. Each new one works on what the ones before got wrong.

```python
y = [10, 20, 30]
pred = [20, 20, 20]                       # start with the mean
errors = [t - p for t, p in zip(y, pred)]
print(errors)                             # [-10, 0, 10]
pred = [p + 0.5 * e for p, e in zip(pred, errors)]
print(pred)                               # [15.0, 20.0, 25.0]
```

Here the next small model is imagined to hit the errors exactly. Its answer is added in small steps.

?> What does the next tree in gradient boosting learn for squared error?
- The same targets again
+ The errors that are left
- Random labels
hint: Look at the second list.
why: For squared error, the leftover differences show the direction to improve.

## The price

Ensembles are often strong on tables of data, but slower and harder to explain than one tree. Too many boosting rounds can overfit. Check with cross-validation.

?> A boosted model gets better on training data and worse on validation data with each new round. What is happening?
+ Overfitting, so stop earlier
- The data is too clean
- The votes are tied
hint: The two scores move apart.
why: Later rounds fit noise. Stopping earlier or using smaller steps helps.
