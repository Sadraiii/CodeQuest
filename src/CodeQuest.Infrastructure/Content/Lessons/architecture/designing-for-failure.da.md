## Dele går i stykker

En server kan være langsom eller nede. Gode systemer bestemmer på forhånd, hvad de så gør. En **timeout** holder op med at vente efter en grænse, så en enkelt langsom del ikke fryser det hele.

?> Hvorfor sætte en timeout på et kald?
+ Så en langsom service ikke kan få dig til at vente for evigt
- For at gøre servicen hurtigere
- For at skjule fejlen
hint: Hvad sker der, hvis der aldrig kommer et svar?
why: Venter man uden grænse, bindes ens egne ressourcer.

## Prøv igen, med omtanke

Nogle fejl går over af sig selv, så et **retry** kan hjælpe. Vent længere hver gang (**exponential backoff**), og stop efter få forsøg. Læg lidt tilfældighed ind, så alle klienter ikke prøver igen samtidig.

```python
delay = 1
for attempt in range(1, 5):
    print(f"attempt {attempt}")
    if attempt < 4:
        print(f"wait {delay}s")
        delay *= 2
```

Gentag kun det, der trygt kan gøres to gange. At læse er som regel trygt; "træk på kortet" er ikke, medmindre servicen genkender en gentagelse, fx med en **idempotency key**.

?> Hvad gør det trygt at prøve en betaling igen?
- En længere timeout
+ Servicen genkender den samme nøgle og trækker kun én gang
- At prøve hurtigere
hint: Servicen skal kunne se, at den har set forespørgslen før.
why: Med nøglen giver en gentagelse det første resultat i stedet for at betale igen.

## Circuit breaker

Efter flere fejl i træk "åbner" en **circuit breaker** (sikring): kald fejler med det samme uden at blive sendt, så den pressede service får tid til at komme sig. Efter en pause slipper den et prøvekald igennem.

?> Hvad gør en åben circuit breaker?
+ Afviser kald med det samme i et stykke tid
- Sender flere kald
- Genstarter serveren
hint: Tænk på sikringen derhjemme.
why: Den skåner begge sider, mens den anden kommer sig.
