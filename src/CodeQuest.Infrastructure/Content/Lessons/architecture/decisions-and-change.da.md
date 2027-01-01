## Skriv beslutningen ned

En **architecture decision record** (ADR), beskrevet af Michael Nygard, er en kort note: baggrunden, beslutningen og dens følger. Senere læsere får at vide **hvorfor**, ikke kun hvad.

```text
Title: Use SQLite for local storage
Context: One learner, one computer, no server.
Decision: Store data in a SQLite file.
Consequences: Easy to back up. Not for many writers at once.
```

?> Hvad bevarer en ADR først og fremmest?
+ Grundene og afvejningerne bag et valg
- Hele kildekoden
- Hvem der kom for sent til mødet
hint: Code shows what was done; what is missing?
why: Uden grundene kan man ikke se, om valget stadig holder.

## Forandr i små trin

**Strangler fig**-mønsteret (Martin Fowler) udskifter et gammelt system lidt ad gangen: nye funktioner, og siden gamle, flyttes over i den nye kode, mens en router sender hver forespørgsel til den rigtige side.

?> Hvad er fordelen frem for én stor omskrivning?
+ Systemet bliver ved med at virke, og hvert trin kan tjekkes
- Der skal ikke testes
- Det er altid billigere
hint: What if the rewrite goes wrong after a year?
why: Små skridt giver tidlig feedback og kan rulles tilbage.

## Tests som sikkerhedsnet

For at ændre struktur uden at ændre adfærd (**refaktorering**) skal man først have tests, der beskriver, hvad systemet gør nu. Regler kan også tjekkes automatisk, fx "domænet importerer aldrig databasen".

?> Du skal til at refaktorere rodet kode uden tests. Hvad først?
- Skrive det hele om
+ Skrive tests, der fanger dens nuværende adfærd
- Slette de ældste filer
hint: How will you know nothing changed?
why: Tests viser, at adfærden er den samme.
