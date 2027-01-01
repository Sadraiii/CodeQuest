## Look one by one

**Linear search** starts at the front and checks each item until it finds the one you want. It works on any list, and costs O(n).

```python
def linear_search(items, wanted):
    for i, item in enumerate(items):
        if item == wanted:
            return i
    return -1

print(linear_search([7, 3, 9, 1], 9))   # 2
print(linear_search([7, 3, 9, 1], 4))   # -1
```

?> When does linear search look at every item?
- When the item is first
+ When the item is last or missing
- Always
hint: It stops as soon as it finds it.
why: It can only give up after it has seen them all.

## Cut in half

If the list is **sorted**, you can do far better. Look at the middle. If what you want is bigger, the whole left half is useless, so throw it away. Repeat. That is **binary search**, O(log n).

```python
def binary_search(items, wanted):
    low, high = 0, len(items) - 1
    while low <= high:
        mid = (low + high) // 2
        if items[mid] == wanted:
            return mid
        if items[mid] < wanted:
            low = mid + 1
        else:
            high = mid - 1
    return -1

print(binary_search([1, 3, 7, 9, 12], 9))   # 3
print(binary_search([1, 3, 7, 9, 12], 2))   # -1
```

The `+ 1` and `- 1` matter: without them the search can look at the same spot for ever.

?> Put the body of binary search in order.
```order
low, high = 0, len(items) - 1
while low <= high:
    mid = (low + high) // 2
    if items[mid] == wanted:
        return mid
    if items[mid] < wanted:
        low = mid + 1
    else:
        high = mid - 1
return -1
```
hint: Find the middle before looking at it, and give up only when the range is empty.
why: Each round picks the middle, stops if it is the one, and otherwise throws away the half that can't hold it.

## Ready-made

Both languages have binary search built in. Python's `bisect_left` gives the first position where the value could be inserted, so check what is there. C#'s `Array.BinarySearch` gives the position, or a negative number when the value is missing.

```python
from bisect import bisect_left

items = [1, 3, 7, 9, 12]
i = bisect_left(items, 9)
print(i < len(items) and items[i] == 9)   # True
print(bisect_left(items, 2))   # 1
```

```csharp
int[] items = [1, 3, 7, 9, 12];
Console.WriteLine(Array.BinarySearch(items, 9));      // 3
Console.WriteLine(Array.BinarySearch(items, 2) < 0);  // True
```

?> What does `bisect_left([1, 3, 7], 5)` return?
- `-1`
+ `2`
- `1`
hint: Where would 5 go to keep the list sorted?
why: 5 fits between 3 and 7, which is position 2.
