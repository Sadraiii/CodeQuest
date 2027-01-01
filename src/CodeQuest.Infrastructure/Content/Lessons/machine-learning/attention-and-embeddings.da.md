## Ord som lister af tal

En model kan ikke sammenligne ord som tekst. En **embedding** giver hvert ord en liste af tal, lært så ord, der bruges på lignende måder, ender tæt på hinanden.

```python
import math

def cosine(a, b):
    dot = sum(x * y for x, y in zip(a, b))
    return dot / (math.hypot(*a) * math.hypot(*b))

print(round(cosine([1, 1], [2, 2]), 2))    # 1.0
print(round(cosine([1, 0], [0, 1]), 2))    # 0.0
```

?> Hvad betyder en cosine similarity på 1?
- De to lister er ens
+ De peger i samme retning
- Ordene staves ens
hint: Sammenlign [1, 1] med [2, 2].
why: Cosine ser kun på retningen, så forskellige længder kan stadig give 1.

## Softmax

**Softmax** laver vilkårlige scorer om til positive vægte, der tilsammen giver 1. Større scorer får større andele.

```python
import math

scores = [2.0, 1.0, 0.0]
exps = [math.exp(s) for s in scores]
print([round(e / sum(exps), 2) for e in exps])   # [0.67, 0.24, 0.09]
```

?> Tre scorer er lige store. Hvilke vægte giver softmax?
- 1, 1, 1
- 0, 0, 0
+ En tredjedel til hver
hint: Vægtene skal give 1 tilsammen.
why: Lige store scorer giver lige store andele.

## Attention

I **attention** sammenlignes en query med en key for hvert ord. Softmax laver scorerne om til vægte, og svaret er den vægtede blanding af values.

```python
weights = [0.9, 0.1]
values = [[1.0, 0.0], [0.0, 1.0]]
mix = [sum(w * v[i] for w, v in zip(weights, values)) for i in range(2)]
print(mix)    # [0.9, 0.1]
```

I en transformer er scorerne prikprodukter divideret med kvadratroden af keyens størrelse, og queries, keys og values beregnes ud fra hvert ord med lærte vægte.

?> Hvad siger et ords attention-vægt?
+ Hvor meget af ordets value der kommer med i blandingen
- Hvor tit ordet forekommer i sproget
- Om ordet er korrekt
hint: Se på, hvordan `mix` beregnes.
why: Outputtet er en vægtet sum. En vægt er ordets andel i den.

## Brug med omtanke

Store sprogmodeller er bygget af mange attention-lag. De forudsiger sandsynlig tekst, og det er ikke det samme som sand tekst. Tjek det, der betyder noget, og send dem ikke private data, du ikke må dele.

?> En model nævner en biblioteksfunktion med stor sikkerhed. Hvad bør du gøre?
- Stole på det, den er jo sikker
+ Tjekke den officielle dokumentation
- Stille samme spørgsmål, indtil den er enig
hint: Sandsynligt er ikke det samme som sandt.
why: Et flydende svar kan stadig være opfundet. Dokumentationen er kilden.
