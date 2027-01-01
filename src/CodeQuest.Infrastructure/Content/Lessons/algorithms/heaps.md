## The smallest on top

A **heap** is a tree kept so that every parent is no bigger than its children. The smallest item is always at the top. Python's `heapq` works on an ordinary list: `heap[0]` is the smallest.

```python
import heapq

heap = []
for x in [5, 1, 4, 2]:
    heapq.heappush(heap, x)

print(heap[0])   # 1
print(heapq.heappop(heap))   # 1
print(heapq.heappop(heap))   # 2
```

Pushing and popping cost O(log n), and looking at the top costs O(1).

?> Is a heap's list fully sorted?
- Yes, always
+ No, only the top is sure to be the smallest
- Only for numbers
hint: The rule is only between parents and children.
why: Keeping less order is what makes a heap quick.

## Priority queues

A heap is the usual way to build a **priority queue**: the most urgent item comes out first. Store pairs, with the priority first.

```python
import heapq

jobs = [(3, "rest"), (1, "fight"), (2, "eat")]
heapq.heapify(jobs)
print(heapq.heappop(jobs)[1])   # fight
```

```csharp
var jobs = new PriorityQueue<string, int>();
jobs.Enqueue("rest", 3);
jobs.Enqueue("fight", 1);
Console.WriteLine(jobs.Dequeue());   // fight
```

C#'s `PriorityQueue` does not promise that items with equal priority come out in the order they went in.

?> Which number comes out first from a `heapq` heap?
+ The smallest
- The newest
- The biggest
hint: It is a min-heap.
why: `heappop` removes the smallest item.

## The top few

A heap is handy when you only want the best few. You don't need to sort everything:

```python
import heapq

scores = [40, 95, 10, 70, 88]
print(heapq.nsmallest(2, scores))   # [10, 40]
print(heapq.nlargest(2, scores))   # [95, 88]
```

?> Why not call `sorted` again every time you need the smallest of a changing list?
- It gives wrong answers
+ It redoes O(n log n) work, where a heap needs O(log n)
- It only works on text
hint: Compare the cost per question.
why: A heap keeps just enough order to answer quickly.
