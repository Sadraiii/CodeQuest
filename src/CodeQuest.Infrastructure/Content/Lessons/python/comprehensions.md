## List comprehensions

A **list comprehension** builds a list from another sequence in one expression:

```python
levels = [1, 2, 3, 4]
xp = [level * 100 for level in levels]
print(xp)   # [100, 200, 300, 400]
```

It reads like a sentence: "`level * 100` for each `level` in `levels`". It does the same as this loop, in less code:

```python
xp = []
for level in levels:
    xp.append(level * 100)
```

?> What is `[len(w) for w in ["hi", "quest", "a"]]`?
- `["hi", "quest", "a"]`
+ `[2, 5, 1]`
- `8`
- `[3]`
hint: The expression before `for` is applied to each item.
why: `len` is applied to each word: `"hi"` has 2 characters, `"quest"` 5 and `"a"` 1.

## Filtering with if

Add an `if` at the end to keep only some items:

```python
scores = [72, 45, 90, 58, 81]
passed = [s for s in scores if s >= 60]
print(passed)                      # [72, 90, 81]

names = ["ada", "", "linus", ""]
clean = [n.title() for n in names if n]
print(clean)                       # ['Ada', 'Linus']
```

To choose between two values for **every** item, put a conditional expression at the front instead: `["pass" if s >= 60 else "fail" for s in scores]`.

?> What is `[s for s in [72, 45, 90, 30] if s < 60]`?
- `[72, 90]`
+ `[45, 30]`
- `[True, False, True, False]`
- `[False, True, False, True]`
hint: The `if` decides which items are kept; the expression before `for` is what's kept.
why: Only 45 and 30 are below 60, and the expression is just `s`, so the items themselves are kept.

## Dict and set comprehensions

The same idea works for dictionaries (with `key: value`) and sets (with braces and a single expression):

```python
heroes = ["Ada", "Linus", "Grace"]
name_lengths = {name: len(name) for name in heroes}
print(name_lengths)        # {'Ada': 3, 'Linus': 5, 'Grace': 5}

initials = {name[0] for name in heroes}
print(initials)            # {'A', 'L', 'G'} (order may vary)

prices = {"sword": 50, "bow": 35, "axe": 45}
cheap = {item: p for item, p in prices.items() if p < 50}
```

Keep comprehensions short. If one needs several conditions or nested loops to read well, a plain `for` loop is clearer.

?> What does `{w: w.upper() for w in ["a", "b"]}` produce?
- `["A", "B"]`
- `{"A", "B"}`
+ `{"a": "A", "b": "B"}`
- `{"A": "a", "B": "b"}`
hint: The part before the colon is the key.
why: It's a dict comprehension: each word is a key and its upper-case version is the value.
