using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> Algorithms1 =>
    [
        Task("algorithms", "counting-steps", "Count the comparisons", Difficulty.Beginner,
            """
            A guild of `n` heroes can greet each other in pairs. Work out two costs without simulating them.

            Input: a number `q`, then `q` lines with one `n` each (`n` can be a billion).

            For each `n`, print three numbers: `n` (the steps of one pass over the list), `n * (n - 1) // 2` (the
            comparisons needed to compare every pair), and how many times `n` can be halved with `//` until it is 1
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
            q = int(input())
            for _ in range(q):
                n = int(input())
                pairs = n * n  # this counts every pair twice, and each hero with themselves

                halvings = 0
                while n > 1:
                    n //= 2
                    halvings += 1

                print(n, pairs, halvings)
            """,
            """
            q = int(input())
            for _ in range(q):
                n = int(input())
                pairs = n * (n - 1) // 2

                halvings = 0
                rest = n
                while rest > 1:
                    rest //= 2
                    halvings += 1

                print(n, pairs, halvings)
            """,
            [
                "Looping over every pair is far too slow for a billion. There is a formula for the number of pairs.",
                "Halving is quick: even a billion reaches 1 after about 30 halvings, so a `while` loop is fine.",
            ],
            [
                Show("3\n4\n10\n1\n", "4 6 2\n10 45 3\n1 0 0"),
                Hide("4\n1024\n1000000\n999999999\n2\n", "1024 523776 10\n1000000 499999500000 19\n999999999 499999998500000001 29\n2 1 1"),
            ]) with
            {
                Pieces = new(
                    """
                    q = int(input())
                    for _ in range(q):
                        n = int(input())
                        pairs = «n * (n - 1)» // 2

                        halvings = 0
                        rest = n
                        while rest «> 1»:
                            rest «//= 2»
                            halvings «+= 1»

                        print(n, pairs, halvings)
                    """,
                    "n * n", "-= 1"),
            },

        Task("algorithms", "arrays-and-lists", "Totals in a flash", Difficulty.Beginner,
            """
            The treasurer keeps `n` daily takings and gets asked for the total between two days, again and again.

            Input: one line `n q`. The takings and the questions are built by the code you are given. Each question
            `(left, right)` asks for `sum(values[left:right])`. Print the sum of all the answers.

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
            n, q = map(int, input().split())
            values = [(i * 37) % 101 for i in range(n)]
            questions = [((i * 7) % (n // 2), n // 2 + (i * 13) % (n // 2)) for i in range(q)]

            # Too slow for big inputs, and it is not finished: it only answers the first question
            left, right = questions[0]
            print(sum(values[left:right]))
            """,
            """
            n, q = map(int, input().split())
            values = [(i * 37) % 101 for i in range(n)]
            questions = [((i * 7) % (n // 2), n // 2 + (i * 13) % (n // 2)) for i in range(q)]

            total = [0]
            for v in values:
                total.append(total[-1] + v)

            print(sum(total[right] - total[left] for left, right in questions))
            """,
            [
                "Build a list `total` where `total[i]` is the sum of the first `i` values. Start it with `[0]`.",
                "The sum of `values[left:right]` is `total[right] - total[left]`.",
            ],
            [
                Show("10 3\n", "591"),
                Hide("1000 500\n", "12499967"),
                Hide("200000 100000\n", "499999999818"),
            ]) with
            {
                Pieces = new(
                    """
                    n, q = map(int, input().split())
                    values = [(i * 37) % 101 for i in range(n)]
                    questions = [((i * 7) % (n // 2), n // 2 + (i * 13) % (n // 2)) for i in range(q)]

                    total = «[0]»
                    for v in values:
                        total.append(«total[-1] + v»)

                    print(sum(«total[right] - total[left]» for left, right in questions))
                    """,
                    "[]", "total[left] - total[right]"),
            },

        Task("algorithms", "searching", "Find it by halving", Difficulty.Beginner,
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
            n, q = map(int, input().split())
            values = [i * 3 for i in range(n)]
            wanted = [(i * 7919) % (n * 3) for i in range(q)]

            found = 0
            positions = 0
            low, high = 0, len(values) - 1
            for x in wanted:
                # Only looks at the middle once
                mid = (low + high) // 2
                if values[mid] == x:
                    found += 1
                    positions += mid

            print(found, positions)
            """,
            """
            n, q = map(int, input().split())
            values = [i * 3 for i in range(n)]
            wanted = [(i * 7919) % (n * 3) for i in range(q)]

            found = 0
            positions = 0
            for x in wanted:
                low, high = 0, len(values) - 1
                while low <= high:
                    mid = (low + high) // 2
                    if values[mid] == x:
                        found += 1
                        positions += mid
                        break
                    if values[mid] < x:
                        low = mid + 1
                    else:
                        high = mid - 1

            print(found, positions)
            """,
            [
                "Keep `low` and `high` around the part that can still hold the number, and look at the middle.",
                "Python's `bisect.bisect_left(values, x)` gives the first position where `x` could be. Check what is there.",
            ],
            [
                Show("5 8\n", "3 7"),
                Hide("1000 400\n", "134 66209"),
                Hide("300000 100000\n", "33334 4999338009"),
            ]) with
            {
                Pieces = new(
                    """
                    n, q = map(int, input().split())
                    values = [i * 3 for i in range(n)]
                    wanted = [(i * 7919) % (n * 3) for i in range(q)]

                    found = 0
                    positions = 0
                    for x in wanted:
                        low, high = 0, «len(values) - 1»
                        while «low <= high»:
                            mid = (low + high) // 2
                            if values[mid] == x:
                                found += 1
                                positions += mid
                                break
                            if values[mid] < x:
                                low = «mid + 1»
                            else:
                                high = «mid - 1»

                    print(found, positions)
                    """,
                    "len(values)", "low < high"),
            },

        Task("algorithms", "sorting", "How unsorted is it?", Difficulty.Intermediate,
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
            n = int(input())
            values = [(i * 7919 + 13) % 10007 for i in range(n)]

            # Only counts neighbours that are out of order
            count = 0
            for i in range(len(values) - 1):
                if values[i] > values[i + 1]:
                    count += 1

            print(count)
            """,
            """
            def sort_and_count(items):
                if len(items) < 2:
                    return items, 0
                middle = len(items) // 2
                left, a = sort_and_count(items[:middle])
                right, b = sort_and_count(items[middle:])
                merged = []
                count = a + b
                i = j = 0
                while i < len(left) and j < len(right):
                    if left[i] <= right[j]:
                        merged.append(left[i])
                        i += 1
                    else:
                        merged.append(right[j])
                        j += 1
                        count += len(left) - i
                merged += left[i:]
                merged += right[j:]
                return merged, count


            n = int(input())
            values = [(i * 7919 + 13) % 10007 for i in range(n)]
            print(sort_and_count(values)[1])
            """,
            [
                "Write a function that returns both the sorted list and the number of out-of-order pairs inside it.",
                "While merging, when you take from the right half, add `len(left) - i` to the count.",
            ],
            [
                Show("6\n", "6"),
                Hide("1000\n", "250046"),
                Hide("150000\n", "5624557051"),
            ]),
    ];
}
