## Rules you write, rules you learn

In ordinary programming you write the rule yourself. Say you sort fruit by weight:

```python
def guess(weight):
    if weight > 120:
        return "orange"
    return "lemon"

print(guess(100))   # lemon
```

You chose the number 120. **Machine learning** turns this around: you give the program examples with the right answers, and it works out the number (or a much bigger set of numbers) from them.

That helps when nobody can write the rule by hand. Try listing exact rules for spotting a cat in a photo. It is far easier to collect photos and say which ones show a cat.

?> Which of these is machine learning?
- A program that adds 25% tax to a price with a formula you typed in
+ A program that looks at thousands of emails marked spam or not spam and works out how to sort new ones
- A program that sorts a list of names alphabetically
hint: Where does the rule come from: a programmer, or examples?
why: The spam filter gets its rule from labelled examples. In the other two, a person has already decided exactly what to compute.

## Examples, features and labels

The data a program learns from is a collection of **examples**, like rows in a table:

```python
examples = [
    # weight in grams, peel thickness in mm, fruit
    (95, 3, "lemon"),
    (110, 4, "lemon"),
    (150, 5, "orange"),
    (170, 6, "orange"),
]

for weight, peel, fruit in examples:
    features = [weight, peel]
    label = fruit
    print(features, "->", label)
```

The **features** are the inputs you know: here weight and peel thickness. The **label** is the answer you want to predict: the kind of fruit.

If the label is a category (lemon or orange), the task is called **classification**. If it is a number (the price of the fruit), it is called **regression**. Both learn from labelled examples, which is called **supervised learning**.

?> You want to predict tomorrow's temperature in degrees from today's humidity and air pressure. What is the label?
- Today's humidity
- Today's air pressure
+ Tomorrow's temperature
hint: The label is the thing you want the program to tell you.
why: Humidity and pressure are features. The temperature is the answer to predict, and since it is a number, this is regression.

## Learning a rule

Here is about the smallest learner there is. It finds the average weight of each fruit and puts the boundary halfway between:

```python
lemons = [95, 110, 101]
oranges = [150, 170, 160]

def mean(values):
    return sum(values) / len(values)

threshold = (mean(lemons) + mean(oranges)) / 2
print(f"{threshold:.1f}")   # 131.0

def predict(weight):
    return "orange" if weight > threshold else "lemon"

print(predict(120))   # lemon
```

Nobody typed 131. It came from the data, and other examples would give another number. The learned value together with the way it is used is called the **model**.

?> With the same code, what is the threshold if `lemons = [100, 100]` and `oranges = [140, 160]`?
- `120.0`
+ `125.0`
- `150.0`
hint: Work out each average first, then take the number halfway between them.
why: The averages are 100 and 150. Halfway between them is 125.

## Training and prediction

Machine learning happens in two stages. **Training** uses labelled examples to build the model. **Prediction** (also called inference) uses the finished model on new examples that have no label.

The popular library **scikit-learn** follows the same pattern with `fit` and `predict`. This snippet is not run in the app:

```python
from sklearn.tree import DecisionTreeClassifier

X = [[95], [110], [101], [150], [170], [160]]   # features
y = ["lemon", "lemon", "lemon", "orange", "orange", "orange"]

model = DecisionTreeClassifier()
model.fit(X, y)                          # training
print(model.predict([[120], [155]]))     # ['lemon' 'orange']
```

A model is only as good as its examples. If every lemon you trained on was small, a huge lemon will probably be called an orange. The model knows nothing about fruit beyond the numbers you showed it.

?> In the snippet, which line is the training step?
+ `model.fit(X, y)`
- `model = DecisionTreeClassifier()`
- `model.predict([[120], [155]])`
hint: Training is the step where the model sees both the features and the labels.
why: `fit` learns from `X` and `y`. The line before only creates an empty model, and `predict` uses the trained one.
