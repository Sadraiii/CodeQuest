## Branches

A **tree** is made of nodes. The top one is the **root**, each node can have children, and a node without children is a **leaf**. In a **binary tree** a node has at most two: left and right.

```python
tree = (8, (3, None, None), (10, None, (14, None, None)))

def count(node):
    if node is None:
        return 0
    value, left, right = node
    return 1 + count(left) + count(right)

print(count(tree))   # 4
```

Trees and recursion fit together: each child is the root of a smaller tree.

?> Which nodes are leaves above?
- 8 and 10
+ 3 and 14
- Only 14
hint: A leaf has no children.
why: 3 has none, and neither has 14. 10 has one child.

## Binary search trees

In a **binary search tree**, everything to the left of a node is smaller and everything to the right is bigger. Searching goes down one side at each node.

```python
class Node:
    def __init__(self, value):
        self.value = value
        self.left = None
        self.right = None

def insert(root, value):
    if root is None:
        return Node(value)
    if value < root.value:
        root.left = insert(root.left, value)
    elif value > root.value:
        root.right = insert(root.right, value)
    return root

def in_order(node):
    if node is None:
        return []
    return in_order(node.left) + [node.value] + in_order(node.right)

root = None
for v in [8, 3, 10, 1, 6]:
    root = insert(root, v)

print(in_order(root))   # [1, 3, 6, 8, 10]
```

Walking left, node, right, called **in-order**, gives the values sorted.

?> In a binary search tree with root 8, where does 6 go?
+ Somewhere in the left subtree
- Somewhere in the right subtree
- Above the root
hint: Compare 6 with 8.
why: 6 is smaller than 8, so it goes left.

## Height matters

A search walks from the root down, so it costs as many steps as the tree is tall. A bushy tree with a million nodes is about 20 to 50 tall. But plant sorted numbers, and every one goes to the same side: the tree becomes a chain and search is O(n). Balanced trees, such as the one behind C#'s `SortedSet<T>`, rearrange themselves to prevent this.

```csharp
var seen = new SortedSet<int> { 8, 3, 10, 1 };
Console.WriteLine(seen.Min);                  // 1
Console.WriteLine(string.Join(" ", seen));    // 1 3 8 10
```

?> What makes a plain binary search tree slow?
- Too many leaves
+ Inserting the values in sorted order
- Negative numbers
hint: Think about where each new value goes.
why: The tree turns into one long chain.
