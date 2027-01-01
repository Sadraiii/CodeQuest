## Prikker og streger

En **graf** er en mængde **knuder**, der er forbundet af **kanter**: byer og veje, eller felter i en labyrint. En almindelig måde at gemme den på er en liste med naboer til hver knude:

```python
roads = {
    "A": ["B", "C"],
    "B": ["A", "D"],
    "C": ["A", "D"],
    "D": ["B", "C", "E"],
    "E": ["D"],
}
print(roads["D"])   # ['B', 'C', 'E']
print(sum(len(n) for n in roads.values()) // 2)   # 5
```

?> Hvor mange naboer har `"A"` ovenfor?
- 1
+ 2
- 5
hint: Se på listen for `"A"`.
why: `"A"` er forbundet med `"B"` og `"C"`.

## I bredden først

**Breadth-first search** udforsker i ringe: alle knuder ét skridt væk, så to og så videre. Den bruger en kø. Første gang den når en knude, er det ad en vej med færrest kanter.

```python
from collections import deque

roads = {"A": ["B", "C"], "B": ["A", "D"], "C": ["A", "D"], "D": ["B", "C", "E"], "E": ["D"]}

steps = {"A": 0}
queue = deque(["A"])
while queue:
    node = queue.popleft()
    for near in roads[node]:
        if near not in steps:
            steps[near] = steps[node] + 1
            queue.append(near)

print(steps["E"])   # 3
```

`steps` husker også, hvilke knuder der er set, så søgningen aldrig går i ring. Den tager O(knuder + kanter).

?> Hvad bruger breadth-first search til at afgøre, hvilken knude der er den næste?
+ En kø
- En stak
- En heap
hint: Den ældste opdagelse går først.
why: Først ind, først ud holder ringene i rækkefølge.

## I dybden først

**Depth-first search** følger én vej så langt som muligt og går så tilbage. Den bruger en stak eller rekursion. Den er god til at finde ud af, **om** man kan komme et sted hen, men dens vej behøver ikke være kort.

```python
roads = {"A": ["B", "C"], "B": ["A"], "C": ["A"], "X": []}
seen = set()

def visit(node):
    seen.add(node)
    for near in roads[node]:
        if near not in seen:
            visit(near)

visit("A")
print(sorted(seen))   # ['A', 'B', 'C']
print("X" in seen)   # False
```

?> Hvad går galt uden settet `seen` i en graf med en løkke i?
- Den springer knuder over
+ Den kører i ring for evigt
- Ingenting
hint: Fra A kan man gå til B og lige tilbage.
why: Uden hukommelse bliver søgningen ved med at besøge de samme knuder.
