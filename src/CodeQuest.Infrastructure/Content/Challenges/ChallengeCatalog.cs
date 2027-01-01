using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Challenges;

/// <summary>
/// The coding challenges. Each reads from stdin and prints to stdout, and is checked by running it
/// against its tests in the sandbox. Tests verify that every solution passes and every starter fails.
/// </summary>
public static partial class ChallengeCatalog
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

        // ---------- Bug hunts: the code is written, but it has a bug. Find it and fix it. ----------
        new(
            "fix-average-damage", "Bug hunt: Average damage", CodeLanguage.Python, "python", Difficulty.Beginner, 25,
            """
            A scout wrote this to report the average damage of a volley. Read whole numbers separated by
            spaces and print their average to one decimal place:

            ```text
            Average: 20.0
            ```

            It runs, but the numbers are wrong, and a single arrow crashes it. Find the bug.
            """,
            """
            nums = [int(x) for x in input().split()]
            total = 0
            for n in nums:
                total += n
            print(f"Average: {total / (len(nums) - 1):.1f}")
            """,
            """
            nums = [int(x) for x in input().split()]
            total = 0
            for n in nums:
                total += n
            print(f"Average: {total / len(nums):.1f}")
            """,
            [
                "Work out the first example by hand: what should you divide the total by?",
                "`len(nums)` is how many numbers there are. Is anything subtracted from it?",
            ],
            [new("10 20 30\n", "Average: 20.0"), new("1 2\n", "Average: 1.5"), new("5\n", "Average: 5.0", Hidden: true)]),

        new(
            "fix-battle-countdown", "Bug hunt: Battle countdown", CodeLanguage.Python, "python", Difficulty.Beginner, 25,
            """
            Read a whole number `n` and count down from `n` to 1, one number per line, then print
            `Charge!`. This version only ever prints the last line. Why?
            """,
            """
            n = int(input())
            for i in range(n, 0):
                print(i)
            print("Charge!")
            """,
            """
            n = int(input())
            for i in range(n, 0, -1):
                print(i)
            print("Charge!")
            """,
            [
                "Try `list(range(3, 0))` in the playground. What do you get?",
                "`range` counts up unless you give it a third argument, the step.",
            ],
            [new("3\n", "3\n2\n1\nCharge!"), new("1\n", "1\nCharge!"), new("0\n", "Charge!", Hidden: true), new("5\n", "5\n4\n3\n2\n1\nCharge!", Hidden: true)]),

        new(
            "fix-longest-name", "Bug hunt: Longest name", CodeLanguage.Python, "python", Difficulty.Intermediate, 30,
            """
            Read names separated by spaces and print the longest one. If several names share the longest
            length, print the **first** of them. This version picks the wrong one in a tie.
            """,
            """
            names = input().split()
            longest = names[0]
            for name in names:
                if len(name) >= len(longest):
                    longest = name
            print(longest)
            """,
            """
            names = input().split()
            longest = names[0]
            for name in names:
                if len(name) > len(longest):
                    longest = name
            print(longest)
            """,
            [
                "In the first example, `linus` and `grace` are both 5 letters. Which one does the loop keep, and why?",
                "Should a name of the *same* length replace the one you already have?",
            ],
            [new("ada linus grace\n", "linus"), new("x yy\n", "yy"), new("bob ann tom\n", "bob", Hidden: true)]),

        new(
            "fix-gold-total", "Bug hunt: Gold total", CodeLanguage.CSharp, "csharp", Difficulty.Beginner, 25,
            """
            Read amounts of gold separated by spaces and print their total:

            ```text
            Total: 60
            ```

            This version crashes every time. Read the error, then find the line.
            """,
            """
            var parts = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var total = 0;
            for (var i = 0; i <= parts.Length; i++)
            {
                total += int.Parse(parts[i]);
            }

            Console.WriteLine($"Total: {total}");
            """,
            """
            var parts = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var total = 0;
            for (var i = 0; i < parts.Length; i++)
            {
                total += int.Parse(parts[i]);
            }

            Console.WriteLine($"Total: {total}");
            """,
            [
                "The crash is an `IndexOutOfRangeException`. If an array has 3 items, what are their indexes?",
                "Look at the loop's condition. On its last pass, what is `i`?",
            ],
            [new("10 20 30\n", "Total: 60"), new("7\n", "Total: 7"), new("1 1 1 1\n", "Total: 4", Hidden: true)]),

        new(
            "fix-rank-check", "Bug hunt: Rank check", CodeLanguage.CSharp, "csharp", Difficulty.Intermediate, 30,
            """
            Read a score from 0 to 100 and print the hero's rank: `S` for 90 and up, `A` for 70 and up,
            `B` for 50 and up, otherwise `C`. Everyone who passes seems to get a `B`.
            """,
            """
            var score = int.Parse(Console.ReadLine()!);
            string rank;
            if (score >= 50) { rank = "B"; }
            else if (score >= 70) { rank = "A"; }
            else if (score >= 90) { rank = "S"; }
            else { rank = "C"; }

            Console.WriteLine(rank);
            """,
            """
            var score = int.Parse(Console.ReadLine()!);
            string rank;
            if (score >= 90) { rank = "S"; }
            else if (score >= 70) { rank = "A"; }
            else if (score >= 50) { rank = "B"; }
            else { rank = "C"; }

            Console.WriteLine(rank);
            """,
            [
                "Follow a score of 95 through the `if`s. Which condition is checked first, and is it true?",
                "In an `if`/`else if` chain only the first true branch runs. Which order makes the strictest check come first?",
            ],
            [new("95\n", "S"), new("72\n", "A"), new("50\n", "B", Hidden: true), new("10\n", "C", Hidden: true)]),

        new(
            "fix-reverse-words", "Bug hunt: Reverse the words", CodeLanguage.CSharp, "csharp", Difficulty.Beginner, 25,
            """
            Read a sentence and print its words in reverse order, separated by single spaces. The words
            come out in the right order but glued together.
            """,
            """
            var words = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var result = new List<string>();
            for (var i = words.Length - 1; i >= 0; i--)
            {
                result.Add(words[i]);
            }

            Console.WriteLine(string.Join("", result));
            """,
            """
            var words = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var result = new List<string>();
            for (var i = words.Length - 1; i >= 0; i--)
            {
                result.Add(words[i]);
            }

            Console.WriteLine(string.Join(" ", result));
            """,
            [
                "The order is right, so the loop is fine. What puts the words back together?",
                "`string.Join(separator, values)` puts the separator between every pair of values.",
            ],
            [new("the dragon sleeps\n", "sleeps dragon the"), new("hello\n", "hello", Hidden: true), new("a b\n", "b a", Hidden: true)]),

        // ---------- Several files ----------
        new(
            "market-basket", "The Market Basket", CodeLanguage.Python, "python", Difficulty.Intermediate, 60,
            """
            The market keeps its prices in `prices.csv`, one `item,price` per line. Read a basket from the input:
            item names separated by spaces. Print the total price, and then one line for each item in the basket
            that the market doesn't sell, in the order they appear:

            ```text
            Total: 8
            Not sold here: sword
            ```

            Put the work in `shop.py`, and let `main.py` read the input and print.
            """,
            """
            from shop import load_prices, total

            prices = load_prices("prices.csv")
            basket = input().split()
            # Print the total, then a "Not sold here: ..." line for each unknown item.
            """,
            """
            from shop import load_prices, total

            prices = load_prices("prices.csv")
            basket = input().split()
            print(f"Total: {total(prices, basket)}")
            for item in basket:
                if item not in prices:
                    print(f"Not sold here: {item}")
            """,
            [
                "`line.split(\",\")` turns `apple,3` into `[\"apple\", \"3\"]`. The price is still text.",
                "`prices.get(item, 0)` gives 0 for an item that isn't in the dictionary.",
                "Print the total first, then loop over the basket again for the items that aren't in `prices`.",
            ],
            [new("apple bread\n", "Total: 8"), new("potion potion sword\n", "Total: 24\nNot sold here: sword"),
                new("rope map apple torch\n", "Total: 11\nNot sold here: map\nNot sold here: torch", Hidden: true), new("bread\n", "Total: 5", Hidden: true)])
        {
            Files =
            [
                new("shop.py", """"
                    def load_prices(path):
                        """Return a dictionary from item name to price, read from the file."""
                        return {}


                    def total(prices, basket):
                        """Return what the items in the basket cost together. Unknown items cost nothing."""
                        return 0
                    """".ReplaceLineEndings("\n"))
                {
                    Solution = """"
                    def load_prices(path):
                        """Return a dictionary from item name to price, read from the file."""
                        prices = {}
                        with open(path) as file:
                            for line in file:
                                name, price = line.strip().split(",")
                                prices[name] = int(price)
                        return prices


                    def total(prices, basket):
                        """Return what the items in the basket cost together. Unknown items cost nothing."""
                        return sum(prices.get(item, 0) for item in basket)
                    """",
                },
                new("prices.csv", "apple,3\nbread,5\npotion,12\nrope,8\n"),
            ],
        },

        // ---------- Algorithms in C#: the same problems as the region's lesson tasks ----------
        .. AlgorithmsCSharp1(),
        .. AlgorithmsCSharp2(),
        .. AlgorithmsCSharp3(),

        .. BugHunts(),
        .. WebBugHunts(),
    ];

    /// <summary>Finds a forge challenge, a lesson code task, a task of the bigger world or a project step by slug.</summary>
    public static Challenge? Find(string slug) => All.FirstOrDefault(c => c.Slug == slug) ?? Exercises.LessonExerciseCatalog.Find(slug) ?? World.WorldTasks.Find(slug)
        ?? ProjectCatalog.All.SelectMany(p => p.Steps).FirstOrDefault(c => c.Slug == slug);
}
