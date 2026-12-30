## What a for loop really does

A `for` loop asks its object for an **iterator** with `iter()`, then calls `next()` on it until it raises `StopIteration`. You can do the same by hand:

```python
potions = ["red", "blue"]
it = iter(potions)
print(next(it))   # red
print(next(it))   # blue
next(it)          # raises StopIteration
```

A list is **iterable**: it can hand out as many fresh iterators as you ask for. An **iterator** is the thing that remembers where you are. It only moves forward.

?> What does this print?
```python
it = iter([1, 2, 3])
next(it)
print(list(it))
```
- `[1, 2, 3]`
+ `[2, 3]`
- `[1]`
- `[3]`
look: 2
hint: The iterator remembers what has already been taken.
why: `next(it)` consumed `1`. `list(it)` can only collect what is left, so it gets `[2, 3]`.

## Generators pause at yield

A function with `yield` in it is a **generator function**. Calling it runs none of its body. It returns a generator, and each `next()` runs the body up to the next `yield`, then pauses with all local variables intact.

```python
def countdown(n):
    print("starting")
    while n > 0:
        yield n
        n -= 1

steps = countdown(2)   # prints nothing
print(next(steps))     # starting, then 2
print(next(steps))     # 1
```

The common surprise: errors inside a generator also wait. A bad argument is not reported where you call the function, but later, where you first loop over it.

?> What does this print?
```python
def gen():
    print("A")
    yield 1

g = gen()
print("B")
next(g)
```
- `A` then `B`
- `B` only
- `A` only
+ `B` then `A`
look: 5
hint: When does the body start running?
why: `gen()` only creates the generator. `B` is printed first, and `A` appears when `next(g)` runs the body up to `yield`.

## One pass only

A generator is its own iterator, so once it is used up it stays empty. No error, just nothing:

```python
squares = (n * n for n in range(4))   # a generator expression
print(sum(squares))   # 14
print(sum(squares))   # 0
```

This bites when a function loops over its argument twice. It works with a list and silently gives wrong results with a generator. If you need two passes, store the values first with `list()`.

?> What does this print?
```python
evens = (n for n in [1, 2, 3, 4] if n % 2 == 0)
print(2 in evens, 2 in evens)
```
+ `True False`
- `True True`
- `False False`
- A `TypeError`
look: 1
hint: `in` reads from the generator until it finds a match.
why: The first test consumes values up to `2`. The second searches what is left (`4`), finds no `2`, and uses the generator up.

## Pipelines that never fill memory

Generators can be chained. Each value travels through the whole chain before the next one is read, so a huge file needs hardly any memory:

```python
from itertools import islice

def naturals():
    n = 1
    while True:        # infinite, and that is fine
        yield n
        n += 1

thirds = (n for n in naturals() if n % 3 == 0)
print(list(islice(thirds, 4)))   # [3, 6, 9, 12]
```

`itertools.islice` takes a limited number of items. You can't slice a generator with `[:4]`. Never call `list()` or `sum()` on an infinite one: they don't return.

?> Why does the example above finish even though `naturals()` never ends?
- Python stops any loop after a fixed number of rounds
- The generator expression builds the list in the background
+ Values are only produced when `islice` asks for them
- `yield` ends the function after the first value
hint: Who decides how many times `next()` is called?
why: Everything is lazy. `islice` requests four items and then stops asking, so the infinite loop stays paused.

## yield from, and when to use a list

`yield from` passes on every value of another iterable, which keeps recursive generators short:

```python
def flatten(items):
    for item in items:
        if isinstance(item, list):
            yield from flatten(item)
        else:
            yield item

print(list(flatten([1, [2, [3, 4]], 5])))   # [1, 2, 3, 4, 5]
```

Don't use a generator just because you can. Return a list when the caller needs `len()`, indexing, several passes, or when the data is small and you want errors to happen right away.

?> Which job is the best fit for a generator?
- Keeping scores that you will sort and index again and again
+ Reading a large log file line by line and keeping only the errors
- Returning three fixed settings
- Looking up a player by name many times
hint: Think about data that you only need to see once.
why: A generator handles one line at a time without loading the file. The other jobs need random access or repeated use, which a list or dictionary does well.
