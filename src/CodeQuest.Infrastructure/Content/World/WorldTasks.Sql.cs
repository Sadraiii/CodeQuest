using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;
using CodeQuest.Infrastructure.Content.Exercises;

namespace CodeQuest.Infrastructure.Content.World;

public static partial class WorldTasks
{
    private static IReadOnlyList<Challenge> Sql() =>
    [
        Sql("at-least-at-most", "At least, at most", Difficulty.Intermediate,
            """
            Null the mole has been asked how much gold there is in the vault. Some of the chests haven't been counted, so nobody can say. But you can say what it is at least, and what it is at most.

            The table `chests` has the columns `name`, `coins` and `holds`. `coins` is `NULL` when nobody has counted the chest. `holds` is how many coins there is room for.

            Show one row with four columns:

            1. How many chests there are.
            2. How many of them haven't been counted.
            3. The least there can be: every uncounted chest is empty.
            4. The most there can be: every uncounted chest is full.

            Write SQL (SQLite's dialect). The input shows the script that fills the tables, and each row of your result is printed with ` | ` between the columns.
            """,
            """
            -- One row: chests, not counted, at least, at most
            SELECT COUNT(*), SUM(coins) FROM chests;
            """,
            """
            SELECT COUNT(*),
                   COUNT(*) - COUNT(coins),
                   COALESCE(SUM(coins), 0),
                   SUM(COALESCE(coins, holds))
            FROM chests;
            """,
            [
                "`COUNT(*)` counts rows. What does `COUNT(coins)` leave out?",
                "`COALESCE(coins, holds)` is the number of coins if it is known, and otherwise the room in the chest. And if no chest at all has been counted, `SUM(coins)` is `NULL`, not 0.",
            ],
            [
                new(
                    """
                    CREATE TABLE chests (name TEXT, coins INTEGER, holds INTEGER);
                    INSERT INTO chests VALUES
                      ('oak', 40, 100),
                      ('iron', NULL, 50),
                      ('small', 0, 20),
                      ('red', NULL, 30);

                    """,
                    "4 | 2 | 40 | 120"),
                new(
                    """
                    CREATE TABLE chests (name TEXT, coins INTEGER, holds INTEGER);
                    INSERT INTO chests VALUES
                      ('oak', NULL, 10),
                      ('iron', NULL, 15);

                    """,
                    "2 | 2 | 0 | 25", Hidden: true),
                new(
                    """
                    CREATE TABLE chests (name TEXT, coins INTEGER, holds INTEGER);
                    INSERT INTO chests VALUES
                      ('oak', 7, 10),
                      ('iron', 0, 15),
                      ('tin', 5, 5);

                    """,
                    "3 | 0 | 12 | 12", Hidden: true),
            ]),

        Sql("who-walked-friday", "Who walked on Friday?", Difficulty.Intermediate,
            """
            Something disappeared from the vault on Friday. Null wants to know who was on their rounds that day, and above all who wasn't.

            The table `guards` has the column `name`. The table `rounds` has `guard`, `day` and `doors`: who walked, on which day, and how many doors they checked.

            Show one row for **every** guard, ordered by name: the name, how many rounds they walked on `Friday`, and how many doors they checked on them. A guard who didn't walk on Friday is shown with 0 and 0.

            Write SQL (SQLite's dialect). The input shows the script that fills the tables, and each row of your result is printed with ` | ` between the columns.
            """,
            """
            -- Every guard must be in the result
            SELECT g.name, COUNT(*), SUM(r.doors)
            FROM guards g
            LEFT JOIN rounds r ON r.guard = g.name
            WHERE r.day = 'Friday'
            GROUP BY g.name
            ORDER BY g.name;
            """,
            """
            SELECT g.name, COUNT(r.guard), COALESCE(SUM(r.doors), 0)
            FROM guards g
            LEFT JOIN rounds r ON r.guard = g.name AND r.day = 'Friday'
            GROUP BY g.name
            ORDER BY g.name;
            """,
            [
                "For a guard with no match, `r.day` is `NULL`. What does `WHERE` do with that row?",
                "Move the condition about the day into `ON`, so it decides what matches and not who is shown. Then count a column from `rounds` instead of `*`.",
            ],
            [
                new(
                    """
                    CREATE TABLE guards (name TEXT);
                    CREATE TABLE rounds (guard TEXT, day TEXT, doors INTEGER);
                    INSERT INTO guards VALUES
                      ('Ulla'),
                      ('Bo'),
                      ('Asta');
                    INSERT INTO rounds VALUES
                      ('Bo', 'Friday', 12),
                      ('Bo', 'Friday', 9),
                      ('Ulla', 'Monday', 14),
                      ('Asta', 'Friday', 3),
                      ('Asta', 'Sunday', 8);

                    """,
                    "Asta | 1 | 3\nBo | 2 | 21\nUlla | 0 | 0"),
                new(
                    """
                    CREATE TABLE guards (name TEXT);
                    CREATE TABLE rounds (guard TEXT, day TEXT, doors INTEGER);
                    INSERT INTO guards VALUES
                      ('Cy'),
                      ('Dee');
                    INSERT INTO rounds VALUES
                      ('Cy', 'Monday', 4),
                      ('Cy', 'Tuesday', 6);

                    """,
                    "Cy | 0 | 0\nDee | 0 | 0", Hidden: true),
                new(
                    """
                    CREATE TABLE guards (name TEXT);
                    CREATE TABLE rounds (guard TEXT, day TEXT, doors INTEGER);
                    INSERT INTO guards VALUES
                      ('Fay'),
                      ('Eli'),
                      ('Gus');
                    INSERT INTO rounds VALUES
                      ('Gus', 'Friday', 0),
                      ('Fay', 'Friday', 5),
                      ('Fay', 'Thursday', 50);

                    """,
                    "Eli | 0 | 0\nFay | 1 | 5\nGus | 1 | 0", Hidden: true),
            ]),

        Sql("below-zero", "The day it went wrong", Difficulty.Advanced,
            """
            Every account in the ledger starts at 0. Null can see that some of them are in trouble, but not when it began.

            The table `entries` has the columns `day`, `account` and `amount`. A positive amount is paid in, a negative one is taken out. An account has at most one entry a day.

            Find the **first** day each account went below zero. Show the account, the day and the balance after that day's entry, ordered by account. Leave out the accounts that never went below zero.

            Write SQL (SQLite's dialect). The input shows the script that fills the tables, and each row of your result is printed with ` | ` between the columns.
            """,
            """
            WITH balances AS (
              -- Add the balance after each entry
              SELECT account, day, amount AS balance
              FROM entries
            )
            SELECT account, day, balance
            FROM balances
            WHERE balance < 0
            ORDER BY account;
            """,
            """
            WITH balances AS (
              SELECT account, day,
                     SUM(amount) OVER (PARTITION BY account ORDER BY day) AS balance
              FROM entries
            ),
            below AS (
              SELECT account, day, balance,
                     ROW_NUMBER() OVER (PARTITION BY account ORDER BY day) AS nr
              FROM balances
              WHERE balance < 0
            )
            SELECT account, day, balance
            FROM below
            WHERE nr = 1
            ORDER BY account;
            """,
            [
                "`SUM(amount) OVER (...)` can give a running total. What must it be split by, and what must it be ordered by?",
                "First find all the days with a balance below 0. Then number them within each account with `ROW_NUMBER()` in one more named query, and keep number 1.",
            ],
            [
                new(
                    """
                    CREATE TABLE entries (day INTEGER, account TEXT, amount INTEGER);
                    INSERT INTO entries VALUES
                      (1, 'inn', 50),
                      (2, 'inn', -30),
                      (3, 'inn', -40),
                      (4, 'inn', -5),
                      (1, 'mill', 20),
                      (3, 'mill', -20),
                      (2, 'ferry', -15),
                      (5, 'ferry', 40);

                    """,
                    "ferry | 2 | -15\ninn | 3 | -20"),
                new(
                    """
                    CREATE TABLE entries (day INTEGER, account TEXT, amount INTEGER);
                    INSERT INTO entries VALUES
                      (9, 'mill', -100),
                      (2, 'mill', 60),
                      (4, 'mill', -70),
                      (5, 'mill', 30);

                    """,
                    "mill | 4 | -10", Hidden: true),
                new(
                    """
                    CREATE TABLE entries (day INTEGER, account TEXT, amount INTEGER);
                    INSERT INTO entries VALUES
                      (1, 'inn', 10),
                      (2, 'ferry', 5),
                      (3, 'mine', -1),
                      (4, 'ferry', -5),
                      (5, 'inn', -11),
                      (6, 'mine', -1),
                      (7, 'ferry', -1);

                    """,
                    "ferry | 7 | -1\ninn | 5 | -1\nmine | 3 | -1", Hidden: true),
            ]),

        Sql(null, "The torn-out pages", Difficulty.Advanced,
            """
            The books in here are old, and somebody has torn pages out of them. The ledger only lists the pages that are left.

            The table `pages` has the columns `book` and `number`. Each row is a page that is still there.

            Find every hole: page numbers missing **between** two pages that are still in the same book. Show the book, the first missing page, the last missing page and how many are missing in that hole. Order by book, then by the first missing page.

            Write SQL (SQLite's dialect). The input shows the script that fills the tables, and each row of your result is printed with ` | ` between the columns.
            """,
            """
            -- For each page: what is the next page that is still there?
            SELECT book, number
            FROM pages
            ORDER BY book, number;
            """,
            """
            WITH steps AS (
              SELECT book, number,
                     LEAD(number) OVER (PARTITION BY book ORDER BY number) AS next
              FROM pages
            )
            SELECT book, number + 1, next - 1, next - number - 1
            FROM steps
            WHERE next > number + 1
            ORDER BY book, number;
            """,
            [
                "You can't look for a row that isn't there. But you can look at each page together with the next one that is.",
                "`LEAD(number) OVER (PARTITION BY book ORDER BY number)` gives the next page's number in the same book. There is a hole when it is more than 1 higher.",
                "Without `LEAD`, call the outer table `p` (`FROM pages p`). Then `(SELECT MIN(number) FROM pages n WHERE n.book = p.book AND n.number > p.number)` gives the same.",
            ],
            [
                new(
                    """
                    CREATE TABLE pages (book TEXT, number INTEGER);
                    INSERT INTO pages VALUES
                      ('red', 1),
                      ('red', 2),
                      ('red', 5),
                      ('red', 6),
                      ('red', 8),
                      ('blue', 3),
                      ('blue', 10);

                    """,
                    "blue | 4 | 9 | 6\nred | 3 | 4 | 2\nred | 7 | 7 | 1"),
                new(
                    """
                    CREATE TABLE pages (book TEXT, number INTEGER);
                    INSERT INTO pages VALUES
                      ('blue', 1),
                      ('blue', 2),
                      ('red', 4);

                    """,
                    "", Hidden: true),
                new(
                    """
                    CREATE TABLE pages (book TEXT, number INTEGER);
                    INSERT INTO pages VALUES
                      ('green', 9),
                      ('green', 1),
                      ('green', 4),
                      ('amber', 7),
                      ('amber', 5),
                      ('green', 5);

                    """,
                    "amber | 6 | 6 | 1\ngreen | 2 | 3 | 2\ngreen | 6 | 8 | 3", Hidden: true),
            ]),
    ];

    /// <summary>The learner writes <c>query.sql</c>, run by the same hidden program as the lessons' tasks.</summary>
    private static Challenge Sql(
        string? slug, string title, Difficulty difficulty,
        string description, string starter, string solution, string[] hints, ChallengeTest[] tests) =>
        (slug is null
            ? Secret(title, CodeLanguage.Python, "sql", description, starter, solution, hints, tests)
            : Quest(slug, title, CodeLanguage.Python, "sql", difficulty, description, starter, solution, hints, tests)) with
        {
            FileName = "query.sql",
            Files = [new CodeFile("main.py", LessonExerciseCatalog.SqlRunner, Hidden: true)],
        };
}
