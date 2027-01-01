## Tre lag

En almindelig måde at ordne et program på er i **lag**: præsentation (skærme og API), domæne (reglerne) og data (lagring). Et lag taler med det under sig, ikke op igen.

```text
presentation  →  domain  →  data
```

Det er den klassiske udgave. De næste to lektioner vender pilen mellem domæne og data om.

?> En helt afslutter en lektion. Sæt turen gennem de tre lag i rækkefølge.
```order
Skærmen tager imod klikket
Domænet bestemmer XP
Datalaget gemmer den
Skærmen viser den nye sum
```
hint: Klikket starter øverst, og intet kan vises, før det er regnet ud og gemt.
why: Præsentationen tager imod input, domænet anvender reglen, datalaget gemmer resultatet, og præsentationen viser det.

## Hold skærmen tynd

Skærmen læser input og viser output. Den beder domænet om svaret.

```python
def xp_for(lessons):          # domæne
    return lessons * 10

def show(lessons):            # præsentation
    print(f"XP: {xp_for(lessons)}")
```

Hvis der senere kommer en telefonapp, kalder den også `xp_for`, og reglen bliver ikke kopieret.

?> Hvorfor ikke udregne XP inde i `show`?
- `print` kan ikke gange
+ En skærm nummer to skulle have en kopi af reglen
- Funktioner skal være korte
hint: Tænk på, at der kommer en telefonapp.
why: Kopier af en regel glider fra hinanden.

## Prisen for lag

Lag giver flere trin. Et lille script har ikke brug for dem; et program, der skal vokse, har glæde af dem. I et strengt lagdelt design rører præsentationen aldrig data direkte.

?> Må skærmen i et strengt lagdelt design selv forespørge i databasen?
- Ja, det er hurtigere
+ Nej, den går gennem laget under sig
- Kun i weekender
hint: Hvilket lag taler skærmen med?
why: Springes et lag over, spredes lagringsdetaljer og regler ud i skærmene.
