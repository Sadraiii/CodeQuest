namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> SecurityDeep = new()
    {
        ["cybersecurity.hashes-and-signatures"] = new(
            "Tjek webhooken",
            """
            Den første inputlinje er en fælles hemmelighed. Alle andre linjer er et tag og en besked, adskilt
            af ét mellemrum. Tagget skal være beskedens HMAC-SHA256 i hex.

            ```text
            s3cret
            c14b0a0a pay 100
            ```

            Udskriv `OK besked`, hvis tagget er rigtigt, og `BAD besked`, hvis det ikke er. Rigtige tags har
            64 tegn; eksemplet ovenfor er forkortet.
            """,
            [
                "`hmac.new(secret, message.encode(), hashlib.sha256).hexdigest()` laver tagget.",
                "Både hemmeligheden og beskeden skal være bytes.",
                "Sammenlign med `hmac.compare_digest`, ikke `==`.",
            ]),

        ["cybersecurity.files-from-strangers"] = new(
            "Hold dem inde i mappen",
            """
            Hver inputlinje er et filnavn sendt af en klient. Filerne ligger i `/srv/files`.

            Sæt navnet sammen med mappen, og ryd op i stien. Udskriv `SERVE sti`, hvis resultatet ligger inde i
            mappen, ellers `DENY navn`. Selve mappen tæller ikke.

            ```text
            report.pdf
            ../files-old/x
            ```

            ```text
            SERVE /srv/files/report.pdf
            DENY ../files-old/x
            ```
            """,
            [
                "`posixpath.normpath` fjerner `..` og `.` fra en sti.",
                "Ryd op først, og tjek bagefter.",
                "Tjek for `BASE + \"/\"`, så `/srv/files-old` ikke slipper igennem.",
            ]),

        ["cybersecurity.server-side-request-forgery"] = new(
            "Må serveren hente den?",
            """
            Hver inputlinje er en URL og den IP-adresse, værten pegede på, adskilt af et mellemrum.

            Udskriv kun `FETCH url`, hvis alt dette gælder, ellers `BLOCK url`:

            - skemaet er `https`
            - værten er præcis `api.example.com` eller `img.example.com` (store og små bogstaver er ligegyldige i værtsnavne)
            - adressen er offentlig (`is_global`)
            """,
            [
                "`urlsplit(url)` giver dig `.scheme` og `.hostname`.",
                "`ipaddress.ip_address(address).is_global` er False for private adresser og loopback.",
                "Alle tre regler skal gælde på samme tid.",
            ]),

        ["cybersecurity.secrets-and-dependencies"] = new(
            "Find hemmelighederne",
            """
            Hver inputlinje er en linje fra en indstillingsfil, `NAVN = værdi`. En linje er en lækage, hvis
            navnet indeholder `KEY`, `TOKEN`, `SECRET` eller `PASSWORD` (store eller små bogstaver), og værdien
            ikke er tom og ikke starter med `env:`.

            Udskriv `LEAK NAVN` for hver lækage i rækkefølge og derefter `Leaks: n`.

            ```text
            PASSWORD = hunter2
            API_KEY = env:API_KEY
            ```

            ```text
            LEAK PASSWORD
            Leaks: 1
            ```
            """,
            [
                "`name.upper()` får tjekket til at ignorere store og små bogstaver.",
                "`any(word in ... for word in WORDS)` prøver hvert ord.",
                "Fjern mellemrummene omkring værdien, før du tester den.",
            ]),

        ["cybersecurity.incident-response"] = new(
            "Byg tidslinjen igen",
            """
            Hver inputlinje er `tid hændelse konto adresse` med tider som `09:05` i UTC, og linjerne kommer fra
            flere logge i vilkårlig rækkefølge. Hændelserne er `login_failed`, `login_ok` og `export`.

            Udskriv linjerne i tidsrækkefølge. Udskriv derefter, for det første `login_ok` fra en adresse, der
            tidligere havde et `login_failed`, linjen `First intrusion: tid konto`. Er der ingen, så udskriv
            `First intrusion: none`.
            """,
            [
                "Tider skrevet som `HH:MM` sorteres rigtigt som tekst.",
                "Husk alle adresser, der har fejlet indtil nu, i et set.",
                "Behold kun det første match.",
            ]),
    };
}
