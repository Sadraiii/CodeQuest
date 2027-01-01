## Giv ting de navne, eksperterne bruger

En **domænemodel** er kode, der bruger problemets ord: Order, Quest, Reward. Eric Evans kalder dette ordforråd det **fælles sprog** (ubiquitous language): de samme ord i samtale og i kode.

?> En laugsmester siger "en mission bliver opgivet". Hvad skal metoden hedde?
+ `abandon()`
- `set_flag_3()`
- `update_row()`
hint: Brug de ord, den talende bruger.
why: Kode, der læses som samtalen, er lettere at holde op mod, hvad der var ment.

## Værdier og entiteter

Et **værdiobjekt** defineres af sit indhold: to beløb på 5 guld er ens. En **entitet** har en identitet: to helte, der hedder Ada, er stadig forskellige helte.

```python
from dataclasses import dataclass

@dataclass(frozen=True)
class Gold:
    amount: int

print(Gold(5) == Gold(5))   # True
```

`frozen=True` betyder, at det ikke kan ændres, efter det er lavet.

?> Hvilken af disse er en entitet?
- Farven rød
- Et beløb på 5 guld
+ En bestemt spillers konto
hint: Ville to med samme indhold stadig være to forskellige ting?
why: En konto beholder sin identitet, selv om alle dens data svarer til en andens.

## Invarianter

En **invariant** er noget, der altid skal være sandt, fx "en gruppe rummer højst 4 helte". Lad det objekt, der ejer dataene, håndhæve den.

```python
class Party:
    def __init__(self):
        self._heroes = []

    def join(self, name):
        if len(self._heroes) == 4:
            return False
        self._heroes.append(name)
        return True
```

?> Hvorfor tjekke grænsen inde i `join`?
- Så listen kan udskrives
+ Så ingen, der kalder, nogensinde kan bryde reglen
- Så det kører hurtigere
hint: Hvad nu, hvis fem skærme alle tilføjer helte?
why: Én bevogtet vej ind holder reglen sand overalt.
