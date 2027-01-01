## Words as lists of numbers

A model cannot compare words as text. An **embedding** gives each word a list of numbers, learned so that words used in similar ways end up close.

```python
import math

def cosine(a, b):
    dot = sum(x * y for x, y in zip(a, b))
    return dot / (math.hypot(*a) * math.hypot(*b))

print(round(cosine([1, 1], [2, 2]), 2))    # 1.0
print(round(cosine([1, 0], [0, 1]), 2))    # 0.0
```

?> What does a cosine similarity of 1 mean?
- The two lists are identical
+ They point in the same direction
- The words are spelled the same
hint: Compare [1, 1] with [2, 2].
why: Cosine looks at direction only, so different lengths can still score 1.

## Softmax

**Softmax** turns any scores into positive weights that add up to 1. Bigger scores get bigger shares.

```python
import math

scores = [2.0, 1.0, 0.0]
exps = [math.exp(s) for s in scores]
print([round(e / sum(exps), 2) for e in exps])   # [0.67, 0.24, 0.09]
```

?> Three scores are equal. What weights does softmax give?
- 1, 1, 1
- 0, 0, 0
+ A third each
hint: The weights must add up to 1.
why: Equal scores give equal shares.

## Attention

In **attention**, a query is compared with a key for every word. Softmax turns the scores into weights, and the answer is the weighted mix of the values.

```python
weights = [0.9, 0.1]
values = [[1.0, 0.0], [0.0, 1.0]]
mix = [sum(w * v[i] for w, v in zip(weights, values)) for i in range(2)]
print(mix)    # [0.9, 0.1]
```

In a transformer, scores are dot products divided by the square root of the key size, and queries, keys and values are computed from each word with learned weights.

?> What does the attention weight of a word say?
+ How much of that word's value goes into the mix
- How often the word occurs in the language
- Whether the word is correct
hint: Look at how `mix` is computed.
why: The output is a weighted sum. A weight is that word's share in it.

## Use with care

Large language models are built from many attention layers. They predict likely text, which is not the same as true text. Check what matters, and do not send them private data you may not share.

?> A model states a library function with great confidence. What should you do?
- Trust it, it is confident
+ Check the official documentation
- Ask the same question until it agrees
hint: Likely is not the same as true.
why: A fluent answer can still be invented. The documentation is the source.
