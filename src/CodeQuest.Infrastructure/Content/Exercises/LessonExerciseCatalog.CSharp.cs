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
            [Show("Ada\n", "Hello, Ada!\nWelcome to the Sharp Citadel."), Hide("Linus\n", "Hello, Linus!\nWelcome to the Sharp Citadel.")]),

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
            [Show("50\n15\n", "Potions: 3\nGold left: 5"), Hide("9\n10\n", "Potions: 0\nGold left: 9"), Hide("40\n8\n", "Potions: 5\nGold left: 0")]),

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
            [Show("5\n", "Sum: 15\nEven: 2"), Hide("1\n", "Sum: 1\nEven: 0"), Hide("10\n", "Sum: 55\nEven: 5")]),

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
            [Show("Ada\nAda|Captain\n", "Hail, Hero Ada!\nHail, Captain Ada!"), Hide("Linus|Sir\nGrace\n", "Hail, Sir Linus!\nHail, Hero Grace!")]),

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
            [Show("Sword 12\nShield 7\n", "Strongest: Sword (12)\nTotal power: 19"), Hide("Wand 5\nStaff 9\nOrb 9\n", "Strongest: Staff (9)\nTotal power: 23")]),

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
    ];
}
