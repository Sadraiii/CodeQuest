## Nøgler hører ikke til i koden

En adgangskode eller API-nøgle, der står i en fil, følger med hver kopi af den: til repositoryet, til buildet og til alle laptops.

```python
import os

key = os.environ["PAYMENT_KEY"]     # set where the program runs
```

Hav rigtige hemmeligheder i miljøvariabler eller et secret store, og hold lokale hemmelighedsfiler ude af Git med `.gitignore`.

?> Hvor skal adgangskoden til en produktionsdatabase ligge?
- I `settings.py` i et privat repository
+ I et secret store eller i serverens miljø
- I en kommentar, så holdet kan finde den
hint: Hvem får en kopi af repositoryet?
why: Et privat repository bliver stadig kopieret til mange maskiner og tjenester. Adgangskoden skal kun være der, hvor den bruges.

## En lækket nøgle er lækket

Sletter du linjen i et nyt commit, står den stadig i historikken. Gå ud fra, at nogen har den: **Spær eller udskift nøglen først**, ryd derefter op, og se i loggen, om den er blevet brugt.

?> Du pushede en API-nøgle for en time siden. Hvad gør du først?
- Sletter filen og pusher igen
- Gør repositoryet privat
+ Spærrer nøglen og laver en ny
hint: Hvad virker stadig for en, der allerede har kopieret den?
why: Kun spærring får den kopierede nøgle til at holde op med at virke. Oprydning i historikken kommer bagefter.

## Andres kode

Dit program indeholder pakker, som andre har skrevet. Lås versionerne, så den samme kode installeres hver gang, og opdatér med vilje. pip kan også tjekke hashes, så en ændret fil bliver afvist.

```text
requests==2.32.3 --hash=sha256:...
```

?> Hvad beskytter en låst version med hash imod?
- Alle fejl i pakken
+ At få en anden fil end den, du har godkendt
- Langsomme installationer
hint: En hash er et fingeraftryk.
why: Installationen sammenligner fingeraftrykket. Det siger ikke noget om, om den godkendte version har fejl.

## Hold øje, og reagér

Tjek dine pakker mod sikkerhedsvarsler med et værktøj som `pip-audit` eller din værts advarsler. Kig en ekstra gang på et nyt pakkenavn: Angribere udgiver navne, der er ét bogstav forkerte.

?> En kollega tilføjer `reqeusts` til requirements. Hvad er risikoen?
+ Det kan være en efterligning med skadelig kode
- Ingen, pip retter stavefejl
- Kun at den er langsom at installere
hint: Læs navnet bogstav for bogstav.
why: pip installerer præcis det navn, der står. Typosquatting lever af det.
