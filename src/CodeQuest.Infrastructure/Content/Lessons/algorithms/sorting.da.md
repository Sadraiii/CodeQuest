## Simple sorteringer

**Selection sort** finder det mindste element og lægger det forrest, så det mindste af resten og så videre. Den er nem at følge og laver cirka n² / 2 sammenligninger: O(n²).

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

?> Hvad står forrest efter første runde af selection sort på `[5, 2, 4, 1]`?
- `2`
+ `1`
- `5`
hint: Første runde leder efter det allermindste.
why: 1 byttes frem forrest.

## Merge sort

**Merge sort** deler listen i halve, indtil hver del har ét element, og **fletter** så delene sammen igen. At flette to sorterede lister kræver kun, at man sammenligner de forreste elementer.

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

Der er cirka log n niveauer af halveringer, og hvert niveau fletter n elementer, så det er **O(n log n)**. For en million elementer er det cirka 20 millioner trin i stedet for 500 milliarder.

?> Hvad bliver `[2, 5]` og `[1, 4]` flettet til?
+ `[1, 2, 4, 5]`
- `[2, 5, 1, 4]`
- `[1, 4, 2, 5]`
hint: Tag altid det mindste af de to forreste.
why: 1, så 2, så 4, så 5.

## Quicksort og de indbyggede

**Quicksort** vælger en pivot, lægger mindre elementer på den ene side og større på den anden og sorterer begge sider. Den er som regel O(n log n), men med uheldige pivoter bliver den O(n²).

I rigtige programmer skal du bruge den indbyggede sortering. Pythons `sorted` holder ens elementer i deres gamle rækkefølge (den er **stabil**). C#'s `Array.Sort` og `List<T>.Sort` er ikke stabile, mens LINQ's `OrderBy` er.

```python
heroes = [("Bo", 3), ("Ada", 5), ("Cy", 3)]
print(sorted(heroes, key=lambda h: h[1]))   # [('Bo', 3), ('Cy', 3), ('Ada', 5)]
```

?> Hvilken beholder ens elementer i deres oprindelige rækkefølge?
- `Array.Sort`
- `List<T>.Sort`
+ Pythons `sorted`
hint: Led efter ordet stabil ovenfor.
why: `sorted` er stabil, så Bo bliver stående før Cy.
