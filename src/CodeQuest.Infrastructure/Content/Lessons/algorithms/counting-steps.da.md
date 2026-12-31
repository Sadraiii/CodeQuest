## Tæl trin, ikke sekunder

Hvor hurtigt et program kører, afhænger af computeren. Hvor mange **trin** det tager, afhænger af din kode. Derfor tæller vi trin og spørger, hvordan tallet vokser, når inputtet vokser.

```python
def total(values):
    steps = 0
    result = 0
    for v in values:
        result += v
        steps += 1
    return result, steps

print(total([1, 2, 3]))   # (6, 3)
print(total(range(1000)))   # (499500, 1000)
```

Ti gange så mange værdier giver ti gange så mange trin. Det er **lineær** vækst, skrevet **O(n)**, hvor `n` er inputtets størrelse.

?> Et loop ser på hvert element én gang. Listen vokser fra 100 til 1.000 elementer. Hvad sker der med antallet af trin?
- Det er det samme
+ Det bliver ti gange større
- Det bliver hundrede gange større
hint: Ét trin pr. element.
why: Antallet af trin følger inputtets størrelse en til en.

## Loops inde i loops

Sammenligner du hvert element med alle andre, har du et loop inde i et loop:

```python
def pairs(n):
    steps = 0
    for a in range(n):
        for b in range(a + 1, n):
            steps += 1
    return steps

print(pairs(10))   # 45
print(pairs(100))   # 4950
```

Ti gange så mange elementer giver cirka hundrede gange så mange trin. Det er **O(n²)**. Big O beholder kun den del, der vokser hurtigst, så `n * (n - 1) / 2` er stadig O(n²): `/ 2` ændrer sekunderne, ikke formen.

?> Hvad er Big O for kode, der tager `3n + 20` trin?
+ O(n)
- O(3n + 20)
- O(n²)
hint: Smid konstanterne væk, og behold væksten.
why: Når `n` er stort, betyder de 20 næsten intet, og 3-tallet ændrer ikke formen.

## Halvering

Noget arbejde smider halvdelen af resten væk i hvert trin. En million bliver til én på cirka 20 trin:

```python
n = 1_000_000
steps = 0
while n > 1:
    n //= 2
    steps += 1
print(steps)   # 19
```

Det er **O(log n)**. Fra bedst til værst kommer du til at møde: O(1), O(log n), O(n), O(n log n), O(n²) og O(2ⁿ).

?> Hvilken vokser langsomst, når `n` bliver stort?
- O(n)
+ O(log n)
- O(n²)
hint: Tænk på halvering.
why: Fordobler du `n`, kommer der kun én halvering mere.
