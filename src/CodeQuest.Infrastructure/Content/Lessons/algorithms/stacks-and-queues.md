## A stack of plates

A **stack** gives back the last thing you put in: last in, first out. You **push** onto the top and **pop** from the top, both O(1). A Python list does this with `append` and `pop`.

```python
stack = []
stack.append("a")
stack.append("b")
print(stack.pop())   # b
print(stack)   # ['a']
```

```csharp
var stack = new Stack<string>();
stack.Push("a");
stack.Push("b");
Console.WriteLine(stack.Pop());   // b
```

?> You push `1`, `2`, `3` and pop twice. What is left on the stack?
+ `1`
- `3`
- `2`
hint: The newest leaves first.
why: 3 leaves, then 2, so 1 remains.

## Matching brackets

A closing bracket must match the **most recent** open one. That is exactly what a stack remembers:

```python
def balanced(text):
    pairs = {")": "(", "]": "["}
    stack = []
    for char in text:
        if char in "([":
            stack.append(char)
        elif char in pairs:
            if not stack or stack.pop() != pairs[char]:
                return False
    return not stack

print(balanced("a[(b)]"))   # True
print(balanced("(]"))   # False
print(balanced("(("))   # False
```

?> Why does `balanced` end with `return not stack`?
- To empty the stack
+ Anything left is a bracket that was never closed
- It is only there for speed
hint: Think about `"(("`.
why: With open brackets left over, the text is not balanced.

## A queue in line

A **queue** gives back the first thing you put in: first in, first out. Python's `list.pop(0)` shifts every item, so use `deque`, which is quick at both ends.

```python
from collections import deque

line = deque(["Ada", "Bo"])
line.append("Cy")
print(line.popleft())   # Ada
print(list(line))   # ['Bo', 'Cy']
```

```csharp
var line = new Queue<string>(["Ada", "Bo"]);
line.Enqueue("Cy");
Console.WriteLine(line.Dequeue());   // Ada
```

?> Which structure fits printing jobs in the order they arrived?
- A stack
+ A queue
- A set
hint: First come, first served.
why: A queue serves the oldest job first.
