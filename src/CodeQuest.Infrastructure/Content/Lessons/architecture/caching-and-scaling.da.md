## Op eller ud

At **skalere op** betyder en større maskine. At **skalere ud** betyder flere maskiner, der deler arbejdet. At skalere ud virker bedst, når serverne er **tilstandsløse**: enhver af dem kan svare på enhver forespørgsel, fordi sessioner ligger et fælles sted.

?> Hvorfor er tilstandsløse servere nemme at skalere ud?
+ Enhver server kan klare enhver forespørgsel
- De bruger ingen hukommelse
- De fejler aldrig
hint: Hvad hvis næste forespørgsel lander på en anden maskine?
why: Intet, brugeren har brug for, sidder fast på en bestemt server.

## Cache-aside

En **cache** holder kopier af svar tæt på. Med **cache-aside** kigger programmet i cachen; findes svaret ikke, læser det databasen og gemmer resultatet.

```python
db = {"ada": 12}
cache = {}

def get(name):
    if name not in cache:
        cache[name] = db[name]      # miss: læs og gem
    return cache[name]

print(get("ada"))   # 12, fra databasen
print(get("ada"))   # 12, fra cachen
```

?> Hvornår læses databasen i `get`?
- Ved hvert kald
+ Kun når navnet ikke er i cachen
- Aldrig
hint: Hvad tjekker `if`-sætningen?
why: Et træf returnerer den gemte kopi.

## Forældede data

Ændres databasen, har cachen stadig den gamle værdi. Slet posten, når du skriver, eller lad poster udløbe efter en **levetid** (TTL, time to live).

?> Du opdaterer en spillers score i databasen. Hvad holder cachen ærlig?
+ At fjerne den spillers post i cachen
- Ikke at gøre noget
- At tilføje en cache mere
hint: Næste læsning skal give et miss.
why: Næste læsning henter den nye værdi.
