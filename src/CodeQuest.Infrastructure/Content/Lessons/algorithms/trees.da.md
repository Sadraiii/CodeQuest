## Grene

Et **træ** består af knuder. Den øverste er **roden**, hver knude kan have børn, og en knude uden børn er et **blad**. I et **binært træ** har en knude højst to: venstre og højre.

```python
tree = (8, (3, None, None), (10, None, (14, None, None)))

def count(node):
    if node is None:
        return 0
    value, left, right = node
    return 1 + count(left) + count(right)

print(count(tree))   # 4
```

Træer og rekursion passer sammen: hvert barn er roden i et mindre træ.

?> Hvilke knuder er blade ovenfor?
- 8 og 10
+ 3 og 14
- Kun 14
hint: Et blad har ingen børn.
why: 3 har ingen, og det har 14 heller ikke. 10 har ét barn.

## Binære søgetræer

I et **binært søgetræ** er alt til venstre for en knude mindre, og alt til højre er større. En søgning går ned ad én side ved hver knude.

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

Går man venstre, knude, højre, kaldet **in-order**, får man værdierne sorteret.

?> Hvor skal 6 hen i et binært søgetræ med roden 8?
+ Et sted i venstre undertræ
- Et sted i højre undertræ
- Over roden
hint: Sammenlign 6 med 8.
why: 6 er mindre end 8, så det går til venstre.

## Højden betyder noget

En søgning går fra roden og ned, så den koster lige så mange trin, som træet er højt. Et buskede træ med en million knuder er cirka 20 til 50 højt. Men planter du sorterede tal, går hvert tal til samme side: træet bliver en kæde, og søgning er O(n). Balancerede træer, som det bag C#'s `SortedSet<T>`, omarrangerer sig selv for at undgå det.

```csharp
var seen = new SortedSet<int> { 8, 3, 10, 1 };
Console.WriteLine(seen.Min);                  // 1
Console.WriteLine(string.Join(" ", seen));    // 1 3 8 10
```

?> Hvad gør et almindeligt binært søgetræ langsomt?
- For mange blade
+ At indsætte værdierne i sorteret rækkefølge
- Negative tal
hint: Tænk på, hvor hver ny værdi havner.
why: Træet bliver til én lang kæde.
