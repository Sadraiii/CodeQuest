## Knuder, der peger

I en **linked list** ligger hvert element i sin egen **knude**, og knuden peger på den næste. Elementerne behøver ikke ligge side om side i hukommelsen.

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

For at finde det tredje element må du følge linkene fra starten, så at læse efter position er **O(n)**.

?> Hvad giver `head.next.value` ovenfor?
- `"a"`
+ `"b"`
- `"c"`
hint: `head` er den første knude.
why: Ét skridt fra hovedet er den anden knude.

## Billig at splejse

Har du allerede fat i en knude, ændrer en indsættelse efter den kun to links, uanset hvor lang listen er: **O(1)**.

```python
class Node:
    def __init__(self, value, next=None):
        self.value = value
        self.next = next

head = Node("a", Node("c"))
head.next = Node("b", head.next)
print(head.next.value, head.next.next.value)   # b c
```

?> Hvad skriver du for at fjerne knuden efter `node`?
+ `node.next = node.next.next`
- `node = node.next`
- `node.next.next = node`
hint: Få `node` til at springe naboen over.
why: Intet peger længere på den gamle knude, så den er væk fra listen.

## Begge veje

En **dobbelt linked list** har også et link tilbage til knuden før, så du kan fjerne en knude, når du kun har fat i den. C# har `LinkedList<T>` lige til at bruge. Python har `deque` til at tilføje og fjerne i enderne. Til links efter navn virker to dictionaries fint.

```csharp
var path = new LinkedList<string>(["a", "c"]);
var a = path.First!;
path.AddAfter(a, "b");
Console.WriteLine(string.Join(" ", path));   // a b c
```

En almindelig liste er stadig det bedste valg det meste af tiden: den fylder lidt og kan læse efter position med det samme.

?> Hvad er en linked list dårlig til?
- At indsætte ved siden af en knude, du har fat i
+ At hoppe til element nummer 500.000
- At vokse
hint: Hvordan kommer du derhen?
why: Du må gå linkene ét ad gangen.
