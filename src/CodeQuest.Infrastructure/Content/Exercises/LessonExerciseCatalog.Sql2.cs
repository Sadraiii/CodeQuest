using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> Sql2 =>
    [
        SqlTask("joins", "Who belongs where", Difficulty.Intermediate,
            """
            `guilds` has `id`, `name` and `city`. `heroes` has `id`, `name`, `guild_id` and `level`, where `guild_id` points to a guild or is `NULL`.

            Show each hero who has a guild: the hero's `name`, the guild's `name` and the guild's `city`. Order by the hero's name.

            Write SQL (SQLite's dialect). The input shows the script that fills the tables, and each row of your result is printed with ` | ` between the columns.
            """,
            """
            SELECT heroes.name, guilds.name, guilds.city
            FROM heroes, guilds
            ORDER BY heroes.name;
            """,
            """
            SELECT h.name, g.name, g.city
            FROM heroes AS h
            JOIN guilds AS g ON g.id = h.guild_id
            ORDER BY h.name;
            """,
            [
                "The starter pairs every hero with every guild. Say which rows belong together.",
                "`JOIN guilds AS g ON g.id = h.guild_id`.",
            ],
            [
                Show(
                    """
                    CREATE TABLE guilds (id INTEGER PRIMARY KEY, name TEXT, city TEXT);
                    INSERT INTO guilds VALUES
                      (1, 'Lanterns', 'Aarhus'),
                      (2, 'Quills', 'Odense'),
                      (3, 'Anvils', 'Aalborg');
                    CREATE TABLE heroes (id INTEGER PRIMARY KEY, name TEXT, guild_id INTEGER, level INTEGER);
                    INSERT INTO heroes VALUES
                      (1, 'Ada', 1, 12),
                      (2, 'Bo', 2, 4),
                      (3, 'Cy', 1, 7),
                      (4, 'Dee', NULL, 3);

                    """,
                    """
                    Ada | Lanterns | Aarhus
                    Bo | Quills | Odense
                    Cy | Lanterns | Aarhus
                    """),
                Hide(
                    """
                    CREATE TABLE guilds (id INTEGER PRIMARY KEY, name TEXT, city TEXT);
                    INSERT INTO guilds VALUES
                      (1, 'Tides', 'Esbjerg'),
                      (2, 'Embers', 'Vejle'),
                      (3, 'Moss', 'Roskilde'),
                      (4, 'Gears', 'Horsens');
                    CREATE TABLE heroes (id INTEGER PRIMARY KEY, name TEXT, guild_id INTEGER, level INTEGER);
                    INSERT INTO heroes VALUES
                      (1, 'Hope', NULL, 11),
                      (2, 'Ike', 3, 2),
                      (3, 'Fay', 3, 9),
                      (4, 'Eli', 3, 15),
                      (5, 'Gus', 1, 1);

                    """,
                    """
                    Eli | Moss | Roskilde
                    Fay | Moss | Roskilde
                    Gus | Tides | Esbjerg
                    Ike | Moss | Roskilde
                    """),
            ]),

        SqlTask("outer-joins", "Every hall, even the empty ones", Difficulty.Intermediate,
            """
            `guilds` has `id`, `name` and `city`. `heroes` has `id`, `name`, `guild_id` and `level`, where `guild_id` points to a guild or is `NULL`.

            Show **every** guild's `name` and how many heroes it has, including 0. Order by the guild's name.

            Write SQL (SQLite's dialect). The input shows the script that fills the tables, and each row of your result is printed with ` | ` between the columns.
            """,
            """
            SELECT g.name, COUNT(*)
            FROM guilds AS g
            JOIN heroes AS h ON h.guild_id = g.id
            GROUP BY g.id
            ORDER BY g.name;
            """,
            """
            SELECT g.name, COUNT(h.id)
            FROM guilds AS g
            LEFT JOIN heroes AS h ON h.guild_id = g.id
            GROUP BY g.id
            ORDER BY g.name;
            """,
            [
                "An inner join drops guilds without heroes. Which join keeps them?",
                "Count `h.id`, so an empty guild counts 0.",
            ],
            [
                Show(
                    """
                    CREATE TABLE guilds (id INTEGER PRIMARY KEY, name TEXT, city TEXT);
                    INSERT INTO guilds VALUES
                      (1, 'Lanterns', 'Aarhus'),
                      (2, 'Quills', 'Odense'),
                      (3, 'Anvils', 'Aalborg');
                    CREATE TABLE heroes (id INTEGER PRIMARY KEY, name TEXT, guild_id INTEGER, level INTEGER);
                    INSERT INTO heroes VALUES
                      (1, 'Ada', 1, 12),
                      (2, 'Bo', 2, 4),
                      (3, 'Cy', 1, 7),
                      (4, 'Dee', NULL, 3);

                    """,
                    """
                    Anvils | 0
                    Lanterns | 2
                    Quills | 1
                    """),
                Hide(
                    """
                    CREATE TABLE guilds (id INTEGER PRIMARY KEY, name TEXT, city TEXT);
                    INSERT INTO guilds VALUES
                      (1, 'Tides', 'Esbjerg'),
                      (2, 'Embers', 'Vejle'),
                      (3, 'Moss', 'Roskilde'),
                      (4, 'Gears', 'Horsens');
                    CREATE TABLE heroes (id INTEGER PRIMARY KEY, name TEXT, guild_id INTEGER, level INTEGER);
                    INSERT INTO heroes VALUES
                      (1, 'Hope', NULL, 11),
                      (2, 'Ike', 3, 2),
                      (3, 'Fay', 3, 9),
                      (4, 'Eli', 3, 15),
                      (5, 'Gus', 1, 1);

                    """,
                    """
                    Embers | 0
                    Gears | 0
                    Moss | 3
                    Tides | 1
                    """),
            ]),

        SqlTask("subqueries", "Above the average", Difficulty.Intermediate,
            """
            `guilds` has `id`, `name` and `city`. `heroes` has `id`, `name`, `guild_id` and `level`, where `guild_id` points to a guild or is `NULL`.

            Show the `name` and `level` of every hero whose level is **above the average** of all heroes. Order by `level`, highest first, then by `name`.

            Write SQL (SQLite's dialect). The input shows the script that fills the tables, and each row of your result is printed with ` | ` between the columns.
            """,
            """
            SELECT name, level FROM heroes
            ORDER BY level DESC, name;
            """,
            """
            SELECT name, level FROM heroes
            WHERE level > (SELECT AVG(level) FROM heroes)
            ORDER BY level DESC, name;
            """,
            [
                "The average needs its own query, in brackets.",
                "`WHERE level > (SELECT AVG(level) FROM heroes)`.",
            ],
            [
                Show(
                    """
                    CREATE TABLE guilds (id INTEGER PRIMARY KEY, name TEXT, city TEXT);
                    INSERT INTO guilds VALUES
                      (1, 'Lanterns', 'Aarhus'),
                      (2, 'Quills', 'Odense'),
                      (3, 'Anvils', 'Aalborg');
                    CREATE TABLE heroes (id INTEGER PRIMARY KEY, name TEXT, guild_id INTEGER, level INTEGER);
                    INSERT INTO heroes VALUES
                      (1, 'Ada', 1, 12),
                      (2, 'Bo', 2, 4),
                      (3, 'Cy', 1, 7),
                      (4, 'Dee', NULL, 3);

                    """,
                    """
                    Ada | 12
                    Cy | 7
                    """),
                Hide(
                    """
                    CREATE TABLE guilds (id INTEGER PRIMARY KEY, name TEXT, city TEXT);
                    INSERT INTO guilds VALUES
                      (1, 'Tides', 'Esbjerg'),
                      (2, 'Embers', 'Vejle'),
                      (3, 'Moss', 'Roskilde'),
                      (4, 'Gears', 'Horsens');
                    CREATE TABLE heroes (id INTEGER PRIMARY KEY, name TEXT, guild_id INTEGER, level INTEGER);
                    INSERT INTO heroes VALUES
                      (1, 'Hope', NULL, 11),
                      (2, 'Ike', 3, 2),
                      (3, 'Fay', 3, 9),
                      (4, 'Eli', 3, 15),
                      (5, 'Gus', 1, 1);

                    """,
                    """
                    Eli | 15
                    Hope | 11
                    Fay | 9
                    """),
            ]),

        SqlTask("changing-data", "Restock the shop", Difficulty.Intermediate,
            """
            The shop's table `items` has `id`, `name`, `price` and `stock`. Do three things:

            1. Raise the `price` of every item cheaper than 10 by 2.
            2. Remove the items with a `stock` of 0.
            3. Add the item `Lantern` with price 25 and stock 3.

            Afterwards the table is printed in `id` order. Write SQL (SQLite's dialect). The input shows the script that fills the table, followed by the query that prints it.
            """,
            """
            -- Write an UPDATE, a DELETE and an INSERT.
            """,
            """
            UPDATE items SET price = price + 2 WHERE price < 10;
            DELETE FROM items WHERE stock = 0;
            INSERT INTO items (name, price, stock) VALUES ('Lantern', 25, 3);
            """,
            [
                "`UPDATE items SET price = price + 2 WHERE ...`.",
                "Leave `id` out of the insert.",
            ],
            [
                Show(
                    """
                    CREATE TABLE items (id INTEGER PRIMARY KEY, name TEXT, price INTEGER, stock INTEGER);
                    INSERT INTO items VALUES
                      (1, 'Rope', 8, 5),
                      (2, 'Torch', 3, 0),
                      (3, 'Compass', 40, 2);
                    -- check
                    SELECT id, name, price, stock FROM items ORDER BY id;

                    """,
                    """
                    1 | Rope | 10 | 5
                    3 | Compass | 40 | 2
                    4 | Lantern | 25 | 3
                    """),
                Hide(
                    """
                    CREATE TABLE items (id INTEGER PRIMARY KEY, name TEXT, price INTEGER, stock INTEGER);
                    INSERT INTO items VALUES
                      (1, 'Apple', 1, 10),
                      (2, 'Map', 10, 4),
                      (3, 'Boots', 30, 0),
                      (4, 'Chalk', 9, 7),
                      (5, 'Key', 12, 1);
                    -- check
                    SELECT id, name, price, stock FROM items ORDER BY id;

                    """,
                    """
                    1 | Apple | 3 | 10
                    2 | Map | 10 | 4
                    4 | Chalk | 11 | 7
                    5 | Key | 12 | 1
                    6 | Lantern | 25 | 3
                    """),
            ]),

        SqlTask("designing-tables", "Build the bestiary", Difficulty.Advanced,
            """
            Create the table `beasts` with:

            - `id`: an integer primary key
            - `name`: text that is required and unique
            - `danger`: an integer that is required, is between 1 and 5, and is 1 when not given

            After your statement, the check inserts rows with `INSERT OR IGNORE`, which skips any row that breaks a rule, and prints the table. Write SQL (SQLite's dialect).
            """,
            """
            CREATE TABLE beasts (
              id INTEGER,
              name TEXT,
              danger INTEGER
            );
            """,
            """
            CREATE TABLE beasts (
              id INTEGER PRIMARY KEY,
              name TEXT NOT NULL UNIQUE,
              danger INTEGER NOT NULL DEFAULT 1 CHECK (danger BETWEEN 1 AND 5)
            );
            """,
            [
                "Put the rules after each column's type: `NOT NULL`, `UNIQUE`, `DEFAULT 1`, `CHECK (...)`.",
                "`CHECK (danger BETWEEN 1 AND 5)`.",
            ],
            [
                Show(
                    """
                    -- check
                    INSERT OR IGNORE INTO beasts (name, danger) VALUES ('Wisp', 2);
                    INSERT OR IGNORE INTO beasts (name, danger) VALUES ('Wisp', 3);
                    INSERT OR IGNORE INTO beasts (name, danger) VALUES ('Troll', 9);
                    INSERT OR IGNORE INTO beasts (name, danger) VALUES ('Imp', 5);
                    INSERT OR IGNORE INTO beasts (name) VALUES ('Moth');
                    SELECT id, name, danger FROM beasts ORDER BY id;

                    """,
                    """
                    1 | Wisp | 2
                    2 | Imp | 5
                    3 | Moth | 1
                    """),
                Hide(
                    """
                    -- check
                    INSERT OR IGNORE INTO beasts (name, danger) VALUES (NULL, 2);
                    INSERT OR IGNORE INTO beasts (name, danger) VALUES ('Bat', 1);
                    INSERT OR IGNORE INTO beasts (name, danger) VALUES ('Ghoul', 0);
                    INSERT OR IGNORE INTO beasts (name, danger) VALUES ('Bat', 4);
                    INSERT OR IGNORE INTO beasts (name, danger) VALUES ('Drake', 4);
                    INSERT OR IGNORE INTO beasts (name) VALUES ('Eel');
                    INSERT OR IGNORE INTO beasts (name, danger) VALUES ('Yeti', NULL);
                    SELECT id, name, danger FROM beasts ORDER BY id;

                    """,
                    """
                    1 | Bat | 1
                    2 | Drake | 4
                    3 | Eel | 1
                    """),
            ]),

        SqlTask("window-functions", "The running ledger", Difficulty.Advanced,
            """
            The table `takings` has `day`, `stall` and `coins`, with one row per stall per day.

            For every row show `stall`, `day`, `coins` and the stall's **running total** up to that day. Order by `stall`, then `day`.

            Write SQL (SQLite's dialect). The input shows the script that fills the tables, and each row of your result is printed with ` | ` between the columns.
            """,
            """
            SELECT stall, day, coins,
              SUM(coins) OVER () AS running
            FROM takings
            ORDER BY stall, day;
            """,
            """
            SELECT stall, day, coins,
              SUM(coins) OVER (PARTITION BY stall ORDER BY day) AS running
            FROM takings
            ORDER BY stall, day;
            """,
            [
                "`PARTITION BY stall` restarts the total for each stall.",
                "`ORDER BY day` inside `OVER` makes the total run.",
            ],
            [
                Show(
                    """
                    CREATE TABLE takings (day INTEGER, stall TEXT, coins INTEGER);
                    INSERT INTO takings VALUES
                      (1, 'Bread', 5),
                      (2, 'Bread', 10),
                      (1, 'Ink', 7),
                      (3, 'Bread', 2),
                      (2, 'Ink', 1);

                    """,
                    """
                    Bread | 1 | 5 | 5
                    Bread | 2 | 10 | 15
                    Bread | 3 | 2 | 17
                    Ink | 1 | 7 | 7
                    Ink | 2 | 1 | 8
                    """),
                Hide(
                    """
                    CREATE TABLE takings (day INTEGER, stall TEXT, coins INTEGER);
                    INSERT INTO takings VALUES
                      (2, 'Fish', 4),
                      (1, 'Fish', 6),
                      (1, 'Wool', 3),
                      (3, 'Wool', 8),
                      (2, 'Wool', 1),
                      (3, 'Fish', 9);

                    """,
                    """
                    Fish | 1 | 6 | 6
                    Fish | 2 | 4 | 10
                    Fish | 3 | 9 | 19
                    Wool | 1 | 3 | 3
                    Wool | 2 | 1 | 4
                    Wool | 3 | 8 | 12
                    """),
            ]),

        SqlTask("indexes-and-safety", "Index the archive", Difficulty.Advanced,
            """
            The table `scrolls` has `id`, `author` and `year`. The archivist often runs:

            ```sql
            SELECT * FROM scrolls WHERE author = 'Ada' ORDER BY year;
            ```

            Create **one** index named `idx_scrolls_author_year` that serves both the search and the sort. The check then lists the indexes and their columns in order. Write SQL (SQLite's dialect).
            """,
            """
            CREATE INDEX idx_scrolls_author_year ON scrolls (year);
            """,
            """
            CREATE INDEX idx_scrolls_author_year ON scrolls (author, year);
            """,
            [
                "An index can cover more than one column.",
                "Put the column you search with first, then the one you sort by.",
            ],
            [
                Show(
                    """
                    CREATE TABLE scrolls (id INTEGER PRIMARY KEY, author TEXT, year INTEGER);
                    INSERT INTO scrolls VALUES
                      (1, 'Ada', 1990),
                      (2, 'Bo', 1985);
                    -- check
                    SELECT i.name, c.name FROM pragma_index_list('scrolls') AS i, pragma_index_info(i.name) AS c ORDER BY i.name, c.seqno;

                    """,
                    """
                    idx_scrolls_author_year | author
                    idx_scrolls_author_year | year
                    """),
                Hide(
                    """
                    CREATE TABLE scrolls (id INTEGER PRIMARY KEY, author TEXT, year INTEGER);
                    INSERT INTO scrolls VALUES
                      (1, 'Cy', 2001),
                      (2, 'Cy', 1999),
                      (3, 'Dee', 2010);
                    -- check
                    SELECT i.name, c.name FROM pragma_index_list('scrolls') AS i, pragma_index_info(i.name) AS c ORDER BY i.name, c.seqno;

                    """,
                    """
                    idx_scrolls_author_year | author
                    idx_scrolls_author_year | year
                    """),
            ]),

    ];
}
