## Take the best now

A **greedy** algorithm makes the choice that looks best right now and never goes back. To pay an amount with coins, it takes the biggest coin that fits, again and again.

```python
def greedy(coins, amount):
    used = []
    for coin in sorted(coins, reverse=True):
        while amount >= coin:
            amount -= coin
            used.append(coin)
    return used

print(greedy([1, 5, 10], 27))   # [10, 10, 5, 1, 1]
print(greedy([1, 3, 4], 6))   # [4, 1, 1]
```

The first answer is the best possible. The second is not: 3 + 3 uses two coins. Greedy is fast, but you must show that it is right for your problem.

?> What does greedy do with coins 1, 7, 10 and amount 14?
- `[7, 7]`
+ `[10, 1, 1, 1, 1]`
- `[10, 7]`
hint: It takes the 10 first.
why: After the 10 only 1s fit, so it misses the two 7s.

## Remember answers

**Dynamic programming** solves each smaller problem once and stores the answer. The fewest coins for `a` is one more than the fewest for `a - coin`, taking the best coin:

```python
def fewest(coins, amount):
    best = [0] + [None] * amount
    for a in range(1, amount + 1):
        options = [best[a - c] for c in coins if c <= a and best[a - c] is not None]
        if options:
            best[a] = min(options) + 1
    return best[amount]

print(fewest([1, 3, 4], 6))   # 2
print(fewest([5, 7], 11))   # None
```

It takes about amount × coins steps.

?> For coins 1, 3, 4, what is `best[7]`?
+ 2
- 3
- 4
hint: 3 and 4.
why: 3 + 4 is 7, with two coins.

## Cache a recursion

Plain recursion often solves the same thing over and over. Python's `cache` remembers results:

```python
from functools import cache

@cache
def ways(stairs):
    if stairs <= 1:
        return 1
    return ways(stairs - 1) + ways(stairs - 2)

print(ways(4))   # 5
print(ways(80))   # 37889062373143906
```

Without `@cache`, `ways(80)` would take longer than your lifetime is worth waiting. With it, each number is worked out once. In C#, keep a `Dictionary` of answers yourself.

?> When does dynamic programming help?
+ When the same smaller problems come up many times
- When every subproblem is different
- Only with coins
hint: What is there to reuse?
why: Storing answers only pays off when they are asked for again.
