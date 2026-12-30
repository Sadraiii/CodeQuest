## Functions are values

You can store a function in a variable, pass it to another function and return it. A **decorator** is a function that takes a function and returns a replacement. The `@` line is shorthand:

```python
def shout(func):
    def wrapper():
        return func().upper() + "!"
    return wrapper

@shout                  # same as: greet = shout(greet)
def greet():
    return "hello"

print(greet())          # HELLO!
```

The decorator runs once, when the function is defined. The wrapper runs every time the function is called.

?> What does this print?
```python
def announce(func):
    print("decorating")
    return func

@announce
def attack():
    print("swing")

print("ready")
```
+ `decorating` then `ready`
- `ready` then `decorating`
- `decorating`, `swing`, `ready`
- `ready` only
look: 5
hint: When is `announce` called?
why: `@announce` calls `announce(attack)` as soon as `attack` is defined. Nobody calls `attack`, so `swing` never appears.

## Pass arguments through, return the result

A useful wrapper works for any signature. Accept `*args` and `**kwargs`, hand them on, and **return** what the function returns:

```python
def logged(func):
    def wrapper(*args, **kwargs):
        print("calling", func.__name__)
        result = func(*args, **kwargs)
        return result
    return wrapper

@logged
def add(a, b):
    return a + b

print(add(2, b=3))   # calling add, then 5
```

The most common mistake is to call `func` and forget the `return`. Every decorated function then quietly returns `None`.

?> What does this print?
```python
def twice(func):
    def wrapper(*args):
        func(*args)
        func(*args)
    return wrapper

@twice
def double(n):
    return n * 2

print(double(4))
```
- `8`
- `16`
+ `None`
- `8 8`
look: 2
hint: What does `wrapper` itself return?
why: `wrapper` calls `double` twice but has no `return`, so the caller gets `None`.

## Keep the identity with functools.wraps

After decoration the name points at your wrapper, so its `__name__` and docstring are the wrapper's. That makes tracebacks, logs and `help()` confusing. `functools.wraps` copies them over:

```python
from functools import wraps

def logged(func):
    @wraps(func)
    def wrapper(*args, **kwargs):
        return func(*args, **kwargs)
    return wrapper

@logged
def heal(hp):
    """Restore hit points."""
    return hp + 10

print(heal.__name__)   # heal
print(heal.__doc__)    # Restore hit points.
```

It also sets `__wrapped__` to the original function, which tests can call to skip the decorator. Use `wraps` on every wrapper you write.

?> Without `@wraps`, what would `heal.__name__` be?
- `heal`
- `logged`
- `None`
+ `wrapper`
hint: Which function object is the name `heal` bound to after decoration?
why: `heal` is now the inner function, and that function is called `wrapper`.

## Decorators with arguments, and stacking

`@repeat(3)` needs one more layer: `repeat(3)` is called first and **returns** the decorator.

```python
from functools import wraps

def repeat(times):
    def decorate(func):
        @wraps(func)
        def wrapper(*args, **kwargs):
            for _ in range(times):
                result = func(*args, **kwargs)
            return result
        return wrapper
    return decorate

@repeat(3)
def cheer():
    print("hey")
```

Stacked decorators apply from the bottom up. `@a` above `@b` means `f = a(b(f))`, so `a` is the outer layer and runs first on each call.

?> What does this print?
```python
def tag(name):
    def decorate(func):
        def wrapper():
            return f"<{name}>{func()}</{name}>"
        return wrapper
    return decorate

@tag("b")
@tag("i")
def word():
    return "hi"

print(word())
```
- `<i><b>hi</b></i>`
+ `<b><i>hi</i></b>`
- `<b>hi</b>`
- `<i>hi</i>`
look: 8
hint: Read it as `tag("b")(tag("i")(word))`.
why: The decorator nearest the function is applied first, so `i` wraps the word and `b` wraps that.

## Caching, and when not to decorate

`functools.cache` remembers results by argument, which turns a slow recursion into a fast one:

```python
from functools import cache

@cache
def paths(n):
    return 1 if n < 2 else paths(n - 1) + paths(n - 2)

print(paths(80))   # 37889062373143906
```

Arguments must be hashable. The cache never forgets (use `lru_cache(maxsize=...)` to bound it), and it hands every caller the **same** object, so don't cache functions that return lists you then change. Don't cache functions that depend on time, randomness or files.

Decorators suit concerns that many functions share. If only one function needs the behaviour, plain code inside it is easier to read.

?> What happens here?
```python
from functools import cache

@cache
def total(items):
    return sum(items)

total([1, 2])
```
- It returns `3` and caches it
- It returns `3` but caches nothing
+ It raises a `TypeError`
- It raises a `ValueError`
look: 7
hint: The cache stores results in a dictionary keyed by the arguments.
why: A list is not hashable, so it can't be part of a dictionary key. Pass a tuple instead.
