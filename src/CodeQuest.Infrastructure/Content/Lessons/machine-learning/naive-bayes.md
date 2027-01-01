## Turning the question around

You want P(spam given the words). It is easier to count P(words given spam) in old mail. **Bayes' rule** connects them.

```python
p_spam = 0.2
p_free_spam = 0.5
p_free_ham = 0.05

spam = p_spam * p_free_spam            # 0.1
ham = (1 - p_spam) * p_free_ham        # 0.04
print(round(spam / (spam + ham), 2))   # 0.71
```

?> Only 20% of mail is spam, yet a message with "free" is 71% likely to be. Why?
+ "free" is ten times more common in spam than in normal mail
- Most mail contains "free"
- The starting 20% is ignored
hint: Compare 0.5 with 0.05.
why: The evidence is strong enough to move a low starting chance far upward.

## The naive part

With many words, **naive Bayes** multiplies one probability per word, as if the words did not depend on each other given the class. That is rarely true, and it still ranks classes well.

?> What does "naive" assume?
- All words are equally common
+ Words are independent of each other once you know the class
- There are only two classes
hint: Why can the probabilities simply be multiplied?
why: Multiplying probabilities is only exact for independent events.

## Zeros and tiny numbers

A word never seen in spam would make the whole product zero. **Laplace smoothing** adds one to every count. Multiplying many small numbers can also end in zero, so add their logarithms instead.

```python
import math

count = {"spam": 0, "ham": 3}
total, vocab = 10, 5
print((count["spam"] + 1) / (total + vocab))     # 0.06666666666666667
print(1e-200 * 1e-200)                           # 0.0
print(round(math.log(1e-200) * 2, 1))            # -921.0
```

?> Why add logarithms instead of multiplying probabilities?
- Logarithms are more accurate for big numbers
+ The product of many small numbers becomes too small for a float
- It removes the need for smoothing
hint: Look at the second line of output.
why: A float rounds a very small product to zero. The sum of logs keeps the order between classes.

## In scikit-learn

```python
from sklearn.naive_bayes import MultinomialNB

X = [[2, 0], [3, 0], [0, 2], [0, 3]]      # counts of two words
y = ["spam", "spam", "ham", "ham"]
model = MultinomialNB(alpha=1.0).fit(X, y)
print(model.predict([[1, 0]]))            # ['spam']
```

This is not run in the app. `alpha=1.0` is the add-one smoothing above.

?> What does `alpha` control here?
+ How much is added to every count
- The number of classes
- How fast the model learns
hint: You added one by hand.
why: A larger alpha pulls all word probabilities closer together.
