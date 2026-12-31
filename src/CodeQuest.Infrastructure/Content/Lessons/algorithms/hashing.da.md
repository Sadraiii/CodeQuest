## Direkte til svaret

En **hashtabel** laver en nøgle om til et tal, dens **hash**, og bruger tallet til at afgøre, hvor værdien skal gemmes. At finde den igen kræver ikke en søgning: i gennemsnit er det **O(1)**. Sådan virker `dict` og `set` i Python og `Dictionary` og `HashSet` i C#.

```python
power = {"Ada": 9, "Bo": 4}
print(power["Ada"])   # 9
print("Bo" in power)   # True
print(power.get("Cy", 0))   # 0
```

```csharp
var power = new Dictionary<string, int> { ["Ada"] = 9, ["Bo"] = 4 };
Console.WriteLine(power["Ada"]);                    // 9
Console.WriteLine(power.ContainsKey("Bo"));         // True
Console.WriteLine(power.GetValueOrDefault("Cy"));   // 0
```

?> Et set har en million navne. Cirka hvor lang tid tager `name in names` sammenlignet med et set med ti?
+ Cirka det samme
- 100.000 gange længere
- 20 gange længere
hint: Den går ikke navnene igennem.
why: Hashen siger, hvor der skal kigges.

## Tæl og husk

En dictionary er oplagt til at tælle og til at huske, hvad du allerede har set:

```python
def first_repeat(items):
    seen = set()
    for item in items:
        if item in seen:
            return item
        seen.add(item)
    return None

print(first_repeat([4, 7, 2, 7, 4]))   # 7
print(first_repeat([1, 2, 3]))   # None
```

Uden settet skulle du sammenligne hvert element med alle de tidligere, O(n²). Med det er én gennemgang nok.

?> Hvad returnerer `first_repeat(["a", "b", "b", "a"])`?
- `"a"`
+ `"b"`
- `None`
hint: Hvilket element ses først for anden gang?
why: Det andet `"b"` kommer før det andet `"a"`.

## Prisen

Hashtabeller bruger ekstra hukommelse, og nøgler må ikke ændre sig, mens de ligger der. Derfor kan en liste i Python ikke være en nøgle, men en tuple med uforanderlige værdier kan. Når mange nøgler havner samme sted, bliver opslag langsommere, men gode hashfunktioner gør det sjældent.

```python
visited = {(0, 0), (0, 1)}
print((0, 1) in visited)   # True
```

?> Hvad kan være en nøgle i en dictionary i Python?
- `[1, 2]`
+ `(1, 2)`
- `{1, 2}`
hint: En nøgle må ikke kunne ændre sig.
why: Tupler med tal kan ikke ændre sig. Lister og sets kan.
