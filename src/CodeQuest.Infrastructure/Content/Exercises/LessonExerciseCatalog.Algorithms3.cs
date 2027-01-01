using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> Algorithms3 =>
    [
        Task("algorithms", "recursion", "The tower's k-th move", Difficulty.Intermediate,
            """
            The Towers of Hanoi: move `n` discs from peg `A` to peg `C`, one at a time, never a bigger disc on a smaller
            one. The shortest way takes `2 ** n - 1` moves.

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
            def move(n, k, start, spare, target):
                # Gives the middle move for every k
                return start, target


            for _ in range(int(input())):
                n, k = map(int, input().split())
                print(*move(n, k, "A", "B", "C"))
            """,
            """
            def move(n, k, start, spare, target):
                middle = 2 ** (n - 1)
                if k == middle:
                    return start, target
                if k < middle:
                    return move(n - 1, k, start, target, spare)
                return move(n - 1, k - middle, spare, start, target)


            for _ in range(int(input())):
                n, k = map(int, input().split())
                print(*move(n, k, "A", "B", "C"))
            """,
            [
                "The middle move is number `2 ** (n - 1)` and goes from the start peg to the target peg.",
                "Before the middle, you move `n - 1` discs from start to spare. After it, from spare to target, and `k` shrinks by the middle number.",
            ],
            [
                Show("3\n2 1\n2 2\n2 3\n", "A B\nA C\nB C"),
                Hide("7\n1 1\n3 7\n4 5\n10 700\n40 123456789012\n60 1\n60 999999999999999999\n", "A C\nA C\nC A\nA B\nB C\nA B\nB C"),
            ]),

        Task("algorithms", "trees", "Grow a search tree", Difficulty.Intermediate,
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
            n = int(input())
            numbers = [(i * 48271 + 11) % 65521 for i in range(n)]

            # A set counts the numbers, but there is no tree yet
            print(len(set(numbers)), 0, 0)
            """,
            """
            n = int(input())
            numbers = [(i * 48271 + 11) % 65521 for i in range(n)]

            root = numbers[0]
            left = {}
            right = {}
            depth = {root: 1}
            for x in numbers[1:]:
                node = root
                while node != x:
                    side = left if x < node else right
                    if node not in side:
                        side[node] = x
                        depth[x] = depth[node] + 1
                    node = side[node]

            leaves = sum(1 for node in depth if node not in left and node not in right)
            print(len(depth), max(depth.values()), leaves)
            """,
            [
                "Store the children in two dictionaries, `left` and `right`, or make a small `Node` class.",
                "Note each node's depth when you add it. The biggest depth is the height, and a leaf has no children.",
            ],
            [
                Show("5\n", "5 4 2"),
                Hide("1000\n", "1000 32 452"),
                Hide("60000\n", "60000 162 453"),
            ]),

        Task("algorithms", "heaps", "Forge the chain", Difficulty.Intermediate,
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
            n = int(input())
            lengths = [(i * 7919) % 1000 + 1 for i in range(n)]

            # Welds in the order the pieces lie, which costs too much
            cost = 0
            chain = lengths[0]
            for length in lengths[1:]:
                chain += length
                cost += chain

            print(cost)
            """,
            """
            import heapq

            n = int(input())
            lengths = [(i * 7919) % 1000 + 1 for i in range(n)]

            heapq.heapify(lengths)
            cost = 0
            while len(lengths) > 1:
                joined = heapq.heappop(lengths) + heapq.heappop(lengths)
                cost += joined
                heapq.heappush(lengths, joined)

            print(cost)
            """,
            [
                "`heapq.heapify(lengths)` turns the list into a heap, and `heapq.heappop` takes the smallest.",
                "Pop two, add their sum to the cost, and push the sum back.",
            ],
            [
                Show("5\n", "7068"),
                Hide("1000\n", "4862448"),
                Hide("100000\n", "818668155"),
            ]),

        Task("algorithms", "graph-search", "Out of the labyrinth", Difficulty.Advanced,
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
            rows, cols, a, b, m = map(int, input().split())


            def is_wall(r, c):
                if (r, c) in ((0, 0), (rows - 1, cols - 1)):
                    return False
                return (r * a + c * b) % m == 0


            # This is the distance with no walls at all
            print(rows - 1 + cols - 1)
            """,
            """
            from collections import deque

            rows, cols, a, b, m = map(int, input().split())


            def is_wall(r, c):
                if (r, c) in ((0, 0), (rows - 1, cols - 1)):
                    return False
                return (r * a + c * b) % m == 0


            steps = {(0, 0): 0}
            queue = deque([(0, 0)])
            while queue:
                r, c = queue.popleft()
                for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
                    if 0 <= nr < rows and 0 <= nc < cols and (nr, nc) not in steps and not is_wall(nr, nc):
                        steps[nr, nc] = steps[r, c] + 1
                        queue.append((nr, nc))

            print(steps.get((rows - 1, cols - 1), "no way"))
            """,
            [
                "Use a `deque` as the queue and remember the distance to every square you have seen.",
                "Take from the front, look at the four neighbours, and add the new ones at the back.",
            ],
            [
                Show("4 5 1 2 5\n", "7"),
                Hide("20 20 1 1 7\n", "no way"),
                Hide("60 60 3 5 11\n", "118"),
                Hide("250 250 7 3 13\n", "498"),
                Hide("10 10 1 1 3\n", "no way"),
            ]),

        Task("algorithms", "shortest-paths", "The cheapest road", Difficulty.Advanced,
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
            n = int(input())
            roads = [[] for _ in range(n)]
            for i in range(n - 1):
                roads[i].append((i + 1, i * 37 % 19 + 5))
                for step, factor in ((7, 53), (31, 71)):
                    if i + step < n:
                        roads[i].append((i + step, i * factor % 97 + step))

            # Follows the next village every time
            print(sum(roads[i][0][1] for i in range(n - 1)))
            """,
            """
            import heapq

            n = int(input())
            roads = [[] for _ in range(n)]
            for i in range(n - 1):
                roads[i].append((i + 1, i * 37 % 19 + 5))
                for step, factor in ((7, 53), (31, 71)):
                    if i + step < n:
                        roads[i].append((i + step, i * factor % 97 + step))

            best = [float("inf")] * n
            best[0] = 0
            heap = [(0, 0)]
            while heap:
                toll, village = heapq.heappop(heap)
                if toll > best[village]:
                    continue
                for there, cost in roads[village]:
                    if toll + cost < best[there]:
                        best[there] = toll + cost
                        heapq.heappush(heap, (toll + cost, there))

            print(best[n - 1])
            """,
            [
                "Keep the best known toll for each village, and a heap of `(toll, village)`.",
                "Pop the cheapest. If it is worse than the best you already have for that village, skip it.",
            ],
            [
                Show("10\n", "40"),
                Hide("500\n", "978"),
                Hide("40000\n", "76473"),
            ]),

        Task("algorithms", "greedy-and-dynamic-programming", "The fewest coins", Difficulty.Advanced,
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
            coins = [int(x) for x in input().split()]
            amount = int(input())

            # Only the greedy way
            used = 0
            left = amount
            for coin in sorted(coins, reverse=True):
                used += left // coin
                left %= coin

            answer = used if left == 0 else "none"
            print(answer)
            print(answer)
            """,
            """
            coins = [int(x) for x in input().split()]
            amount = int(input())

            impossible = amount + 1
            best = [0] + [impossible] * amount
            for a in range(1, amount + 1):
                for coin in coins:
                    if coin <= a and best[a - coin] + 1 < best[a]:
                        best[a] = best[a - coin] + 1

            used = 0
            left = amount
            for coin in sorted(coins, reverse=True):
                used += left // coin
                left %= coin

            print(best[amount] if best[amount] < impossible else "none")
            print(used if left == 0 else "none")
            """,
            [
                "Build a list `best` where `best[a]` is the fewest coins that pay `a`, starting with `best[0] = 0`.",
                "For each amount, try every coin that fits: `best[a - coin] + 1`.",
            ],
            [
                Show("1 3 4\n6\n", "2\n3"),
                Hide("1 5 10 25\n63\n", "6\n6"),
                Hide("5 7\n11\n", "none\nnone"),
                Hide("3 7\n14\n", "2\n2"),
                Hide("1 7 10\n14\n", "2\n5"),
                Hide("4 9 17 23\n200000\n", "8697\nnone"),
            ]),
    ];
}
