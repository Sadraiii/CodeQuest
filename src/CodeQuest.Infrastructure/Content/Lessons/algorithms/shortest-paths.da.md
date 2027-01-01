## Veje med priser

Når kanterne har **vægte**, for eksempel afstande eller told, er vejen med færrest kanter ikke altid den billigste:

```python
roads = {"A": {"B": 10, "C": 1}, "C": {"D": 1}, "D": {"B": 1}, "B": {}}

print(roads["A"]["B"])   # 10
print(roads["A"]["C"] + roads["C"]["D"] + roads["D"]["B"])   # 3
```

?> Hvad er den billigste pris fra A til B ovenfor?
- 10
+ 3
- 1
hint: Prøv omvejen gennem C og D.
why: Tre billige veje koster mindre end én dyr.

## Dijkstra

**Dijkstras algoritme** fortsætter altid fra den billigste knude, der er fundet indtil nu, og en heap leverer den. For hver nabo tjekker den, om denne vej er billigere end alt, hvad den har set før.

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

Linjen med `continue` springer gamle poster over, som en billigere har afløst.

?> Hvilken by tages først ud af heapen efter A?
- B til 10
+ C til 1
- D til 2
hint: Heapen giver den billigste. D er ikke fundet endnu.
why: Efter A indeholder heapen B til 10 og C til 1.

## Hvornår den virker

Dijkstra kræver priser, der **aldrig er negative**. Den afgør, at den hidtil billigste by er færdig, og en negativ vej kunne senere gøre den billigere. Med en heap er arbejdet cirka O((knuder + kanter) log knuder).

Koster alle veje det samme, klarer almindelig breadth-first search opgaven uden en heap.

?> Alle veje koster 1. Hvad er det enkleste gode valg?
+ Breadth-first search
- Dijkstra med en heap
- At sortere vejene
hint: Så er færrest kanter også billigst.
why: Begge virker, men breadth-first search er enklere og hurtigere.
