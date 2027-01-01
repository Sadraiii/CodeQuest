namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> BugHunts = new()
    {
        ["fix-shortest-path-visited"] = new(
            "Fejljagt: Den lange omvej",
            """
            Læs dørene mellem rum, én linje med par som `a-b b-c`, og derefter en linje med et startrum og et mål.
            Udskriv det færreste antal døre, du skal igennem, eller `-1` hvis målet ikke kan nås.

            Spejderens program finder en vej, men ikke altid den korteste.
            """,
            [
                "Hvilket rum tager `pop()` ud af en deque: det ældste eller det nyeste?",
                "En søgning efter det færreste antal skridt behandler rummene i den rækkefølge, den fandt dem.",
            ]),

        ["fix-binary-search-edge"] = new(
            "Fejljagt: Den glemte sidste hylde",
            """
            Læs en linje med heltal sorteret fra lavt til højt og derefter tallet, der skal findes. Udskriv dets
            position talt fra 0, eller `-1` hvis det ikke er der.

            Programmet siger `-1` om nogle tal, der tydeligvis står i listen.
            """,
            [
                "Prøv en liste med kun ét tal. Kører loopet overhovedet?",
                "Når `low` og `high` mødes, er der stadig én plads, der ikke er undersøgt.",
            ]),

        ["fix-shared-cart"] = new(
            "Fejljagt: Den fælles kurv",
            """
            Hver linje i input er én kundes bestilling: varenavne adskilt af mellemrum. Læs linjer, indtil der kommer
            en tom, og udskriv, hvor mange varer hver kunde har bestilt, ét tal pr. linje.

            Alle kunder efter den første får også de andres varer med.
            """,
            [
                "Hvor bliver `items` oprettet, og hvor mange gange?",
                "En liste skrevet direkte i klassen tilhører klassen, så alle kurve deler den.",
            ]),

        ["fix-hidden-dependency"] = new(
            "Fejljagt: Uret der aldrig går",
            """
            En port er åben fra klokken 8 og frem til, men ikke med, klokken 18. Læs hele timetal, ét pr. linje, indtil
            en tom linje, og udskriv `open` eller `closed` for hver.

            Porten giver det samme svar hele dagen.
            """,
            [
                "Hvornår spørger porten uret, hvad klokken er?",
                "Gem selve uret, og spørg det, hver gang `state` kaldes.",
            ]),

        ["fix-token-expiry"] = new(
            "Fejljagt: Det udløbne adgangskort",
            """
            Hver linje er en session: et brugernavn og det minut, dens token udløber. Den første linje er det aktuelle
            minut. Udskriv navnene på dem, hvis token stadig gælder, ét pr. linje. Et token gælder ikke længere **i** det
            minut, det udløber.

            Vagten lukker udløbne tokens ind.
            """,
            [
                "Hvad sker der med et token, der udløber præcis nu?",
                "Et sikkerhedstjek skal afvise, når der er tvivl.",
            ]),

        ["fix-allow-list"] = new(
            "Fejljagt: Den venlige fremmede",
            """
            Læs en webadresse pr. linje, indtil der kommer en tom. Udskriv `allow`, når værtsnavnet er præcis
            `guild.example` eller et underdomæne af det, og ellers `block`.

            Nogle adresser, der kun ligner laugets, slipper igennem.
            """,
            [
                "Slutter `evilguild.example` på `guild.example`?",
                "Et underdomæne har et punktum før domænet. Selve domænet har intet foran.",
            ]),

        ["fix-train-test-leak"] = new(
            "Fejljagt: Modellen der kiggede",
            """
            Den første linje har træningstallene, den anden testtallene. Skalér hvert testtal til, hvor det ligger
            mellem det mindste (0) og det største (1) **træningstal**, og udskriv hvert med to decimaler, adskilt af
            mellemrum.

            Resultaterne ser for gode ud, fordi programmet lærer af testdataene.
            """,
            [
                "Hvilke tal bestemmer `low` og `high`?",
                "Alt, der læres til skaleringen, må kun komme fra træningstallene.",
            ]),

        ["fix-accuracy-rounding"] = new(
            "Fejljagt: Nul procent rigtige",
            """
            Den første linje har de rigtige etiketter, den anden de forudsagte. Udskriv andelen, der passer, som en
            hel procent, fx `75%`.

            Programmet siger `0%`, medmindre hver eneste forudsigelse er rigtig.
            """,
            [
                "Hvad er `3 // 4`?",
                "Dividér først med `/`, lav det så om til procent, og afrund.",
            ]),

        ["fix-port-range"] = new(
            "Fejljagt: Porten der ikke findes",
            """
            Læs én værdi pr. linje, indtil der kommer en tom. Udskriv `ok` for en gyldig TCP-port, et heltal fra 1 til
            65535, og `bad` for alt andet.

            Et par umulige porte bliver godkendt.
            """,
            [
                "Tjek begge ender: er 0 en port? Er 65536?",
                "Et portnummer er 16 bit, og 0 er reserveret.",
            ]),

        ["fix-subnet-mask"] = new(
            "Fejljagt: Det forkerte nabolag",
            """
            Læs et netværk som `10.0.0.0/24` og derefter adresser, én pr. linje, indtil der kommer en tom. Udskriv
            `local` for en adresse inden for netværket og `remote` for en udenfor.

            Programmet sammenligner kun begyndelsen af teksten.
            """,
            [
                "Ligger `10.0.5.9` inden for `10.0.0.0/24`?",
                "Modulet `ipaddress` ved, hvad tallet efter `/` betyder: prøv `ip_address(x) in ip_network(y)`.",
            ]),

        ["fix-counter-component"] = new(
            "Fejljagt: Knappen der tæller én gang",
            """
            Her efterlignes en tællerkomponent. Læs et antal klik, og udskriv `Count: n` efter hvert enkelt.

            Tallet kommer aldrig over 1.
            """,
            [
                "Hvor bor tallet, og hvor mange af de steder er der?",
                "Tilstand lever kun så længe, som objektet der holder den.",
            ]),

        ["fix-unsubscribed-event"] = new(
            "Fejljagt: Den glemte lytter",
            """
            En side lytter efter nyheder og holder op, når den lukkes. Input er en række ord: `open` åbner siden,
            `close` lukker den, og alt andet er nyheder. Udskriv `page got <nyhed>` for nyheder, mens siden er åben.

            En lukket side svarer stadig, og en genåbnet svarer to gange.
            """,
            [
                "Hvad skal `close` fortryde?",
                "Hvert `+=` på et event skal have et tilsvarende `-=`.",
            ]),

        ["fix-status-code"] = new(
            "Fejljagt: Alt er i orden",
            """
            Et API har quest-id'erne `1`, `2` og `3`. Læs en forespørgsel pr. linje, fx `GET 2`, indtil en tom linje.
            Udskriv `200`, når et `GET` finder questen, og `404`, når det ikke gør. Ved `DELETE` udskrives `204`, og
            questen fjernes, eller `404` hvis den ikke findes.

            API'et siger, at en quest, der ikke findes, blev fundet.
            """,
            [
                "Kigger `GET`-grenen nogensinde på id'et?",
                "404 betyder, at der ikke er noget på den adresse.",
            ]),

        ["fix-paging"] = new(
            "Fejljagt: Den gentagne vare",
            """
            Den første linje har en liste af varer, den anden et sidenummer talt fra 1 og en sidestørrelse. Udskriv
            sidens varer adskilt af mellemrum, eller `(empty)` når siden ingen har.

            Siderne overlapper, og side 1 springer de første varer over.
            """,
            [
                "Hvor mange varer kommer før side 1?",
                "Siderne tælles fra 1, men `Skip` tæller, hvor mange der skal udelades.",
            ]),
        ["fix-missing-heroes"] = new(
            "Fejljagt: De forsvundne helte",
            """
            Forespørgslen skal vise alle helte med deres antal opgaver, sorteret efter navn. Helte uden en opgave
            mangler på listen.

            Tabellerne er `heroes (name)` og `quests (hero, title)`.
            """,
            [
                "Hvilke rækker beholder `JOIN`, når en helt ikke har nogen opgave?",
                "`LEFT JOIN` beholder alle helte. Tæl derefter en kolonne fra `quests`, så et tomt match tæller som 0.",
            ]),
        ["fix-no-guild"] = new(
            "Fejljagt: Ingen uden laug",
            """
            Forespørgslen skal vise navnene på de helte, der ikke har noget laug, sorteret efter navn. Den viser
            ingen, selvom nogle helte ikke har et.

            Tabellen er `heroes (name, guild)`.
            """,
            [
                "Hvad svarer SQL, når du sammenligner noget med `NULL` ved hjælp af `=`?",
                "En manglende værdi tester man med `IS NULL`.",
            ]),
    };
}
