using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> CSharp =>
    [
        Task("csharp", "hello-csharp", "Hail the hero", Difficulty.Beginner,
            """
            Read a name with `Console.ReadLine()` and greet them on two lines:

            ```text
            Hello, Ada!
            Welcome to the Sharp Citadel.
            ```
            """,
            """
            string? name = Console.ReadLine();
            Console.WriteLine("Hello!");
            """,
            """
            string? name = Console.ReadLine();
            Console.WriteLine($"Hello, {name}!");
            Console.WriteLine("Welcome to the Sharp Citadel.");
            """,
            [
                "Put a `$` before a string to use `{name}` inside it (string interpolation).",
                "Each `Console.WriteLine` prints one line.",
            ],
            [Show("Ada\n", "Hello, Ada!\nWelcome to the Sharp Citadel."), Hide("Linus\n", "Hello, Linus!\nWelcome to the Sharp Citadel.")]) with
            {
                Pieces = new(
                    """
                    string? name = «Console.ReadLine()»;
                    Console.WriteLine(«$"Hello, {name}!"»);
                    «Console.WriteLine("Welcome to the Sharp Citadel.");»
                    """,
                    "\"Hello, {name}!\"", "$\"Hello, name!\""),
            },

        Task("csharp", "types-and-variables", "Shopping with gold", Difficulty.Beginner,
            """
            Read your gold (first line) and the price of a potion (second line), both whole numbers.
            Print how many potions you can buy and how much gold is left:

            ```text
            50
            15
            ```

            ```text
            Potions: 3
            Gold left: 5
            ```
            """,
            """
            int gold = int.Parse(Console.ReadLine()!);
            int price = int.Parse(Console.ReadLine()!);
            Console.WriteLine($"Potions: {gold}");
            """,
            """
            int gold = int.Parse(Console.ReadLine()!);
            int price = int.Parse(Console.ReadLine()!);
            Console.WriteLine($"Potions: {gold / price}");
            Console.WriteLine($"Gold left: {gold % price}");
            """,
            [
                "Dividing two `int`s gives a whole number: `50 / 15` is `3`.",
                "The `%` operator gives the remainder: `50 % 15` is `5`.",
            ],
            [Show("50\n15\n", "Potions: 3\nGold left: 5"), Hide("9\n10\n", "Potions: 0\nGold left: 9"), Hide("40\n8\n", "Potions: 5\nGold left: 0")]) with
            {
                Pieces = new(
                    """
                    int gold = int.Parse(Console.ReadLine()!);
                    int price = «int.Parse(Console.ReadLine()!)»;
                    Console.WriteLine($"Potions: {«gold / price»}");
                    Console.WriteLine($"Gold left: {«gold % price»}");
                    """,
                    "Console.ReadLine()!", "gold - price"),
            },

        Task("csharp", "control-flow", "Training tally", Difficulty.Beginner,
            """
            Read a whole number `n`. Using a `for` loop over 1 to `n`, print the sum of those numbers
            and how many of them are even:

            ```text
            5
            ```

            ```text
            Sum: 15
            Even: 2
            ```
            """,
            """
            int n = int.Parse(Console.ReadLine()!);
            int sum = 0;
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine("Even: 0");
            """,
            """
            int n = int.Parse(Console.ReadLine()!);
            int sum = 0;
            int even = 0;
            for (int i = 1; i <= n; i++)
            {
                sum += i;
                if (i % 2 == 0)
                {
                    even++;
                }
            }

            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Even: {even}");
            """,
            [
                "`for (int i = 1; i <= n; i++)` visits 1, 2, ... up to `n`.",
                "Inside the loop, add `i` to the sum, and use `if (i % 2 == 0)` to count the even ones.",
            ],
            [Show("5\n", "Sum: 15\nEven: 2"), Hide("1\n", "Sum: 1\nEven: 0"), Hide("10\n", "Sum: 55\nEven: 5")]) with
            {
                Pieces = new(
                    """
                    int n = int.Parse(Console.ReadLine()!);
                    int sum = 0;
                    int even = 0;
                    for (int i = «1»; «i <= n»; «i++»)
                    {
                        «sum += i;»
                        if («i % 2 == 0»)
                        {
                            even++;
                        }
                    }

                    Console.WriteLine($"Sum: {sum}");
                    Console.WriteLine($"Even: {even}");
                    """,
                    "i < n", "i % 2 == 1"),
            },

        Task("csharp", "methods", "Titles by default", Difficulty.Beginner,
            """
            Write a method `Hail(string name, string title = "Hero")` that returns `Hail, <title> <name>!`.

            Each input line is either a name, or a name and a title separated by `|`. Call `Hail`
            with one or two arguments to match:

            ```text
            Ada           ->  Hail, Hero Ada!
            Ada|Captain   ->  Hail, Captain Ada!
            ```
            """,
            """
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split('|');
                Console.WriteLine(Hail(parts[0]));
            }

            static string Hail(string name) => $"Hail, {name}!";
            """,
            """
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split('|');
                Console.WriteLine(parts.Length == 2 ? Hail(parts[0], parts[1]) : Hail(parts[0]));
            }

            static string Hail(string name, string title = "Hero") => $"Hail, {title} {name}!";
            """,
            [
                "An optional parameter has a default value: `string title = \"Hero\"`.",
                "Call `Hail(parts[0], parts[1])` when there are two parts, and `Hail(parts[0])` when there's one.",
            ],
            [Show("Ada\nAda|Captain\n", "Hail, Hero Ada!\nHail, Captain Ada!"), Hide("Linus|Sir\nGrace\n", "Hail, Sir Linus!\nHail, Hero Grace!")]) with
            {
                Pieces = new(
                    """
                    string? line;
                    while ((line = Console.ReadLine()) is not null)
                    {
                        string[] parts = line.Split('|');
                        Console.WriteLine(parts.Length == 2 ? «Hail(parts[0], parts[1])» : «Hail(parts[0])»);
                    }

                    static string Hail(string name, string title = «"Hero"») => $"Hail, {«title»} {«name»}!";
                    """,
                    "Hail(parts[1], parts[0])", "\"title\""),
            },

        Task("csharp", "classes-and-records", "Loot records", Difficulty.Beginner,
            """
            Each input line is an item and its power, like `Sword 12`. Store each one as a
            `record Item(string Name, int Power)`, then print the strongest item and the total power:

            ```text
            Strongest: Sword (12)
            Total power: 19
            ```

            If two items tie, the first one wins.
            """,
            """
            var items = new List<Item>();
            Console.WriteLine($"Total power: {items.Count}");

            record Item(string Name, int Power);
            """,
            """
            var items = new List<Item>();
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                items.Add(new Item(parts[0], int.Parse(parts[1])));
            }

            Item strongest = items[0];
            foreach (Item item in items)
            {
                if (item.Power > strongest.Power)
                {
                    strongest = item;
                }
            }

            Console.WriteLine($"Strongest: {strongest.Name} ({strongest.Power})");
            Console.WriteLine($"Total power: {items.Sum(i => i.Power)}");

            record Item(string Name, int Power);
            """,
            [
                "Read lines in a `while ((line = Console.ReadLine()) is not null)` loop.",
                "Create a record with `new Item(name, power)`; its properties are `item.Name` and `item.Power`.",
                "Only replace the strongest item when the new one is strictly stronger, so ties keep the first.",
            ],
            [Show("Sword 12\nShield 7\n", "Strongest: Sword (12)\nTotal power: 19"), Hide("Wand 5\nStaff 9\nOrb 9\n", "Strongest: Staff (9)\nTotal power: 23")]) with
            {
                Pieces = new(
                    """
                    var items = new List<Item>();
                    string? line;
                    while ((line = Console.ReadLine()) is not null)
                    {
                        string[] parts = line.Split(' ');
                        items.Add(«new Item(parts[0], int.Parse(parts[1]))»);
                    }

                    Item strongest = items[0];
                    foreach (Item item in items)
                    {
                        if («item.Power > strongest.Power»)
                        {
                            «strongest = item;»
                        }
                    }

                    Console.WriteLine($"Strongest: {strongest.Name} ({strongest.Power})");
                    Console.WriteLine($"Total power: {items.Sum(«i => i.Power»)}");

                    record Item(string Name, int Power);
                    """,
                    "item.Power >= strongest.Power", "item = strongest;"),
            },

        Task("csharp", "collections", "Inventory", Difficulty.Intermediate,
            """
            Keep an inventory in a `Dictionary<string, int>`. Each line is a command:

            - `add potion 3` adds 3 potions
            - `use potion 1` removes 1; when a count reaches 0, remove the item completely

            At the end, print every item as `name: count`, in alphabetical order. If nothing is
            left, print `Empty`.
            """,
            """
            var bag = new Dictionary<string, int>();
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                bag[parts[1]] = int.Parse(parts[2]);
            }

            foreach (var (name, count) in bag)
            {
                Console.WriteLine($"{name}: {count}");
            }
            """,
            """
            var bag = new Dictionary<string, int>();
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                string item = parts[1];
                int amount = int.Parse(parts[2]);
                int current = bag.GetValueOrDefault(item);
                int next = parts[0] == "add" ? current + amount : current - amount;
                if (next > 0)
                {
                    bag[item] = next;
                }
                else
                {
                    bag.Remove(item);
                }
            }

            if (bag.Count == 0)
            {
                Console.WriteLine("Empty");
            }

            foreach (string name in bag.Keys.Order())
            {
                Console.WriteLine($"{name}: {bag[name]}");
            }
            """,
            [
                "`bag.GetValueOrDefault(item)` gives 0 for an item you don't have yet.",
                "`bag.Remove(item)` deletes a key completely.",
                "`bag.Keys.Order()` gives the names in alphabetical order.",
            ],
            [
                Show("add potion 3\nadd sword 1\nuse potion 1\n", "potion: 2\nsword: 1"),
                Hide("add gem 2\nuse gem 2\n", "Empty"),
                Hide("add potion 1\nadd potion 2\nadd arrow 10\nuse arrow 4\n", "arrow: 6\npotion: 3"),
            ]),

        Task("csharp", "linq", "Quest statistics", Difficulty.Intermediate,
            """
            Read whole numbers separated by spaces: the XP from each quest. Use LINQ to print:

            ```text
            3 8 5 10 1
            ```

            ```text
            Big quests: 8, 10
            Average: 5.4
            Best three: 10, 8, 5
            ```

            A big quest gives more than 5 XP. Print the average with one decimal place.
            """,
            """
            var xp = Console.ReadLine()!.Split(' ').Select(int.Parse).ToList();
            Console.WriteLine($"Big quests: {string.Join(", ", xp)}");
            """,
            """
            using System.Globalization;

            var xp = Console.ReadLine()!.Split(' ').Select(int.Parse).ToList();
            var big = xp.Where(x => x > 5);
            var best = xp.OrderByDescending(x => x).Take(3);
            Console.WriteLine($"Big quests: {string.Join(", ", big)}");
            Console.WriteLine("Average: " + xp.Average().ToString("0.0", CultureInfo.InvariantCulture));
            Console.WriteLine($"Best three: {string.Join(", ", best)}");
            """,
            [
                "`Where` filters, `OrderByDescending` sorts high to low, and `Take(3)` keeps the first three.",
                "`Average()` returns a `double`; format it with `.ToString(\"0.0\")`.",
                "`string.Join(\", \", items)` glues a sequence into one string.",
            ],
            [Show("3 8 5 10 1\n", "Big quests: 8, 10\nAverage: 5.4\nBest three: 10, 8, 5"), Hide("6 7\n", "Big quests: 6, 7\nAverage: 6.5\nBest three: 7, 6")]),

        Task("csharp", "generics", "Pick with a fallback", Difficulty.Intermediate,
            """
            Write one **generic** method that works for any type:

            ```csharp
            static T Pick<T>(IReadOnlyList<T> items, int index, T fallback)
            ```

            It returns the item at `index`, or `fallback` when the index is outside the list.

            The program reads a line of words, a line of numbers and an index, and prints
            `Pick(words, index, "(none)")` and `Pick(numbers, index, 0)`.
            """,
            """
            var words = Console.ReadLine()!.Split(' ');
            var numbers = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
            int index = int.Parse(Console.ReadLine()!);
            Console.WriteLine(Pick(words, index, "(none)"));
            Console.WriteLine(Pick(numbers, index, 0));

            static T Pick<T>(IReadOnlyList<T> items, int index, T fallback) => fallback;
            """,
            """
            var words = Console.ReadLine()!.Split(' ');
            var numbers = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
            int index = int.Parse(Console.ReadLine()!);
            Console.WriteLine(Pick(words, index, "(none)"));
            Console.WriteLine(Pick(numbers, index, 0));

            static T Pick<T>(IReadOnlyList<T> items, int index, T fallback) =>
                index >= 0 && index < items.Count ? items[index] : fallback;
            """,
            [
                "Inside the method, `T` is just \"whatever type the caller used\": `string` for words, `int` for numbers.",
                "Valid indexes run from 0 to `items.Count - 1`.",
            ],
            [Show("sword shield bow\n10 20 30\n1\n", "shield\n20"), Hide("a b\n1 2 3\n2\n", "(none)\n3"), Hide("x\n7\n-1\n", "(none)\n0")]),

        Task("csharp", "async-await", "Scout the towns", Difficulty.Advanced,
            """
            `ScoutAsync(town)` pretends to ask a far-away town how much gold it has. It is slow, so
            start **all** the scouts at once and wait for them together with `Task.WhenAll`.

            Read town names separated by spaces and print each town's gold in the same order, then
            the total:

            ```text
            Oakvale: 70
            Rook: 40
            Total: 110
            ```

            (A town's gold is 10 times the length of its name.)
            """,
            """
            var towns = Console.ReadLine()!.Split(' ');
            Console.WriteLine("Total: 0");

            static async Task<int> ScoutAsync(string town)
            {
                await Task.Delay(50);
                return town.Length * 10;
            }
            """,
            """
            var towns = Console.ReadLine()!.Split(' ');
            int[] gold = await Task.WhenAll(towns.Select(ScoutAsync));
            for (int i = 0; i < towns.Length; i++)
            {
                Console.WriteLine($"{towns[i]}: {gold[i]}");
            }

            Console.WriteLine($"Total: {gold.Sum()}");

            static async Task<int> ScoutAsync(string town)
            {
                await Task.Delay(50);
                return town.Length * 10;
            }
            """,
            [
                "`towns.Select(ScoutAsync)` starts one task per town without waiting for any of them.",
                "`await Task.WhenAll(tasks)` waits for all of them and gives you the results in the same order.",
                "Top-level statements can use `await` directly.",
            ],
            [Show("Oakvale Rook\n", "Oakvale: 70\nRook: 40\nTotal: 110"), Hide("A Bb Ccc\n", "A: 10\nBb: 20\nCcc: 30\nTotal: 60")]),

        Task("csharp", "dependency-injection", "Inject the dice", Difficulty.Advanced,
            """
            `Attack` shouldn't create its own dice: then tests could never control the roll. Give
            `Attack` a constructor that **takes an `IDice`** and uses it in `Damage(bonus)`, which
            returns the roll plus the bonus.

            The program reads the value the dice should always roll and a bonus, wires up
            `new Attack(new FixedDice(roll))`, and prints `Damage: 7`.
            """,
            """
            var parts = Console.ReadLine()!.Split(' ');
            var attack = new Attack();
            Console.WriteLine($"Damage: {attack.Damage(int.Parse(parts[1]))}");

            interface IDice { int Roll(); }

            class FixedDice(int value) : IDice
            {
                public int Roll() => value;
            }

            class Attack
            {
                private readonly IDice dice = new FixedDice(1);

                public int Damage(int bonus) => dice.Roll() + bonus;
            }
            """,
            """
            var parts = Console.ReadLine()!.Split(' ');
            var attack = new Attack(new FixedDice(int.Parse(parts[0])));
            Console.WriteLine($"Damage: {attack.Damage(int.Parse(parts[1]))}");

            interface IDice { int Roll(); }

            class FixedDice(int value) : IDice
            {
                public int Roll() => value;
            }

            class Attack(IDice dice)
            {
                public int Damage(int bonus) => dice.Roll() + bonus;
            }
            """,
            [
                "Ask for what you need in the constructor: `class Attack(IDice dice)` (a primary constructor).",
                "Then the caller decides which dice to pass in: `new Attack(new FixedDice(4))`.",
            ],
            [Show("4 3\n", "Damage: 7"), Hide("6 0\n", "Damage: 6"), Hide("1 10\n", "Damage: 11")]),

        Task("csharp", "interfaces-and-polymorphism", "Guild wages", Difficulty.Intermediate,
            """
            Each input line is a role, a name and a level: `knight`, `cleric` or `squire`. Print every
            unit's upkeep, the total, and how many units can heal:

            ```text
            knight Bram 3
            cleric Ada 2
            squire Pip 1
            ```

            ```text
            Bram: 30
            Ada: 20
            Pip: 2
            Total: 52
            Healers: 1
            ```

            A knight costs `level * 10`, a cleric `level * level * 5` and a squire always `2`. Only clerics heal.
            Let each class answer for itself: an abstract `Upkeep()` and an `IHealer` interface.
            """,
            """
            var units = new List<Unit>();
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] p = line.Split(' ');
                units.Add(new Knight(p[1], int.Parse(p[2])));
            }

            foreach (Unit unit in units)
            {
                Console.WriteLine($"{unit.Name}: {unit.Upkeep()}");
            }

            abstract class Unit(string name, int level)
            {
                public string Name => name;
                protected int Level => level;
                public abstract int Upkeep();
            }

            class Knight(string name, int level) : Unit(name, level)
            {
                public override int Upkeep() => Level * 10;
            }
            """,
            """
            var units = new List<Unit>();
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] p = line.Split(' ');
                int level = int.Parse(p[2]);
                units.Add(p[0] switch
                {
                    "knight" => new Knight(p[1], level),
                    "cleric" => new Cleric(p[1], level),
                    _ => new Squire(p[1], level),
                });
            }

            foreach (Unit unit in units)
            {
                Console.WriteLine($"{unit.Name}: {unit.Upkeep()}");
            }

            Console.WriteLine($"Total: {units.Sum(u => u.Upkeep())}");
            Console.WriteLine($"Healers: {units.OfType<IHealer>().Count()}");

            interface IHealer;

            abstract class Unit(string name, int level)
            {
                public string Name => name;
                protected int Level => level;
                public abstract int Upkeep();
            }

            class Knight(string name, int level) : Unit(name, level)
            {
                public override int Upkeep() => Level * 10;
            }

            class Cleric(string name, int level) : Unit(name, level), IHealer
            {
                public override int Upkeep() => Level * Level * 5;
            }

            class Squire(string name, int level) : Unit(name, level)
            {
                public override int Upkeep() => 2;
            }
            """,
            [
                "Add a `Cleric` and a `Squire` class that each `override` `Upkeep()`; a `switch` expression on the first word picks which one to create.",
                "Declare `interface IHealer;` and let only `Cleric` implement it.",
                "`units.OfType<IHealer>().Count()` counts the healers without checking class names.",
            ],
            [
                Show("knight Bram 3\ncleric Ada 2\nsquire Pip 1\n", "Bram: 30\nAda: 20\nPip: 2\nTotal: 52\nHealers: 1"),
                Hide("cleric Mia 3\ncleric Ola 1\n", "Mia: 45\nOla: 5\nTotal: 50\nHealers: 2"),
                Hide("squire Ib 9\n", "Ib: 2\nTotal: 2\nHealers: 0"),
            ]),

        Task("csharp", "delegates-and-events", "The alarm bell", Difficulty.Intermediate,
            """
            Guards join and leave a watch tower's bell. Each input line is one of:

            - `join <name>` subscribes that guard (ignore it if they already listen)
            - `leave <name>` unsubscribes them (ignore it if they don't listen)
            - `ring <word>` raises the event: every listener prints `<name> heard <word>`, in the order they joined

            A ring with no listeners prints `(silence)`.

            ```text
            join Ada
            join Bo
            ring wolves
            leave Ada
            ring fire
            leave Bo
            ring rain
            ```

            ```text
            Ada heard wolves
            Bo heard wolves
            Bo heard fire
            (silence)
            ```

            The starter never manages to remove anyone. Find out why.
            """,
            """
            var bell = new Bell();
            var joined = new HashSet<string>();
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] p = line.Split(' ');
                string arg = p[1];
                if (p[0] == "join" && joined.Add(arg))
                {
                    bell.Rang += word => Console.WriteLine($"{arg} heard {word}");
                }
                else if (p[0] == "leave")
                {
                    bell.Rang -= word => Console.WriteLine($"{arg} heard {word}");
                    joined.Remove(arg);
                }
                else if (p[0] == "ring")
                {
                    bell.Ring(arg);
                }
            }

            class Bell
            {
                public event Action<string>? Rang;

                public void Ring(string word) => Rang?.Invoke(word);
            }
            """,
            """
            var bell = new Bell();
            var handlers = new Dictionary<string, Action<string>>();
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] p = line.Split(' ');
                string arg = p[1];
                if (p[0] == "join" && !handlers.ContainsKey(arg))
                {
                    Action<string> handler = word => Console.WriteLine($"{arg} heard {word}");
                    handlers[arg] = handler;
                    bell.Rang += handler;
                }
                else if (p[0] == "leave" && handlers.Remove(arg, out var old))
                {
                    bell.Rang -= old;
                }
                else if (p[0] == "ring")
                {
                    bell.Ring(arg);
                }
            }

            class Bell
            {
                public event Action<string>? Rang;

                public void Ring(string word)
                {
                    if (Rang is null)
                    {
                        Console.WriteLine("(silence)");
                        return;
                    }

                    Rang(word);
                }
            }
            """,
            [
                "`-=` only removes the same delegate instance that was added. A new lambda with identical code is a different one.",
                "Keep each guard's handler in a `Dictionary<string, Action<string>>` and unsubscribe that one.",
                "Inside `Bell`, an event with no subscribers is `null`: print `(silence)` then.",
            ],
            [
                Show("join Ada\njoin Bo\nring wolves\nleave Ada\nring fire\nleave Bo\nring rain\n", "Ada heard wolves\nBo heard wolves\nBo heard fire\n(silence)"),
                Hide("ring early\njoin Cy\njoin Cy\nring once\nleave Cy\nring late\n", "(silence)\nCy heard once\n(silence)"),
                Hide("join A\njoin B\nleave A\njoin A\nleave Z\nring go\n", "B heard go\nA heard go"),
            ]),

        Task("csharp", "exceptions-and-disposal", "The toll ledger", Difficulty.Advanced,
            """
            The first line is the gold in the chest. Every following line is one of:

            - a number: pay it and print `Paid <amount>`. If it costs more than you have, throw your own
              `ShortFundsException`, catch it and print `Short by <missing>`; the gold stays the same
            - `raid`: throw an `InvalidOperationException` that ends the whole session
            - `stop`: print `Left: <gold>` and finish
            - anything else: print `Bad amount: <text>`

            The `Ledger` is `IDisposable` and prints `Ledger closed` when disposed, **also** after a raid.
            A raid prints `Ledger closed` and then `Aborted: raid`.

            ```text
            100
            30
            ten
            90
            stop
            ```

            ```text
            Paid 30
            Bad amount: ten
            Short by 20
            Left: 70
            Ledger closed
            ```
            """,
            """
            int gold = int.Parse(Console.ReadLine()!);
            var ledger = new Ledger();
            string? line;
            while ((line = Console.ReadLine()) is not null && line != "stop")
            {
                int amount = int.Parse(line);
                gold -= amount;
                Console.WriteLine($"Paid {amount}");
            }

            Console.WriteLine($"Left: {gold}");

            class Ledger : IDisposable
            {
                public void Dispose() => Console.WriteLine("Ledger closed");
            }
            """,
            """
            int gold = int.Parse(Console.ReadLine()!);
            try
            {
                using var ledger = new Ledger();
                string? line;
                while ((line = Console.ReadLine()) is not null && line != "stop")
                {
                    if (line == "raid")
                    {
                        throw new InvalidOperationException("raid");
                    }

                    if (!int.TryParse(line, out int amount))
                    {
                        Console.WriteLine($"Bad amount: {line}");
                        continue;
                    }

                    try
                    {
                        if (amount > gold)
                        {
                            throw new ShortFundsException(amount - gold);
                        }

                        gold -= amount;
                        Console.WriteLine($"Paid {amount}");
                    }
                    catch (ShortFundsException e)
                    {
                        Console.WriteLine($"Short by {e.Missing}");
                    }
                }

                Console.WriteLine($"Left: {gold}");
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine($"Aborted: {e.Message}");
            }

            class ShortFundsException(int missing) : Exception("Not enough gold")
            {
                public int Missing => missing;
            }

            class Ledger : IDisposable
            {
                public void Dispose() => Console.WriteLine("Ledger closed");
            }
            """,
            [
                "`int.TryParse` handles text that isn't a number without an exception.",
                "Catch `ShortFundsException` inside the loop, so the next line is still processed.",
                "A `using var` inside a `try` block is disposed before the matching `catch` runs.",
            ],
            [
                Show("100\n30\nten\n90\nstop\n", "Paid 30\nBad amount: ten\nShort by 20\nLeft: 70\nLedger closed"),
                Hide("50\n50\n1\nraid\n5\n", "Paid 50\nShort by 1\nLedger closed\nAborted: raid"),
                Hide("10\nstop\n", "Left: 10\nLedger closed"),
            ]),

        Task("csharp", "testing-with-xunit", "Build a tiny theory runner", Difficulty.Advanced,
            """
            Act as the test runner for a theory. Each input line is a row: `value min max expected`.
            The method under test is `Clamp(value, min, max)`. It must **throw** `ArgumentException` when
            `min > max`; a row expecting that has `throws` as its last word.

            For each row print `PASS`, or `FAIL expected <expected>, got <actual>`, where `<actual>` is the
            number or `throws`. A row must never stop the rows after it. Finish with `<n> passed, <m> failed`.

            ```text
            15 0 10 10
            -3 0 10 0
            7 0 10 8
            5 9 1 throws
            ```

            ```text
            PASS
            PASS
            FAIL expected 8, got 7
            PASS
            3 passed, 1 failed
            ```
            """,
            """
            int passed = 0, failed = 0;
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] p = line.Split(' ');
                int actual = Clamp(int.Parse(p[0]), int.Parse(p[1]), int.Parse(p[2]));
                Console.WriteLine(actual == int.Parse(p[3]) ? "PASS" : "FAIL");
            }

            Console.WriteLine($"{passed} passed, {failed} failed");

            static int Clamp(int value, int min, int max) => Math.Min(Math.Max(value, min), max);
            """,
            """
            int passed = 0, failed = 0;
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] p = line.Split(' ');
                string actual;
                try
                {
                    actual = Clamp(int.Parse(p[0]), int.Parse(p[1]), int.Parse(p[2])).ToString();
                }
                catch (ArgumentException)
                {
                    actual = "throws";
                }

                if (actual == p[3])
                {
                    passed++;
                    Console.WriteLine("PASS");
                }
                else
                {
                    failed++;
                    Console.WriteLine($"FAIL expected {p[3]}, got {actual}");
                }
            }

            Console.WriteLine($"{passed} passed, {failed} failed");

            static int Clamp(int value, int min, int max)
            {
                if (min > max)
                {
                    throw new ArgumentException("min is greater than max");
                }

                return Math.Min(Math.Max(value, min), max);
            }
            """,
            [
                "Give `Clamp` a guard that throws `ArgumentException` when `min > max`.",
                "Catch it around each row on its own, and record the outcome as the text `throws`.",
                "If you turn the result into a string, one comparison handles both numbers and `throws`.",
            ],
            [
                Show("15 0 10 10\n-3 0 10 0\n7 0 10 8\n5 9 1 throws\n", "PASS\nPASS\nFAIL expected 8, got 7\nPASS\n3 passed, 1 failed"),
                Hide("1 5 2 3\n4 4 4 4\n", "FAIL expected 3, got throws\nPASS\n1 passed, 1 failed"),
                Hide("2 0 3 throws\n", "FAIL expected throws, got 2\n0 passed, 1 failed"),
            ]),

        Task("csharp", "ef-core", "Write a change tracker", Difficulty.Advanced,
            """
            Model how EF Core's change tracker works. The first line is the database: `id:price` pairs.
            Every following line is a command:

            - `load <id>` starts tracking the row. Loading it again keeps the tracked values
            - `set <id> <price>` changes the tracked object (the id is always loaded first)
            - `peek <id>` prints the value **in the database**, as `<id> = <price>`
            - `save` writes only tracked rows whose price differs from the database, printing
              `UPDATE <id> price=<price>` for each in id order, then `Saved <count>`

            ```text
            1:10 2:20
            load 1
            load 2
            set 1 15
            peek 1
            save
            save
            ```

            ```text
            1 = 10
            UPDATE 1 price=15
            Saved 1
            Saved 0
            ```
            """,
            """
            var database = Console.ReadLine()!.Split(' ')
                .Select(pair => pair.Split(':'))
                .ToDictionary(p => int.Parse(p[0]), p => int.Parse(p[1]));
            var tracked = new SortedDictionary<int, int>();
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] p = line.Split(' ');
                switch (p[0])
                {
                    case "load":
                        tracked[int.Parse(p[1])] = database[int.Parse(p[1])];
                        break;
                    case "set":
                        tracked[int.Parse(p[1])] = int.Parse(p[2]);
                        break;
                    case "save":
                        foreach (var (id, price) in tracked)
                        {
                            database[id] = price;
                            Console.WriteLine($"UPDATE {id} price={price}");
                        }

                        Console.WriteLine($"Saved {tracked.Count}");
                        break;
                }
            }
            """,
            """
            var database = Console.ReadLine()!.Split(' ')
                .Select(pair => pair.Split(':'))
                .ToDictionary(p => int.Parse(p[0]), p => int.Parse(p[1]));
            var tracked = new SortedDictionary<int, int>();
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] p = line.Split(' ');
                switch (p[0])
                {
                    case "load":
                        tracked.TryAdd(int.Parse(p[1]), database[int.Parse(p[1])]);
                        break;
                    case "set":
                        tracked[int.Parse(p[1])] = int.Parse(p[2]);
                        break;
                    case "peek":
                        Console.WriteLine($"{p[1]} = {database[int.Parse(p[1])]}");
                        break;
                    case "save":
                        var changed = tracked.Where(t => database[t.Key] != t.Value).ToList();
                        foreach (var (id, price) in changed)
                        {
                            database[id] = price;
                            Console.WriteLine($"UPDATE {id} price={price}");
                        }

                        Console.WriteLine($"Saved {changed.Count}");
                        break;
                }
            }
            """,
            [
                "`TryAdd` only adds a key that isn't there, so a second `load` keeps your changes.",
                "A row has changed when its tracked price differs from the database price. Collect those before writing.",
                "`SortedDictionary` already gives you the ids in order.",
            ],
            [
                Show("1:10 2:20\nload 1\nload 2\nset 1 15\npeek 1\nsave\nsave\n", "1 = 10\nUPDATE 1 price=15\nSaved 1\nSaved 0"),
                Hide("3:5 1:7\nload 3\nload 1\nset 3 9\nset 1 8\nload 3\nsave\npeek 3\n", "UPDATE 1 price=8\nUPDATE 3 price=9\nSaved 2\n3 = 9"),
                Hide("4:4\nload 4\nset 4 6\nset 4 4\nsave\npeek 4\n", "Saved 0\n4 = 4"),
            ]),

        Task("csharp", "solid-and-patterns", "Stacked discounts", Difficulty.Advanced,
            """
            Each input line is a price and a comma-separated list of discount rules, applied left to right:

            - `tenth`: take off `price / 10` (whole numbers)
            - `half`: `price / 2`
            - `flat5`: take off 5, never going below 0
            - `none`: no change

            Print the final price. If any rule is unknown, print `Unknown rule: <name>` for that line instead.

            ```text
            100 tenth,flat5
            3 flat5
            80 half,gold
            ```

            ```text
            85
            0
            Unknown rule: gold
            ```

            Put each rule behind `IDiscount` and look it up in a dictionary, so a new rule needs no new `if`.
            """,
            """
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] p = line.Split(' ');
                int price = int.Parse(p[0]);
                string rule = p[1].Split(',')[0];
                if (rule == "tenth")
                {
                    price -= price / 10;
                }

                Console.WriteLine(price);
            }
            """,
            """
            var rules = new Dictionary<string, IDiscount>
            {
                ["tenth"] = new Rule(p => p - p / 10),
                ["half"] = new Rule(p => p / 2),
                ["flat5"] = new Rule(p => Math.Max(0, p - 5)),
                ["none"] = new Rule(p => p),
            };

            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                int price = int.Parse(parts[0]);
                string[] names = parts[1].Split(',');
                string? unknown = names.FirstOrDefault(n => !rules.ContainsKey(n));
                if (unknown is not null)
                {
                    Console.WriteLine($"Unknown rule: {unknown}");
                    continue;
                }

                Console.WriteLine(names.Aggregate(price, (current, n) => rules[n].Apply(current)));
            }

            interface IDiscount { int Apply(int price); }

            class Rule(Func<int, int> apply) : IDiscount
            {
                public int Apply(int price) => apply(price);
            }
            """,
            [
                "Declare `interface IDiscount { int Apply(int price); }` and store one object per rule name.",
                "Check all the names before applying any: `names.FirstOrDefault(n => !rules.ContainsKey(n))`.",
                "Apply them in order with a loop, or with `Aggregate` starting from the price.",
            ],
            [
                Show("100 tenth,flat5\n3 flat5\n80 half,gold\n", "85\n0\nUnknown rule: gold"),
                Hide("99 half,half\n50 none\n", "24\n50"),
                Hide("20 flat5,half,tenth\n", "7"),
            ]),
    ];
}
