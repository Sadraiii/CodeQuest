using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Challenges;

/// <summary>
/// The coding challenges. Each reads from stdin and prints to stdout, and is checked by running it
/// against its tests in the sandbox. Tests verify that every solution passes and every starter fails.
/// </summary>
public static class ChallengeCatalog
{
    public static IReadOnlyList<Challenge> All { get; } =
    [
        // ---------- Python ----------
        new(
            "welcome-the-hero", "Welcome the Hero", CodeLanguage.Python, "python", Difficulty.Beginner, 30,
            """
            A new hero arrives at the guild hall. Read their name from the input and greet them:

            ```text
            Welcome, Ada!
            ```

            Visitors are sloppy typists, so ignore any spaces around the name.
            """,
            """
            # Read one line of input with input(), then print the greeting.
            name = "???"
            print(name)
            """,
            """
            name = input().strip()
            print(f"Welcome, {name}!")
            """,
            [
                "`input()` returns the line the user typed, as a string.",
                "`.strip()` removes spaces from both ends of a string.",
                "An f-string such as `f\"Welcome, {name}!\"` puts the value of `name` inside the text.",
            ],
            [new("Ada\n", "Welcome, Ada!"), new("Grace\n", "Welcome, Grace!"), new("   Linus  \n", "Welcome, Linus!", Hidden: true)]),

        new(
            "xp-to-level", "XP to Level", CodeLanguage.Python, "python", Difficulty.Beginner, 40,
            """
            In this guild every level takes exactly **100 XP**, and everyone starts at level 1. Read a hero's
            total XP (a whole number) and print their level.

            | XP | Level |
            |---|---|
            | 0 | 1 |
            | 99 | 1 |
            | 100 | 2 |
            | 250 | 3 |
            """,
            """
            xp = input()
            # Work out the level and print it.
            """,
            """
            xp = int(input())
            print(xp // 100 + 1)
            """,
            [
                "`input()` gives you a string. Convert it with `int()` before doing maths.",
                "`//` is floor division: `250 // 100` is `2`.",
                "Levels start at 1, not 0. What do you need to add?",
            ],
            [new("0\n", "1"), new("250\n", "3"), new("99\n", "1", Hidden: true), new("1000\n", "11", Hidden: true)]),

        new(
            "loot-counter", "Loot Counter", CodeLanguage.Python, "python", Difficulty.Intermediate, 60,
            """
            After a dungeon run, the party dumps its loot on the table as one line of item names separated
            by spaces. Count each kind of item and print one line per item, **in the order each item first
            appeared**:

            ```text
            sword sword potion gem potion sword
            ```

            prints

            ```text
            sword: 3
            potion: 2
            gem: 1
            ```
            """,
            """
            items = input().split()
            # Count the items, then print "item: count" for each one.
            """,
            """
            items = input().split()
            counts = {}
            for item in items:
                counts[item] = counts.get(item, 0) + 1
            for item, count in counts.items():
                print(f"{item}: {count}")
            """,
            [
                "A dictionary is perfect for counting: the item is the key and the count is the value.",
                "`counts.get(item, 0)` returns the current count, or 0 if the item isn't there yet.",
                "Dictionaries remember insertion order, so looping over `counts.items()` gives first-seen order.",
            ],
            [
                new("sword sword potion gem potion sword\n", "sword: 3\npotion: 2\ngem: 1"),
                new("gem\n", "gem: 1"),
                new("shield potion shield shield potion\n", "shield: 3\npotion: 2", Hidden: true),
            ]),

        new(
            "fizzbuzz-drill", "FizzBuzz Drill", CodeLanguage.Python, "python", Difficulty.Intermediate, 60,
            """
            The drill sergeant calls out numbers from 1 to **n** (read `n` from the input), one per line.
            But for multiples of 3 the recruits shout `Fizz`, for multiples of 5 `Buzz`, and for multiples
            of both `FizzBuzz`.

            For `n = 5`:

            ```text
            1
            2
            Fizz
            4
            Buzz
            ```
            """,
            """
            n = int(input())
            for i in range(1, n + 1):
                print(i)
            """,
            """
            n = int(input())
            for i in range(1, n + 1):
                if i % 15 == 0:
                    print("FizzBuzz")
                elif i % 3 == 0:
                    print("Fizz")
                elif i % 5 == 0:
                    print("Buzz")
                else:
                    print(i)
            """,
            [
                "`i % 3 == 0` is true when `i` is a multiple of 3.",
                "Order matters: check for multiples of both 3 and 5 (that is, of 15) before checking 3 or 5 alone.",
            ],
            [
                new("5\n", "1\n2\nFizz\n4\nBuzz"),
                new("15\n", "1\n2\nFizz\n4\nBuzz\nFizz\n7\n8\nFizz\nBuzz\n11\nFizz\n13\n14\nFizzBuzz"),
                new("1\n", "1", Hidden: true),
            ]),

        // ---------- C# ----------
        new(
            "citadel-gate", "The Citadel Gate", CodeLanguage.CSharp, "csharp", Difficulty.Beginner, 30,
            """
            The guard at the Sharp Citadel asks every visitor's name. Read it from the console and print:

            ```text
            Welcome, Ada!
            ```

            Ignore any spaces around the name.
            """,
            """
            // Read a line with Console.ReadLine(), then greet the visitor.
            var name = "???";
            Console.WriteLine(name);
            """,
            """
            var name = Console.ReadLine()?.Trim();
            Console.WriteLine($"Welcome, {name}!");
            """,
            [
                "`Console.ReadLine()` returns the next line of input (or `null` at the end of input).",
                "`.Trim()` removes spaces from both ends of a string.",
                "String interpolation: `$\"Welcome, {name}!\"`.",
            ],
            [new("Ada\n", "Welcome, Ada!"), new("Grace\n", "Welcome, Grace!"), new("  Linus \n", "Welcome, Linus!", Hidden: true)]),

        new(
            "count-the-gold", "Count the Gold", CodeLanguage.CSharp, "csharp", Difficulty.Beginner, 40,
            """
            The treasurer hands you one line of coin piles, as whole numbers separated by spaces. Print the
            total, then the largest pile:

            ```text
            Total: 60
            Largest: 30
            ```

            for the input `10 20 30`.
            """,
            """
            var line = Console.ReadLine() ?? "";
            // Split the line into numbers,
            // then print the total and the largest pile.
            """,
            """
            var piles = (Console.ReadLine() ?? "")
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToList();

            Console.WriteLine($"Total: {piles.Sum()}");
            Console.WriteLine($"Largest: {piles.Max()}");
            """,
            [
                "`line.Split(' ', StringSplitOptions.RemoveEmptyEntries)` gives you the pieces without empty strings.",
                "`.Select(int.Parse)` turns each piece into an `int`.",
                "LINQ has `.Sum()` and `.Max()` for exactly this.",
            ],
            [new("10 20 30\n", "Total: 60\nLargest: 30"), new("7\n", "Total: 7\nLargest: 7"), new("5  40 3 12\n", "Total: 60\nLargest: 40", Hidden: true)]),

        new(
            "quest-grade", "Grade the Quest", CodeLanguage.CSharp, "csharp", Difficulty.Intermediate, 50,
            """
            The guild grades every finished quest by its score (a whole number from 0 to 100):

            | Score | Grade |
            |---|---|
            | 90 or more | `S` |
            | 75 to 89 | `A` |
            | 50 to 74 | `B` |
            | below 50 | `C` |

            Read the score and print the grade. A `switch` expression with relational patterns is a neat fit.
            """,
            """
            var score = int.Parse(Console.ReadLine()!);
            Console.WriteLine(score);
            """,
            """
            var score = int.Parse(Console.ReadLine()!);
            var grade = score switch
            {
                >= 90 => "S",
                >= 75 => "A",
                >= 50 => "B",
                _ => "C",
            };
            Console.WriteLine(grade);
            """,
            [
                "Arms of a switch expression are checked from top to bottom, and the first match wins.",
                "So start with the highest grade: `>= 90 => \"S\"`, then `>= 75`, and so on.",
                "Finish with `_ => \"C\"` to catch everything else.",
            ],
            [new("95\n", "S"), new("75\n", "A"), new("74\n", "B"), new("12\n", "C", Hidden: true), new("90\n", "S", Hidden: true)]),

        new(
            "rumour-mill", "The Rumour Mill", CodeLanguage.CSharp, "csharp", Difficulty.Advanced, 70,
            """
            The tavern is full of gossip. Read one line of words (separated by spaces) and print the word
            that appears **most often**, in lowercase, followed by how many times:

            ```text
            dragon 3
            ```

            Treat `Dragon` and `dragon` as the same word. If two words are tied, print the one that comes
            first alphabetically.
            """,
            """
            var words = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            // Find the most common word.
            """,
            """
            var top = (Console.ReadLine() ?? "")
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .GroupBy(word => word.ToLowerInvariant())
                .OrderByDescending(group => group.Count())
                .ThenBy(group => group.Key, StringComparer.Ordinal)
                .First();

            Console.WriteLine($"{top.Key} {top.Count()}");
            """,
            [
                "`GroupBy` collects equal words together; group by the lowercase word so case doesn't matter.",
                "Sort the groups with `OrderByDescending(g => g.Count())`.",
                "Break ties with `.ThenBy(g => g.Key)`, then take `.First()`.",
            ],
            [
                new("the Dragon saw the dragon and the DRAGON\n", "dragon 3"),
                new("gold gem gold gem\n", "gem 2"),
                new("Orc\n", "orc 1", Hidden: true),
            ]),
    ];

    /// <summary>Finds a forge challenge or a lesson code task by slug.</summary>
    public static Challenge? Find(string slug) => All.FirstOrDefault(c => c.Slug == slug) ?? Exercises.LessonExerciseCatalog.Find(slug);
}
