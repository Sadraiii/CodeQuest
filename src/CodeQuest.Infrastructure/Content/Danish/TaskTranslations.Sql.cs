namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> Sql = new()
    {
        ["sql.select-basics"] = new(
            "Navneopråb",
            """
            Regnskabet har én tabel, `heroes`, med kolonnerne `name`, `class`, `level` og `gold`.

            Vis `name` og `level` for hver helt, sorteret efter `name` fra A til Z.

            Skriv SQL (SQLites dialekt). Inputtet viser det script, der fylder tabellerne, og hver række i dit resultat udskrives med ` | ` mellem kolonnerne.
            """,
            [
                "Skriv begge kolonner efter `SELECT` med et komma imellem.",
                "`ORDER BY name` sorterer fra A til Z.",
            ]),

        ["sql.filtering"] = new(
            "Hvem må komme ind i hvælvingen",
            """
            Regnskabet har én tabel, `heroes`, med kolonnerne `name`, `class`, `level` og `gold`.

            Kun mages og rogues på niveau 5 eller højere må komme ind i hvælvingen. Vis deres `name`, sorteret efter `name`.

            Skriv SQL (SQLites dialekt). Inputtet viser det script, der fylder tabellerne, og hver række i dit resultat udskrives med ` | ` mellem kolonnerne.
            """,
            [
                "`IN ('Mage', 'Rogue')` er sand for begge klasser.",
                "Bind de to betingelser sammen med `AND`, og brug `>=` for \"eller højere\".",
            ]),

        ["sql.sorting-and-limits"] = new(
            "Rigmandslisten",
            """
            Regnskabet har én tabel, `heroes`, med kolonnerne `name`, `class`, `level` og `gold`.

            Vis `name` og `gold` for de **tre rigeste** helte, mest guld først. Helte med lige meget guld sorteres efter `name`.

            Skriv SQL (SQLites dialekt). Inputtet viser det script, der fylder tabellerne, og hver række i dit resultat udskrives med ` | ` mellem kolonnerne.
            """,
            [
                "Sortér efter `gold` med `DESC` og derefter efter `name` ved lighed.",
                "`LIMIT 3` beholder de tre første rækker.",
            ]),

        ["sql.expressions-and-null"] = new(
            "Ledige dusører",
            """
            Tabellen `quests` har kolonnerne `title`, `hero` og `reward`. En mission, som ingen har taget, har `NULL` som `hero`.

            Vis hver missions `title`, derefter helten eller ordet `open`, hvis der ingen er, og derefter `big` for en belønning på 100 eller mere og ellers `small`. Sortér efter `title`.

            Skriv SQL (SQLites dialekt). Inputtet viser det script, der fylder tabellerne, og hver række i dit resultat udskrives med ` | ` mellem kolonnerne.
            """,
            [
                "`COALESCE(hero, 'open')` erstatter `NULL`.",
                "`CASE WHEN ... THEN ... ELSE ... END` vælger et ord.",
            ]),

        ["sql.aggregates"] = new(
            "Tæl skatkammeret",
            """
            Regnskabet har én tabel, `heroes`, med kolonnerne `name`, `class`, `level` og `gold`.

            Udskriv **én række** med: antallet af helte, deres samlede guld, det højeste niveau og gennemsnitsniveauet afrundet til én decimal.

            Skriv SQL (SQLites dialekt). Inputtet viser det script, der fylder tabellerne, og hver række i dit resultat udskrives med ` | ` mellem kolonnerne.
            """,
            [
                "`COUNT(*)`, `SUM`, `MAX` og `AVG` laver hver mange rækker om til én værdi.",
                "`ROUND(AVG(level), 1)` beholder én decimal.",
            ]),

        ["sql.grouping"] = new(
            "Fyldte klasser",
            """
            Regnskabet har én tabel, `heroes`, med kolonnerne `name`, `class`, `level` og `gold`.

            For hver klasse med **mindst to** helte skal du vise `class`, antallet af helte og deres samlede guld. Sortér efter det samlede guld, størst først.

            Skriv SQL (SQLites dialekt). Inputtet viser det script, der fylder tabellerne, og hver række i dit resultat udskrives med ` | ` mellem kolonnerne.
            """,
            [
                "`GROUP BY class` giver én række pr. klasse.",
                "Filtrér grupperne med `HAVING`, ikke `WHERE`.",
            ]),

        ["sql.joins"] = new(
            "Hvem hører til hvor",
            """
            `guilds` har `id`, `name` og `city`. `heroes` har `id`, `name`, `guild_id` og `level`, hvor `guild_id` peger på et laug eller er `NULL`.

            Vis hver helt, der har et laug: heltens `name`, laugets `name` og laugets `city`. Sortér efter heltens navn.

            Skriv SQL (SQLites dialekt). Inputtet viser det script, der fylder tabellerne, og hver række i dit resultat udskrives med ` | ` mellem kolonnerne.
            """,
            [
                "Startkoden parrer hver helt med hvert laug. Sig, hvilke rækker der hører sammen.",
                "`JOIN guilds AS g ON g.id = h.guild_id`.",
            ]),

        ["sql.outer-joins"] = new(
            "Alle haller, også de tomme",
            """
            `guilds` har `id`, `name` og `city`. `heroes` har `id`, `name`, `guild_id` og `level`, hvor `guild_id` peger på et laug eller er `NULL`.

            Vis **hvert** laugs `name` og hvor mange helte det har, også 0. Sortér efter laugets navn.

            Skriv SQL (SQLites dialekt). Inputtet viser det script, der fylder tabellerne, og hver række i dit resultat udskrives med ` | ` mellem kolonnerne.
            """,
            [
                "Et inner join fjerner laug uden helte. Hvilket join beholder dem?",
                "Tæl `h.id`, så et tomt laug tæller 0.",
            ]),

        ["sql.subqueries"] = new(
            "Over gennemsnittet",
            """
            `guilds` har `id`, `name` og `city`. `heroes` har `id`, `name`, `guild_id` og `level`, hvor `guild_id` peger på et laug eller er `NULL`.

            Vis `name` og `level` for hver helt, hvis niveau er **over gennemsnittet** for alle helte. Sortér efter `level`, højest først, og derefter efter `name`.

            Skriv SQL (SQLites dialekt). Inputtet viser det script, der fylder tabellerne, og hver række i dit resultat udskrives med ` | ` mellem kolonnerne.
            """,
            [
                "Gennemsnittet kræver sin egen forespørgsel i parentes.",
                "`WHERE level > (SELECT AVG(level) FROM heroes)`.",
            ]),

        ["sql.changing-data"] = new(
            "Fyld butikken op",
            """
            Butikkens tabel `items` har `id`, `name`, `price` og `stock`. Gør tre ting:

            1. Hæv `price` med 2 for hver vare, der koster under 10.
            2. Fjern varerne med `stock` på 0.
            3. Tilføj varen `Lantern` med pris 25 og lager 3.

            Bagefter udskrives tabellen i rækkefølge efter `id`. Skriv SQL (SQLites dialekt). Inputtet viser det script, der fylder tabellen, efterfulgt af forespørgslen, der udskriver den.
            """,
            [
                "`UPDATE items SET price = price + 2 WHERE ...`.",
                "Opdatér, før du tilføjer lanternen, og udelad `id` i indsættelsen.",
            ]),

        ["sql.designing-tables"] = new(
            "Byg bestiariet",
            """
            Opret tabellen `beasts` med:

            - `id`: en heltallig primærnøgle
            - `name`: tekst, der er påkrævet og unik
            - `danger`: et heltal, der er påkrævet, ligger mellem 1 og 5 og er 1, når det ikke angives

            Efter din sætning indsætter kontrollen rækker med `INSERT OR IGNORE`, som springer rækker over, der bryder en regel, og udskriver tabellen. Skriv SQL (SQLites dialekt).
            """,
            [
                "Skriv reglerne efter hver kolonnes type: `NOT NULL`, `UNIQUE`, `DEFAULT 1`, `CHECK (...)`.",
                "`CHECK (danger BETWEEN 1 AND 5)`.",
            ]),

        ["sql.window-functions"] = new(
            "Den løbende regnskabsbog",
            """
            Tabellen `takings` har `day`, `stall` og `coins` med én række pr. bod pr. dag.

            Vis for hver række `stall`, `day`, `coins` og bodens **løbende sum** til og med den dag. Sortér efter `stall` og derefter `day`.

            Skriv SQL (SQLites dialekt). Inputtet viser det script, der fylder tabellerne, og hver række i dit resultat udskrives med ` | ` mellem kolonnerne.
            """,
            [
                "`PARTITION BY stall` starter summen forfra for hver bod.",
                "`ORDER BY day` inde i `OVER` gør summen løbende.",
            ]),

        ["sql.indexes-and-safety"] = new(
            "Indeksér arkivet",
            """
            Tabellen `scrolls` har `id`, `author` og `year`. Arkivaren kører ofte:

            ```sql
            SELECT * FROM scrolls WHERE author = 'Ada' ORDER BY year;
            ```

            Opret **ét** indeks med navnet `idx_scrolls_author_year`, som klarer både søgningen og sorteringen. Kontrollen viser derefter indekserne og deres kolonner i rækkefølge. Skriv SQL (SQLites dialekt).
            """,
            [
                "Et indeks kan dække mere end én kolonne.",
                "Sæt den kolonne, du søger på, først, og derefter den, du sorterer efter.",
            ]),

    };
}
