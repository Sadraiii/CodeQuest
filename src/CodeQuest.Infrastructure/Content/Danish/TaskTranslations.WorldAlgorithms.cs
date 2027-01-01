namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> WorldAlgorithms = new()
    {
        ["world.algorithms.left-or-right"] = new(
            "Venstre eller højre",
            """
            Muldvarpen Mid har en sorteret tunnel med op til en milliard tal og nægter at gå den igennem. "Find pladsen
            i tredive kig, ikke en milliard."

            Tunnelen har `n` positioner, `0` til `n - 1`, og tallet på position `i` er `i * i // 7`. Byg ikke listen:
            regn først et tal ud, når du kigger på det.

            Input: en linje `n q` og derefter `q` linjer med én grænse `x` hver.

            For hvert `x` skal du finde den første position, hvor tallet er mindst `x` (er der ingen, er positionen `n`).
            Tæl dine kig, og søg præcis sådan her, så antallet passer:

            - Start med `low = 0` og `high = n`.
            - Så længe `low < high`: kig på `mid = (low + high) // 2`. Det er ét kig.
            - Er tallet der mindre end `x`, så sæt `low = mid + 1`, ellers sæt `high = mid`.

            Positionen er så `low`. Udskriv én linje per grænse: positionen og antallet af kig. Tællingen starter på 0
            for hver grænse.

            ```text
            10 2
            5
            100
            ```

            ```text
            6 4
            10 3
            ```
            """,
            [
                "Efter ét kig på midten, hvilken halvdel kan du så smide væk?",
                "Hold `low` og `high` i et `while`-loop, læg 1 til en tæller i hver runde, og flyt kun én af de to ender.",
            ]),

        ["world.algorithms.both-ends"] = new(
            "Fra begge ender",
            """
            Mid vil have to sten fra en sorteret række, hvis vægte tilsammen kommer så tæt på et mål som muligt. At
            prøve alle par ville vare helt til næste release.

            Input: første linje er målet. Anden linje beskriver vægtene, enten `list 1 4 6` (selve vægtene) eller
            `gen n m` (tallene `i * 7919 % m` for `i` fra 0 til `n - 1`, sorteret; den givne kode bygger dem). Listen er
            altid sorteret og har mindst 2 tal.

            Vælg to forskellige positioner. Udskriv de to vægte, mindste først, hvis sum er tættest på målet. Er to
            summer lige tæt på, så tag den mindste sum. Har flere par den sum, så tag parret med den mindste første vægt.

            ```text
            10
            list 1 3 4 8 11
            ```

            ```text
            1 8
            ```

            Her er `1 + 8 = 9` og `3 + 8 = 11` begge 1 fra 10, så den mindste sum vinder.
            """,
            [
                "Start med den mindste og den største vægt. Hvis summen er for lille, hvilken finger kan så gøre den større?",
                "Så længe `left < right`: husk det bedste par indtil nu, og ryk så `left` op, hvis summen er under målet, ellers ryk `right` ned.",
            ]),

        ["world.algorithms.write-it-down"] = new(
            "Skriv det ned",
            """
            Kaninerne bliver ved med at spørge, på hvor mange måder de kan hoppe ned gennem en tunnel, og de regner det
            ud forfra hver gang. Mid giver dem en notesbog.

            En tunnel er `n` skridt lang, og en kanin kan lave hop af de givne længder. Kaninerne bruger denne funktion:

            - `ask(0)` er 1.
            - `ask(n)` er summen af `ask(n - hop)` for hver hoplængde med `hop <= n`. Passer intet hop, er den 0.

            Input: første linje er `n` (0 til 500), anden linje har de forskellige hoplængder, hver mindst 1.

            Udskriv to linjer. Først `ask(n)`. Derefter hvor mange kald notesbogen sparer: antallet af kald til `ask`
            uden notesbog minus antallet med. Det første kald `ask(n)` tæller med. Med notesbog tæller et kald for et
            `n`, der allerede er skrevet ned, stadig med, men det laver ingen flere kald.

            ```text
            4
            1 2
            ```

            ```text
            5
            4
            ```

            Uden notesbog fører `ask(4)` til 12 kald i alt, med notesbog kræver det 8.
            """,
            [
                "Hvor mange kald koster `ask(n)` uden notesbog, hvis du allerede kender prisen for hvert af de mindre kald, den laver?",
                "Cache en funktion, der returnerer to ting: svaret, og 1 plus prisen for dens kald. Tæl de rigtige kald i en separat variabel, én gang for hvert kald, der laves.",
            ]),

        ["world.algorithms.secret"] = new(
            "Det længste stræk",
            """
            Mid lægger værktøj på række og vil have det længste sammenhængende stræk uden to ens. Mid er praktisk
            anlagt og tilgiver op til `k` overskydende kopier.

            Et stræk har `længde - antal forskellige værktøjer` overskydende kopier. Så `saw axe saw saw` har 2.

            Input: første linje er `k`. Anden linje beskriver rækken, enten `list saw axe saw` (selve værktøjerne, måske
            slet ingen) eller `gen n m` (værktøj `i` er tallet `(i * i * 7 + i) % m` for `i` fra 0 til `n - 1`; den givne
            kode bygger rækken).

            Udskriv længden af det længste stræk med højst `k` overskydende kopier og positionen, hvor det starter
            (det første værktøj er position 0). Er flere stræk lige lange, så udskriv det, der starter først. For en tom
            række udskriver du `0 0`.

            ```text
            1
            list saw axe saw pick axe pick
            ```

            ```text
            4 0
            ```

            `saw axe saw pick` har én overskydende `saw`. Intet stræk på 5 har kun én overskydende kopi.
            """,
            [
                "Når strækket har for mange overskydende kopier, skal du så starte forfra, eller bare smide værktøj ud fra venstre ende?",
                "Hold styr på antallet af hvert værktøj i vinduet og på antallet af overskydende kopier. Tilføjer du et værktøj, der allerede er der, giver det én kopi mere.",
                "Fjerner du værktøjet længst til venstre, forsvinder en overskydende kopi kun, hvis der stadig er en kopi mere i vinduet. Gør vinduet mindre, så længe der er mere end `k`.",
            ]),
    };
}
