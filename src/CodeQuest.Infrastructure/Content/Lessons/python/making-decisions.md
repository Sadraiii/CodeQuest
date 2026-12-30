## if, elif and else

An `if` statement runs a block only when its condition is true. The block is the **indented** lines under the colon:

```python
hp = 30
if hp <= 0:
    print("Defeated")
elif hp < 50:
    print("Wounded")
else:
    print("Healthy")
```

Python checks the conditions from top to bottom and runs **only the first** branch whose condition is true. `elif` ("else if") and `else` are both optional. Here it prints `Wounded`.

?> With `gold = 120`, what does this print?
```
if gold > 100:
    print("rich")
elif gold > 50:
    print("comfortable")
else:
    print("poor")
```
- `rich` and `comfortable`
+ `rich`
- `comfortable`
- `poor`
look: 1
hint: How many branches of one if/elif/else chain can run?
why: `gold > 100` is true, so the first branch runs and the rest are skipped, even though `gold > 50` is also true.

## Comparisons and combining conditions

Comparisons give a `bool`: `==` (equal), `!=` (not equal), `<`, `<=`, `>`, `>=`. Combine them with the words `and`, `or` and `not`:

```python
level, has_key = 7, True
if level >= 5 and has_key:
    print("The gate opens")
if not has_key or level < 3:
    print("Come back later")
print(3 <= level <= 10)   # True: comparisons can be chained
```

`and` is true only if both sides are true. `or` is true if at least one is. Note the difference between `=` (assignment) and `==` (comparison).

?> Which condition is true when `level = 4` and `has_key = False`?
- `level > 5 and has_key`
- `has_key`
+ `level > 5 or not has_key`
- `not level == 4`
hint: Work out each side separately. What is `not has_key`?
why: `level > 5` is False, but `not has_key` is True, and `or` needs only one true side.

## Truthiness and the conditional expression

A condition doesn't have to be a `bool`. Python treats **empty or zero** values as false: `0`, `0.0`, `""`, `[]`, `{}` and `None`. Everything else is true:

```python
inventory = []
if not inventory:
    print("Your bag is empty")

name = input("Name? ")
greeting = f"Hi {name}" if name else "Hi, stranger"
```

The last line is a **conditional expression**: `a if condition else b` picks one of two values in a single line. Use it for short choices, and a full `if` statement for anything longer.

?> What does `print("yes" if "0" else "no")` show?
+ `yes`
- `no`
- `0`
- An error
hint: Is `"0"` the number zero, or something else?
why: `"0"` is a non-empty string, so it's truthy. Only the number `0` and the empty string `""` are falsy.
