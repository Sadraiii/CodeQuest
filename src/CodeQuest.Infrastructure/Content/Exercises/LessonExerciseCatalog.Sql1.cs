using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> Sql1 =>
    [
        SqlTask("select-basics", "Call the roll", Difficulty.Beginner,
            """
            The ledger has one table, `heroes`, with the columns `name`, `class`, `level` and `gold`.

            Show every hero's `name` and `level`, ordered by `name` from A to Z.

            Write SQL (SQLite's dialect). The input shows the script that fills the tables, and each row of your result is printed with ` | ` between the columns.
            """,
            """
            -- Show name and level for every hero, in name order.
            SELECT name FROM heroes;
            """,
            """
            SELECT name, level FROM heroes ORDER BY name;
            """,
            [
                "List both columns after `SELECT`, with a comma between them.",
                "`ORDER BY name` sorts from A to Z.",
            ],
            [
                Show(
                    """
                    CREATE TABLE heroes (name TEXT, class TEXT, level INTEGER, gold INTEGER);
                    INSERT INTO heroes VALUES
                      ('Ada', 'Mage', 12, 90),
                      ('Bo', 'Rogue', 4, 40),
                      ('Cy', 'Bard', 7, 25),
                      ('Dee', 'Mage', 3, 10);

                    """,
                    """
                    Ada | 12
                    Bo | 4
                    Cy | 7
                    Dee | 3
                    """),
                Hide(
                    """
                    CREATE TABLE heroes (name TEXT, class TEXT, level INTEGER, gold INTEGER);
                    INSERT INTO heroes VALUES
                      ('Hope', 'Rogue', 11, 75),
                      ('Eli', 'Bard', 15, 200),
                      ('Ike', 'Bard', 5, 30),
                      ('Gus', 'Mage', 1, 5),
                      ('Fay', 'Rogue', 9, 55);

                    """,
                    """
                    Eli | 15
                    Fay | 9
                    Gus | 1
                    Hope | 11
                    Ike | 5
                    """),
            ]) with
            {
                Pieces = new(
                    """
                    SELECT «name, level» FROM «heroes» ORDER BY «name»;
                    """,
                    "*", "level DESC", "guilds"),
            },

        SqlTask("filtering", "Who may enter the vault", Difficulty.Beginner,
            """
            The ledger has one table, `heroes`, with the columns `name`, `class`, `level` and `gold`.

            Only mages and rogues of level 5 or higher may enter the vault. Show their `name`, ordered by `name`.

            Write SQL (SQLite's dialect). The input shows the script that fills the tables, and each row of your result is printed with ` | ` between the columns.
            """,
            """
            -- Find mages and rogues of level 5 or higher.
            SELECT name FROM heroes
            ORDER BY name;
            """,
            """
            SELECT name FROM heroes
            WHERE class IN ('Mage', 'Rogue') AND level >= 5
            ORDER BY name;
            """,
            [
                "`IN ('Mage', 'Rogue')` is true for either class.",
                "Join the two conditions with `AND`, and use `>=` for \"or higher\".",
            ],
            [
                Show(
                    """
                    CREATE TABLE heroes (name TEXT, class TEXT, level INTEGER, gold INTEGER);
                    INSERT INTO heroes VALUES
                      ('Ada', 'Mage', 12, 90),
                      ('Bo', 'Rogue', 4, 40),
                      ('Cy', 'Bard', 7, 25),
                      ('Dee', 'Mage', 5, 10);

                    """,
                    """
                    Ada
                    Dee
                    """),
                Hide(
                    """
                    CREATE TABLE heroes (name TEXT, class TEXT, level INTEGER, gold INTEGER);
                    INSERT INTO heroes VALUES
                      ('Hope', 'Rogue', 11, 75),
                      ('Eli', 'Bard', 15, 200),
                      ('Ike', 'Bard', 5, 30),
                      ('Gus', 'Mage', 1, 5),
                      ('Fay', 'Rogue', 9, 55);

                    """,
                    """
                    Fay
                    Hope
                    """),
            ]) with
            {
                Pieces = new(
                    """
                    SELECT name FROM heroes
                    WHERE class «IN» ('Mage', 'Rogue') «AND» level «>=» 5
                    ORDER BY name;
                    """,
                    "OR", "=", ">"),
            },

        SqlTask("sorting-and-limits", "The rich list", Difficulty.Beginner,
            """
            The ledger has one table, `heroes`, with the columns `name`, `class`, `level` and `gold`.

            Show the `name` and `gold` of the **three richest** heroes, most gold first. Heroes with equal gold are ordered by `name`.

            Write SQL (SQLite's dialect). The input shows the script that fills the tables, and each row of your result is printed with ` | ` between the columns.
            """,
            """
            -- Three richest heroes, most gold first.
            SELECT name, gold FROM heroes
            ORDER BY name;
            """,
            """
            SELECT name, gold FROM heroes
            ORDER BY gold DESC, name
            LIMIT 3;
            """,
            [
                "Sort by `gold` with `DESC`, then by `name` to settle ties.",
                "`LIMIT 3` keeps the first three rows.",
            ],
            [
                Show(
                    """
                    CREATE TABLE heroes (name TEXT, class TEXT, level INTEGER, gold INTEGER);
                    INSERT INTO heroes VALUES
                      ('Ada', 'Mage', 12, 90),
                      ('Bo', 'Rogue', 4, 40),
                      ('Cy', 'Bard', 7, 25),
                      ('Dee', 'Mage', 3, 95);

                    """,
                    """
                    Dee | 95
                    Ada | 90
                    Bo | 40
                    """),
                Hide(
                    """
                    CREATE TABLE heroes (name TEXT, class TEXT, level INTEGER, gold INTEGER);
                    INSERT INTO heroes VALUES
                      ('Zed', 'Bard', 2, 50),
                      ('Amy', 'Mage', 8, 50),
                      ('Kai', 'Rogue', 3, 80),
                      ('Lou', 'Bard', 6, 20),
                      ('Max', 'Mage', 9, 50);

                    """,
                    """
                    Kai | 80
                    Amy | 50
                    Max | 50
                    """),
            ]) with
            {
                Pieces = new(
                    """
                    SELECT name, gold FROM heroes
                    ORDER BY gold «DESC», name
                    «LIMIT» «3»;
                    """,
                    "ASC", "OFFSET", "1"),
            },

        SqlTask("expressions-and-null", "Unclaimed bounties", Difficulty.Intermediate,
            """
            The table `quests` has the columns `title`, `hero` and `reward`. A quest nobody has taken has `NULL` as its `hero`.

            Show each quest's `title`, then the hero or the word `open` when there is none, then `big` for a reward of 100 or more and `small` otherwise. Order by `title`.

            Write SQL (SQLite's dialect). The input shows the script that fills the tables, and each row of your result is printed with ` | ` between the columns.
            """,
            """
            SELECT title, hero, reward FROM quests
            ORDER BY title;
            """,
            """
            SELECT title,
              COALESCE(hero, 'open'),
              CASE WHEN reward >= 100 THEN 'big' ELSE 'small' END
            FROM quests
            ORDER BY title;
            """,
            [
                "`COALESCE(hero, 'open')` replaces `NULL`.",
                "`CASE WHEN ... THEN ... ELSE ... END` picks a word.",
            ],
            [
                Show(
                    """
                    CREATE TABLE quests (title TEXT, hero TEXT, reward INTEGER);
                    INSERT INTO quests VALUES
                      ('Rats in the cellar', 'Ada', 20),
                      ('Dragon egg', NULL, 500),
                      ('Lost map', 'Bo', 100);

                    """,
                    """
                    Dragon egg | open | big
                    Lost map | Bo | big
                    Rats in the cellar | Ada | small
                    """),
                Hide(
                    """
                    CREATE TABLE quests (title TEXT, hero TEXT, reward INTEGER);
                    INSERT INTO quests VALUES
                      ('Bridge toll', NULL, 99),
                      ('Crown recovery', 'Cy', 1000),
                      ('Apple thief', NULL, 5),
                      ('Well water', 'Dee', 101);

                    """,
                    """
                    Apple thief | open | small
                    Bridge toll | open | small
                    Crown recovery | Cy | big
                    Well water | Dee | big
                    """),
            ]),

        SqlTask("aggregates", "Count the treasury", Difficulty.Intermediate,
            """
            The ledger has one table, `heroes`, with the columns `name`, `class`, `level` and `gold`.

            Print **one row** with: the number of heroes, their total gold, the highest level, and the average level rounded to one decimal.

            Write SQL (SQLite's dialect). The input shows the script that fills the tables, and each row of your result is printed with ` | ` between the columns.
            """,
            """
            SELECT level, gold FROM heroes;
            """,
            """
            SELECT COUNT(*), SUM(gold), MAX(level), ROUND(AVG(level), 1)
            FROM heroes;
            """,
            [
                "`COUNT(*)`, `SUM`, `MAX` and `AVG` each turn many rows into one value.",
                "`ROUND(AVG(level), 1)` keeps one decimal.",
            ],
            [
                Show(
                    """
                    CREATE TABLE heroes (name TEXT, class TEXT, level INTEGER, gold INTEGER);
                    INSERT INTO heroes VALUES
                      ('Ada', 'Mage', 12, 90),
                      ('Bo', 'Rogue', 4, 40),
                      ('Cy', 'Bard', 7, 25),
                      ('Dee', 'Mage', 3, 10);

                    """,
                    """
                    4 | 165 | 12 | 6.5
                    """),
                Hide(
                    """
                    CREATE TABLE heroes (name TEXT, class TEXT, level INTEGER, gold INTEGER);
                    INSERT INTO heroes VALUES
                      ('Hope', 'Rogue', 11, 75),
                      ('Eli', 'Bard', 15, 200),
                      ('Ike', 'Bard', 5, 30),
                      ('Gus', 'Mage', 1, 5),
                      ('Fay', 'Rogue', 9, 55);

                    """,
                    """
                    5 | 365 | 15 | 8.2
                    """),
            ]),

        SqlTask("grouping", "Crowded classes", Difficulty.Intermediate,
            """
            The ledger has one table, `heroes`, with the columns `name`, `class`, `level` and `gold`.

            For every class with **at least two** heroes, show `class`, the number of heroes and their total gold. Order by total gold, highest first.

            Write SQL (SQLite's dialect). The input shows the script that fills the tables, and each row of your result is printed with ` | ` between the columns.
            """,
            """
            SELECT class, COUNT(*), SUM(gold)
            FROM heroes;
            """,
            """
            SELECT class, COUNT(*), SUM(gold)
            FROM heroes
            GROUP BY class
            HAVING COUNT(*) >= 2
            ORDER BY SUM(gold) DESC;
            """,
            [
                "`GROUP BY class` makes one row per class.",
                "Filter the groups with `HAVING`, not `WHERE`.",
            ],
            [
                Show(
                    """
                    CREATE TABLE heroes (name TEXT, class TEXT, level INTEGER, gold INTEGER);
                    INSERT INTO heroes VALUES
                      ('Ada', 'Mage', 12, 90),
                      ('Bo', 'Rogue', 4, 40),
                      ('Cy', 'Bard', 7, 25),
                      ('Dee', 'Mage', 3, 10),
                      ('Ed', 'Rogue', 2, 80),
                      ('Flo', 'Monk', 9, 500);

                    """,
                    """
                    Rogue | 2 | 120
                    Mage | 2 | 100
                    """),
                Hide(
                    """
                    CREATE TABLE heroes (name TEXT, class TEXT, level INTEGER, gold INTEGER);
                    INSERT INTO heroes VALUES
                      ('Hope', 'Rogue', 11, 75),
                      ('Eli', 'Bard', 15, 200),
                      ('Ike', 'Bard', 5, 30),
                      ('Gus', 'Mage', 1, 5),
                      ('Fay', 'Rogue', 9, 55),
                      ('Jo', 'Monk', 2, 1000);

                    """,
                    """
                    Bard | 2 | 230
                    Rogue | 2 | 130
                    """),
            ]),

    ];
}
