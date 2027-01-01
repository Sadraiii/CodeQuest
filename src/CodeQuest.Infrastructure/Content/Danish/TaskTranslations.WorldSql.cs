namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> WorldSql = new()
    {
        ["world.sql.at-least-at-most"] = new(
            "Mindst og højst",
            """
            Muldvarpen Null er blevet spurgt, hvor meget guld der er i hvælvingen. Nogle af kisterne er ikke talt op, så det kan ingen sige. Men du kan sige, hvor meget der mindst er, og hvor meget der højst er.

            Tabellen `chests` har kolonnerne `name`, `coins` og `holds`. `coins` er `NULL`, når ingen har talt kisten op. `holds` er, hvor mange mønter der er plads til.

            Vis én række med fire kolonner:

            1. Hvor mange kister der er.
            2. Hvor mange af dem der ikke er talt op.
            3. Det mindste, der kan være: alle de kister, der ikke er talt op, er tomme.
            4. Det meste, der kan være: alle de kister, der ikke er talt op, er fulde.

            Skriv SQL (SQLites dialekt). Inputtet viser det script, der fylder tabellerne, og hver række i dit resultat bliver udskrevet med ` | ` mellem kolonnerne.
            """,
            [
                "`COUNT(*)` tæller rækker. Hvad springer `COUNT(coins)` over?",
                "`COALESCE(coins, holds)` er antallet af mønter, hvis det er kendt, og ellers pladsen i kisten. Og er slet ingen kister talt op, er `SUM(coins)` `NULL` og ikke 0.",
            ]),

        ["world.sql.who-walked-friday"] = new(
            "Hvem gik runden fredag?",
            """
            Der forsvandt noget fra hvælvingen i fredags. Null vil vide, hvem der gik runder den dag, og især hvem der ikke gjorde det.

            Tabellen `guards` har kolonnen `name`. Tabellen `rounds` har `guard`, `day` og `doors`: hvem der gik, hvilken dag, og hvor mange døre de tjekkede.

            Vis én række for **hver** vagt, sorteret efter navn: navnet, hvor mange runder vagten gik om fredagen (`Friday`), og hvor mange døre der blev tjekket på dem. En vagt, der ikke gik runder om fredagen, vises med 0 og 0.

            Skriv SQL (SQLites dialekt). Inputtet viser det script, der fylder tabellerne, og hver række i dit resultat bliver udskrevet med ` | ` mellem kolonnerne.
            """,
            [
                "For en vagt uden et match er `r.day` `NULL`. Hvad gør `WHERE` ved den række?",
                "Flyt betingelsen om dagen ind i `ON`, så den afgør, hvad der matcher, og ikke, hvem der vises. Tæl så en kolonne fra `rounds` i stedet for `*`.",
            ]),

        ["world.sql.below-zero"] = new(
            "Dagen, det gik galt",
            """
            Alle konti i regnskabet starter på 0. Null kan se, at nogle af dem er i knibe, men ikke, hvornår det begyndte.

            Tabellen `entries` har kolonnerne `day`, `account` og `amount`. Et positivt beløb er sat ind, et negativt er taget ud. En konto har højst én postering om dagen.

            Find den **første** dag, hver konto kom under nul. Vis kontoen, dagen og saldoen efter den dags postering, sorteret efter konto. Udelad de konti, der aldrig kom under nul.

            Skriv SQL (SQLites dialekt). Inputtet viser det script, der fylder tabellerne, og hver række i dit resultat bliver udskrevet med ` | ` mellem kolonnerne.
            """,
            [
                "`SUM(amount) OVER (...)` kan give en løbende sum. Hvad skal den deles op efter, og hvad skal den sorteres efter?",
                "Find først alle de dage, hvor saldoen er under 0. Nummerér dem så inden for hver konto med `ROW_NUMBER()` i endnu en navngiven forespørgsel, og behold nummer 1.",
            ]),

        ["world.sql.secret"] = new(
            "De udrevne sider",
            """
            Bøgerne herinde er gamle, og nogen har revet sider ud af dem. Regnskabet viser kun de sider, der er tilbage.

            Tabellen `pages` har kolonnerne `book` og `number`. Hver række er en side, der stadig er der.

            Find alle huller: sidetal, der mangler **mellem** to sider, som stadig er i den samme bog. Vis bogen, den første manglende side, den sidste manglende side, og hvor mange der mangler i det hul. Sortér efter bog og derefter efter den første manglende side.

            Skriv SQL (SQLites dialekt). Inputtet viser det script, der fylder tabellerne, og hver række i dit resultat bliver udskrevet med ` | ` mellem kolonnerne.
            """,
            [
                "Du kan ikke lede efter en række, der ikke er der. Men du kan se på hver side sammen med den næste, der er der.",
                "`LEAD(number) OVER (PARTITION BY book ORDER BY number)` giver nummeret på den næste side i samme bog. Der er et hul, når det er mere end 1 højere.",
                "Uden `LEAD` kan du kalde den ydre tabel `p` (`FROM pages p`). Så giver `(SELECT MIN(number) FROM pages n WHERE n.book = p.book AND n.number > p.number)` det samme.",
            ]),
    };
}
