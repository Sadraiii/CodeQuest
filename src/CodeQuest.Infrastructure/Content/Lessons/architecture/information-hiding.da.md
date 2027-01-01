## Skjul beslutningen

I 1972 foreslog David Parnas at dele et program op, så hvert modul **skjuler én beslutning**, der sandsynligvis ændrer sig: hvordan data gemmes, hvilket filformat der bruges, hvilken algoritme der kører. Andre ser kun et lille **interface**.

?> Hvad skal et moduls interface vise?
+ Hvad andre kan bede det om at gøre
- Alle lister og dictionaries, det bruger indeni
- Rækkefølgen af dets private hjælpekald
hint: De, der kalder, skal ikke behøve at vide, hvordan det virker.
why: Jo mindre de, der kalder, ved, desto mindre går der i stykker, når det indre ændres.

## Et lille interface, et dybt modul

Denne pung lover to ting. Om den gemmer et tal eller en liste med transaktioner, er dens egen hemmelighed.

```python
class Wallet:
    def __init__(self):
        self._history = []

    def add(self, amount):
        self._history.append(amount)

    def balance(self):
        return sum(self._history)

w = Wallet()
w.add(10)
w.add(-3)
print(w.balance())   # 7
```

?> Hvis `Wallet` i stedet begynder at holde en løbende sum, hvad ændres så for dem, der kalder?
+ Intet, `add` og `balance` virker som før
- De skal læse `_history`
- De skal kalde `add` to gange
hint: De, der kalder, bruger kun de to metoder.
why: Historikken er skjult, så den kan udskiftes.

## Vogt reglerne

Fordi hver ændring går gennem metoder, kan modulet afvise de dårlige. En indledende understregning er Pythons måde at sige "privat, lad være med at røre"; C# håndhæver det med `private`.

```python
def spend(self, amount):
    if amount > self.balance():
        raise ValueError("not enough gold")
    self._history.append(-amount)
```

?> Hvorfor sende forbrug gennem `spend` i stedet for at redigere listen?
- Lister kan ikke rumme negative tal
+ Reglen "aldrig under nul" tjekkes ét sted
- Det bruger mindre hukommelse
hint: Hvor ville du lægge tjekket, hvis alle kunne redigere listen?
why: Én dør betyder ét sted til reglen.
