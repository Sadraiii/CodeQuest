## Tag det bedste nu

En **grådig** algoritme træffer det valg, der ser bedst ud lige nu, og går aldrig tilbage. Skal den betale et beløb med mønter, tager den den største mønt, der passer, igen og igen.

```python
def greedy(coins, amount):
    used = []
    for coin in sorted(coins, reverse=True):
        while amount >= coin:
            amount -= coin
            used.append(coin)
    return used

print(greedy([1, 5, 10], 27))   # [10, 10, 5, 1, 1]
print(greedy([1, 3, 4], 6))   # [4, 1, 1]
```

Det første svar er det bedst mulige. Det andet er ikke: 3 + 3 bruger to mønter. Grådighed er hurtig, men du skal vise, at den er rigtig til dit problem.

?> Hvad gør den grådige med mønterne 1, 7, 10 og beløbet 14?
- `[7, 7]`
+ `[10, 1, 1, 1, 1]`
- `[10, 7]`
hint: Den tager 10 først.
why: Efter 10 passer kun 1'ere, så den overser de to 7'ere.

## Husk svarene

**Dynamisk programmering** løser hvert mindre problem én gang og gemmer svaret. Det færreste antal mønter til `a` er én mere end det færreste til `a - coin` med den bedste mønt:

```python
def fewest(coins, amount):
    best = [0] + [None] * amount
    for a in range(1, amount + 1):
        options = [best[a - c] for c in coins if c <= a and best[a - c] is not None]
        if options:
            best[a] = min(options) + 1
    return best[amount]

print(fewest([1, 3, 4], 6))   # 2
print(fewest([5, 7], 11))   # None
```

Det tager cirka beløb × mønter trin.

?> Hvad er `best[7]` for mønterne 1, 3, 4?
+ 2
- 3
- 4
hint: 3 og 4.
why: 3 + 4 er 7 med to mønter.

## Gem resultaterne af en rekursion

Almindelig rekursion løser ofte det samme igen og igen. Pythons `cache` husker resultaterne:

```python
from functools import cache

@cache
def ways(stairs):
    if stairs <= 1:
        return 1
    return ways(stairs - 1) + ways(stairs - 2)

print(ways(4))   # 5
print(ways(80))   # 37889062373143906
```

Uden `@cache` ville `ways(80)` tage så lang tid, at det ikke var værd at vente. Med den regnes hvert tal ud én gang. I C# må du selv holde en `Dictionary` med svar.

?> Hvornår hjælper dynamisk programmering?
+ Når de samme mindre problemer dukker op mange gange
- Når alle delproblemer er forskellige
- Kun med mønter
hint: Hvad kan genbruges?
why: At gemme svar kan kun betale sig, når de bliver efterspurgt igen.
