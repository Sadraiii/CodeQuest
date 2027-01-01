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

?> Fill the gaps so that the loop hits the slime until its `hp` runs out.
```fill
hp = 10
while hp «>» 0:
    print("Hit! HP:", hp)
    hp «-=» 4
```
decoy: <
decoy: +=
hint: The loop runs while the condition is true, and each round must bring `hp` closer to 0.
why: It repeats while `hp > 0`, and `hp -= 4` takes 4 away each round, so it ends.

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

?> Put the lines in order, so that the program prints the sum of 0 to 4.
```order
total = 0
for n in range(5):
    total += n
print(total)
```
hint: What has to exist before the loop can add to it, and what should happen only once, at the end?
why: `total` starts at 0, the loop adds each number, and the unindented `print` runs once when the loop is done.
