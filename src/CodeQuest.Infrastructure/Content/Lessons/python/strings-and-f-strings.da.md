## Indeksering og slicing

En streng er en række tegn, og hvert tegn har en position, der tælles fra **0**. Negative positioner tæller bagfra:

```python
word = "Python"
print(word[0])    # P
print(word[-1])   # n
print(len(word))  # 6
```

Et **slice** `[start:stop]` tager et udsnit. `start` er med, men det er `stop` ikke. Udelader du en af dem, går udsnittet helt ud til kanten:

```python
print(word[0:2])  # Py
print(word[2:])   # thon
print(word[:-1])  # Pytho
```

Strenge er **immutable**, altså uforanderlige: `word[0] = "J"` giver en fejl. Byg i stedet en ny streng: `"J" + word[1:]`.

?> Hvad er `"dragen"[1:4]`?
- `"drag"`
+ `"rag"`
- `"rage"`
- `"ra"`
hint: Tæl fra 0. Startindekset er med, stopindekset er ikke.
why: Indeks 1, 2 og 3 er `r`, `a` og `g`. Indeks 4 er stop, så det kommer ikke med.

## Nyttige strengmetoder

Strenge har **metoder**, som er funktioner, du kalder med et punktum. De returnerer nye strenge og ændrer aldrig den oprindelige:

```python
name = "  ada lovelace  "
print(name.strip())            # ada lovelace
print(name.strip().title())    # Ada Lovelace
print("a,b,c".split(","))      # ['a', 'b', 'c']
print("-".join(["a", "b"]))    # a-b
print("quest".upper())         # QUEST
print("bug" in "debugging")    # True
```

`in` tjekker, om en streng findes inde i en anden. `.replace(old, new)` udskifter tekst, og `.startswith()` og `.endswith()` tjekker, hvad strengen starter og slutter med.

?> Hvad returnerer `"  Hej  ".strip().lower()`?
- `"  hej  "`
+ `"hej"`
- `"Hej"`
- `"  Hej"`
hint: Metoder i en kæde bliver kaldt fra venstre mod højre. Hvad gør hver af dem?
why: `.strip()` fjerner mellemrummene i begge ender og giver `"Hej"`, og `.lower()` laver det om til `"hej"`.

## f-strings

En **f-string** (en streng med et `f` foran anførselstegnet) lader dig skrive udtryk inde i `{}`. Python beregner hvert udtryk og sætter resultatet ind:

```python
hero, xp = "Ada", 1250
print(f"{hero} har {xp} XP")          # Ada har 1250 XP
print(f"Næste niveau ved {xp + 250}")  # Næste niveau ved 1500
print(f"{xp:,} XP")                   # 1,250 XP
print(f"{2 / 3:.2f}")                 # 0.67
```

Efter et kolon kan du angive et **format**: `,` tilføjer tusindtalsseparatorer, og `.2f` viser to decimaler. Python bruger engelsk talformat, så tusinder adskilles med komma og decimaler med punktum. f-strings er den mest brugte måde at bygge tekst på i moderne Python.

?> Hvad giver `f"Guld: {gold * 2}"`, når `gold = 7`?
- `"Guld: {gold * 2}"`
- `"Guld: gold * 2"`
+ `"Guld: 14"`
- `"Guld: 77"`
hint: `f` foran strengen ændrer, hvad der sker med krøllede parenteser.
why: I en f-string bliver udtrykket inde i `{}` beregnet, så `gold * 2` bliver til `14`. Uden `f` ville parenteserne blive udskrevet, præcis som de står.
