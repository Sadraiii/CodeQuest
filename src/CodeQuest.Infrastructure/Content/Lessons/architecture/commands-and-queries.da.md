## Spørg eller ændr, ikke begge dele

**Command–query separation** (Bertrand Meyer) siger, at en metode enten skal **ændre** noget (en command) eller **svare** på et spørgsmål (en query), ikke begge dele. Så kan man trygt kalde queries så tit, man vil.

?> Hvilken metode er en ren query?
+ `balance()` returnerer guldet
- `pay(5)` tager guld og returnerer den nye saldo
- `reset()` rydder kontoen
hint: It must not change anything.
why: At læse saldoen lader kontoen være, som den var.

## En overraskelse, du skal undgå

```python
def next_id(counter):
    counter["value"] += 1     # changes
    return counter["value"]   # and answers

c = {"value": 0}
print(next_id(c), next_id(c))   # 1 2
```

To kald giver forskellige svar, hvilket overrasker den, der tror, den kun læser. Del den i `advance()` og `current()`, når du kan.

?> Hvorfor hjælper rene queries, når man tester?
+ At kalde dem ændrer intet, så en test frit kan spørge
- De er altid hurtigere
- De behøver ingen argumenter
hint: What happens if the test asks twice?
why: At spørge forstyrrer aldrig den tilstand, der testes.

## Adskilte modeller: CQRS

**CQRS** (Command Query Responsibility Segregation) går videre: én model til at skrive og en anden, formet til læsning, til forespørgslerne. Det giver flere bevægelige dele, så brug det kun, hvor læsning og skrivning virkelig er forskellige.

?> Hvornår er CQRS mest sandsynligt det værd?
- Til en lille huskeliste
+ Når læsning og skrivning har meget forskellige behov og belastning
- Altid, for en sikkerheds skyld
hint: Extra parts should pay for themselves.
why: De fleste små systemer klarer sig fint med én model.
