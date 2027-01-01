## Dots and lines

A **graph** is a set of **nodes** joined by **edges**: towns and roads, or squares in a maze. A common way to store it is a list of neighbours for each node:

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

?> How many neighbours does `"A"` have above?
- 1
+ 2
- 5
hint: Look at the list for `"A"`.
why: `"A"` is joined to `"B"` and `"C"`.

## Breadth first

**Breadth-first search** explores in rings: all nodes one step away, then two, and so on. It uses a queue. The first time it reaches a node is by a path with the fewest edges.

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

`steps` also remembers which nodes were seen, so the search never goes round in circles. It takes O(nodes + edges).

?> What does breadth-first search use to decide which node is next?
+ A queue
- A stack
- A heap
hint: The oldest discovery goes first.
why: First in, first out keeps the rings in order.

## Depth first

**Depth-first search** follows one path as far as it can, then backs up. It uses a stack, or recursion. It is good for finding out **whether** you can get somewhere, but its path need not be short.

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

?> What goes wrong without the `seen` set on a graph with a loop?
- It skips nodes
+ It goes round for ever
- Nothing
hint: From A you can go to B and straight back.
why: Without memory the search keeps revisiting the same nodes.
