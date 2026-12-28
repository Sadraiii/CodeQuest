## Hvad beskytter du?

**Trusselsmodellering** er at tænke igennem, hvordan et system kan misbruges, før nogen gør det. En udbredt ramme er fire spørgsmål: hvad arbejder vi på, hvad kan gå galt, hvad vil vi gøre ved det, og gjorde vi det godt nok?

Til det første skriver du tre ting ned:

- **Aktiver:** det, der ville gøre ondt at miste eller få ændret. Kundedata, penge, muligheden for at tage imod ordrer.
- **Indgange:** hvor input kommer ind. Formularer, API'er, filuploads, adminsider, dem, der tager telefonen.
- **Trust boundaries (tillidsgrænser):** hvor data går fra noget, der er mindre betroet, til noget mere betroet.

En lille tegning med kasser og pile er nok:

```text
[browser] --HTTPS-->| [webapp] --> [database]
[admin]   --VPN---->|     |
                          +--> [betalingsudbyder]
```

`|` markerer en tillidsgrænse. Hver pil, der krydser den, kræver tjek på modtagersiden.

?> Hvilken af disse er et aktiv?
- Loginformularen
- Firewallen
+ Listen over kunder og deres ordrer
- HTTPS-porten
hint: Et aktiv er det, nogen gerne vil stjæle, ændre eller ødelægge, og ikke vejen derind.
why: Kundedata er det, du beskytter. Formularen og porten er indgange, og firewallen er en beskyttelse.

## Hvad kan gå galt?

**STRIDE** er en tjekliste med seks slags trusler. Gå hver pil og kasse i din tegning igennem med den:

| Trussel | Spørgsmål |
|---|---|
| Spoofing | Kan nogen udgive sig for at være en anden bruger eller et andet system? |
| Tampering | Kan data ændres, som ikke må ændres? |
| Repudiation | Kan nogen nægte en handling, fordi intet registrerede den? |
| Information disclosure | Kan nogen læse det, de ikke må? |
| Denial of service | Kan nogen forhindre andre i at bruge systemet? |
| Elevation of privilege | Kan nogen få rettigheder, de ikke har fået tildelt? |

Skriv hver trussel som en sætning med en aktør, en handling og et resultat: "En kunde, der er logget ind, ændrer ordrenummeret i adressen og læser en anden kundes faktura."

?> En butik registrerer ikke, hvem der har ændret prisen på en vare. Hvilken STRIDE-kategori åbner det især for?
- Spoofing
+ Repudiation
- Denial of service
- Elevation of privilege
hint: Tænk på samtalen, efter den forkerte pris er opdaget.
why: Uden en registrering kan den, der lavede ændringen, nægte det, og ingen kan vise noget andet.

## Vælg, hvad der skal gøres først

Du finder flere trusler, end du kan rette på én gang. Giv hver en grov **sandsynlighed** og **konsekvens**, for eksempel 1 til 3, og begynd med det højeste produkt.

For hver trussel vælger du en af fire reaktioner:

- **Afhjælp:** tilføj en kontrol, for eksempel et tjek af ejerskab.
- **Fjern:** tag den funktionalitet væk, der skaber truslen.
- **Overfør:** lad en, der står bedre til det, bære den, for eksempel en betalingsudbyder, der håndterer kortnumre.
- **Accepter:** skriv ned, hvem der besluttede at leve med den, og hvorfor.

Tjek derefter dit arbejde: findes der en test, der viser, at hver afhjælpning holder? Opdater modellen, når systemet ændrer sig.

?> Et produktteam gemmer kortnumre alene for at vise de sidste fire cifre. Hvilken reaktion fjerner mest risiko?
- Accepter det, da databasen har en adgangskode
- Tilføj en advarsel på siden om privatliv
+ Hold op med at gemme hele kortnumre
- Log hver læsning af tabellen
hint: Data, du aldrig har, kan ikke lække fra dig.
why: Uden de fulde numre er truslen fjernet. Logning registrerer den kun bagefter.

## Byg et isoleret laboratorium

Skal du øve angreb, har du brug for mål, der er dine egne, og som intet andet kan nå.

1. Installer **VirtualBox** på din computer.
2. Tilføj en VM med **Kali Linux**, den angribende maskine. Kali udgiver færdige images til VirtualBox.
3. Tilføj et bevidst sårbart mål, for eksempel **Metasploitable 2**.
4. Sæt målet på et **Host-only**- eller **Internal**-netværk og ikke andet.

| Adaptertype i VirtualBox | VM'en kan nå |
|---|---|
| NAT | Internettet gennem din computer |
| Bridged | Dit rigtige netværk som endnu en maskine på det |
| Host-only | Din computer og andre VM'er på det samme host-only-netværk |
| Internal | Kun VM'er på det samme interne netværk |

Et sårbart mål må aldrig stå på **Bridged**: alle på dit netværk derhjemme eller på arbejdet ville kunne bryde ind i det. Giv det heller ikke NAT. Kali kan have en ekstra adapter med NAT til opdateringer. **Internal** er det strengeste valg, men kræver, at adresser sættes op i hånden, eller at du har din egen DHCP-server.

Før du angriber noget, så tjek fra målet, at det ikke kan nå internettet, og tag et **snapshot** af hver VM, så du kan rulle tilbage.

Et laboratorium derhjemme er dit. Et virksomhedsnetværk er ikke dit, heller ikke det, du selv arbejder på: at teste det kræver en skriftlig tilladelse, der nævner systemer, datoer og metoder.

?> Dit mål har én Host-only-adapter. Hvem af disse kan nå det?
- Enhver bærbar på det samme wifi
+ Din computer og de andre VM'er på det host-only-netværk
- Alle på internettet, der kender adressen
- Slet ingen, heller ikke Kali
hint: Læs rækken om host-only i tabellen.
why: Host-only forbinder værten og de VM'er, der er koblet på, uden nogen vej til netværket udenfor.
