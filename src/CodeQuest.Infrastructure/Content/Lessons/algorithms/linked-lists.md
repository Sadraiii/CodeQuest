## Nodes that point

In a **linked list** each item sits in its own **node**, and the node points to the next one. The items do not have to lie side by side in memory.

```python
class Node:
    def __init__(self, value, next=None):
        self.value = value
        self.next = next

head = Node("a", Node("b", Node("c")))

node = head
while node:
    print(node.value, end="")
    node = node.next
print()
```

To find the third item you must follow the links from the start, so reading by position is **O(n)**.

?> What does `head.next.value` give above?
- `"a"`
+ `"b"`
- `"c"`
hint: `head` is the first node.
why: One step from the head is the second node.

## Cheap to splice

If you already hold a node, inserting after it only changes two links, however long the list is: **O(1)**.

```python
class Node:
    def __init__(self, value, next=None):
        self.value = value
        self.next = next

head = Node("a", Node("c"))
head.next = Node("b", head.next)
print(head.next.value, head.next.next.value)   # b c
```

?> To remove the node after `node`, what do you write?
+ `node.next = node.next.next`
- `node = node.next`
- `node.next.next = node`
hint: Make `node` skip over its neighbour.
why: Nothing points at the old node any more, so it is gone from the list.

## Both ways

A **doubly linked list** also links back to the node before, so you can remove a node when you only hold that node. C# has `LinkedList<T>` ready-made. Python has `deque` for adding and removing at the ends. For links by name, two dictionaries work well.

```csharp
var path = new LinkedList<string>(["a", "c"]);
var a = path.First!;
path.AddAfter(a, "b");
Console.WriteLine(string.Join(" ", path));   // a b c
```

A normal list is still the better choice most of the time: it is compact and reads by position at once.

?> What is a linked list bad at?
- Inserting next to a node you hold
+ Jumping to item number 500,000
- Growing
hint: How do you get there?
why: You must walk the links one at a time.
