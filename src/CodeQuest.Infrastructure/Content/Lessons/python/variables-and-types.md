## Names for values

A **variable** is a name that refers to a value. You create one with `=`, which means "assign", not "equals":

```python
hero = "Ada"
level = 3
level = level + 1   # take the current value, add 1, store it back
print(hero, level)  # Ada 4
```

Names can use letters, digits and underscores, but can't start with a digit. By convention Python uses `snake_case`: `max_health`, not `maxHealth`. Names are case-sensitive, so `level` and `Level` are different variables.

?> What is `gold` after running `gold = 10`, then `gold = gold * 2`, then `gold = gold - 5`?
- `10`
- `20`
+ `15`
- `-5`
hint: Follow it line by line. Each line uses the value from the line before.
why: `gold` starts at 10, becomes 20, then 15. The right-hand side is worked out first, then stored under the name.

## The four basic types

Every value has a **type**. You'll use these four constantly:

| Type | Example | What it is |
|---|---|---|
| `int` | `42`, `-7` | Whole numbers, any size |
| `float` | `3.14`, `2.0` | Numbers with a fractional part |
| `str` | `"Ada"`, `'hi'` | Text |
| `bool` | `True`, `False` | Yes or no |

`type()` tells you what you have:

```python
print(type(42))      # <class 'int'>
print(type(2.0))     # <class 'float'>
print(type("42"))    # <class 'str'>
```

A variable doesn't have a fixed type. The *value* does, and a name can later refer to a value of another type. That's called **dynamic typing**.

?> What is the type of `"7"`?
- `int`
- `float`
+ `str`
- `bool`
hint: Look closely at what surrounds the 7.
why: Anything in quotes is a string, even if it looks like a number. `"7" + "7"` is `"77"`, not `14`.

## Converting between types

Python won't guess: `"7" + 3` is a `TypeError`. Convert explicitly with `int()`, `float()`, `str()` and `bool()`:

```python
age = int("7") + 3        # 10
label = "Level " + str(5) # 'Level 5'
ratio = float(3)          # 3.0
```

`int()` on a float **truncates** toward zero: `int(3.9)` is `3`. And `input()`, which reads what the user types, always returns a `str`, so you'll often convert its result.

?> What does `int("12") + int(2.7)` evaluate to?
- `14.7`
+ `14`
- `15`
- `"122"`
hint: Convert each side first. What does `int()` do with the `.7`?
why: `int("12")` is `12`, and `int(2.7)` drops the fraction to give `2` (it doesn't round). `12 + 2` is `14`.
