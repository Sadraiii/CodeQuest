## A row of numbered boxes

A Python `list` and a C# `List<T>` keep their items side by side, in order. The computer can work out where item `i` is, so reading it takes the same time however long the list is: **O(1)**.

```python
loot = ["map", "key", "gem"]
print(loot[2])   # gem
loot.append("coin")
print(len(loot))   # 4
```

```csharp
var loot = new List<string> { "map", "key", "gem" };
Console.WriteLine(loot[2]);      // gem
loot.Add("coin");
Console.WriteLine(loot.Count);   // 4
```

Adding at the **end** is usually O(1) too. Now and then the list has to move to a bigger space, but spread over many appends the cost stays small.

?> Which costs about the same for a list of 10 and a list of 10 million?
+ `loot[5]`
- `"gem" in loot`
- `sum(loot)`
hint: Only one of them knows where to look.
why: Indexing jumps to the place. The other two may read every item.

## What costs more

Inserting or removing at the **front** shifts every other item, so it is O(n). Searching with `in` or `Contains` reads items one by one, also O(n).

```python
queue = ["b", "c"]
queue.insert(0, "a")   # every item shifts
print(queue)   # ['a', 'b', 'c']
print("c" in queue)   # True
```

A slice such as `values[10:500]` copies those items, so it costs as much as its length.

?> You insert at the front of a list with a million items. About how many items move?
- One
- About 20
+ About a million
hint: Everyone has to make room.
why: Each item shifts one place to the right.

## Add up once

If you are asked for many sums of parts of a list, don't add each part again. Store the **running totals** once. The sum from `left` up to `right` is then one subtraction:

```python
values = [3, 1, 4, 1, 5]
total = [0]
for v in values:
    total.append(total[-1] + v)

print(total)   # [0, 3, 4, 8, 9, 14]
print(total[4] - total[1])   # 6
```

`values[1:4]` is `1, 4, 1`, and its sum is 6. Building `total` is O(n) once, and every question after that is O(1).

?> With the running totals above, what is the sum of `values[0:3]`?
- `9`
+ `8`
- `4`
hint: It is `total[3] - total[0]`.
why: `total[3]` is 8 and `total[0]` is 0.
