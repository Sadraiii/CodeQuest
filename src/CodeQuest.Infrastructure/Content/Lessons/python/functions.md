## Defining and calling functions

A **function** packages a piece of work under a name. Define it with `def`, then call it with parentheses:

```python
def greet(name):
    return f"Welcome, {name}!"

message = greet("Ada")
print(message)   # Welcome, Ada!
```

`name` is a **parameter**; `"Ada"` is the **argument** you pass in. `return` sends a value back to the caller. A function without a `return` gives back `None`.

?> Fill the gaps so that this prints `8`.
```fill
def double(n):
    «return» n * 2

print(«double»(4))
```
decoy: print
decoy: def
hint: The function has to send its result back, and the last line has to call it.
why: `return` hands `n * 2` back to the caller, and `double(4)` calls the function with 4.

## Default and keyword arguments

A parameter can have a **default value**, used when the caller leaves it out. Callers can also pass arguments **by name**, in any order:

```python
def attack(target, damage=10, critical=False):
    total = damage * 2 if critical else damage
    return f"{target} takes {total} damage"

print(attack("slime"))                       # slime takes 10 damage
print(attack("orc", 15))                     # orc takes 15 damage
print(attack("dragon", critical=True))       # dragon takes 20 damage
```

Keyword arguments make calls easier to read, especially for flags like `critical=True`.

?> What does `attack("bat", critical=True, damage=3)` return?
- `"bat takes 3 damage"`
+ `"bat takes 6 damage"`
- `"bat takes 20 damage"`
- An error: keyword arguments must follow the definition order
hint: Keyword arguments are matched by name, not position.
why: `damage` is 3 and `critical` is True, so the total is `3 * 2 = 6`. Order doesn't matter for keyword arguments.

## Scope and returning several values

Variables created inside a function are **local**: they exist only during the call and can't be seen from outside. To get results out, return them. Returning several values separated by commas gives a tuple you can unpack:

```python
def split_loot(gold, heroes):
    share = gold // heroes
    left_over = gold % heroes
    return share, left_over

each, rest = split_loot(100, 3)
print(each, rest)   # 33 1
```

Prefer passing values in and returning values out over changing global variables. Functions that do that are easier to test and reuse.

?> After this runs, what does `print(score)` do?
```
def level_up():
    score = 100

level_up()
print(score)
```
- Prints `100`
- Prints `0`
+ Raises `NameError`
- Prints `None`
look: 2
hint: Where does `score` exist?
why: `score` is local to `level_up`. Outside the function there is no variable called `score`, so Python raises `NameError`.
