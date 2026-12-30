## Keep the steps together

A model is rarely alone. You fill in missing values, scale features, then predict. Every step that *learns* something (such as a mean) must learn it from the training data only, and the same numbers must be reused later.

```python
train = [10, 20, 30]
new = [40]

mean = sum(train) / len(train)          # learned from training data
print([x - mean for x in train])        # [-10.0, 0.0, 10.0]
print([x - mean for x in new])          # [20.0]
```

scikit-learn's **Pipeline** glues the steps into one object, so you cannot forget one or fit it on the wrong data (not run in the app):

```python
from sklearn.linear_model import LogisticRegression
from sklearn.pipeline import make_pipeline
from sklearn.preprocessing import StandardScaler

X_train = [[10], [20], [30], [40]]
y_train = [0, 0, 1, 1]
model = make_pipeline(StandardScaler(), LogisticRegression())
model.fit(X_train, y_train)    # scaler and model learn from training data
print(model.predict([[35]]))   # [1]
```

?> You scale with the mean and standard deviation of the training data. A new example arrives. What should you use to scale it?
- The new example's own value as the mean
+ The mean and standard deviation from training
- A mean computed from the test data
- No scaling, since it is only one example
hint: The model only understands numbers prepared the way it saw them.
why: The model was fitted on data scaled with the training numbers, so new data must be transformed with exactly the same ones.

## Look inside the average

One score can hide a lot. A model can be right 90% of the time overall and much worse for one group. Always measure per group as well:

```python
results = [("north", True)] * 90 + [("south", True)] * 5 + [("south", False)] * 5

for group in ["north", "south"]:
    hits = [ok for g, ok in results if g == group]
    print(group, f"{sum(hits) / len(hits):.2f}")
print("all", f"{sum(ok for _, ok in results) / len(results):.2f}")
```

It prints `north 1.00`, `south 0.50` and `all 0.95`. The 95% looks fine, yet for the south it is a coin flip.

Such **bias** often starts in the data. With **selection bias**, the examples do not reflect the real world, for example because few southerners were recorded. With **historical bias**, old data carries old unfairness, and a model learns to repeat it. Removing the group column is not always enough, because other features can stand in for it.

?> A model scores 95% overall. What should you do before trusting it with people?
- Nothing, 95% is high enough
+ Check the score for each group it affects
- Add more layers
- Test it on the training data again
hint: The average mixes everyone together.
why: A large group can lift the average while a small group gets poor results.

## The world changes

A model learns from the past. If the data it meets later looks different, it gets worse, often without any error message. This is commonly called **drift**. Prices rise, a new phone camera changes the photos, spammers change their words.

A simple alarm compares a feature now with the same feature in training:

```python
from statistics import mean, stdev

train = [20, 22, 19, 21, 18]
now = [27, 29, 26, 30, 28]

shift = abs(mean(now) - mean(train)) / stdev(train)
print(f"{shift:.2f}")   # 5.06
```

The mean has moved about five standard deviations, so something is different. Check whether the data is broken, or whether the world moved and the model needs retraining. Also compare predictions with real outcomes when they arrive, since some drift does not show up in a single feature.

?> Your model gets worse over months, but the code never changed. What is a likely cause?
+ The incoming data no longer looks like the training data
- Python forgets the weights over time
- The test set was too large
- The model has started training itself
hint: What else goes into a prediction besides the code?
why: The model is fixed, so if the inputs or their relation to the labels change, its predictions fit reality less well.

## Using a model responsibly

Before and after release, ask:

- **Compared with what?** A model should beat a simple baseline, such as always guessing the most common label.
- **What does a mistake cost?** A wrong song suggestion is minor. A wrong loan refusal is not. For high stakes, let a person review and let users appeal.
- **What data is this?** Collect only what you need, and be allowed to use it.
- **How will you notice trouble?** Log, monitor, and keep a way to switch the model off or go back.

```python
labels = ["ok"] * 98 + ["fraud"] * 2
baseline = labels.count("ok") / len(labels)
print(f"{baseline:.2f}")   # 0.98
```

Here a model with 97% accuracy is worse than doing nothing clever at all, which is why precision and recall matter too.

People also tend to trust a computer's answer too much (**automation bias**), so show uncertainty and make it easy to disagree.

?> 1% of transactions are fraud. A model is 99% accurate. What do you know?
- It catches almost all fraud
- It is ready to block payments on its own
+ Not much: always saying "not fraud" scores the same
- It has no bias
hint: Work out the baseline first.
why: Predicting "not fraud" every time is also 99% accurate while catching nothing, so you need precision and recall.
