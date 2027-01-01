## En række nummererede kasser

En `list` i Python og en `List<T>` i C# gemmer deres elementer side om side i rækkefølge. Computeren kan regne ud, hvor element `i` ligger, så det tager lige lang tid at læse det, uanset hvor lang listen er: **O(1)**.

```python
loot = ["map", "key", "gem"]
print(loot[2])   # gem
loot.append("coin")
print(len(loot))   # 4
```

```csharp
var loot = new List<string> { "map", "key", "gem" };
Console.WriteLine(loot[2]);      // gem
loot.Add("coin");
Console.WriteLine(loot.Count);   // 4
```

At tilføje til **enden** er som regel også O(1). Nu og da må listen flytte til en større plads, men fordelt over mange tilføjelser er prisen stadig lille.

?> Hvad koster cirka det samme for en liste med 10 og en liste med 10 millioner?
+ `loot[5]`
- `"gem" in loot`
- `sum(loot)`
hint: Kun én af dem ved, hvor den skal kigge.
why: Indeksering hopper til pladsen. De to andre læser måske alle elementer.

## Hvad der koster mere

At indsætte eller fjerne **forrest** flytter alle andre elementer, så det er O(n). At søge med `in` eller `Contains` læser elementerne ét ad gangen, også O(n).

```python
queue = ["b", "c"]
queue.insert(0, "a")   # every item shifts
print(queue)   # ['a', 'b', 'c']
print("c" in queue)   # True
```

Et udsnit som `values[10:500]` kopierer de elementer, så det koster det, som udsnittet er langt.

?> Du indsætter forrest i en liste med en million elementer. Cirka hvor mange elementer flytter sig?
- Ét
- Cirka 20
+ Cirka en million
hint: Alle skal gøre plads.
why: Hvert element rykker én plads til højre.

## Læg sammen én gang

Bliver du spurgt om mange summer af dele af en liste, så læg ikke hver del sammen igen. Gem de **løbende summer** én gang. Summen fra `left` op til `right` er så ét minusstykke:

```python
values = [3, 1, 4, 1, 5]
total = [0]
for v in values:
    total.append(total[-1] + v)

print(total)   # [0, 3, 4, 8, 9, 14]
print(total[4] - total[1])   # 6
```

`values[1:4]` er `1, 4, 1`, og summen er 6. At bygge `total` koster O(n) én gang, og hvert spørgsmål derefter er O(1).

?> Hvad er summen af `values[0:3]` med de løbende summer ovenfor?
- `9`
+ `8`
- `4`
hint: Det er `total[3] - total[0]`.
why: `total[3]` er 8, og `total[0]` er 0.
