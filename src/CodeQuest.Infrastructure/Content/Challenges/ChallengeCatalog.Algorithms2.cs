using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Challenges;

public static partial class ChallengeCatalog
{
    private static IReadOnlyList<Challenge> AlgorithmsCSharp2() =>
    [
        new(
            "algorithms-hashing-csharp", "Pairs that make the price (C#)", CodeLanguage.CSharp, "algorithms", Difficulty.Intermediate, 35,
            """
            A merchant wants two different coins from the pile that add up to exactly the price.

            Input: one line `n price`. The code you are given builds the pile of `n` coins.

            Print how many pairs of positions `i < j` have `coins[i] + coins[j] == price`. Trying every pair is too slow.
            Remember what you have already seen in a dictionary.

            ```text
            8 217
            ```

            ```text
            4
            ```
            """,
            """
            var parts = Console.ReadLine()!.Split(' ');
            int n = int.Parse(parts[0]), price = int.Parse(parts[1]);
            var coins = Enumerable.Range(0, n).Select(i => (int)((long)i * 31 % 1009)).ToArray();

            // Only tries pairs that stand next to each other
            long pairs = 0;
            for (var i = 0; i < n - 1; i++)
            {
                if (coins[i] + coins[i + 1] == price)
                {
                    pairs++;
                }
            }

            Console.WriteLine(pairs);
            """,
            """
            var parts = Console.ReadLine()!.Split(' ');
            int n = int.Parse(parts[0]), price = int.Parse(parts[1]);
            var coins = Enumerable.Range(0, n).Select(i => (int)((long)i * 31 % 1009)).ToArray();

            var seen = new Dictionary<int, int>();
            long pairs = 0;
            foreach (var coin in coins)
            {
                pairs += seen.GetValueOrDefault(price - coin);
                seen[coin] = seen.GetValueOrDefault(coin) + 1;
            }

            Console.WriteLine(pairs);
            """,
            [
                "Walk through the coins once. For each coin, the partner it needs is `price - coin`.",
                "Keep a `Dictionary<int, int>` from coin value to how many times you have seen it. `GetValueOrDefault` gives 0 for a new one.",
            ],
            [
                new("8 217\n", "4"),
                new("5000 1000\n", "12285", Hidden: true),
                new("300000 1000\n", "44245078", Hidden: true),
            ]),

        new(
            "algorithms-stacks-and-queues-csharp", "Next taller tower (C#)", CodeLanguage.CSharp, "algorithms", Difficulty.Intermediate, 35,
            """
            Towers stand in a row. For each one, find the first **taller** tower to its right and how many steps away it is.

            Input: one line `n`. The code you are given builds the heights.

            Print the sum of all the distances. A tower with no taller one to its right counts 0. Walking right from every
            tower is too slow. Keep a stack of the towers that are still waiting for a taller one.

            ```text
            8
            ```

            ```text
            12
            ```
            """,
            """
            var n = int.Parse(Console.ReadLine()!);
            var heights = Enumerable.Range(0, n).Select(i => (n - i) * 10 + (int)((long)i * 7919 % 97)).ToArray();
            heights[^1] = n * 100; // a giant at the end

            // Only looks at the next tower
            long total = 0;
            for (var i = 0; i < n - 1; i++)
            {
                if (heights[i + 1] > heights[i])
                {
                    total++;
                }
            }

            Console.WriteLine(total);
            """,
            """
            var n = int.Parse(Console.ReadLine()!);
            var heights = Enumerable.Range(0, n).Select(i => (n - i) * 10 + (int)((long)i * 7919 % 97)).ToArray();
            heights[^1] = n * 100; // a giant at the end

            var waiting = new Stack<int>();
            long total = 0;
            for (var i = 0; i < n; i++)
            {
                while (waiting.Count > 0 && heights[waiting.Peek()] < heights[i])
                {
                    total += i - waiting.Pop();
                }

                waiting.Push(i);
            }

            Console.WriteLine(total);
            """,
            [
                "Put positions on the stack, not heights.",
                "When a new tower is taller than the one on top of the stack, pop it and add the difference in positions.",
            ],
            [
                new("8\n", "12"),
                new("1000\n", "139766", Hidden: true),
                new("200000\n", "5567128864", Hidden: true),
            ]),

        new(
            "algorithms-linked-lists-csharp", "The marching order (C#)", CodeLanguage.CSharp, "algorithms", Difficulty.Intermediate, 35,
            """
            Heroes join a marching column. Hero 0 marches alone at first. Then every hero `i` from 1 to `n - 1` steps in
            **right behind** a hero already there, the one the code you are given calls `ahead`. At last, every hero whose
            number divides by 3 leaves, except hero 0.

            Input: one line `n`.

            Print how many heroes remain and then the first five of them, front to back. Searching a list for a hero is too
            slow. Give each hero a link to the one behind and one to the one in front.

            ```text
            10
            ```

            ```text
            7
            0 1 8 2 7
            ```
            """,
            """
            var n = int.Parse(Console.ReadLine()!);
            var order = new List<int> { 0 };
            for (var i = 1; i < n; i++)
            {
                var ahead = (int)((long)i * 48271 % 65521 % i);
                order.Add(i); // joins at the back instead of behind `ahead`
            }

            var left = order.Where(h => h == 0 || h % 3 != 0).ToList();
            Console.WriteLine(left.Count);
            Console.WriteLine(string.Join(" ", left.Take(5)));
            """,
            """
            var n = int.Parse(Console.ReadLine()!);
            var column = new LinkedList<int>();
            var places = new LinkedListNode<int>[n];
            places[0] = column.AddFirst(0);
            for (var i = 1; i < n; i++)
            {
                var ahead = (int)((long)i * 48271 % 65521 % i);
                places[i] = column.AddAfter(places[ahead], i);
            }

            for (var h = 3; h < n; h += 3)
            {
                column.Remove(places[h]);
            }

            Console.WriteLine(column.Count);
            Console.WriteLine(string.Join(" ", column.Take(5)));
            """,
            [
                "`LinkedList<int>` is ready-made. Keep each hero's `LinkedListNode<int>` in an array.",
                "`AddAfter(node, value)` and `Remove(node)` take the same short time however long the column is.",
            ],
            [
                new("10\n", "7\n0 1 8 2 7"),
                new("1000\n", "667\n0 1 494 133 181", Hidden: true),
                new("400000\n", "266667\n0 327605 262084 131042 65521", Hidden: true),
            ]),
    ];
}
