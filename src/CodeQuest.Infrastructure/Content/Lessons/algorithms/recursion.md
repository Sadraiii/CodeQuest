## A function that calls itself

**Recursion** solves a problem using a smaller copy of the same problem. It needs two things: a **base case** that answers at once, and a step that moves towards it.

```python
def total(n):
    if n == 0:
        return 0
    return n + total(n - 1)

print(total(4))   # 10
```

`total(4)` waits for `total(3)`, which waits for `total(2)`, down to `total(0)`. Then the answers come back up.

?> What happens with no base case?
- It returns 0
+ The calls pile up until the program fails
- It runs once
hint: Nothing tells it to stop.
why: Python raises `RecursionError`, and a C# program crashes with a stack overflow.

## The call stack

Every unfinished call is kept on the **call stack**, so recursion that is n deep uses O(n) memory. Python stops at about 1,000 calls deep by default. For very deep work, use a loop.

```python
import sys

print(sys.getrecursionlimit())   # 1000
```

?> Which call is finished first in `total(3)`?
- `total(3)`
- `total(2)`
+ `total(0)`
hint: The others are waiting for an answer.
why: The base case returns first, then each waiting call.

## Halve the problem

Recursion shines when a problem splits neatly. To raise a number to a power, square the half:

```python
def power(base, exp):
    if exp == 0:
        return 1
    half = power(base, exp // 2)
    if exp % 2 == 0:
        return half * half
    return half * half * base

print(power(2, 10))   # 1024
```

This takes O(log n) calls instead of n. Merge sort and binary search are built on the same idea.

?> Why store `half` instead of calling `power` twice?
+ Two calls would repeat the same work again and again
- Python doesn't allow two calls
- It uses a shorter name
hint: Count the calls if each call makes two.
why: Calling twice turns O(log n) back into O(n).
