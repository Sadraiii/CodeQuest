using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> Algorithms2 =>
    [
        Task("algorithms", "hashing", "Pairs that make the price", Difficulty.Intermediate,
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
            n, price = map(int, input().split())
            coins = [(i * 31) % 1009 for i in range(n)]

            # Only tries pairs that stand next to each other
            pairs = 0
            for i in range(n - 1):
                if coins[i] + coins[i + 1] == price:
                    pairs += 1

            print(pairs)
            """,
            """
            n, price = map(int, input().split())
            coins = [(i * 31) % 1009 for i in range(n)]

            seen = {}
            pairs = 0
            for coin in coins:
                pairs += seen.get(price - coin, 0)
                seen[coin] = seen.get(coin, 0) + 1

            print(pairs)
            """,
            [
                "Walk through the coins once. For each coin, the partner it needs is `price - coin`.",
                "Keep a dictionary from coin value to how many times you have seen it. Add the partner's count, then record the coin.",
            ],
            [
                Show("8 217\n", "4"),
                Hide("5000 1000\n", "12285"),
                Hide("300000 1000\n", "44245078"),
            ]),

        Task("algorithms", "stacks-and-queues", "Next taller tower", Difficulty.Intermediate,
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
            n = int(input())
            heights = [(n - i) * 10 + (i * 7919) % 97 for i in range(n)]
            heights[-1] = n * 100  # a giant at the end

            # Only looks at the next tower
            total = 0
            for i in range(n - 1):
                if heights[i + 1] > heights[i]:
                    total += 1

            print(total)
            """,
            """
            n = int(input())
            heights = [(n - i) * 10 + (i * 7919) % 97 for i in range(n)]
            heights[-1] = n * 100  # a giant at the end

            waiting = []
            total = 0
            for i, height in enumerate(heights):
                while waiting and heights[waiting[-1]] < height:
                    total += i - waiting.pop()
                waiting.append(i)

            print(total)
            """,
            [
                "Put positions on the stack, not heights.",
                "When a new tower is taller than the one on top of the stack, pop it and add the difference in positions.",
            ],
            [
                Show("8\n", "12"),
                Hide("1000\n", "139766"),
                Hide("200000\n", "5567128864"),
            ]),

        Task("algorithms", "linked-lists", "The marching order", Difficulty.Intermediate,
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
            n = int(input())
            order = [0]
            for i in range(1, n):
                ahead = (i * 48271 % 65521) % i
                order.append(i)  # joins at the back instead of behind `ahead`

            left = [h for h in order if h == 0 or h % 3 != 0]
            print(len(left))
            print(*left[:5])
            """,
            """
            n = int(input())
            after = {0: None}
            before = {0: None}
            for i in range(1, n):
                ahead = (i * 48271 % 65521) % i
                behind = after[ahead]
                after[ahead] = i
                before[i] = ahead
                after[i] = behind
                if behind is not None:
                    before[behind] = i

            for h in range(3, n, 3):
                front, back = before[h], after[h]
                after[front] = back
                if back is not None:
                    before[back] = front

            column = []
            h = 0
            while h is not None:
                column.append(h)
                h = after[h]

            print(len(column))
            print(*column[:5])
            """,
            [
                "Keep `after[h]` and `before[h]` for every hero, with `None` at the ends.",
                "To remove a hero, join the one in front to the one behind. Nothing else moves.",
            ],
            [
                Show("10\n", "7\n0 1 8 2 7"),
                Hide("1000\n", "667\n0 1 494 133 181"),
                Hide("400000\n", "266667\n0 327605 262084 131042 65521"),
            ]),
    ];
}
