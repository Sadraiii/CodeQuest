using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Challenges;

public static partial class ChallengeCatalog
{
    private static IReadOnlyList<Challenge> AlgorithmsCSharp3() =>
    [
        new(
            "algorithms-recursion-csharp", "The tower's k-th move (C#)", CodeLanguage.CSharp, "algorithms", Difficulty.Intermediate, 35,
            """
            The Towers of Hanoi: move `n` discs from peg `A` to peg `C`, one at a time, never a bigger disc on a smaller
            one. The shortest way takes `(1L << n) - 1` moves.

            Input: a number `q`, then `q` lines `n k`. For each, print move number `k` (counting from 1) as `from to`.

            `n` can be 60, so making all the moves would take for ever. Use the shape of the recursion: the middle move
            moves the biggest disc, and each side of it is a smaller tower.

            ```text
            3
            2 1
            2 2
            2 3
            ```

            ```text
            A B
            A C
            B C
            ```
            """,
            """
            var q = int.Parse(Console.ReadLine()!);
            for (var i = 0; i < q; i++)
            {
                var parts = Console.ReadLine()!.Split(' ');
                Console.WriteLine(Move(int.Parse(parts[0]), long.Parse(parts[1]), "A", "B", "C"));
            }

            // Gives the middle move for every k
            string Move(int n, long k, string start, string spare, string target) => $"{start} {target}";
            """,
            """
            var q = int.Parse(Console.ReadLine()!);
            for (var i = 0; i < q; i++)
            {
                var parts = Console.ReadLine()!.Split(' ');
                Console.WriteLine(Move(int.Parse(parts[0]), long.Parse(parts[1]), "A", "B", "C"));
            }

            string Move(int n, long k, string start, string spare, string target)
            {
                var middle = 1L << (n - 1);
                if (k == middle)
                {
                    return $"{start} {target}";
                }

                return k < middle
                    ? Move(n - 1, k, start, target, spare)
                    : Move(n - 1, k - middle, spare, start, target);
            }
            """,
            [
                "The middle move is number `1L << (n - 1)` and goes from the start peg to the target peg.",
                "Before the middle, you move `n - 1` discs from start to spare. After it, from spare to target, and `k` shrinks by the middle number.",
            ],
            [
                new("3\n2 1\n2 2\n2 3\n", "A B\nA C\nB C"),
                new("7\n1 1\n3 7\n4 5\n10 700\n40 123456789012\n60 1\n60 999999999999999999\n", "A C\nA C\nC A\nA B\nB C\nA B\nB C", Hidden: true),
            ]),

        new(
            "algorithms-trees-csharp", "Grow a search tree (C#)", CodeLanguage.CSharp, "algorithms", Difficulty.Intermediate, 35,
            """
            Plant numbers in a binary search tree, one at a time: smaller goes left, bigger goes right, and a number that
            is already there is skipped.

            Input: one line `n`. The code you are given builds the `n` numbers.

            Print three things on one line: how many different numbers are in the tree, the height (the number of nodes on
            the longest path down from the root) and the number of leaves.

            ```text
            5
            ```

            ```text
            5 4 2
            ```
            """,
            """
            var n = int.Parse(Console.ReadLine()!);
            var numbers = Enumerable.Range(0, n).Select(i => (int)(((long)i * 48271 + 11) % 65521)).ToArray();

            // A set counts the numbers, but there is no tree yet
            Console.WriteLine($"{numbers.Distinct().Count()} 0 0");
            """,
            """
            var n = int.Parse(Console.ReadLine()!);
            var numbers = Enumerable.Range(0, n).Select(i => (int)(((long)i * 48271 + 11) % 65521)).ToArray();

            var root = numbers[0];
            var left = new Dictionary<int, int>();
            var right = new Dictionary<int, int>();
            var depth = new Dictionary<int, int> { [root] = 1 };
            foreach (var x in numbers.Skip(1))
            {
                var node = root;
                while (node != x)
                {
                    var side = x < node ? left : right;
                    if (!side.TryGetValue(node, out var child))
                    {
                        child = x;
                        side[node] = x;
                        depth[x] = depth[node] + 1;
                    }

                    node = child;
                }
            }

            var leaves = depth.Keys.Count(node => !left.ContainsKey(node) && !right.ContainsKey(node));
            Console.WriteLine($"{depth.Count} {depth.Values.Max()} {leaves}");
            """,
            [
                "Store the children in two dictionaries, `left` and `right`, or make a small `Node` class.",
                "Note each node's depth when you add it. The biggest depth is the height, and a leaf has no children.",
            ],
            [
                new("5\n", "5 4 2"),
                new("1000\n", "1000 32 452", Hidden: true),
                new("60000\n", "60000 162 453", Hidden: true),
            ]),

        new(
            "algorithms-heaps-csharp", "Forge the chain (C#)", CodeLanguage.CSharp, "algorithms", Difficulty.Intermediate, 35,
            """
            The smith welds `n` chain pieces into one. Welding two pieces costs the sum of their lengths, and gives one
            piece of that length.

            Input: one line `n`. The code you are given builds the lengths.

            Print the lowest total cost. Always weld the two shortest pieces first. A heap gives you the shortest one quickly.

            ```text
            5
            ```

            ```text
            7068
            ```
            """,
            """
            var n = int.Parse(Console.ReadLine()!);
            var lengths = Enumerable.Range(0, n).Select(i => (long)i * 7919 % 1000 + 1).ToArray();

            // Welds in the order the pieces lie, which costs too much
            long cost = 0, chain = lengths[0];
            foreach (var length in lengths.Skip(1))
            {
                chain += length;
                cost += chain;
            }

            Console.WriteLine(cost);
            """,
            """
            var n = int.Parse(Console.ReadLine()!);
            var lengths = Enumerable.Range(0, n).Select(i => (long)i * 7919 % 1000 + 1);

            var heap = new PriorityQueue<long, long>(lengths.Select(length => (length, length)));
            long cost = 0;
            while (heap.Count > 1)
            {
                var joined = heap.Dequeue() + heap.Dequeue();
                cost += joined;
                heap.Enqueue(joined, joined);
            }

            Console.WriteLine(cost);
            """,
            [
                "`PriorityQueue<long, long>` is a heap: `Enqueue(item, priority)` and `Dequeue()` takes the smallest priority.",
                "Take two out, add their sum to the cost, and put the sum back.",
            ],
            [
                new("5\n", "7068"),
                new("1000\n", "4862448", Hidden: true),
                new("100000\n", "818668155", Hidden: true),
            ]),

        new(
            "algorithms-graph-search-csharp", "Out of the labyrinth (C#)", CodeLanguage.CSharp, "algorithms", Difficulty.Advanced, 45,
            """
            You stand in the top left square of a grid and the exit is the bottom right one. You can step up, down, left or
            right, but not into a wall.

            Input: one line `rows cols a b m`. Square `(r, c)` is a wall when `(r * a + c * b) % m == 0`, except the start
            and the exit.

            Print the fewest steps to the exit, or `no way`. Breadth-first search finds it.

            ```text
            4 5 1 2 5
            ```

            ```text
            7
            ```
            """,
            """
            var p = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
            int rows = p[0], cols = p[1], a = p[2], b = p[3], m = p[4];

            bool IsWall(int r, int c) =>
                !(r == 0 && c == 0) && !(r == rows - 1 && c == cols - 1) && (r * a + c * b) % m == 0;

            // This is the distance with no walls at all
            Console.WriteLine(rows - 1 + cols - 1);
            """,
            """
            var p = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
            int rows = p[0], cols = p[1], a = p[2], b = p[3], m = p[4];

            bool IsWall(int r, int c) =>
                !(r == 0 && c == 0) && !(r == rows - 1 && c == cols - 1) && (r * a + c * b) % m == 0;

            var steps = new Dictionary<(int, int), int> { [(0, 0)] = 0 };
            var queue = new Queue<(int Row, int Col)>();
            queue.Enqueue((0, 0));
            while (queue.Count > 0)
            {
                var (r, c) = queue.Dequeue();
                foreach (var (nr, nc) in new[] { (r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1) })
                {
                    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !steps.ContainsKey((nr, nc)) && !IsWall(nr, nc))
                    {
                        steps[(nr, nc)] = steps[(r, c)] + 1;
                        queue.Enqueue((nr, nc));
                    }
                }
            }

            Console.WriteLine(steps.TryGetValue((rows - 1, cols - 1), out var found) ? found.ToString() : "no way");
            """,
            [
                "Use a `Queue<(int, int)>` and remember the distance to every square you have seen.",
                "Take from the front, look at the four neighbours, and add the new ones at the back.",
            ],
            [
                new("4 5 1 2 5\n", "7"),
                new("20 20 1 1 7\n", "no way", Hidden: true),
                new("60 60 3 5 11\n", "118", Hidden: true),
                new("250 250 7 3 13\n", "498", Hidden: true),
                new("10 10 1 1 3\n", "no way", Hidden: true),
            ]),

        new(
            "algorithms-shortest-paths-csharp", "The cheapest road (C#)", CodeLanguage.CSharp, "algorithms", Difficulty.Advanced, 45,
            """
            `n` villages are numbered from 0. One-way roads join them, each with a toll. The code you are given builds the
            roads.

            Input: one line `n`. Print the lowest total toll from village 0 to village `n - 1`.

            A road with few steps is not always cheap. Dijkstra's algorithm, with a heap, finds the lowest toll.

            ```text
            10
            ```

            ```text
            40
            ```
            """,
            """
            var n = int.Parse(Console.ReadLine()!);
            var roads = Enumerable.Range(0, n).Select(_ => new List<(int To, int Toll)>()).ToArray();
            for (var i = 0; i < n - 1; i++)
            {
                roads[i].Add((i + 1, i * 37 % 19 + 5));
                foreach (var (step, factor) in new[] { (7, 53), (31, 71) })
                {
                    if (i + step < n)
                    {
                        roads[i].Add((i + step, i * factor % 97 + step));
                    }
                }
            }

            // Follows the next village every time
            Console.WriteLine(Enumerable.Range(0, n - 1).Sum(i => (long)roads[i][0].Toll));
            """,
            """
            var n = int.Parse(Console.ReadLine()!);
            var roads = Enumerable.Range(0, n).Select(_ => new List<(int To, int Toll)>()).ToArray();
            for (var i = 0; i < n - 1; i++)
            {
                roads[i].Add((i + 1, i * 37 % 19 + 5));
                foreach (var (step, factor) in new[] { (7, 53), (31, 71) })
                {
                    if (i + step < n)
                    {
                        roads[i].Add((i + step, i * factor % 97 + step));
                    }
                }
            }

            var best = new long[n];
            Array.Fill(best, long.MaxValue);
            best[0] = 0;
            var heap = new PriorityQueue<int, long>();
            heap.Enqueue(0, 0);
            while (heap.TryDequeue(out var village, out var toll))
            {
                if (toll > best[village])
                {
                    continue;
                }

                foreach (var (there, cost) in roads[village])
                {
                    if (toll + cost < best[there])
                    {
                        best[there] = toll + cost;
                        heap.Enqueue(there, toll + cost);
                    }
                }
            }

            Console.WriteLine(best[n - 1]);
            """,
            [
                "Keep the best known toll for each village, and a `PriorityQueue<int, long>` of villages by toll.",
                "Take the cheapest. If it is worse than the best you already have for that village, skip it.",
            ],
            [
                new("10\n", "40"),
                new("500\n", "978", Hidden: true),
                new("40000\n", "76473", Hidden: true),
            ]),

        new(
            "algorithms-greedy-and-dynamic-programming-csharp", "The fewest coins (C#)", CodeLanguage.CSharp, "algorithms", Difficulty.Advanced, 45,
            """
            Pay an amount with as few coins as possible. You have any number of each coin.

            Input: the first line holds the coin values, the second the amount.

            Print two lines: the fewest coins that pay it exactly (`none` if it can't be done), and how many coins the greedy
            way uses, always taking the biggest coin that fits (`none` if greedy gets stuck).

            ```text
            1 3 4
            6
            ```

            ```text
            2
            3
            ```
            """,
            """
            var coins = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
            var amount = int.Parse(Console.ReadLine()!);

            // Only the greedy way
            int used = 0, left = amount;
            foreach (var coin in coins.OrderDescending())
            {
                used += left / coin;
                left %= coin;
            }

            var answer = left == 0 ? used.ToString() : "none";
            Console.WriteLine(answer);
            Console.WriteLine(answer);
            """,
            """
            var coins = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
            var amount = int.Parse(Console.ReadLine()!);

            var impossible = amount + 1;
            var best = new int[amount + 1];
            Array.Fill(best, impossible);
            best[0] = 0;
            for (var a = 1; a <= amount; a++)
            {
                foreach (var coin in coins)
                {
                    if (coin <= a && best[a - coin] + 1 < best[a])
                    {
                        best[a] = best[a - coin] + 1;
                    }
                }
            }

            int used = 0, left = amount;
            foreach (var coin in coins.OrderDescending())
            {
                used += left / coin;
                left %= coin;
            }

            Console.WriteLine(best[amount] < impossible ? best[amount].ToString() : "none");
            Console.WriteLine(left == 0 ? used.ToString() : "none");
            """,
            [
                "Build an array `best` where `best[a]` is the fewest coins that pay `a`, starting with `best[0] = 0`.",
                "For each amount, try every coin that fits: `best[a - coin] + 1`.",
            ],
            [
                new("1 3 4\n6\n", "2\n3"),
                new("1 5 10 25\n63\n", "6\n6", Hidden: true),
                new("5 7\n11\n", "none\nnone", Hidden: true),
                new("3 7\n14\n", "2\n2", Hidden: true),
                new("1 7 10\n14\n", "2\n5", Hidden: true),
                new("4 9 17 23\n200000\n", "8697\nnone", Hidden: true),
            ]),
    ];
}
