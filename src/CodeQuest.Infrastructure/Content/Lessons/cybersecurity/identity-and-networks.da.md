## Hvem er du, og hvad siger domænet?

De fleste firmanetværk på Windows bruger **Active Directory** (AD). En server, der kaldes en **domain controller**, har domænets konti, grupper og computere og svarer på spørgsmålet "er det virkelig den bruger?", som regel med protokollen Kerberos. Group Policy sender indstillinger derfra ud til maskinerne.

Én konto virker så alle de steder, den har fået adgang til. Det er praktisk, og det betyder, at en stjålet konto også kommer vidt omkring. Hold øje med de magtfulde grupper, frem for alt `Domain Admins`.

Tre vaner begrænser skaden:

- Administratorer bruger en separat admin-konto og kun på maskiner, der er beregnet til administration. En admin, der logger ind på en almindelig pc, kan efterlade loginoplysninger, som malware kan tage.
- [Windows LAPS](https://learn.microsoft.com/en-us/windows-server/identity/laps/laps-overview) giver hver maskine sin egen lokale administratorkode, der skiftes løbende.
- De magtfulde grupper har få medlemmer, medlemmerne er skrevet ned, og listen bliver gennemgået.

?> Hvorfor bør en domæneadministrator ikke bruge den konto til at læse e-mail på en bærbar?
- E-mailprogrammer kan ikke køre under administratorkonti
+ En kompromitteret bærbar kan så opsnappe en konto, der styrer hele domænet
- Man kan kun logge på domain controlleren én gang om dagen
hint: Spørg dig selv, hvad en angriber på den bærbare ville få ud af det.
why: Loginoplysninger, der bruges på en maskine, kan stjæles fra den. Hold de mest magtfulde konti væk fra maskiner, der håndterer indhold, du ikke kan stole på.

## Servicekonti

Programmer har også brug for konti. I AD har en servicekonto ofte et **Service Principal Name** (SPN), og enhver domænebruger må bede om en Kerberos-billet til den service. En del af billetten er krypteret med en nøgle, der er lavet ud fra servicekontoens adgangskode. En angriber, der henter den, kan prøve adgangskoder mod den offline, uden mislykkede logins, der kan opdages. Det kaldes **Kerberoasting**.

Forsvaret handler om adgangskoden og rettighederne, som [Microsofts vejledning](https://www.microsoft.com/security/blog/2024/10/11/microsofts-guidance-to-help-mitigate-kerberoasting) beskriver:

- Brug group Managed Service Accounts (gMSA), hvor Windows laver og skifter en lang tilfældig adgangskode.
- Hvor det ikke kan lade sig gøre, så brug en lang tilfældig adgangskode på mindst 14 tegn.
- Brug AES-kryptering, ikke den ældre RC4.
- Fjern SPN'er og rettigheder, kontoen ikke har brug for.

?> En servicekonto har adgangskoden `Summer2024!`, et SPN og er medlem af Domain Admins. Hvilken ændring mindsker risikoen mest?
- Skjul kontoens navn fra brugerlisten
- Hæv grænsen for, hvornår kontoen bliver låst
+ Fjern den fra Domain Admins, og erstat koden med en lang, tilfældig og administreret kode
hint: Tænk både på, hvor let koden er at gætte, og hvad den giver adgang til.
why: En administreret tilfældig kode gør offline gætteri urealistisk, og uden admin-rettigheder er skaden mindre, hvis kontoen alligevel bliver taget.

## Segmentering

I et fladt netværk kan alle maskiner tale med alle andre. **Segmentering** deler det op i zoner, for eksempel kontor-pc'er, servere, gæster og administration, med en firewall imellem, der kun tillader den trafik, du kan sætte navn på.

```text
kontor-pc'er -> webserver       TCP 443    tillad
kontor-pc'er -> database        TCP 1433   afvis
webserver    -> database        TCP 1433   tillad
gæster       -> alt indenfor               afvis
```

Slut med "afvis alt andet". Så giver et indbrud på én kontor-pc ikke en direkte vej til databasen.

Et segment er kun så virkeligt som dets regler, så test fra hver side, at de blokerede forbindelser fejler.

?> Med reglerne ovenfor bliver en kontor-pc overtaget. Kan den forbinde direkte til databasen på TCP 1433?
+ Nej, den vej er afvist
- Ja, for det må webserveren
- Ja, hvis den bruger HTTPS
hint: Find den linje, der starter, hvor angriberen er, og slutter, hvor angriberen vil hen.
why: Reglerne handler om afsender og modtager. Webserverens tilladelse går ikke videre til kontor-pc'en, men selve webapplikationen skal stadig beskyttes.

## Det grundlæggende om cloud

I clouden sikrer udbyderen bygningerne og hardwaren. Hvor meget mere udbyderen tager sig af, afhænger af tjenesten, men dine data, dine konti og hvem der har adgang, er stadig dit ansvar. Den fordeling kaldes **shared responsibility**.

De typiske fejl er fejl med identitet:

- En storage-container, som alle på internettet kan læse.
- En rolle eller nøgle med langt flere rettigheder, end programmet bruger.
- Adgangsnøgler med lang levetid i kildekoden. Brug hellere platformens managed identities eller roller, som udsteder kortlivede loginoplysninger.
- Admin-konti uden multifaktorgodkendelse.

?> Dit team gemmer filer hos en cloududbyder og kommer til at gøre lageret offentligt. Hvis fejl er det ifølge shared responsibility?
- Udbyderens, fordi udbyderen driver serverne
- Ingens, fordi offentlig er en gyldig indstilling
+ Kundens, fordi adgangsindstillingerne på data er dit ansvar
hint: Skil maskinerne fra de indstillinger, du selv har valgt.
why: Udbyderen driver tjenesten. Du konfigurerer selv, hvem der kan læse dine data.

## Logning og detektion

Forebyggelse svigter nogle gange, så du skal kunne se, hvad der skete. Saml logs et centralt sted, som en angriber på én maskine ikke kan redigere, hold urene synkroniserede, og beslut, hvilke hændelser der skal vække nogen. Log ikke adgangskoder eller tokens.

Nogle event-ID'er i Windows Security-loggen, der er værd at kende:

| ID | Betydning |
|---|---|
| 4624 | En konto loggede ind |
| 4625 | Et login mislykkedes |
| 4720 | En brugerkonto blev oprettet |
| 4732 | Et medlem blev føjet til en lokal sikkerhedsgruppe |
| 4740 | En konto blev låst |
| 1102 | Audit-loggen blev ryddet |

Ét mislykket login er normalt. Én kilde, der fejler én gang mod mange forskellige konti, ligner **password spraying**: man prøver nogle få almindelige adgangskoder på alle, langsomt nok til at undgå låsning.

?> Hvilken logpost fortjener det hurtigste kig?
- Ét 4625 for en bruger en mandag morgen
+ Et 1102 på en server, som ingen havde planlagt at arbejde på
- Et 4624 for en bruger ved brugerens sædvanlige plads
hint: Hvilken hændelse fjerner din mulighed for at se de andre?
why: Det er sjældent, at audit-loggen bliver ryddet, og det kan være et forsøg på at skjule aktivitet. Der skal altid være en kendt grund.
