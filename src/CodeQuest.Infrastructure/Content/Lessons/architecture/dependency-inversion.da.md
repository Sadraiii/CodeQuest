## Afhæng af det, du behøver, ikke af, hvem der gør det

**Dependency inversion-princippet** siger, at regler på højt niveau ikke skal afhænge af detaljer på lavt niveau; begge afhænger af en **abstraktion**. En påmindelsesservice behøver "noget, der kan sende en besked", ikke "Gmail-biblioteket".

?> Hvad skal reglerne for påmindelser afhænge af?
- Et bestemt mailfirmas bibliotek
+ En lille kontrakt som "har en metode `send`"
- Databasedriveren
hint: Reglerne skal overleve et skift af mailudbyder.
why: Alt, der opfylder kontrakten, kan bruges, så reglerne aldrig skal ændres for en ny udbyder.

## Send den ind udefra

At sende en samarbejdspartner ind udefra kaldes **dependency injection**. I Python dur ethvert objekt med den rigtige metode (duck typing); C# erklærer et `interface`.

```python
class ConsoleSender:
    def send(self, text):
        print(text)

class Reminder:
    def __init__(self, sender):
        self.sender = sender

    def remind(self, name):
        self.sender.send(f"{name}, your streak is waiting")

Reminder(ConsoleSender()).remind("Ada")
```

?> Gør `Reminder` færdig, så den kan få en hvilken som helst afsender.
```fill
class Reminder:
    def __init__(self, «sender»):
        self.sender = «sender»

    def remind(self, name):
        «self.sender».send(f"{name}, your streak is waiting")
```
decoy: ConsoleSender()
decoy: print
decoy: Reminder
hint: Klassen skal aldrig selv oprette afsenderen.
why: Afsenderen kommer ind gennem `__init__` og bruges gennem `self.sender`, så en test kan give en falsk.

## Ét sted, der kobler det hele sammen

Et sted, som regel tæt på programmets start, ligger **composition root**: stedet, der opretter de rigtige objekter og kobler dem sammen. Kun det ved, hvilken afsender der bruges.

?> Hvor skal `GmailSender()` oprettes?
- Inde i `Reminder.remind`
+ Der, hvor programmet sættes op
- I hver funktion, der måske får brug for den
hint: Hvilket sted skal kende til valget?
why: Der er kun ét sted at skifte udbyder, og reglerne ved intet om det.
