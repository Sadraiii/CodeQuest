using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Challenges;

public static partial class ChallengeCatalog
{
    private static IReadOnlyList<Challenge> AlgorithmsCSharp1() =>
    [
        new(
            "algorithms-counting-steps-csharp", "Count the comparisons (C#)", CodeLanguage.CSharp, "algorithms", Difficulty.Beginner, 25,
            """
            A guild of `n` heroes can greet each other in pairs. Work out two costs without simulating them.

            Input: a number `q`, then `q` lines with one `n` each (`n` can be a billion).

            For each `n`, print three numbers: `n` (the steps of one pass over the list), `n * (n - 1) / 2` (the
            comparisons needed to compare every pair), and how many times `n` can be halved with `/` until it is 1
            (the steps of a binary search).

            ```text
            3
            4
            10
            1
            ```

            ```text
            4 6 2
            10 45 3
            1 0 0
            ```
            """,
            """
            var q = int.Parse(Console.ReadLine()!);
            for (var i = 0; i < q; i++)
            {
                var n = long.Parse(Console.ReadLine()!);
                var pairs = n * n; // this counts every pair twice, and each hero with themselves

                var halvings = 0;
                while (n > 1)
                {
                    n /= 2;
                    halvings++;
                }

                Console.WriteLine($"{n} {pairs} {halvings}");
            }
            """,
            """
            var q = int.Parse(Console.ReadLine()!);
            for (var i = 0; i < q; i++)
            {
                var n = long.Parse(Console.ReadLine()!);
                var pairs = n * (n - 1) / 2;

                var halvings = 0;
                for (var rest = n; rest > 1; rest /= 2)
                {
                    halvings++;
                }

                Console.WriteLine($"{n} {pairs} {halvings}");
            }
            """,
            [
                "Looping over every pair is far too slow for a billion. There is a formula for the number of pairs.",
                "Halving is quick: even a billion reaches 1 after about 30 halvings, so a `while` loop is fine.",
            ],
            [
                new("3\n4\n10\n1\n", "4 6 2\n10 45 3\n1 0 0"),
                new("4\n1024\n1000000\n999999999\n2\n", "1024 523776 10\n1000000 499999500000 19\n999999999 499999998500000001 29\n2 1 1", Hidden: true),
            ]),

        new(
            "algorithms-arrays-and-lists-csharp", "Totals in a flash (C#)", CodeLanguage.CSharp, "algorithms", Difficulty.Beginner, 25,
            """
            The treasurer keeps `n` daily takings and gets asked for the total between two days, again and again.

            Input: one line `n q`. The takings and the questions are built by the code you are given. Each question
            `(left, right)` asks for the sum of `values[left..right]`. Print the sum of all the answers.

            Adding up a slice for every question is too slow for the large tests. Add up once, then answer each
            question with one subtraction.

            ```text
            10 3
            ```

            ```text
            591
            ```
            """,
            """
            var parts = Console.ReadLine()!.Split(' ');
            int n = int.Parse(parts[0]), q = int.Parse(parts[1]);
            var values = Enumerable.Range(0, n).Select(i => (long)i * 37 % 101).ToArray();
            var questions = Enumerable.Range(0, q).Select(i => (Left: (int)((long)i * 7 % (n / 2)), Right: n / 2 + (int)((long)i * 13 % (n / 2)))).ToArray();

            // It only answers the first question
            var (left, right) = questions[0];
            Console.WriteLine(values[left..right].Sum());
            """,
            """
            var parts = Console.ReadLine()!.Split(' ');
            int n = int.Parse(parts[0]), q = int.Parse(parts[1]);
            var values = Enumerable.Range(0, n).Select(i => (long)i * 37 % 101).ToArray();
            var questions = Enumerable.Range(0, q).Select(i => (Left: (int)((long)i * 7 % (n / 2)), Right: n / 2 + (int)((long)i * 13 % (n / 2)))).ToArray();

            var total = new long[n + 1];
            for (var i = 0; i < n; i++)
            {
                total[i + 1] = total[i] + values[i];
            }

            long answer = 0;
            foreach (var (left, right) in questions)
            {
                answer += total[right] - total[left];
            }

            Console.WriteLine(answer);
            """,
            [
                "Build an array `total` where `total[i]` is the sum of the first `i` values. It has one more place than `values`.",
                "The sum of `values[left..right]` is `total[right] - total[left]`.",
            ],
            [
                new("10 3\n", "591"),
                new("1000 500\n", "12499967", Hidden: true),
                new("200000 100000\n", "499999999818", Hidden: true),
            ]),

        new(
            "algorithms-searching-csharp", "Find it by halving (C#)", CodeLanguage.CSharp, "algorithms", Difficulty.Beginner, 25,
            """
            The archive holds `n` scrolls, numbered `0, 3, 6, 9, …` in order. Answer `q` requests for a number.

            Input: one line `n q`. The code you are given builds the sorted list and the requests.

            Print two numbers: how many requests were found, and the sum of the positions where they were found.
            Use binary search. Looking through the list from the start is too slow for the large tests.

            ```text
            5 8
            ```

            ```text
            3 7
            ```
            """,
            """
            var parts = Console.ReadLine()!.Split(' ');
            int n = int.Parse(parts[0]), q = int.Parse(parts[1]);
            var values = Enumerable.Range(0, n).Select(i => i * 3).ToArray();
            var wanted = Enumerable.Range(0, q).Select(i => (int)((long)i * 7919 % ((long)n * 3))).ToArray();

            long found = 0, positions = 0;
            foreach (var x in wanted)
            {
                // Only looks at the middle once
                var mid = (values.Length - 1) / 2;
                if (values[mid] == x)
                {
                    found++;
                    positions += mid;
                }
            }

            Console.WriteLine($"{found} {positions}");
            """,
            """
            var parts = Console.ReadLine()!.Split(' ');
            int n = int.Parse(parts[0]), q = int.Parse(parts[1]);
            var values = Enumerable.Range(0, n).Select(i => i * 3).ToArray();
            var wanted = Enumerable.Range(0, q).Select(i => (int)((long)i * 7919 % ((long)n * 3))).ToArray();

            long found = 0, positions = 0;
            foreach (var x in wanted)
            {
                var index = Array.BinarySearch(values, x);
                if (index >= 0)
                {
                    found++;
                    positions += index;
                }
            }

            Console.WriteLine($"{found} {positions}");
            """,
            [
                "Keep `low` and `high` around the part that can still hold the number, and look at the middle.",
                "`Array.BinarySearch(values, x)` gives the position of `x`, or a negative number when it is missing.",
            ],
            [
                new("5 8\n", "3 7"),
                new("1000 400\n", "134 66209", Hidden: true),
                new("300000 1000000\n", "333334 49999188009", Hidden: true),
            ]),

        new(
            "algorithms-sorting-csharp", "How unsorted is it? (C#)", CodeLanguage.CSharp, "algorithms", Difficulty.Intermediate, 35,
            """
            A pair is **out of order** when a bigger number stands before a smaller one. Count those pairs.

            Input: one line `n`. The code you are given builds `n` numbers.

            Print the number of out-of-order pairs. Comparing every pair is too slow. Merge sort can count them while it
            sorts: when the next number comes from the right half, it jumps ahead of everything left in the left half.

            ```text
            6
            ```

            ```text
            6
            ```
            """,
            """
            var n = int.Parse(Console.ReadLine()!);
            var values = Enumerable.Range(0, n).Select(i => (int)(((long)i * 7919 + 13) % 10007)).ToArray();

            // Only counts neighbours that are out of order
            long count = 0;
            for (var i = 0; i < values.Length - 1; i++)
            {
                if (values[i] > values[i + 1])
                {
                    count++;
                }
            }

            Console.WriteLine(count);
            """,
            """
            var n = int.Parse(Console.ReadLine()!);
            var values = Enumerable.Range(0, n).Select(i => (int)(((long)i * 7919 + 13) % 10007)).ToArray();
            var buffer = new int[n];
            Console.WriteLine(Sort(0, n));

            // Sorts values[from..to] and returns how many pairs in it were out of order
            long Sort(int from, int to)
            {
                if (to - from < 2)
                {
                    return 0;
                }

                var middle = (from + to) / 2;
                var count = Sort(from, middle) + Sort(middle, to);
                int i = from, j = middle;
                for (var k = from; k < to; k++)
                {
                    if (j >= to || (i < middle && values[i] <= values[j]))
                    {
                        buffer[k] = values[i++];
                    }
                    else
                    {
                        count += middle - i;
                        buffer[k] = values[j++];
                    }
                }

                Array.Copy(buffer, from, values, from, to - from);
                return count;
            }
            """,
            [
                "Write a method that sorts one part of the array and returns the number of out-of-order pairs inside it.",
                "While merging, when you take from the right half, add the number of items still waiting in the left half.",
            ],
            [
                new("6\n", "6"),
                new("1000\n", "250046", Hidden: true),
                new("150000\n", "5624557051", Hidden: true),
            ]),
    ];
}
