## Lists

A **list** holds values in order, between square brackets. Lists use the same indexing and slicing as strings, but unlike strings they're **mutable**: you can change them in place.

```python
party = ["Ada", "Linus"]
party.append("Grace")        # add to the end
party.insert(0, "Guido")     # add at a position
party[1] = "Ada L."          # replace an item
print(party)                 # ['Guido', 'Ada L.', 'Linus', 'Grace']
print(len(party), party[-1]) # 4 Grace
```

`.remove(x)` deletes the first `x`, `.pop()` removes and returns the last item, and `x in party` checks membership.

?> What is `items` after this runs?
```python
items = ["sword", "shield"]
items.append("potion")
items.pop(0)
```
- `["sword", "shield"]`
+ `["shield", "potion"]`
- `["sword", "potion"]`
- `["potion"]`
look: 3
hint: `pop(0)` removes the item at position 0.
why: After `append` the list is `["sword", "shield", "potion"]`. `pop(0)` removes `"sword"`, leaving `["shield", "potion"]`.

## Sorting, and names that share a list

`sorted()` returns a **new** sorted list. The `.sort()` method sorts the list **in place** and returns `None`:

```python
scores = [40, 10, 30]
print(sorted(scores))                 # [10, 30, 40]; scores is unchanged
scores.sort(reverse=True)             # scores is now [40, 30, 10]
print(sorted(["bow", "Axe", "club"], key=str.lower))  # ['Axe', 'bow', 'club']
```

Assigning a list to a second name does **not** copy it. Both names point at the same list:

```python
a = [1, 2]
b = a
b.append(3)
print(a)          # [1, 2, 3]
c = a.copy()      # a real (shallow) copy
```

?> What does `print(result)` show?
```python
nums = [3, 1, 2]
result = nums.sort()
```
- `[1, 2, 3]`
- `[3, 1, 2]`
+ `None`
- An error
look: 2
hint: Which one returns the sorted list: `sorted(nums)` or `nums.sort()`?
why: `.sort()` changes `nums` in place and returns `None`. Use `sorted(nums)` when you want the sorted list as a value.

## Tuples and unpacking

A **tuple** is like a list that can't be changed. Write it with parentheses (or just commas). Use tuples for small, fixed groups of values, like a coordinate or a function returning two results:

```python
position = (3, 7)
x, y = position              # unpacking
print(f"x={x}, y={y}")

hero = ("Ada", "Code Mage", 5)
name, hero_class, level = hero

a, b = 1, 2
a, b = b, a                  # swap without a temporary variable
```

`position[0] = 9` raises `TypeError`, because tuples are immutable. A one-item tuple needs a trailing comma: `(5,)`.

?> What are `a` and `b` after `a, b = 1, 2` and then `a, b = b, a`?
- `a = 1`, `b = 2`
+ `a = 2`, `b = 1`
- `a = 2`, `b = 2`
- An error: you need a temporary variable
hint: The right side is built as a tuple before anything is assigned.
why: `b, a` first becomes the tuple `(2, 1)`, which is then unpacked into `a` and `b`, so the values swap.
