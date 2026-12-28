## Why hold data back

Imagine a student who gets the exam questions, with answers, the week before. A top mark tells you nothing about what they understand. A model can cheat the same way:

```python
train = {95: "lemon", 110: "lemon", 150: "orange", 170: "orange"}

def memoriser(weight):
    return train.get(weight, "lemon")

correct = sum(memoriser(w) == fruit for w, fruit in train.items())
print(correct / len(train))   # 1.0
```

It scores 100% on the examples it has seen, but a new orange of 160 grams is called a lemon. What you care about is how well a model does on data it has **not** seen. So you set some examples aside before training and use them only to measure.

?> A model gets every training example right. What do you know about new data?
- It will also get all of it right
- It will get all of it wrong
+ Not much until you test it on examples it did not train on
hint: Think about the memoriser.
why: A perfect training score can come from memorising. Only unseen examples show whether the model has learned something that carries over.

## Training set and test set

The **training set** is what the model learns from. The **test set** is what you measure it on. Shuffle first, so that a file sorted by label does not end up with only one kind in the test set:

```python
import random

data = list(range(1, 11))        # ten examples
random.Random(42).shuffle(data)  # a fixed seed gives the same order every run

cut = int(len(data) * 0.8)
train, test = data[:cut], data[cut:]
print(len(train), len(test))     # 8 2
```

An 80/20 split is common, but it is a habit and not a law. When you try out many settings, you also keep a third part, the **validation set**, to choose between them. The test set then stays untouched until the very end.

In scikit-learn the split is one call. This snippet is not run in the app:

```python
from sklearn.model_selection import train_test_split

X = [[i] for i in range(10)]
y = [0, 1] * 5

X_train, X_test, y_train, y_test = train_test_split(
    X, y, test_size=0.2, random_state=42)
print(len(X_train), len(X_test))   # 8 2
```

?> A file lists 80 lemons first and then 20 oranges. You take the last 20 rows as the test set without shuffling. What goes wrong?
+ The test set holds only oranges, and the model trained on only lemons
- The test set is too large
- Nothing: the order of rows never matters
hint: Which rows end up on each side of the cut?
why: All the oranges land in the test set, so the model never sees one while training. Shuffling first mixes both kinds into both parts.

## Leakage

**Data leakage** is when training uses information the model would not have in real use, such as something from the test set. The score then looks better than what you will get in real use.

A sneaky case is preparing the data before splitting it. Here the values are centred around their average:

```python
values = [10, 20, 30, 40, 100]
train, test = values[:4], values[4:]

mean = sum(train) / len(train)    # from the training data only
print([v - mean for v in train])  # [-15.0, -5.0, 5.0, 15.0]
print([v - mean for v in test])   # [75.0]
```

Had you used `sum(values) / len(values)`, the test value 100 would have shaped the training data. The rule: **split first**, compute anything you need from the training set only, and apply that same step to the test set.

?> You scale your features using the largest value in the data. Which largest value should you use?
- The largest in the whole dataset
+ The largest in the training set
- The largest in the test set
hint: What is the model allowed to know about the test data?
why: Everything computed from data is part of the model. It must come from the training set, even if a test value then ends up above 1.

## Other ways to leak

Leakage has more forms than preprocessing:

- **Duplicates.** If the same row is in both sets, the model has already seen the answer.
- **Features from the future.** To predict whether a customer will cancel, a feature like "date the account was closed" gives the answer away. You would not have it at prediction time.
- **Peeking again and again.** If you keep changing the model until the test score goes up, you are slowly fitting the test set. Tune on the validation set.

You can remove duplicates before splitting:

```python
rows = [(95, "lemon"), (150, "orange"), (95, "lemon")]
unique = list(dict.fromkeys(rows))   # keeps the first of each, in order
print(unique)   # [(95, 'lemon'), (150, 'orange')]
```

?> Which feature leaks the answer when you predict whether a patient will be admitted to hospital next week?
- The patient's age
- Number of visits last year
+ The ward they were admitted to next week
hint: Which of these would you not know yet when you make the prediction?
why: The ward only exists once the patient has been admitted, so it contains the answer.
