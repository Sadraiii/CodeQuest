namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> Architecture1 = new()
    {
        ["architecture.what-is-architecture"] = new(
            "Vælg efter det, der tæller",
            """
            Dit laug skal vælge et design. Hvert design har en score fra 0 til 10 for **hastighed** og for **hvor nemt det er at
            ændre**, og lauget giver hver kvalitet en vægt.

            Input: en linje med de to vægte (hastighed, ændring), derefter et tal `n` og så `n` linjer `navn hastighed ændring`.

            Udskriv navnet på det design, der har den højeste sum `hastighed * vægt_hastighed + ændring * vægt_ændring`.
            Står to lige, så udskriv det, der står først.

            ```text
            3 1
            2
            cache 9 3
            modules 5 9
            ```

            ```text
            cache
            ```
            """,
            [
                "Gang hver kvalitet med dens vægt, før du lægger sammen.",
                "Udskift kun det bedste design, når den nye score er højere, ikke bare lige så høj.",
            ]),

        ["architecture.coupling-and-cohesion"] = new(
            "Spørg i stedet for at grave",
            """
            Butikkens rapport rækker ind i, hvordan `Bag` gemmer ting. Giv `Bag` to metoder, `count()` og `total()`, så
            rapporten aldrig selv rører tingene.

            Input: et tal `n` og derefter `n` linjer `navn pris`.

            Udskriv antallet af ting og deres samlede pris, sådan her: `2 items, 15 gold`.

            ```text
            2
            rope 5
            lamp 10
            ```

            ```text
            2 items, 15 gold
            ```
            """,
            [
                "Skriv begge metoder inde i klassen, og brug `self._items`.",
                "To ting kan hedde det samme. Gemmer du dem i en dictionary efter navn, går en tabt.",
            ]),

        ["architecture.information-hiding"] = new(
            "Vogt guldet",
            """
            En `Wallet` holder sin historik for sig selv. Gør den færdig, så den tilbyder `earn(amount)`, `spend(amount)`
            og `balance()`. `spend` skal afvise og returnere `False`, når der ikke er guld nok; ellers returnerer den `True`.

            Input: et tal `n` og derefter `n` linjer `earn X` eller `spend X`.

            Udskriv `refused` for hvert afvist forbrug og til sidst saldoen.

            ```text
            3
            earn 10
            spend 4
            spend 9
            ```

            ```text
            refused
            6
            ```
            """,
            [
                "Sammenlign beløbet med `self.balance()`, før du ændrer noget.",
                "Det er tilladt at bruge præcis alt dit guld.",
            ]),

        ["architecture.layers"] = new(
            "Tre tynde lag",
            """
            Programmet skal have et **datalag** (`load`), et **domænelag** (`level_for`) og et **præsentationslag**
            (udskriften). Reglerne: en helt får 10 XP pr. lektion, og niveauet er `XP // 100 + 1`.

            Input: et tal `n` og derefter `n` linjer `navn lektioner`.

            Udskriv `navn: level L (X XP)` for hver helt, højeste XP først. Lige XP sorteres efter navn.

            ```text
            2
            Ada 12
            Bo 3
            ```

            ```text
            Ada: level 2 (120 XP)
            Bo: level 1 (30 XP)
            ```
            """,
            [
                "Rækkefølgen er også en regel, så den hører til i `ranking`, ikke i udskriftsloopet.",
                "`sorted` tager en `key`. En tuple af minus XP og navnet sorterer begge veje på én gang.",
            ]),

        ["architecture.dependency-inversion"] = new(
            "Send afsenderen ind",
            """
            `Reminder` må ikke selv oprette sin afsender. Giv den en afsender udefra, så de samme regler kan udskrive eller
            samle beskeder.

            Input: en linje med tilstanden (`print` eller `count`), et tal `n` og derefter `n` linjer `navn dage` (dage siden
            sidste besøg).

            Alle, der har været væk i mindst 2 dage, får en påmindelse med teksten `name, your streak is waiting`.
            Med tilstanden `print` udskrives hver besked. Med `count` sendes de til en `Counter`-afsender, og kun antallet udskrives.

            ```text
            print
            3
            Ada 3
            Bo 1
            Cy 2
            ```

            ```text
            Ada, your streak is waiting
            Cy, your streak is waiting
            ```
            """,
            [
                "Kald kun `self.sender.send(...)` inde i `run`. Brug ikke `print` der.",
                "`days` kommer ind som tekst, så lav det om til et tal, før du sammenligner.",
            ]),

        ["architecture.ports-and-adapters"] = new(
            "Én port, to adaptere",
            """
            Reglerne gemmer scorer gennem en port med `save(name, score)` og `all()`. `DictScores` gemmer kun hver spillers
            bedste. Gør den færdig, og gør `top` færdig, som virker med enhver adapter.

            Input: et tal `n` og derefter `n` linjer `navn score`.

            Udskriv de tre bedste spillere som `navn score`, højeste score først, lige scorer efter navn. Negative scorer ignoreres.

            ```text
            4
            Ada 10
            Bo 7
            Ada 4
            Cy 9
            ```

            ```text
            Ada 10
            Cy 9
            Bo 7
            ```
            """,
            [
                "`self._best.get(name, score)` giver det hidtil bedste, eller denne score for en ny spiller.",
                "`top` må kun bruge `scores.all()`, aldrig `scores._best`.",
            ]),
    };
}
