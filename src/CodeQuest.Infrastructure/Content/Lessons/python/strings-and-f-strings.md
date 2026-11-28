## Indexing and slicing

A string is a sequence of characters, and each one has a position, starting at **0**. Negative positions count from the end:

```python
word = "Python"
print(word[0])    # P
print(word[-1])   # n
print(len(word))  # 6
```

A **slice** `[start:stop]` takes a range. `start` is included and `stop` is not. Leave either out to go to the edge:

```python
print(word[0:2])  # Py
print(word[2:])   # thon
print(word[:-1])  # Pytho
```

Strings are **immutable**: `word[0] = "J"` is an error. You build a new string instead: `"J" + word[1:]`.

?> What is `"dragon"[1:4]`?
- `"drag"`
+ `"rag"`
- `"rago"`
- `"ra"`
hint: Count from 0. The start index is included, the stop index is not.
why: Indexes 1, 2 and 3 are `r`, `a` and `g`. Index 4 is the stop, so it's left out.

## Useful string methods

Strings come with **methods**, functions you call with a dot. They return new strings and never change the original:

```python
name = "  ada lovelace  "
print(name.strip())            # 'ada lovelace'
print(name.strip().title())    # 'Ada Lovelace'
print("a,b,c".split(","))      # ['a', 'b', 'c']
print("-".join(["a", "b"]))    # 'a-b'
print("quest".upper())         # 'QUEST'
print("bug" in "debugging")    # True
```

`in` checks whether one string appears inside another. `.replace(old, new)` swaps text, and `.startswith()` / `.endswith()` check the ends.

?> What does `"  Hi  ".strip().lower()` return?
- `"  hi  "`
+ `"hi"`
- `"Hi"`
- `"  Hi"`
hint: Methods chain left to right. What does each one do?
why: `.strip()` removes the surrounding spaces to give `"Hi"`, then `.lower()` makes it `"hi"`.

## f-strings

An **f-string** (a string with an `f` before the quote) lets you put expressions inside `{}`. Python evaluates each one and inserts the result:

```python
hero, xp = "Ada", 1250
print(f"{hero} has {xp} XP")          # Ada has 1250 XP
print(f"Next level at {xp + 250}")    # Next level at 1500
print(f"{xp:,} XP")                   # 1,250 XP
print(f"{2 / 3:.2f}")                 # 0.67
```

After a colon you can add a **format spec**: `,` adds thousands separators, and `.2f` shows two decimal places. f-strings are the usual way to build text in modern Python.

?> With `gold = 7`, what does `f"Gold: {gold * 2}"` produce?
- `"Gold: {gold * 2}"`
- `"Gold: gold * 2"`
+ `"Gold: 14"`
- `"Gold: 77"`
hint: The `f` prefix changes what happens to the braces.
why: In an f-string, the expression inside `{}` is evaluated, so `gold * 2` becomes `14`. Without the `f`, the braces would be printed as-is.
