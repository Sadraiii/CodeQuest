## Usikre indstillinger

Koden kan være korrekt, og systemet alligevel stå åbent på grund af måden, det er sat op på. Security Misconfiguration er nummer to i OWASP Top 10:2025.

Typiske fund:

- En standard- eller eksempelkonto, der stadig har sin oprindelige adgangskode.
- Debugsider i produktion. Stack traces afslører stier og versioner, og Flasks interaktive debugger kan lade en besøgende køre Python.
- Services, porte og eksempelapps, som ingen bruger.
- Cloud-lager eller en database, som alle på internettet kan læse.
- CORS, der accepterer alle origins og samtidig tillader credentials.

```csharp
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}
```

Hold indstillinger i filer eller scripts, der får review ligesom kode, så test og produktion ikke glider fra hinanden gennem rettelser i hånden.

?> En fejlside i produktion viser en stack trace med filstier og biblioteksversioner. Hvad er den bedste rettelse?
- Skjul teksten med CSS
+ Vis en generel fejlside, og skriv detaljerne i serverens log
- Returnér status `200`, så det ser normalt ud
- Fjern al håndtering af exceptions
hint: Udviklerne har stadig brug for detaljerne. Det har den besøgende ikke.
why: Du har stadig oplysningerne i loggen, og de hjælper ikke længere en, der kortlægger dit system.

## Andres kode

Det meste af en applikation er pakker, du ikke selv har skrevet, plus de pakker, de afhænger af. Software Supply Chain Failures er nummer tre i Top 10:2025.

Spørg, hvad du faktisk leverer:

```bash
dotnet package list --vulnerable --include-transitive
pip-audit -r requirements.txt
```

`--include-transitive` tager de indirekte afhængigheder med. `pip-audit` er et separat værktøj fra Python Packaging Authority. Begge sammenligner versioner med offentliggjorte advisories, så et rent resultat betyder kun, at intet kendt blev fundet.

Desuden: commit dine lock-filer, så builds bruger de versioner, du har testet, fjern pakker, du ikke bruger, og tjek det præcise navn, før du installerer. Angribere udgiver pakker med navne, der ligger én tastefejl fra populære pakker. En build-server har hemmeligheder og kan udgive releases, så beskyt den, som du beskytter produktion.

?> En audit af dine direkte afhængigheder er ren. Hvorfor er det ikke nok?
- Direkte afhængigheder kan ikke have sårbarheder
+ En pakke, du bruger, kan trække en sårbar pakke med ind
- Audit-værktøjer virker kun på din egen kode
- Lock-filer retter automatisk sårbarheder
hint: Tænk på, hvad dine afhængigheder selv har brug for for at virke.
why: Indirekte afhængigheder kører i din applikation med den samme adgang som dem, du selv har valgt.

## Logs, der kan svare på spørgsmål

Hvis ingen registrerer, hvad der skete, kan et angreb køre i månedsvis. En nyttig log siger, hvem der gjorde hvad, mod hvilket objekt, hvornår, hvorfra, og om det blev tilladt. Log mislykkede logins, afvist adgang, ændringer af roller og adgangskoder samt serverfejl. Sørg så for, at nogen får en **alarm**. En log, som ingen læser, opdager ingenting.

```python
log.warning("access denied user=%s action=delete invoice=%s ip=%s",
            user_id, invoice_id, ip)
```

Udelad adgangskoder, session-id'er, tokens og kortnumre. Den, der kan læse loggen, ville få dem. Fjern linjeskift fra brugerinput, før du logger det, ellers kan nogen skrive falske linjer i din log.

?> Hvilken af disse bør ikke skrives i loggen?
- Id'et på den bruger, der blev nægtet adgang
- Tidspunktet for et mislykket login
+ Den adgangskode, der blev prøvet
- Den sti, der blev bedt om
hint: Forestil dig, at logfilen bliver kopieret af en, der ikke skal have den.
why: En forkert indtastet adgangskode er ofte næsten den rigtige eller adgangskoden til en anden konto. Selve hændelsen er nok.

## Code review med fokus på sikkerhed

Et sikkerhedsreview følger data, du ikke kan stole på. Start, hvor input kommer ind (request body, query string, headere, cookies, uploadede filer, et andet systems API), og følg det, indtil der bliver gjort noget med det.

Spørg ved hvert stop:

- Hvem må gøre det her, og hvor bliver det tjekket?
- Bliver værdien sat ind i SQL, HTML, en shellkommando eller en filsti?
- Hvad sker der, hvis den mangler, er enorm eller har den forkerte type?
- Hvad afslører en fejl, og ender den med et nej?
- Er der hemmeligheder i koden eller i dens historik?

Søgeværktøjer og scannere finder mønstre. De ved ikke, at kun ejeren af en faktura må hente den, så læs selv autorisationstjekkene. En hemmelighed, der er blevet committet, skal udskiftes, for den bliver i historikken, selvom du sletter linjen.

?> Hvad er der galt her?
```python
def may_open(user, doc):
    try:
        return permissions.check(user, doc)
    except Exception:
        return True
```
- Den fanger fejlen for tidligt til at være hurtig
+ Hvis adgangstjekket går i stykker, gives der adgang
- `user` burde tjekkes efter `doc`
- Intet, for fejlene bliver håndteret
look: 5
hint: Følg den vej, hvor tjekket aldrig giver et svar.
why: Det kaldes at fejle åbent. Når et sikkerhedstjek ikke kan afgøre noget, skal svaret være nej.
