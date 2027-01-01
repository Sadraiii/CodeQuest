namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> WorldCybersecurity = new()
    {
        ["world.cybersecurity.pinch-of-salt"] = new(
            "Et nip salt",
            """
            To personer valgte den samme adgangskode. Det må ingen kunne se. Gem en hash med salt i stedet for adgangskoden, og tjek logins mod den.

            Hver inputlinje er en af disse, og ingen af ordene indeholder mellemrum:

            - `register <user> <salt> <password>`: hash saltet efterfulgt direkte af adgangskoden (`salt + password`, UTF-8) med SHA-256, og gem den. Udskriv `<user> <de første 16 hex-tegn af hashen>`. Hvis en bruger registreres igen, erstattes det gamle salt og den gamle adgangskode.
            - `login <user> <password>`: udskriv `ok`, hvis adgangskoden er rigtig, og `denied`, hvis den ikke er, eller hvis brugeren ikke findes.

            Saltet står i inputtet, så outputtet er det samme hver gang. Et rigtigt system laver et tilfældigt salt til hver adgangskode og bruger en langsom password-hash som Argon2 eller PBKDF2, ikke ren SHA-256.

            ```text
            register anna x9 hunter2
            register bo q4 hunter2
            login anna hunter2
            login bo Hunter2
            ```

            ```text
            anna bc099fbe522ee25b
            bo 042ae72e0fee59c7
            ok
            denied
            ```
            """,
            [
                "Sammenlign de to hashes, dit program udskriver for `hunter2`. Hvad mangler der i dem?",
                "Et login skal hashe med det samme salt som registreringen. Hvor kan du gemme det?",
                "Gem et par for hver bruger: saltet og hashen af `salt + password`. Tag saltet fra parret ved login, og hash forsøget på samme måde.",
            ]),

        ["world.cybersecurity.who-knocked"] = new(
            "Hvem bankede på?",
            """
            Nogen prøvede fyrre adgangskoder på et minut. Find adressen i loggen.

            Den første inputlinje er `limit window`, to hele tal. Alle andre linjer er `<second> <address> <result>`, hvor resultatet er `FAIL` eller `OK`. Linjerne står i tidsrækkefølge, og flere kan have det samme sekund.

            Markér en adresse, når den har mindst `limit` fejlede logins med mindre end `window` sekunder imellem: på tidspunktet `t` for et fejlet login tæller du adressens fejl med et tidspunkt større end `t - window`, den aktuelle medregnet. Med et vindue på 60 er fejl i sekund 0 og sekund 60 ikke i samme vindue. `OK`-linjer tæller ikke med og nulstiller ikke noget.

            Udskriv `<address> <second>` i det øjeblik, en adresse bliver markeret, og kun første gang for hver adresse. Hvis ingen adresse bliver markeret, udskriver du `quiet`.

            ```text
            3 60
            0 10.0.0.5 FAIL
            10 10.0.0.9 FAIL
            20 10.0.0.5 FAIL
            30 10.0.0.5 OK
            40 10.0.0.5 FAIL
            ```

            ```text
            10.0.0.5 40
            ```
            """,
            [
                "Skal en fejl fra en time siden stadig tælle imod en adresse nu?",
                "Hold en liste med tidspunkter for fejl for hver adresse. Hvilke af dem ligger stadig inden for vinduet, når der kommer en ny?",
                "Ved hver fejl smider du de tidspunkter væk, der er `now - window` eller ældre, tilføjer `now` og tjekker så længden.",
            ]),

        ["world.cybersecurity.stay-inside"] = new(
            "Bliv indenfor",
            """
            Filnavnet siger `../../etc`. Hold alle inde i mappen.

            Hver inputlinje er en sti, som nogen beder om, relativt til den delte mappe, med `/` mellem delene. Arbejd kun med teksten, uden at røre et filsystem. Læs delene fra venstre mod højre:

            - Tomme dele (fra `//` eller et `/` til sidst) og `.` springes over.
            - `..` fjerner delen før. Hvis der ikke er noget at fjerne, har stien forladt mappen og bliver afvist, også selvom senere dele ville føre ind igen.
            - Alle andre dele er almindelige navne, også `...` og `..notes`.

            En sti, der starter med `/`, bliver også afvist. Udskriv for hver linje `blocked` eller den rensede sti med delene sat sammen med `/`. Hvis der ingen dele er tilbage, er stien selve mappen: udskriv `.`.

            En rigtig server skal også holde øje med symbolske links, som teksten alene ikke kan afsløre.

            ```text
            notes/todo.txt
            ../../etc/passwd
            img/./cats//tom.png
            docs/../readme.md
            ```

            ```text
            notes/todo.txt
            blocked
            img/cats/tom.png
            readme.md
            ```
            """,
            [
                "Hvad udskriver startkoden for `....//secret`? At fjerne tekst er ikke det samme som at forstå stien.",
                "Del stien ved `/`, og hold en liste over de mapper, du står inde i. Hvad skal `..` gøre ved den liste?",
                "Brug listen som en stack: et navn lægges på, `..` tager det øverste af, og er listen tom, er svaret `blocked`.",
            ]),

        ["world.cybersecurity.secret"] = new(
            "Den signerede seddel",
            """
            Tjek signaturen, før du tror på et ord. En server udleverer signerede tokens og får dem tilbage fra folk, der måske har rettet i dem.

            De første tre inputlinjer er den hemmelige nøgle, det aktuelle tidspunkt `now` (et helt tal) og den rolle, der kræves. Hver linje derefter er et token:

            ```text
            <payload>.<signature>
            ```

            Signaturen er HMAC-SHA256 af payloaden med den hemmelige nøgle (begge UTF-8), skrevet som hex med små bogstaver. Del ved det sidste `.`. En korrekt signeret payload er `user:role:expires`, for eksempel `nora:admin:2000`. Tokens indeholder kun ASCII-tegn.

            Tjek hvert token i denne rækkefølge, og udskriv det første svar, der passer:

            1. `bad signature`, hvis signaturen ikke passer, eller linjen ikke har noget `.`. Læs ikke noget i payloaden, før dette tjek er bestået: den kan være det rene vrøvl.
            2. `expired`, hvis `now` er større end eller lig med `expires`.
            3. `forbidden`, hvis rollen ikke er præcis den krævede rolle.
            4. Ellers `ok <user>`.

            Sammenlign signaturer med `hmac.compare_digest`, som tager lige lang tid, uanset hvor meget af et gæt der er rigtigt.

            ```text
            hedgehog-key
            1000
            admin
            nora:admin:2000.80fd7470bc297fecc8ae63eb5a597a1663de18717b29980951c649749666dd93
            bo:admin:2000.811f1cb4b7012b6997589f27bf10acd7b32dfc4648afef2a39fd86ad0ab82e54
            ib:admin:900.8df5ef1fa11990610d8919cb7ca7487e0d83d99890200da701bbcbaebcd6636e
            bo:reader:2000.811f1cb4b7012b6997589f27bf10acd7b32dfc4648afef2a39fd86ad0ab82e54
            ```

            ```text
            ok nora
            bad signature
            expired
            forbidden
            ```
            """,
            [
                "Hvilke dele af et token kan afsenderen have fundet på, og hvad kan man ikke lave uden nøglen?",
                "`hmac.new(key, payload.encode(), hashlib.sha256).hexdigest()` giver den signatur, payloaden burde have.",
                "Skriv en funktion, der returnerer tidligt: forkert signatur, så del payloaden ved `:`, så udløbstiden og til sidst rollen.",
            ]),
    };
}
