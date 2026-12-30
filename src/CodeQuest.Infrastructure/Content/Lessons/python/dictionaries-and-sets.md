## Dictionaries

A **dictionary** maps keys to values. Look things up by key instead of by position:

```python
hero = {"name": "Ada", "level": 5, "gold": 120}
print(hero["name"])          # Ada
hero["gold"] += 30           # update a value
hero["title"] = "Hydra Tamer"  # add a new key
print(len(hero))             # 4
print("level" in hero)       # True: `in` checks the keys
```

Keys must be immutable (strings, numbers and tuples are common) and each key appears once. Since Python 3.7, dictionaries keep the order in which keys were inserted.

?> What does `prices["bow"]` give?
```python
prices = {"sword": 50, "bow": 35}
prices["bow"] = 40
prices["axe"] = 45
```
- `35`
+ `40`
- `45`
- A `KeyError`
look: 2
hint: Assigning to an existing key replaces its value.
why: `"bow"` was already a key, so `prices["bow"] = 40` overwrote 35 with 40.

## Safe lookups and looping

Reading a missing key with `d[key]` raises `KeyError`. `.get()` returns a default instead:

```python
inventory = {"potion": 3}
print(inventory.get("potion", 0))   # 3
print(inventory.get("elixir", 0))   # 0, no error

for item, count in inventory.items():
    print(f"{item}: {count}")
```

`.keys()`, `.values()` and `.items()` give views for looping. A common pattern is counting with `.get()`:

```python
counts = {}
for word in "to be or not to be".split():
    counts[word] = counts.get(word, 0) + 1
print(counts)   # {'to': 2, 'be': 2, 'or': 1, 'not': 1}
```

?> What does `stock.get("gem", 1) + stock.get("ore", 1)` return when `stock = {"ore": 4}`?
- `2`
+ `5`
- `4`
- A `KeyError`
hint: `.get` returns the stored value if the key exists, otherwise the default.
why: `"gem"` is missing, so its lookup gives the default 1. `"ore"` exists and gives 4. The total is 5.

## Sets

A **set** is an unordered collection of **unique** values. Adding a duplicate does nothing. Sets make membership checks fast and support maths-style operations:

```python
visited = {"woods", "citadel"}
visited.add("woods")             # already there: no change
print(len(visited))              # 2

mage = {"python", "sql"}
knight = {"csharp", "sql"}
print(mage & knight)             # {'sql'}  in both
print(mage | knight)             # all three skills
print(mage - knight)             # {'python'} only in mage
print(set([3, 1, 3, 2]))         # {1, 2, 3}: duplicates removed
```

Write an empty set as `set()`: `{}` is an empty **dictionary**.

?> What is `{"woods", "citadel"} & {"citadel", "forge"}`?
- `{"woods", "citadel", "forge"}`
+ `{"citadel"}`
- `{"woods", "forge"}`
- An error: sets can't be combined
hint: `&` keeps what appears in both sets.
why: `&` is intersection, so only `"citadel"`, which is in both sets, remains. `|` would give all three.
