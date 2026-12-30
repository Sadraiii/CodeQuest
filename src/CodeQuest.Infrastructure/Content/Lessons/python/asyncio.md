## Coroutines do nothing until awaited

`async def` creates a **coroutine function**. Calling it only builds a coroutine object. `await` runs it, and `asyncio.run()` starts the event loop that drives everything:

```python
import asyncio

async def brew():
    await asyncio.sleep(0.01)   # stands for waiting on a network or disk
    return "potion"

async def main():
    drink = await brew()
    print(drink)                # potion

asyncio.run(main())
```

asyncio is one thread taking turns. A coroutine keeps running until it reaches an `await` that has to wait. Then another task gets a turn.

?> What happens to `brew()` written on its own line, without `await`?
- It runs in the background
- It runs right away and the result is thrown away
+ Its body never runs, and Python warns that it was never awaited
- It blocks until it is done
hint: What does calling a coroutine function return?
why: You get a coroutine object that nobody drives. Python emits a `RuntimeWarning` when it is thrown away.

## Waiting side by side

Two `await`s in a row wait one after the other. To overlap them, start **tasks**. A `TaskGroup` (Python 3.11 and newer) waits for all of them when its block ends:

```python
import asyncio

async def fetch(name, seconds):
    await asyncio.sleep(seconds)
    print("got", name)
    return name

async def main():
    async with asyncio.TaskGroup() as tg:
        slow = tg.create_task(fetch("map", 0.02))
        fast = tg.create_task(fetch("key", 0.01))
    print(slow.result(), fast.result())

asyncio.run(main())
# got key, got map, map key
```

The total time is about the longest wait, not the sum. `asyncio.gather()` also runs things side by side and returns results in argument order.

?> Roughly how long does this take?
```python
await asyncio.sleep(1)
await asyncio.sleep(2)
```
- 1 second
- 2 seconds
+ 3 seconds
- No time at all
look: 2
hint: Is the second sleep started before the first is finished?
why: Each `await` finishes before the next line runs, so the waits add up. Tasks are what make them overlap.

## When a task fails

If one task in a group raises, the group cancels the others and raises an `ExceptionGroup`, which you handle with `except*`:

```python
import asyncio

async def fail():
    raise ValueError("cursed")

async def main():
    try:
        async with asyncio.TaskGroup() as tg:
            tg.create_task(asyncio.sleep(10))
            tg.create_task(fail())
    except* ValueError as group:
        print(group.exceptions[0])   # cursed

asyncio.run(main())
```

`gather()` is different: the first error reaches you, but the other awaitables keep running. If you use `asyncio.create_task()` directly, keep a reference to the task. The loop holds only a weak one, so a forgotten task can vanish before it finishes.

?> In the example, what happens to the 10 second sleep?
+ It is cancelled
- The program waits 10 seconds for it
- It keeps running after `main` returns
- It raises `ValueError` too
hint: What does a `TaskGroup` do with the remaining tasks?
why: The first failure cancels the other tasks in the group, so the program finishes at once.

## Timeouts and cancellation

Waiting forever is a bug. `asyncio.timeout()` (3.11 and newer) cancels the work inside and raises `TimeoutError`, which you catch **outside** the block:

```python
import asyncio

async def main():
    try:
        async with asyncio.timeout(0.01):
            await asyncio.sleep(5)
    except TimeoutError:
        print("too slow")   # too slow

asyncio.run(main())
```

Cancellation arrives as `asyncio.CancelledError` at an `await`. Clean up with `try`/`finally`. If you do catch it, raise it again: swallowing it breaks timeouts and task groups.

?> Why should a coroutine re-raise `CancelledError`?
- Otherwise Python exits
- Otherwise the event loop restarts the task
- It is a `SyntaxError` not to
+ Otherwise whoever cancelled it can't stop it, and timeouts stop working
hint: `asyncio.timeout()` is built on cancellation.
why: Cancellation is a request to stop. A coroutine that swallows it keeps running, which defeats timeouts and task groups.

## Don't block the loop

One blocking call freezes every task, because there is only one thread:

```python
import asyncio
import time

async def bad(name):
    time.sleep(0.01)          # blocks everything
    print(name)

async def good(name):
    await asyncio.sleep(0.01) # lets others run
    print(name)
```

For a blocking library call, `await asyncio.to_thread(func, arg)` moves it to another thread. Python in a browser, including this app's iPhone runner, can't start threads or processes: there `to_thread` raises `RuntimeError`, so try it with Python on your computer.

asyncio helps when your program spends its time **waiting** on many things. It doesn't speed up heavy calculation: use processes for that. For a script that does one thing at a time, ordinary code is simpler.

?> Which program gains most from asyncio?
- One that multiplies large matrices in pure Python
+ One that waits for replies from 200 servers
- One that reads a number and prints its square
- One that sorts a list once
hint: asyncio overlaps waiting, not computing.
why: While one request waits, others can be sent. Pure calculation never yields, so there is nothing to overlap.
