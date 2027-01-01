using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.World;

public static partial class WorldTasks
{
    private static IReadOnlyList<Challenge> Algorithms() =>
    [
        Quest("left-or-right", "Left or right", CodeLanguage.Python, "algorithms", Difficulty.Intermediate,
            """
            Mid the mole has a sorted tunnel with up to a billion numbers and refuses to walk it. "Find the place in
            thirty looks, not a billion."

            The tunnel has `n` positions, `0` to `n - 1`, and the number at position `i` is `i * i // 7`. Don't build
            the list: work out a number only when you look at it.

            Input: one line `n q`, then `q` lines with one limit `x` each.

            For each `x`, find the first position whose number is at least `x` (if there is none, the position is `n`).
            Count your looks, and search exactly like this so the count matches:

            - Start with `low = 0` and `high = n`.
            - While `low < high`: look at `mid = (low + high) // 2`. That is one look.
            - If the number there is smaller than `x`, set `low = mid + 1`, otherwise set `high = mid`.

            The position is then `low`. Print one line per limit: the position and the number of looks. The count starts
            at 0 for every limit.

            ```text
            10 2
            5
            100
            ```

            ```text
            6 4
            10 3
            ```
            """,
            """
            n, q = map(int, input().split())

            for _ in range(q):
                x = int(input())
                # Find the first position with i * i // 7 >= x, and count the looks
                position = 0
                looks = 0
                print(position, looks)
            """,
            """
            n, q = map(int, input().split())

            for _ in range(q):
                x = int(input())
                low, high, looks = 0, n, 0
                while low < high:
                    mid = (low + high) // 2
                    looks += 1
                    if mid * mid // 7 < x:
                        low = mid + 1
                    else:
                        high = mid
                print(low, looks)
            """,
            [
                "After one look in the middle, which half can you throw away?",
                "Keep `low` and `high` in a `while` loop, add 1 to a counter each round, and move only one of the two ends.",
            ],
            [
                new("10 2\n5\n100\n", "6 4\n10 3"),
                new("1 2\n0\n1\n", "0 1\n1 1"),
                new("0 1\n5\n", "0 0", Hidden: true),
                new("20 3\n0\n1\n7\n", "0 5\n3 5\n7 5", Hidden: true),
                new("1000000000 4\n123456789012\n0\n142857142571428571\n999999999999999999\n", "929623 30\n0 30\n999999999 30\n1000000000 29", Hidden: true),
            ]),

        Quest("both-ends", "Both ends", CodeLanguage.Python, "algorithms", Difficulty.Intermediate,
            """
            Mid wants two stones from a sorted row whose weights add up as close to a target as possible. Trying every
            pair would take until the next release.

            Input: the first line is the target. The second line describes the weights, either `list 1 4 6` (the weights
            themselves) or `gen n m` (the numbers `i * 7919 % m` for `i` from 0 to `n - 1`, sorted; the given code builds them). The list is always sorted and holds at
            least 2 numbers.

            Pick two different positions. Print the two weights, smallest first, whose sum is closest to the target. If
            two sums are equally close, take the smaller sum. If several pairs have that sum, take the one with the
            smallest first weight.

            ```text
            10
            list 1 3 4 8 11
            ```

            ```text
            1 8
            ```

            Here `1 + 8 = 9` and `3 + 8 = 11` are both 1 away from 10, so the smaller sum wins.
            """,
            """
            target = int(input())
            kind, *rest = input().split()
            if kind == "list":
                weights = [int(w) for w in rest]
            else:
                n, m = map(int, rest)
                weights = sorted(i * 7919 % m for i in range(n))

            # Put one finger at each end and move them towards each other
            print(weights[0], weights[-1])
            """,
            """
            target = int(input())
            kind, *rest = input().split()
            if kind == "list":
                weights = [int(w) for w in rest]
            else:
                n, m = map(int, rest)
                weights = sorted(i * 7919 % m for i in range(n))

            left, right = 0, len(weights) - 1
            best = None
            while left < right:
                a, b = weights[left], weights[right]
                found = (abs(a + b - target), a + b, a, b)
                if best is None or found < best:
                    best = found
                if a + b < target:
                    left += 1
                else:
                    right -= 1

            print(best[2], best[3])
            """,
            [
                "Start with the smallest and the largest weight. If their sum is too small, which finger can make it bigger?",
                "While `left < right`: remember the best pair so far, then move `left` up if the sum is below the target, else move `right` down.",
            ],
            [
                new("10\nlist 1 3 4 8 11\n", "1 8"),
                new("100\nlist 2 5\n", "2 5"),
                new("10\nlist 1 2 5 5 8 9\n", "1 9", Hidden: true),
                new("-4\nlist -9 -3 -2 0 7 7\n", "-3 -2", Hidden: true),
                new("500000\ngen 200000 1000003\n", "0 500001", Hidden: true),
            ]),

        Quest("write-it-down", "Write it down", CodeLanguage.Python, "algorithms", Difficulty.Intermediate,
            """
            The rabbits keep asking in how many ways they can hop down a tunnel, and they work it out from scratch every
            time. Mid hands them a notebook.

            A tunnel is `n` steps long, and a rabbit can make hops of the given lengths. The rabbits use this function:

            - `ask(0)` is 1.
            - `ask(n)` is the sum of `ask(n - hop)` for every hop length with `hop <= n`. If no hop fits, it is 0.

            Input: the first line is `n` (0 to 500), the second holds the different hop lengths, each at least 1.

            Print two lines. First `ask(n)`. Then how many calls the notebook saves: the number of calls of `ask`
            without a notebook, minus the number with one. The first call `ask(n)` counts too. With a notebook, a call
            for an `n` that is already written down still counts, but it makes no further calls.

            ```text
            4
            1 2
            ```

            ```text
            5
            4
            ```

            Without a notebook `ask(4)` leads to 12 calls in total, with one it takes 8.
            """,
            """
            n = int(input())
            hops = [int(h) for h in input().split()]

            # Work out ask(n), and count the calls with and without a notebook.
            # Without a notebook the calls are far too many to actually make.
            ways = 0
            saved = 0

            print(ways)
            print(saved)
            """,
            """
            from functools import cache

            n = int(input())
            hops = [int(h) for h in input().split()]
            calls = 1


            @cache
            def ask(n):
                # The answer, and the number of calls it costs without a notebook.
                global calls
                if n == 0:
                    return 1, 1
                ways, plain = 0, 1
                for hop in hops:
                    if hop <= n:
                        calls += 1
                        more_ways, more_plain = ask(n - hop)
                        ways += more_ways
                        plain += more_plain
                return ways, plain


            ways, plain = ask(n)
            print(ways)
            print(plain - calls)
            """,
            [
                "How many calls does `ask(n)` cost without a notebook, if you already know the cost of each smaller call it makes?",
                "Cache a function that returns two things: the answer, and 1 plus the costs of its calls. Count the real calls in a separate variable, once for each call made.",
            ],
            [
                new("4\n1 2\n", "5\n4"),
                new("0\n3\n", "1\n0"),
                new("7\n2 4\n", "0\n1", Hidden: true),
                new("30\n1 2 3\n", "53798080\n117897752", Hidden: true),
                new("400\n1 2\n", "284812298108489611757988937681460995615380088782304890986477195645969271404032323901\n745648276861993189984204820755333242001144560869101973859680384188513887852280666676", Hidden: true),
            ]),

        Secret("The longest stretch", CodeLanguage.Python, "algorithms",
            """
            Mid lays tools in a row and wants the longest unbroken stretch with no tool twice. Being practical, Mid
            forgives up to `k` spare copies.

            A stretch has `length - number of different tools` spare copies. So `saw axe saw saw` has 2.

            Input: the first line is `k`. The second line describes the row, either `list saw axe saw` (the tools
            themselves, possibly none) or `gen n m` (tool `i` is the number `(i * i * 7 + i) % m` for `i` from 0 to `n - 1`; the
            given code builds the row).

            Print the length of the longest stretch with at most `k` spare copies, and the position where it starts
            (the first tool is position 0). If several stretches are that long, print the one that starts first. For an
            empty row print `0 0`.

            ```text
            1
            list saw axe saw pick axe pick
            ```

            ```text
            4 0
            ```

            `saw axe saw pick` has one spare `saw`. No stretch of 5 has only one spare copy.
            """,
            """
            k = int(input())
            kind, *rest = input().split()
            if kind == "list":
                tools = rest
            else:
                n, m = map(int, rest)
                tools = [(i * i * 7 + i) % m for i in range(n)]

            # Find the longest stretch with at most k spare copies, without starting over
            best_length = 0
            best_start = 0

            print(best_length, best_start)
            """,
            """
            k = int(input())
            kind, *rest = input().split()
            if kind == "list":
                tools = rest
            else:
                n, m = map(int, rest)
                tools = [(i * i * 7 + i) % m for i in range(n)]

            count = {}
            start = spare = best_length = best_start = 0
            for end, tool in enumerate(tools):
                if count.get(tool, 0) > 0:
                    spare += 1
                count[tool] = count.get(tool, 0) + 1

                while spare > k:
                    left = tools[start]
                    count[left] -= 1
                    if count[left] > 0:
                        spare -= 1
                    start += 1

                if end - start + 1 > best_length:
                    best_length, best_start = end - start + 1, start

            print(best_length, best_start)
            """,
            [
                "When the stretch has too many spare copies, do you need to start again, or only to drop tools from its left end?",
                "Keep a count of each tool inside the window and the number of spare copies. Adding a tool that is already there adds one spare.",
                "Dropping the leftmost tool removes a spare only if another copy of it is still in the window. Shrink while there are more than `k`.",
            ],
            [
                new("1\nlist saw axe saw pick axe pick\n", "4 0"),
                new("0\nlist saw axe pick saw rope axe\n", "4 1"),
                new("2\nlist\n", "0 0", Hidden: true),
                new("3\nlist axe axe axe axe axe axe\n", "4 0", Hidden: true),
                new("25\ngen 300000 100003\n", "50027 7118", Hidden: true),
            ]),
    ];
}
