## Your first program

A Python program is a text file of instructions that Python runs **from top to bottom**, one line at a time. The classic first program is a single line:

```python
print("Hello, world!")
```

`print()` is a built-in **function**: you call it by writing its name followed by parentheses, and whatever you put inside the parentheses is what it shows. Text in quotes is a **string**. Single or double quotes both work, as long as they match.

> **Try it:** save the line as `hello.py` and run `python hello.py` in a terminal (on some systems the command is `python3`). From Phase 4 you'll run code right here in the playground.

?> Which line prints the text `Ready`?
- `print(Ready)`
- `print "Ready"`
+ `print("Ready")`
- `Print("Ready")`
hint: Text needs quotes, functions need parentheses, and Python cares about upper and lower case.
why: Strings go in quotes, calls need parentheses (Python 3 has no `print "..."` statement), and names are case-sensitive, so `Print` isn't `print`.

## Printing more than one value

`print()` accepts any number of arguments, separated by commas. It puts a space between them and ends with a new line.

```python
print("Level", 3)        # Level 3
print("XP:", 40 + 2)     # XP: 42
print()                  # an empty line
```

Python works out each argument **before** calling `print`, so `40 + 2` arrives as `42`. Everything after a `#` is a **comment**: Python ignores it, and it's there for human readers.

?> What does `print("Gold", 10 * 3)` show?
- `Gold 10 * 3`
+ `Gold 30`
- `Gold30`
- An error, because you can't mix text and numbers
hint: Which happens first: the multiplication, or the printing?
why: `10 * 3` is evaluated to `30` first. `print` then joins `"Gold"` and `30` with a space. Mixing types in `print` is fine.

## How Python reads your code

Python reads your file in order, and stops at the first error, showing a **traceback**. The last line of a traceback names the problem:

```python
print("one")
prnt("two")
print("three")
```

```text
one
Traceback (most recent call last):
  File "hello.py", line 2, in <module>
    prnt("two")
    ^^^^
NameError: name 'prnt' is not defined. Did you mean: 'print'?
```

`one` is printed, then the typo on line 2 stops the program, so `three` never appears. Read tracebacks **from the bottom up**: the error type and message first, then the line that caused it. Recent Python versions even suggest a fix.

?> In the example above, why is `three` never printed?
- Python checks the whole file before running anything
+ The program stops at the error on line 2
- `print` can only be called twice
- Comments are missing
hint: Python runs one line at a time. What happens when one of them fails?
why: An unhandled error ends the program right there. Lines after it don't run. (Syntax errors are different: they're found before anything runs.)
