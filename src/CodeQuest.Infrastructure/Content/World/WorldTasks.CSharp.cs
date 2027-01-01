using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.World;

public static partial class WorldTasks
{
    private static IReadOnlyList<Challenge> CSharp() =>
    [
        Quest("ask-later", "Ask later", CodeLanguage.CSharp, "csharp", Difficulty.Intermediate,
            """
            Linq runs the waiting list at the tavern, and the groups that get printed are not the groups that were called. Find the bug and fix it.

            The input is one command per line, until the input ends:

            - `add <name> <level>`: a hero arrives and stays on the list.
            - `min <level>`: changes the minimum level, which is `1` at the start.
            - `call`: makes a group of the heroes who are on the list **right now** and have at least the **current** minimum level, in the order they arrived. Each member gets the next ticket number (`1`, `2`, `3`, ...). A hero who is in several groups gets a new number each time.

            Nothing is printed until the input ends. Then print one line per `call`, in order, with the members as `ticket:name` separated by spaces, or `-` if the group is empty. Last, print `Tickets: ` and how many numbers were handed out.

            ```text
            add Ada 5
            add Bo 2
            call
            min 3
            add Cy 9
            call
            ```

            ```text
            1:Ada 2:Bo
            3:Ada 4:Cy
            Tickets: 4
            ```
            """,
            """
            var heroes = new List<(string Name, int Level)>();
            var groups = new List<IEnumerable<string>>();
            int min = 1;
            int tickets = 0;

            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                switch (parts[0])
                {
                    case "add":
                        heroes.Add((parts[1], int.Parse(parts[2])));
                        break;
                    case "min":
                        min = int.Parse(parts[1]);
                        break;
                    case "call":
                        groups.Add(heroes.Where(h => h.Level >= min).Select(h => $"{++tickets}:{h.Name}"));
                        break;
                }
            }

            foreach (var group in groups)
            {
                Console.WriteLine(group.Any() ? string.Join(" ", group) : "-");
            }

            Console.WriteLine($"Tickets: {tickets}");
            """,
            """
            var heroes = new List<(string Name, int Level)>();
            var groups = new List<List<string>>();
            int min = 1;
            int tickets = 0;

            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                switch (parts[0])
                {
                    case "add":
                        heroes.Add((parts[1], int.Parse(parts[2])));
                        break;
                    case "min":
                        min = int.Parse(parts[1]);
                        break;
                    case "call":
                        // ToList runs the query now, and only once.
                        groups.Add(heroes.Where(h => h.Level >= min).Select(h => $"{++tickets}:{h.Name}").ToList());
                        break;
                }
            }

            foreach (var group in groups)
            {
                Console.WriteLine(group.Any() ? string.Join(" ", group) : "-");
            }

            Console.WriteLine($"Tickets: {tickets}");
            """,
            [
                "When does the code inside `Where` and `Select` actually run: at `call`, or somewhere else?",
                "A LINQ query runs again every time something asks it for items. Count how often the last loop asks each group.",
                "Store the result of the query at the moment of the `call`, not the query itself.",
            ],
            [
                new("add Ada 5\nadd Bo 2\ncall\nmin 3\nadd Cy 9\ncall\n", "1:Ada 2:Bo\n3:Ada 4:Cy\nTickets: 4"),
                new("call\nadd Ada 1\n", "-\nTickets: 0"),
                new("add Dee 4\ncall\ncall\n", "1:Dee\n2:Dee\nTickets: 2", Hidden: true),
                new("min 5\nadd Eve 3\nadd Finn 7\ncall\nmin 1\ncall\nmin 10\ncall\n", "1:Finn\n2:Eve 3:Finn\n-\nTickets: 3", Hidden: true),
                new("add Gil 2\n", "Tickets: 0", Hidden: true),
            ]),

        Quest("first-or-nothing", "First, or nothing", CodeLanguage.CSharp, "csharp", Difficulty.Intermediate,
            """
            Linq keeps the score book for the dice table. The program crashes as soon as somebody asks about a player who never played, because `First()` found nothing.

            The first line of input holds the rounds in the order they were played, as `name:score` separated by spaces. It can be empty. A score is a whole number and can be `0` or negative. Every following line is a name to look up. Upper and lower case count as different in names.

            For each name, print `name: ` and that player's **first** score, or `name: never played`. After all the names, print `Best: ` and the highest score in the whole book, or `Best: none` if the book is empty.

            ```text
            Ada:7 Bo:0 Ada:12
            Ada
            Bo
            Cy
            ```

            ```text
            Ada: 7
            Bo: 0
            Cy: never played
            Best: 12
            ```
            """,
            """
            var rounds = (Console.ReadLine() ?? "")
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(entry => entry.Split(':'))
                .Select(parts => (Name: parts[0], Score: int.Parse(parts[1])))
                .ToList();

            string? name;
            while ((name = Console.ReadLine()) is not null)
            {
                int first = rounds.Where(r => r.Name == name).Select(r => r.Score).First();
                Console.WriteLine($"{name}: {first}");
            }

            // The best score of the whole book goes here.
            """,
            """
            var rounds = (Console.ReadLine() ?? "")
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(entry => entry.Split(':'))
                .Select(parts => (Name: parts[0], Score: int.Parse(parts[1])))
                .ToList();

            string? name;
            while ((name = Console.ReadLine()) is not null)
            {
                // int? makes "nothing" null instead of 0, which could be a real score.
                int? first = rounds.Where(r => r.Name == name).Select(r => (int?)r.Score).FirstOrDefault();
                Console.WriteLine($"{name}: {first?.ToString() ?? "never played"}");
            }

            int? best = rounds.Max(r => (int?)r.Score);
            Console.WriteLine($"Best: {best?.ToString() ?? "none"}");
            """,
            [
                "What does `FirstOrDefault()` give back for an empty sequence of `int`? Could a player really have scored that?",
                "An `int?` can be `null`, which no real score can. What happens if you turn each score into an `int?` before picking one?",
                "Select `(int?)r.Score`, then `FirstOrDefault()` gives `null` for nothing. `Max` over `int?` values gives `null` for an empty list too.",
            ],
            [
                new("Ada:7 Bo:0 Ada:12\nAda\nBo\nCy\n", "Ada: 7\nBo: 0\nCy: never played\nBest: 12"),
                new("Dee:-4 Eve:-9 Dee:-1\nEve\nDee\n", "Eve: -9\nDee: -4\nBest: -1"),
                new("\nAda\n", "Ada: never played\nBest: none", Hidden: true),
                new("Finn:0\nFinn\nfinn\n", "Finn: 0\nfinn: never played\nBest: 0", Hidden: true),
                new("Gil:3 Gil:8\n", "Best: 8", Hidden: true),
            ]),

        Quest("group-photo", "Group photo", CodeLanguage.CSharp, "csharp", Difficulty.Intermediate,
            """
            Linq is taking the yearly guild photo, and the teams will not sort themselves. Put everybody in the right row and count heads.

            Each input line is a hero's name and team, separated by a space, until the input ends. Team names can be typed in any mix of upper and lower case: `Red` and `red` are the same team. Names start with a capital letter followed by lower case letters, and two heroes can have the same name (both are counted).

            Print one row per team as `team (count): name, name`:

            - the team name in lower case,
            - the biggest team first, and teams of the same size in alphabetical order,
            - the names in each row in alphabetical order.

            Then print `Biggest: ` followed by every team that has the largest size, in alphabetical order, separated by `, `. If there is no input at all, print only `Nobody came`.

            ```text
            Cy red
            Ada Blue
            Bo RED
            Dee blue
            Eve green
            ```

            ```text
            blue (2): Ada, Dee
            red (2): Bo, Cy
            green (1): Eve
            Biggest: blue, red
            ```
            """,
            """
            var heroes = new List<(string Name, string Team)>();
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                heroes.Add((parts[0], parts[1]));
            }

            // Build the rows and print them.
            """,
            """
            var heroes = new List<(string Name, string Team)>();
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                heroes.Add((parts[0], parts[1]));
            }

            var rows = heroes
                .GroupBy(h => h.Team.ToLowerInvariant())
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key, StringComparer.Ordinal)
                .ToList();

            if (rows.Count == 0)
            {
                Console.WriteLine("Nobody came");
                return;
            }

            foreach (var row in rows)
            {
                var names = row.Select(h => h.Name).Order(StringComparer.Ordinal);
                Console.WriteLine($"{row.Key} ({row.Count()}): {string.Join(", ", names)}");
            }

            var biggest = rows.Where(g => g.Count() == rows[0].Count()).Select(g => g.Key);
            Console.WriteLine($"Biggest: {string.Join(", ", biggest)}");
            """,
            [
                "Which LINQ method collects items that share a key? And what should the key be, so that `Red` and `RED` end up together?",
                "Sort the groups with `OrderByDescending` on their size, and break ties with `ThenBy` on the key.",
                "After sorting, the first group has the largest size. Every group with that same count belongs on the `Biggest:` line.",
            ],
            [
                new("Cy red\nAda Blue\nBo RED\nDee blue\nEve green\n", "blue (2): Ada, Dee\nred (2): Bo, Cy\ngreen (1): Eve\nBiggest: blue, red"),
                new("Ada owls\n", "owls (1): Ada\nBiggest: owls"),
                new("", "Nobody came", Hidden: true),
                new("Zed wolves\nBo Bats\nBo bats\nAbe wolves\nKim WOLVES\n", "wolves (3): Abe, Kim, Zed\nbats (2): Bo, Bo\nBiggest: wolves", Hidden: true),
                new("Ida c\nHal b\nGus a\n", "a (1): Gus\nb (1): Hal\nc (1): Ida\nBiggest: a, b, c", Hidden: true),
            ]),

        Secret("Somebody has to stop it", CodeLanguage.CSharp, "csharp",
            """
            Linq found a machine that counts upwards, and nobody wrote the end. Build a lazy pipeline that takes only what it needs from it.

            The first input line is the number where counting starts (`0` or more). Every following line is a step, applied in the order given:

            - `keep k`: lets through only multiples of `k` (`k` is at least 1)
            - `times k`: multiplies each number by `k` (`k` is at least 1)
            - `limit n`: lets through the first `n` numbers, then stops (`n` can be `0`)
            - `until x`: lets numbers through while they are at most `x`, and stops at the first one above `x`

            There is always at least one `limit` or `until`.

            The machine is an endless sequence `start`, `start + 1`, `start + 2`, ... Each time it produces a number, print `make <number>` right then. Each time a number comes out of the last step, print `got <number>` right then. At the end, print `done`.

            Nothing may be made that isn't needed: after `limit n` has let its last number through, it must not ask for another one, and `limit 0` asks for nothing. `until` has to see one number above `x` to know it should stop, and asks for nothing after that.

            Write the machine with `yield return`, and write the steps as your own lazy extension methods.

            ```text
            1
            keep 2
            times 10
            limit 2
            ```

            ```text
            make 1
            make 2
            got 20
            make 3
            make 4
            got 40
            done
            ```
            """,
            """
            int start = int.Parse(Console.ReadLine()!);
            var steps = new List<(string Name, int Value)>();
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                steps.Add((parts[0], int.Parse(parts[1])));
            }

            // Make the endless sequence, put the steps on it in order,
            // and print what comes out.
            // Extension methods go in a static class at the bottom of the file.

            Console.WriteLine("done");
            """,
            """
            int start = int.Parse(Console.ReadLine()!);
            IEnumerable<int> numbers = CountFrom(start);

            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                int value = int.Parse(parts[1]);
                numbers = parts[0] switch
                {
                    "keep" => numbers.Keep(value),
                    "times" => numbers.Times(value),
                    "limit" => numbers.Limit(value),
                    _ => numbers.Until(value),
                };
            }

            foreach (int number in numbers)
            {
                Console.WriteLine($"got {number}");
            }

            Console.WriteLine("done");

            static IEnumerable<int> CountFrom(int first)
            {
                for (int number = first; ; number++)
                {
                    Console.WriteLine($"make {number}");
                    yield return number;
                }
            }

            static class Steps
            {
                public static IEnumerable<int> Keep(this IEnumerable<int> source, int k)
                {
                    foreach (int number in source)
                    {
                        if (number % k == 0)
                        {
                            yield return number;
                        }
                    }
                }

                public static IEnumerable<int> Times(this IEnumerable<int> source, int k)
                {
                    foreach (int number in source)
                    {
                        yield return number * k;
                    }
                }

                public static IEnumerable<int> Limit(this IEnumerable<int> source, int count)
                {
                    if (count == 0)
                    {
                        yield break;
                    }

                    foreach (int number in source)
                    {
                        yield return number;
                        // Stop here: going round the loop again would ask for one more.
                        if (--count == 0)
                        {
                            yield break;
                        }
                    }
                }

                public static IEnumerable<int> Until(this IEnumerable<int> source, int max)
                {
                    foreach (int number in source)
                    {
                        if (number > max)
                        {
                            yield break;
                        }

                        yield return number;
                    }
                }
            }
            """,
            [
                "Who decides when the machine makes its next number: the machine, or the `foreach` that asks it?",
                "Each step can be an iterator that loops over the one before it and uses `yield return`. `yield break` ends it.",
                "In `limit`, check the count right after `yield return`, before the loop asks for the next number. Handle `0` before the loop starts.",
            ],
            [
                new("1\nkeep 2\ntimes 10\nlimit 2\n", "make 1\nmake 2\ngot 20\nmake 3\nmake 4\ngot 40\ndone"),
                new("5\ntimes 3\nuntil 18\n", "make 5\ngot 15\nmake 6\ngot 18\nmake 7\ndone"),
                new("7\nlimit 0\n", "done", Hidden: true),
                new("0\nlimit 4\nkeep 3\ntimes 2\n", "make 0\ngot 0\nmake 1\nmake 2\nmake 3\ngot 6\ndone", Hidden: true),
                new("2\ntimes 5\nkeep 4\nuntil 40\nlimit 2\n", "make 2\nmake 3\nmake 4\ngot 20\nmake 5\nmake 6\nmake 7\nmake 8\ngot 40\ndone", Hidden: true),
            ]),
    ];
}
