## Simple sorts

**Selection sort** finds the smallest item and puts it first, then the smallest of the rest, and so on. It is easy to follow and takes about n² / 2 comparisons: O(n²).

```python
def selection_sort(items):
    items = list(items)
    for i in range(len(items)):
        smallest = i
        for j in range(i + 1, len(items)):
            if items[j] < items[smallest]:
                smallest = j
        items[i], items[smallest] = items[smallest], items[i]
    return items

print(selection_sort([5, 2, 4, 1]))   # [1, 2, 4, 5]
```

?> After the first round of selection sort on `[5, 2, 4, 1]`, what is in front?
- `2`
+ `1`
- `5`
hint: The first round looks for the smallest of all.
why: 1 is swapped to the front.

## Merge sort

**Merge sort** splits the list in halves until each piece has one item, then **merges** the pieces back together. Merging two sorted lists only needs to compare their front items.

```python
def merge_sort(items):
    if len(items) < 2:
        return items
    middle = len(items) // 2
    left = merge_sort(items[:middle])
    right = merge_sort(items[middle:])
    merged = []
    i = j = 0
    while i < len(left) and j < len(right):
        if left[i] <= right[j]:
            merged.append(left[i])
            i += 1
        else:
            merged.append(right[j])
            j += 1
    return merged + left[i:] + right[j:]

print(merge_sort([5, 2, 4, 1, 3]))   # [1, 2, 3, 4, 5]
```

There are about log n levels of halving and each level merges n items, so it is **O(n log n)**. For a million items that is about 20 million steps instead of 500 billion.

?> What are `[2, 5]` and `[1, 4]` merged?
+ `[1, 2, 4, 5]`
- `[2, 5, 1, 4]`
- `[1, 4, 2, 5]`
hint: Always take the smaller of the two front items.
why: 1, then 2, then 4, then 5.

## Quicksort and the built-ins

**Quicksort** picks a pivot, puts smaller items on one side and bigger ones on the other, and sorts both sides. It is usually O(n log n), but with unlucky pivots it becomes O(n²).

In real programs, use the built-in sort. Python's `sorted` keeps equal items in their old order (it is **stable**). C#'s `Array.Sort` and `List<T>.Sort` are not stable, while LINQ's `OrderBy` is.

```python
heroes = [("Bo", 3), ("Ada", 5), ("Cy", 3)]
print(sorted(heroes, key=lambda h: h[1]))   # [('Bo', 3), ('Cy', 3), ('Ada', 5)]
```

?> Which one keeps equal items in their original order?
- `Array.Sort`
- `List<T>.Sort`
+ Python's `sorted`
hint: Look for the word stable above.
why: `sorted` is stable, so Bo stays before Cy.
