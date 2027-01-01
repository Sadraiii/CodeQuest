## Count steps, not seconds

How fast a program runs depends on the computer. How many **steps** it takes depends on your code. So we count steps, and ask how that number grows when the input grows.

```python
def total(values):
    steps = 0
    result = 0
    for v in values:
        result += v
        steps += 1
    return result, steps

print(total([1, 2, 3]))   # (6, 3)
print(total(range(1000)))   # (499500, 1000)
```

Ten times as many values means ten times as many steps. That is **linear** growth, written **O(n)**, where `n` is the size of the input.

?> A loop looks at every item once. The list grows from 100 to 1,000 items. What happens to the number of steps?
- It stays the same
+ It grows ten times
- It grows a hundred times
hint: One step per item.
why: The steps follow the size of the input one to one.

## Loops inside loops

Compare every item with every other one, and you have a loop inside a loop:

```python
def pairs(n):
    steps = 0
    for a in range(n):
        for b in range(a + 1, n):
            steps += 1
    return steps

print(pairs(10))   # 45
print(pairs(100))   # 4950
```

Ten times as many items gives about a hundred times as many steps. This is **O(n²)**. Big O keeps only the fastest growing part, so `n * (n - 1) / 2` is still O(n²): the `/ 2` changes the seconds, not the shape.

?> What is the Big O of code that takes `3n + 20` steps?
+ O(n)
- O(3n + 20)
- O(n²)
hint: Drop the constants and keep how it grows.
why: For a big `n`, the 20 hardly matters and the 3 doesn't change the shape.

## Halving

Some work throws away half of what is left at every step. A million becomes one in about 20 steps:

```python
n = 1_000_000
steps = 0
while n > 1:
    n //= 2
    steps += 1
print(steps)   # 19
```

That is **O(log n)**. From best to worst you will meet: O(1), O(log n), O(n), O(n log n), O(n²) and O(2ⁿ).

?> Which grows slowest as `n` gets big?
- O(n)
+ O(log n)
- O(n²)
hint: Think of halving.
why: Doubling `n` adds only one more halving.
