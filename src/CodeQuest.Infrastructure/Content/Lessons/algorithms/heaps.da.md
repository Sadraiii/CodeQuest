## Den mindste øverst

En **heap** er et træ, der holdes sådan, at ingen forælder er større end sine børn. Det mindste element ligger altid øverst. Pythons `heapq` arbejder på en almindelig liste: `heap[0]` er den mindste.

```python
import heapq

heap = []
for x in [5, 1, 4, 2]:
    heapq.heappush(heap, x)

print(heap[0])   # 1
print(heapq.heappop(heap))   # 1
print(heapq.heappop(heap))   # 2
```

At pushe og poppe koster O(log n), og at kigge øverst koster O(1).

?> Er listen i en heap helt sorteret?
- Ja, altid
+ Nej, kun toppen er med sikkerhed den mindste
- Kun for tal
hint: Reglen gælder kun mellem forældre og børn.
why: Netop fordi den holder mindre orden, er en heap hurtig.

## Prioritetskøer

En heap er den sædvanlige måde at bygge en **prioritetskø** på: det mest presserende kommer ud først. Gem par med prioriteten først.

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

C#'s `PriorityQueue` lover ikke, at elementer med samme prioritet kommer ud i den rækkefølge, de kom ind.

?> Hvilket tal kommer først ud af en heap fra `heapq`?
+ Det mindste
- Det nyeste
- Det største
hint: Det er en min-heap.
why: `heappop` fjerner det mindste element.

## De øverste få

En heap er praktisk, når du kun vil have de få bedste. Du behøver ikke sortere det hele:

```python
import heapq

scores = [40, 95, 10, 70, 88]
print(heapq.nsmallest(2, scores))   # [10, 40]
print(heapq.nlargest(2, scores))   # [95, 88]
```

?> Hvorfor ikke kalde `sorted` igen, hver gang du skal bruge det mindste i en liste, der ændrer sig?
- Den giver forkerte svar
+ Den gentager O(n log n) arbejde, hvor en heap klarer sig med O(log n)
- Den virker kun på tekst
hint: Sammenlign prisen pr. spørgsmål.
why: En heap holder netop nok orden til at svare hurtigt.
