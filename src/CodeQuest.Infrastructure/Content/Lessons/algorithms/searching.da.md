## Kig én ad gangen

**Lineær søgning** starter forrest og tjekker hvert element, indtil det finder det, du leder efter. Det virker på enhver liste og koster O(n).

```python
def linear_search(items, wanted):
    for i, item in enumerate(items):
        if item == wanted:
            return i
    return -1

print(linear_search([7, 3, 9, 1], 9))   # 2
print(linear_search([7, 3, 9, 1], 4))   # -1
```

?> Hvornår ser lineær søgning på alle elementer?
- Når elementet er det første
+ Når elementet er det sidste eller mangler
- Altid
hint: Den stopper, så snart den finder det.
why: Den kan først give op, når den har set dem alle.

## Skær midt over

Er listen **sorteret**, kan du gøre det meget bedre. Se på midten. Er det, du leder efter, større, kan hele venstre halvdel ikke bruges, så smid den væk. Gentag. Det er **binær søgning**, O(log n).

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

`+ 1` og `- 1` er vigtige: uden dem kan søgningen blive ved med at se på det samme sted.

?> Sæt kroppen af binær søgning i rækkefølge.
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
hint: Find midten, før du kigger på den, og giv først op, når området er tomt.
why: Hver runde vælger midten, stopper, hvis det er den rigtige, og smider ellers den halvdel væk, der ikke kan indeholde den.

## Lige til at bruge

Begge sprog har binær søgning indbygget. Pythons `bisect_left` giver den første position, hvor værdien kan sættes ind, så tjek, hvad der står der. C#'s `Array.BinarySearch` giver positionen, eller et negativt tal, når værdien mangler.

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

?> Hvad returnerer `bisect_left([1, 3, 7], 5)`?
- `-1`
+ `2`
- `1`
hint: Hvor skal 5 stå, for at listen forbliver sorteret?
why: 5 passer ind mellem 3 og 7, altså på position 2.
