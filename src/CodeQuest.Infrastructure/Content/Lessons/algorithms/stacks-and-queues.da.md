## En stak tallerkener

En **stak** giver det sidste, du lagde i, tilbage først: sidst ind, først ud. Du **pusher** ovenpå og **popper** fra toppen, begge dele i O(1). En liste i Python gør det med `append` og `pop`.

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

?> Du pusher `1`, `2`, `3` og popper to gange. Hvad ligger tilbage på stakken?
+ `1`
- `3`
- `2`
hint: Den nyeste går først.
why: 3 ryger ud, så 2, så 1 er tilbage.

## Parenteser, der passer sammen

En slutparentes skal passe til den **seneste** åbne. Det er præcis det, en stak husker:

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

?> Hvorfor slutter `balanced` med `return not stack`?
- For at tømme stakken
+ Det, der er tilbage, er parenteser, der aldrig blev lukket
- Det er kun for hastighedens skyld
hint: Tænk på `"(("`.
why: Er der åbne parenteser tilbage, passer teksten ikke.

## En kø

En **kø** giver det første, du lagde i, tilbage først: først ind, først ud. Pythons `list.pop(0)` flytter alle elementer, så brug `deque`, som er hurtig i begge ender.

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

?> Gør koden færdig, så folk bliver betjent i den rækkefølge, de kom.
```fill
from collections import «deque»

line = deque(["Ada", "Bo"])
line.«append»("Cy")
print(line.«popleft»())
```
decoy: pop
decoy: list
decoy: appendleft
hint: Nye stiller sig bagerst, og den, der har ventet længst, går fra den anden ende.
why: En kø tilføjer bagerst med `append` og tager forfra med `popleft`.
