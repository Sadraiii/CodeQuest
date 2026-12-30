## Reading a traceback

When something goes wrong, Python stops and prints a **traceback**. Read it from the **bottom up**: the last line names the exception and gives a message, and the lines above show where it happened.

```text
Traceback (most recent call last):
  File "main.py", line 4, in <module>
    print(share(100, 0))
  File "main.py", line 2, in share
    return gold / heroes
ZeroDivisionError: division by zero
```

Recent Python versions also underline the failing part of a line with `^` marks. Here the error is a `ZeroDivisionError`, raised on line 2 inside `share`, which was called from line 4. Other common ones are `NameError` (unknown name), `TypeError` (wrong type, like `"3" + 4`), `ValueError` (right type, bad value, like `int("abc")`), `KeyError` and `IndexError`.

?> Which exception does `"Level " + 3` raise?
+ `TypeError`
- `ValueError`
- `NameError`
- `SyntaxError`
hint: Python won't silently turn a number into text when you use `+`.
why: `+` can't join a `str` and an `int`, which is a problem with the types, so it's a `TypeError`. Use `f"Level {3}"` or `"Level " + str(3)`.

## Handling errors with try/except

Wrap code that might fail in `try`, and handle a **specific** exception in `except`:

```python
text = input("How many potions? ")
try:
    count = int(text)
except ValueError:
    print("That's not a number. You get 0 potions.")
    count = 0
else:
    print("Got it.")        # runs only if no exception happened
finally:
    print("Shop closed.")   # always runs
```

Catch only the exceptions you expect and can handle. A bare `except:` hides real bugs, such as typos that raise `NameError`.

?> What does this print?
```python
try:
    print("A")
    x = 1 / 0
    print("B")
except ZeroDivisionError:
    print("C")
finally:
    print("D")
```
- `A B D`
+ `A C D`
- `A C`
- `C D`
look: 3
hint: The line after the failing one never runs.
why: `A` prints, then `1 / 0` raises. `B` is skipped, the `except` block prints `C`, and `finally` always prints `D`.

## Raising your own errors

Use `raise` when your code receives something it can't work with. It's better to fail loudly and early than to carry on with bad data:

```python
def buy(item, gold, price):
    if price < 0:
        raise ValueError(f"price can't be negative: {price}")
    if gold < price:
        raise ValueError(f"not enough gold for {item}")
    return gold - price

try:
    buy("sword", 20, 50)
except ValueError as error:
    print("Can't buy:", error)
```

`except ValueError as error` gives you the exception object, and `print(error)` shows its message.

?> What does the `except` block print?
```python
try:
    raise KeyError("map")
except KeyError as e:
    print("Missing", type(e).__name__)
```
- `Missing map`
+ `Missing KeyError`
- `Missing e`
- Nothing: the error isn't caught
look: 4
hint: `type(e).__name__` is the name of the exception's class.
why: The raised exception is a `KeyError`, so it's caught, and `type(e).__name__` is `"KeyError"`.
