## Reglerne i midten

**Ports and adapters**, også kaldet hexagonal arkitektur (Alistair Cockburn), lægger programmets regler i midten. En **port** er en kontrakt, som midten behøver eller tilbyder, fx "gem en score". En **adapter** kobler en port til omverdenen: en database, et web-API, en skærm.

?> Hvad er en adapter?
+ Kode, der kobler en port til en rigtig teknologi
- En regel i spillet
- En slags testresultat
hint: It translates between the middle and the outside world.
why: Reglerne taler deres eget sprog; adapteren oversætter det til SQL, HTTP eller filer.

## Samme regler, to adaptere

Reglerne gemmer gennem en port. Én adapter skriver til en database; en anden holder scorer i hukommelsen til tests.

```python
class MemoryScores:
    def __init__(self):
        self.data = {}

    def save(self, name, score):
        self.data[name] = score

    def best(self):
        return max(self.data, key=self.data.get)

def record(scores, name, score):
    if score >= 0:
        scores.save(name, score)

scores = MemoryScores()
record(scores, "Ada", 12)
record(scores, "Bo", 9)
print(scores.best())   # Ada
```

?> Hvorfor kan `record` testes uden en database?
- Den gemmer aldrig noget
+ Den behøver kun et objekt med `save`
- Tests udskifter Pythons database
look: 11
hint: What is the first argument?
why: Enhver adapter med de rigtige metoder passer, også den i hukommelsen.

## Afhængigheder peger indad

Reglerne importerer aldrig databasekoden. Adapteren afhænger af porten, så man kan skifte SQLite ud med en anden database uden at røre midten.

?> Hvilken import ville bryde reglen?
- At databaseadapteren importerer reglerne
+ At reglerne importerer databaseadapteren
- At en test importerer reglerne
hint: The middle knows nothing about the outside.
why: Hvis midten importerer en adapter, ændres reglerne, når teknologien skiftes.
