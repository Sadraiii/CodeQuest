## for loops and range()

A `for` loop runs its block once for each item in a sequence:

```python
for hero in ["Ada", "Linus", "Grace"]:
    print("Welcome,", hero)
```

To count, loop over `range()`. `range(stop)` goes from 0 up to, but not including, `stop`. `range(start, stop, step)` gives more control:

```python
for i in range(3):
    print(i)          # 0, 1, 2
for i in range(10, 0, -3):
    print(i)          # 10, 7, 4, 1
```

?> How many times does `for i in range(2, 8): ...` run its block?
- 8
- 7
+ 6
- 5
hint: `stop` is excluded. List the numbers it produces.
why: It produces 2, 3, 4, 5, 6 and 7, which is 6 numbers. The length of `range(a, b)` is `b - a`.

## while loops

A `while` loop repeats **as long as** its condition is true. Use it when you don't know in advance how many rounds you need:

```python
hp = 10
while hp > 0:
    print("Hit! HP:", hp)
    hp -= 4
print("The slime is defeated")
```

Something in the loop must eventually make the condition false. If nothing does, the loop runs forever (in the Playground, the time limit stops it).

?> What is the last line this prints before "The slime is defeated"?
- `Hit! HP: 0`
+ `Hit! HP: 2`
- `Hit! HP: 4`
- `Hit! HP: -2`
hint: Track `hp`: 10, then 6, then...
why: It prints at 10, 6 and 2. After that `hp` becomes -2, the condition `hp > 0` is false, and the loop stops.

## break, continue and enumerate

`break` leaves the loop right away. `continue` skips to the next round. `enumerate()` gives you the position and the item together:

```python
loot = ["potion", "rock", "sword", "trap", "gem"]
for i, item in enumerate(loot, start=1):
    if item == "rock":
        continue          # skip the rock
    if item == "trap":
        print("A trap! Stop looting.")
        break             # leave the loop
    print(i, item)
```

This prints `1 potion`, `3 sword`, then the trap message. The gem is never reached.

?> What does this print?
```
for n in range(5):
    if n == 3:
        break
    print(n, end=" ")
```
- `0 1 2 3`
+ `0 1 2`
- `0 1 2 4`
- `3`
look: 2
hint: `break` happens before the `print` when `n` is 3.
why: The loop prints 0, 1 and 2. When `n` is 3, `break` ends the loop before printing.
