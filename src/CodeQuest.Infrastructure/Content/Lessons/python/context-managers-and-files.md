## with closes the file for you

A file object holds an operating system resource. `with` closes it when the block ends, even if an exception is raised inside:

```python
with open("quest.txt", "w", encoding="utf-8") as f:
    f.write("find the key\n")

with open("quest.txt", encoding="utf-8") as f:
    for line in f:                # one line at a time
        print(line.rstrip())      # find the key

print(f.closed)                   # True
```

Always pass `encoding`. Before Python 3.15 the default depends on the system's locale, so a file that reads fine on your machine can break on another.

?> What happens if an exception is raised inside a `with open(...)` block?
- The file stays open until the program ends
- The exception is ignored
+ The file is closed and the exception continues upwards
- The file is deleted
hint: `with` cleans up. Does it also handle the error?
why: A file's context manager closes the file and lets the exception propagate. You still need `try`/`except` if you want to handle it.

## Modes that destroy and modes that don't

The mode decides what happens to an existing file:

| Mode | Effect |
|---|---|
| `"r"` | Read. Fails if the file is missing. |
| `"w"` | **Empties** the file first, then writes. |
| `"a"` | Writes at the end. |
| `"x"` | Creates a new file. Fails if it exists. |

```python
with open("log.txt", "w", encoding="utf-8") as f:
    f.write("one")
    f.write("two")
with open("log.txt", encoding="utf-8") as f:
    print(f.read())   # onetwo
```

`write()` adds no newline. For a small file, `pathlib.Path("log.txt").read_text(encoding="utf-8")` opens, reads and closes in one call, with no `with` needed.

?> A file contains `abc`. What does it contain after this?
```python
with open("data.txt", "w", encoding="utf-8") as f:
    pass
```
- `abc`
+ Nothing
- `abcabc`
- The file is gone
look: 1
hint: When does mode `"w"` empty the file: on the first write, or on open?
why: Opening with `"w"` truncates the file immediately, even if you never write to it.

## Your own context manager

Any object with `__enter__` and `__exit__` works with `with`. `__enter__` returns the value bound by `as`. `__exit__` runs on the way out and receives the exception, or three `None`s:

```python
class Torch:
    def __enter__(self):
        print("lit")
        return self

    def __exit__(self, exc_type, exc, tb):
        print("out", exc_type.__name__ if exc_type else "cleanly")
        return False          # don't swallow exceptions

with Torch():
    print("exploring")
# lit, exploring, out cleanly
```

If `__exit__` returns a true value, the exception is **suppressed**. Returning `True` by habit hides bugs. And if `__enter__` itself raises, `__exit__` is never called.

?> What does this print?
```python
class Quiet:
    def __enter__(self):
        return self
    def __exit__(self, *exc):
        return True

with Quiet():
    print("a")
    raise ValueError
    print("b")
print("c")
```
- `a`, `b`, `c`
- `a` then a traceback
+ `a`, `c`
- `c` only
look: 9
hint: Suppressing an exception doesn't jump back into the block.
why: The rest of the block (`b`) is skipped, `__exit__` swallows the error, and execution continues after the `with`.

## contextlib.contextmanager

Often a generator is shorter than a class. Code before `yield` is the setup, code after it is the cleanup:

```python
from contextlib import contextmanager

@contextmanager
def section(name):
    print("enter", name)
    try:
        yield name.upper()
    finally:
        print("leave", name)

with section("cave") as label:
    print(label)
# enter cave, CAVE, leave cave
```

An exception in the block is raised **at the `yield`**. Without `try`/`finally` your cleanup is skipped exactly when you need it. If you catch the exception there and don't re-raise it, it is suppressed.

?> The `try`/`finally` is removed and the block raises an exception. What happens to the line after `yield`?
+ It is skipped
- It runs as usual
- It runs twice
- It runs before the block
hint: An exception appears at the `yield` line, like any other line that fails.
why: The exception leaves the generator at `yield`, so the statements after it never run.

## The lazy read trap, and ready-made helpers

The file is closed when the block ends, so anything lazy must be consumed inside it:

```python
def bad_lines(path):
    with open(path, encoding="utf-8") as f:
        return (line.rstrip() for line in f)   # file closes on return
```

Looping over the result raises `ValueError: I/O operation on closed file`. Return a list, or make the function itself a generator so the `with` stays open while it yields.

`contextlib.suppress(FileNotFoundError)` replaces a `try`/`except`/`pass`. Keep it narrow. You don't need a context manager when there is nothing to release.

?> Which version lets the caller loop over the lines safely?
- `return f` from inside the `with` block
- `return (line for line in f)` from inside the `with` block
- `return iter(f)` from inside the `with` block
+ `yield from f` inside the `with` block
hint: In each version, is the file still open when the caller reads?
why: `yield from f` makes the function a generator. It stays suspended inside `with`, so the file is open while the caller reads.
