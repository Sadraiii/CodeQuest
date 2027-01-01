## Roads with prices

When edges have **weights**, such as distances or tolls, the path with the fewest edges is not always the cheapest:

```python
roads = {"A": {"B": 10, "C": 1}, "C": {"D": 1}, "D": {"B": 1}, "B": {}}

print(roads["A"]["B"])   # 10
print(roads["A"]["C"] + roads["C"]["D"] + roads["D"]["B"])   # 3
```

?> What is the cheapest price from A to B above?
- 10
+ 3
- 1
hint: Try the detour through C and D.
why: Three cheap roads cost less than one dear one.

## Dijkstra

**Dijkstra's algorithm** always continues from the cheapest node found so far, and a heap hands it over. For each neighbour it checks whether going this way is cheaper than anything seen before.

```python
import heapq

roads = {"A": {"B": 10, "C": 1}, "C": {"D": 1}, "D": {"B": 1}, "B": {}}

best = {"A": 0}
heap = [(0, "A")]
while heap:
    price, town = heapq.heappop(heap)
    if price > best[town]:
        continue
    for there, toll in roads[town].items():
        if price + toll < best.get(there, float("inf")):
            best[there] = price + toll
            heapq.heappush(heap, (price + toll, there))

print(best["B"])   # 3
```

The line with `continue` skips old entries that a cheaper one has replaced.

?> Which town is taken from the heap first after A?
- B, at 10
+ C, at 1
- D, at 2
hint: The heap gives the cheapest. D is not found yet.
why: After A the heap holds B at 10 and C at 1.

## When it works

Dijkstra needs prices that are **never negative**. It decides that the cheapest town so far is finished, and a negative road could later make it cheaper. With a heap the work is about O((nodes + edges) log nodes).

If every road costs the same, plain breadth-first search does the job without a heap.

?> Every road costs 1. What is the simplest good choice?
+ Breadth-first search
- Dijkstra with a heap
- Sorting the roads
hint: Fewest edges is then the cheapest.
why: Both work, but breadth-first search is simpler and faster.
