## When accuracy misleads

**Accuracy** is the share of predictions that are right. It is easy to read, and easy to be fooled by.

Say 10 out of 100 emails are spam. This "model" never looks at the email:

```python
actual = ["spam"] * 10 + ["ham"] * 90
predicted = ["ham"] * 100

correct = sum(a == p for a, p in zip(actual, predicted))
print(f"{correct / len(actual):.2f}")    # 0.90
```

It scores 90% and catches no spam at all. When one class is much rarer than the other (**imbalanced** data), accuracy mostly tells you about the common class.

?> Only 1 in 100 transactions is fraud. A model always answers "not fraud". What is its accuracy?
- 1%
- 50%
+ 99%
- 0%
hint: Count how many of 100 answers are correct.
why: It is right on all 99 honest transactions and wrong on the one fraud, so 99%, while being useless for finding fraud.

## The confusion matrix

To see *how* a model is wrong, pick the class you are looking for and call it **positive** (here: spam). Each prediction then lands in one of four boxes:

| | predicted spam | predicted ham |
|---|---|---|
| **actually spam** | true positive (TP) | false negative (FN) |
| **actually ham** | false positive (FP) | true negative (TN) |

The second word is what the model said. The first says whether it was right.

```python
actual    = [1, 1, 1, 0, 0, 0, 0, 0]   # 1 = spam
predicted = [1, 1, 0, 1, 0, 0, 0, 0]

pairs = list(zip(actual, predicted))
tp = pairs.count((1, 1))
fn = pairs.count((1, 0))
fp = pairs.count((0, 1))
tn = pairs.count((0, 0))
print(tp, fn, fp, tn)    # 2 1 1 4
```

?> A real email from your boss lands in the spam folder. Which box is that?
- True positive
+ False positive
- False negative
- True negative
hint: What did the model say, and was it right?
why: The model said "spam" (positive) and that was wrong (false): a false positive.

## Precision and recall

Two questions matter for the positive class:

- **Precision**: of everything the model flagged, how much really was spam? `TP / (TP + FP)`
- **Recall**: of all the real spam, how much did the model catch? `TP / (TP + FN)`

A filter is tested on 100 emails and finds TP = 8, FN = 2, FP = 4, TN = 86:

```python
tp, fn, fp, tn = 8, 2, 4, 86

accuracy = (tp + tn) / (tp + tn + fp + fn)
precision = tp / (tp + fp)
recall = tp / (tp + fn)
print(f"{accuracy:.2f} {precision:.2f} {recall:.2f}")    # 0.94 0.67 0.80
```

If the model never says "positive", `TP + FP` is 0 and precision would divide by zero. Your code has to decide what to show then, often 0.

?> A test must not miss sick patients, even if some healthy ones get a second check. Which number matters most?
- Precision
+ Recall
- The number of true negatives
- The number of healthy patients
hint: Missing a sick patient is a false negative. Which formula has FN in it?
why: Recall is TP / (TP + FN), so it drops every time a sick patient is missed.

## The trade-off

Many models give a score, and you choose the **threshold** above which the answer is "positive". Moving it trades one kind of mistake for the other:

```python
scores = [0.95, 0.90, 0.75, 0.60, 0.55, 0.40, 0.35, 0.10]
actual = [1, 1, 1, 0, 1, 0, 1, 0]

for threshold in (0.3, 0.5, 0.8):
    predicted = [int(s >= threshold) for s in scores]
    tp = sum(a == 1 and p == 1 for a, p in zip(actual, predicted))
    print(threshold, f"{tp / sum(predicted):.2f} {tp / sum(actual):.2f}")
```

```text
0.3 0.71 1.00
0.5 0.80 0.80
0.8 1.00 0.40
```

The columns are threshold, precision and recall. A higher threshold makes the model more careful. The **F1 score**, `2 * precision * recall / (precision + recall)`, combines the two into one number that is low if either one is low.

In real projects, scikit-learn does the counting (this is not run in the app). Its matrix has the true class in the rows, so with labels 0 and 1 it reads `[[TN, FP], [FN, TP]]`:

```python
from sklearn.metrics import confusion_matrix, precision_score, recall_score

actual = [1, 1, 1, 0, 0, 0, 0, 0]
predicted = [1, 1, 0, 1, 0, 0, 0, 0]
print(confusion_matrix(actual, predicted))    # [[4 1]
                                              #  [1 2]]
print(precision_score(actual, predicted))     # 0.6666666666666666
print(recall_score(actual, predicted))        # 0.6666666666666666
```

?> You raise the threshold of a spam filter. What usually happens?
+ Fewer real emails are flagged, but more spam gets through
- Both precision and recall always rise
- The model has to be trained again
- Recall rises and precision falls
hint: A higher threshold means the filter says "spam" less often.
why: Saying "spam" less often tends to cut false positives and add false negatives. Recall cannot go up, and the model itself is unchanged.
