## To ord til at bedømme et design

**Kobling** er, hvor meget en del afhænger af det indre i en anden. **Samhørighed** (cohesion) er, hvor meget tingene inde i en del hører sammen. Sigt efter lav kobling og høj samhørighed: så holder en ændring sig ét sted.

?> Hvad vil du gerne have?
+ Lav kobling og høj samhørighed
- Høj kobling og lav samhørighed
- Høj kobling og høj samhørighed
hint: Delene skal kunne stå på egne ben, og hver skal have ét job.
why: Dele, der kun behøver lidt af hinanden og rummer beslægtede ting, kan ændres hver for sig.

## Tæt kobling

Her rækker `report` ind i den måde, en helt gemmer ting på. Hvis `bag` bliver til en dictionary med antal, fx `{"rope": 2, "lamp": 1}`, tæller `len` slagsene og ikke tingene, og så er `report` forkert, uden at nogen opdager det.

```python
class Hero:
    def __init__(self):
        self.bag = ["rope", "lamp"]

def report(hero):
    return len(hero.bag)
```

Spørg objektet i stedet, så kun `Hero` ved, hvad `bag` er.

```python
class Hero:
    def __init__(self):
        self._bag = ["rope", "lamp"]

    def item_count(self):
        return len(self._bag)
```

?> Med `item_count()`, hvad skal ændres, hvis `bag` bliver en dictionary?
- Alle, der kalder
+ Kun klassen `Hero`
- Slet ingenting
hint: Hvem ved stadig, hvordan tingene gemmes?
why: De, der kalder, kender kun metoden, så dens indre frit kan ændres.

## Ting, der ændres sammen

En klasse, der gemmer filer, sender mail **og** udregner XP, har lav samhørighed: den ændres af tre grunde, der ikke hænger sammen. Gruppér kode efter grunden til, at den ændres.

?> Hvad hører sammen med en funktion, der udregner XP?
- En funktion, der formaterer en mail
- En funktion, der åbner databasen
+ Tabellen over, hvor meget XP hvert niveau kræver
hint: Hvilken ændrer sig, når spillets regler ændres?
why: Begge ændres, når reglerne for belønning ændres, så de hører sammen.
