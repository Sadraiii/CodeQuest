## Tilladelsen kommer først

Den samme scanning er et arbejde, når ejeren har sagt ja til den, og en lovovertrædelse, når ejeren ikke har. At du arbejder i et firma, har en konto der eller mener det godt, giver dig ikke ret til at teste firmaets systemer.

Før enhver test skal du have **skriftlig tilladelse** fra en person, der har bemyndigelse til at give den. Den angiver:

- hvilke systemer der må testes,
- datoer og tidspunkter,
- hvilke metoder der er tilladt.

Et system, som en anden driver, for eksempel en cloudtjeneste eller en leverandørs produkt, kan også kræve den udbyders tilladelse, eller at du følger udbyderens offentliggjorte regler for test. Indtil du har det hele, øver du kun på dine egne maskiner og lab-VM'er.

?> En leder siger på gangen: "Ja ja, prøv bare kræfter med vores intranet." Hvad gør du nu?
- Starter med forsigtige test, for nu har du fået et ja
+ Får det på skrift fra en, der har bemyndigelse over systemet, med scope, datoer og metoder, før du tester
- Tester hjemmefra, så det ikke forstyrrer nogen
hint: Tænk over, hvad du kan vise frem, hvis noget går i stykker, og nogen spørger, hvem der godkendte det.
why: En mundtlig bemærkning sætter ingen grænser og kan komme fra en, der ikke kan godkende det. Skriftlig tilladelse beskytter både ejeren og dig.

## Scope og rules of engagement

**Scope** siger, hvad der er med, og hvad der ikke er. **Rules of engagement** siger, hvordan testen udføres. [NIST](https://csrc.nist.gov/glossary/term/rules_of_engagement) kalder dem retningslinjer og begrænsninger for udførelsen af sikkerhedstest.

```text
I scope:          192.168.56.0/24 (lab), https://shop.lab.test
Uden for scope:   192.168.56.1 (værtsmaskinen)
Hvornår:          hverdage 18:00-22:00
Tilladt:          scanning, manuel test med to testkonti
Ikke tilladt:     denial of service, social engineering, rigtige kundedata
Stop og ring:     tjenesten går ned, rigtige persondata dukker op, tegn på en rigtig angriber
Kontakter:        systemejer og en teknisk kontakt med telefonnumre
```

Finder du en vej, der fører ud af scope, så stop ved kanten, skriv det ned og spørg. En ændring af scope sker også skriftligt.

?> Under en test finder du en adgangskode, der ville åbne en server uden for scope. Hvad er rigtigt?
- Log ind én gang for at bevise konsekvensen, og rapportér det så
- Slet filen, den stod i, så ingen andre kan bruge den
+ Brug den ikke dér; notér, hvor du fandt den, og fortæl det til din kontakt
hint: At have en nøgle og at have lov til at bruge den er to forskellige ting.
why: Hvis du brugte den, ville det være adgang uden tilladelse. Den blotlagte kode er allerede et fund, og ejeren bestemmer, hvad der skal ske.

## Vurdering af risiko

En rapport skal sige, hvad der skal rettes først. Risiko kombinerer, hvor **sandsynligt** det er, at et problem bliver udnyttet, med hvor stor **skade** det vil gøre på netop denne organisation.

| | Lav konsekvens | Mellem konsekvens | Høj konsekvens |
|---|---|---|---|
| **Høj sandsynlighed** | Mellem | Høj | Kritisk |
| **Mellem sandsynlighed** | Lav | Mellem | Høj |
| **Lav sandsynlighed** | Lav | Lav | Mellem |

Tabellen er et eksempel. Aftal den, I bruger, før testen, og skriv begrundelsen ved hver vurdering.

Du møder også [CVSS](https://www.first.org/cvss/v4-0/), en score fra 0.0 til 10.0 for, hvor alvorlig en sårbarhed er. I version 4.0 er 9.0 og op Critical, og 7.0 til 8.9 er High. En alvorlighedsscore alene ved ikke, hvor vigtigt dit system er, så det må du selv lægge til.

?> Den samme fejl findes på en offentlig betalingsserver og på en lab-maskine med testdata. Hvordan bør vurderingerne se ud i forhold til hinanden?
+ Betalingsserveren har som regel den højeste risiko, fordi både eksponering og skade er større
- De skal være ens, fordi fejlen er den samme
- Lab-maskinen har den højeste risiko, fordi den er lettere at teste
hint: Se på begge akser i tabellen for hver maskine.
why: Risikoen afhænger af, hvem der kan nå fejlen, og hvad der går tabt, hvis de gør.

## Rapporten

Rapporten er det, ejeren betaler for. Start med et kort resumé i almindeligt sprog: hvad der blev testet, de værste problemer, og hvad der skal gøres ved dem. Angiv derefter scope, datoer og det, du ikke kunne teste, og lav ét afsnit pr. fund.

```text
Titel:     Enhver indlogget bruger kan læse andres ordrer
Risiko:    Høj (sandsynlig: kræver kun en konto; konsekvens: navne og adresser)
Sted:      GET /api/orders/{id} på shop.lab.test
Trin:      1. Log ind som testbruger A
           2. Hent en ordre, der tilhører testbruger B
           3. Serveren returnerer den med status 200
Bevis:     request og svar med persondata sløret
Løsning:   tjek på serveren, at ordren tilhører den indloggede bruger
```

En anden skal kunne gentage trinene. Vis kun så mange følsomme data, som det kræver at bevise pointen, og opbevar og send rapporten sikkert. Den er et kort over svaghederne.

?> Hvilken sætning hører hjemme i et godt fund?
- "Sikkerheden i API'et er meget dårlig"
+ "Da jeg var logget ind som bruger A, gav en request efter ordre 1002, der tilhører bruger B, B's adresse"
- "Jeg hackede ordrerne"
hint: Hvilken af dem kan en udvikler genskabe?
why: Et fund fortæller, hvad du gjorde, og hvad der skete, så læseren kan tjekke og rette det.

## Retest

Et fund er ikke lukket, fordi en udvikler siger, det er rettet. Kør de oprindelige trin igen i et miljø og tidsrum, du stadig har tilladelse til. Prøv derefter beslægtede varianter: andre metoder på samme ressource, andre endpoints med samme mønster.

Notér en status for hvert fund, for eksempel rettet, delvist rettet, ikke rettet eller risiko accepteret. At acceptere en risiko er ejerens beslutning, ikke testerens, og den skal skrives ned med et navn.

Ryd op bagefter: fjern testkonti og filer, du har oprettet, og slet eller aflevér indsamlede data som aftalt.

?> Rettelsen blokerer `GET /api/orders/{id}` for andre brugere. Hvad bør retesten ellers tjekke?
- Ingenting, den rapporterede request fejler nu
- Om rettelsen fik siden til at indlæse hurtigere
+ Om det også er blokeret at opdatere eller slette en anden brugers ordre
hint: Det manglende tjek kan have manglet flere steder.
why: Den samme fejl går ofte igen på tværs af metoder og endpoints. En retest bekræfter, at svagheden er væk, ikke kun én request.
