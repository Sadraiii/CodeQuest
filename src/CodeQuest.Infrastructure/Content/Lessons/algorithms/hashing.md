## Straight to the answer

A **hash table** turns a key into a number, its **hash**, and uses that number to decide where to keep the value. Finding it again does not mean searching: on average it is **O(1)**. Python's `dict` and `set` and C#'s `Dictionary` and `HashSet` work this way.

```python
power = {"Ada": 9, "Bo": 4}
print(power["Ada"])   # 9
print("Bo" in power)   # True
print(power.get("Cy", 0))   # 0
```

```csharp
var power = new Dictionary<string, int> { ["Ada"] = 9, ["Bo"] = 4 };
Console.WriteLine(power["Ada"]);                    // 9
Console.WriteLine(power.ContainsKey("Bo"));         // True
Console.WriteLine(power.GetValueOrDefault("Cy"));   // 0
```

?> A set holds a million names. About how long does `name in names` take compared with a set of ten?
+ About the same
- 100,000 times longer
- 20 times longer
hint: It does not walk through the names.
why: The hash says where to look.

## Count and remember

A dictionary is perfect for counting, and for remembering what you have already seen:

```python
def first_repeat(items):
    seen = set()
    for item in items:
        if item in seen:
            return item
        seen.add(item)
    return None

print(first_repeat([4, 7, 2, 7, 4]))   # 7
print(first_repeat([1, 2, 3]))   # None
```

Without the set you would compare every item with all the earlier ones, O(n²). With it, one pass is enough.

?> What does `first_repeat(["a", "b", "b", "a"])` return?
- `"a"`
+ `"b"`
- `None`
hint: Which item is seen a second time first?
why: The second `"b"` comes before the second `"a"`.

## The price

Hash tables use extra memory, and keys must not change while they are stored. That is why a Python list can't be a key, but a tuple of unchanging values can. When many keys land in the same place, lookups slow down, but good hash functions make this rare.

```python
visited = {(0, 0), (0, 1)}
print((0, 1) in visited)   # True
```

?> Which can be a key in a Python dictionary?
- `[1, 2]`
+ `(1, 2)`
- `{1, 2}`
hint: A key must not be able to change.
why: Tuples of numbers can't change. Lists and sets can.
