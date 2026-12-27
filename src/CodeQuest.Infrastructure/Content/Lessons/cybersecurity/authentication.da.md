## Opbevaring af adgangskoder

En applikation må aldrig kunne fortælle dig en brugers adgangskode. Den gemmer en **hash**: resultatet af en envejsfunktion, som beregnes igen ved login og sammenlignes.

En hurtig hash som SHA-256 er det forkerte værktøj. Den, der stjæler databasen, kan afprøve gæt med enorm fart. Funktioner til hashing af adgangskoder er bevidst langsomme og kan justeres: Argon2id, scrypt, bcrypt og PBKDF2. Hver adgangskode får også sit eget tilfældige **salt**, som gemmes ved siden af hashen. Så får to brugere med samme adgangskode forskellige hashes, og hver af dem skal knækkes for sig.

```python
import hashlib, hmac, os

def hash_password(password: str) -> tuple[bytes, bytes]:
    salt = os.urandom(16)
    digest = hashlib.scrypt(password.encode(), salt=salt,
                            n=2**17, r=8, p=1, maxmem=2**28)
    return salt, digest

def verify(password: str, salt: bytes, expected: bytes) -> bool:
    digest = hashlib.scrypt(password.encode(), salt=salt,
                            n=2**17, r=8, p=1, maxmem=2**28)
    return hmac.compare_digest(digest, expected)
```

Det er indstillingerne for scrypt fra [OWASP's cheat sheet om opbevaring af adgangskoder](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html). I en rigtig app bør du bruge frameworkets egen hasher, fx `PasswordHasher` i ASP.NET Core Identity.

?> Hvad opnår man med et unikt salt til hver adgangskode?
- Serveren kan gendanne en glemt adgangskode
- En svag adgangskode bliver umulig at gætte
- Hashen forbliver hemmelig, hvis databasen bliver stjålet
+ En angriber kan ikke knække alle brugere med samme adgangskode på én gang
hint: Saltet ligger i klartekst ved siden af hashen. Tænk på to brugere, der begge har valgt `sommer2024`.
why: Med forskellige salte giver samme adgangskode forskellige hashes. Arbejdet med én bruger kan derfor ikke genbruges på den næste, og tabeller beregnet på forhånd er ubrugelige.

## Gæt på loginformularen

Angribere behøver ikke databasen, hvis loginformularen lader dem gætte i det uendelige. De prøver almindelige adgangskoder, og ved **credential stuffing** prøver de par af e-mail og adgangskode, som er lækket fra andre sites.

Brems dem med rate limiting: tæl fejlede forsøg pr. konto og pr. afsender, og indfør forsinkelser eller midlertidige spærringer. Tænk også over, hvordan forsvaret kan misbruges. Hvis fem fejl låser en konto for altid, kan hvem som helst lukke dine brugere ude.

[NIST SP 800-63B](https://pages.nist.gov/800-63-4/sp800-63b/authenticators) kræver lange adgangskoder (mindst 15 tegn, når adgangskoden er den eneste faktor), tjek mod lister over lækkede adgangskoder, ingen regler som "et stort bogstav og et specialtegn" og ingen tvungen udskiftning med faste mellemrum. Med en ekstra faktor, helst en passkey eller en sikkerhedsnøgle, er en stjålet adgangskode ikke nok.

Fejlbeskeden bør ikke afsløre, hvilken halvdel der var forkert. "Forkert e-mail eller adgangskode" fortæller en angriber mindre end "Brugeren findes ikke".

?> Hvilken adgangskodepolitik følger anbefalingerne fra NIST?
- Skift hver 90. dag, med stort bogstav, tal og specialtegn
+ En høj minimumslængde og afvisning af kendte, lækkede adgangskoder
- Højst 12 tegn, så brugerne kan huske dem
- Bloker for at indsætte i adgangskodefeltet
hint: Regler, der får folk til at skrive `Password1!`, hjælper ikke meget.
why: Længde og en spærreliste stopper de gæt, angribere faktisk laver. Tvungne skift og regler om tegntyper skubber folk mod forudsigelige mønstre.

## Sessions og cookies

HTTP har ingen hukommelse. Efter login opretter serveren et tilfældigt **session**-ID, gemmer sessionen hos sig selv og sender ID'et i en cookie. Den, der har ID'et, er brugeren, så det skal beskyttes:

```
Set-Cookie: __Host-session=Qm9vaJ3kX0c...; Path=/; Secure; HttpOnly; SameSite=Lax
```

| Attribut | Virkning |
| --- | --- |
| `Secure` | sendes kun over HTTPS |
| `HttpOnly` | JavaScript på siden kan ikke læse den |
| `SameSite=Lax` | udelades fra de fleste requests, som andre sites sætter i gang |
| præfikset `__Host-` | browseren kræver `Secure`, `Path=/` og intet `Domain` |

Giv et nyt session-ID ved login. Ellers kan en angriber, der på forhånd har plantet et ID i din browser, dele din session, når du er logget ind (**session fixation**). Logout skal slette sessionen på serveren, og sessions bør udløbe af sig selv.

?> Et script, der er blevet injiceret på en side, prøver at læse `document.cookie`. Hvilken attribut holder session-cookien uden for rækkevidde?
- `Secure`
- `SameSite`
+ `HttpOnly`
- `Path`
hint: Spørgsmålet handler om JavaScript, ikke om hvilken forbindelse cookien sendes over.
why: `HttpOnly` skjuler cookien for scripts. Det forhindrer ikke et injiceret script i at sende requests, mens siden er åben, så det begrænser skaden uden at rette selve injektionen.

## Tokens

API'er bruger ofte **tokens** i en `Authorization: Bearer`-header. JWT er et udbredt format: header, payload og signatur, hver især kodet med base64url.

Payload er kodet, ikke krypteret. Enhver, der har tokenet, kan læse den:

```python
import base64
base64.urlsafe_b64decode("eyJzdWIiOiI0MiIsInJvbGUiOiJ1c2VyIn0=")
# b'{"sub":"42","role":"user"}'
```

Serveren skal tjekke signaturen med en algoritme, den selv har valgt, samt udløbstidspunktet, udstederen og den tiltænkte modtager. Brug et vedligeholdt bibliotek til det, og tag aldrig imod et token, der påstår, at dets algoritme er `none`.

Et signeret token gælder, indtil det udløber, også efter logout. Hold levetiden kort, eller gem en liste over tilbagekaldte tokens på serveren.

?> En bruger afkoder sit JWT, ændrer `"role":"user"` til `"role":"admin"` og koder det igen. Hvad bør der ske?
+ Serveren afviser det, fordi signaturen ikke længere passer
- Serveren godtager det, fordi tokenet blev udstedt til den bruger
- Det kan brugeren ikke, fordi JWT'er er krypterede
- Serveren godtager det, hvis det sendes over HTTPS
hint: Hvad blev beregnet ud fra den oprindelige payload, og hvem har nøglen?
why: Signaturen dækker header og payload. Uden serverens nøgle kan brugeren ikke lave en, der passer, forudsat at serveren faktisk tjekker den.
