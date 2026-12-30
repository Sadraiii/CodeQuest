using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> MachineLearning4 =>
    [
        Task("machine-learning", "k-means-clustering", "Settle the camps", Difficulty.Advanced,
            """
            Run k-means on points on a map. The first line is `k`. The next `k` lines are the starting
            centroids, and every line after that is a point. Each centroid or point is written as `x y`.

            Repeat these two steps until the centroids stop changing:

            1. Give every point to its nearest centroid (`math.dist`).
            2. Move each centroid to the mean of its points. A centroid with no points stays put.

            Print one line per centroid, in the starting order: `x y count`, with x and y to two decimals.
            `count` is the number of points that belong to that centroid.
            """,
            """
            import math
            import sys

            lines = sys.stdin.read().split("\n")
            k = int(lines[0])
            rows = [tuple(map(float, line.split())) for line in lines[1:] if line.strip()]
            centroids, points = rows[:k], rows[k:]

            groups = [[] for _ in centroids]
            for p in points:
                i = min(range(k), key=lambda i: math.dist(p, centroids[i]))
                groups[i].append(p)

            # TODO: move the centroids and repeat until they stop changing
            for c, g in zip(centroids, groups):
                print(f"{c[0]:.2f} {c[1]:.2f} {len(g)}")
            """,
            """
            import math
            import sys

            lines = sys.stdin.read().split("\n")
            k = int(lines[0])
            rows = [tuple(map(float, line.split())) for line in lines[1:] if line.strip()]
            centroids, points = rows[:k], rows[k:]

            while True:
                groups = [[] for _ in centroids]
                for p in points:
                    i = min(range(k), key=lambda i: math.dist(p, centroids[i]))
                    groups[i].append(p)
                new = [
                    (sum(x for x, y in g) / len(g), sum(y for x, y in g) / len(g)) if g else c
                    for c, g in zip(centroids, groups)
                ]
                if new == centroids:
                    break
                centroids = new

            for c, g in zip(centroids, groups):
                print(f"{c[0]:.2f} {c[1]:.2f} {len(g)}")
            """,
            [
                "Wrap the grouping in a `while True:` loop and build the groups fresh each round.",
                "The new centroid is `(mean of x, mean of y)`. Keep the old one if the group is empty.",
                "Stop when the new list of centroids equals the old one.",
            ],
            [
                Show("2\n1 1\n2 1\n1 1\n2 1\n1 2\n8 8\n9 8\n8 9\n", "1.33 1.33 3\n8.33 8.33 3"),
                Hide("2\n0 0\n1 0\n0 0\n1 0\n10 0\n11 0\n12 0\n", "0.50 0.00 2\n11.00 0.00 3"),
                Hide("3\n0 0\n5 5\n100 100\n1 0\n0 2\n6 5\n4 7\n5 6\n", "0.50 1.00 2\n5.00 6.00 3\n100.00 100.00 0"),
            ]),

        Task("machine-learning", "neural-networks", "Forward pass", Difficulty.Advanced,
            """
            Compute the output of a small network with two inputs, one hidden layer with ReLU, and one
            sigmoid output neuron.

            - The first line is `h`, the number of hidden neurons.
            - The next `h` lines are one hidden neuron each: `w1 w2 bias`.
            - The next line is the output neuron: `h` weights, then the bias.
            - Every remaining line is an input: `a b`.

            For each input print the output, `1 / (1 + e^-z)`, with three decimals.
            """,
            """
            import math
            import sys

            lines = [list(map(float, line.split())) for line in sys.stdin if line.strip()]
            h = int(lines[0][0])
            hidden = lines[1:h + 1]
            output = lines[h + 1]

            for a, b in lines[h + 2:]:
                # TODO: the hidden neurons need ReLU, and the output needs sigmoid
                values = [w1 * a + w2 * b + bias for w1, w2, bias in hidden]
                z = sum(w * v for w, v in zip(output, values)) + output[-1]
                print(f"{z:.3f}")
            """,
            """
            import math
            import sys

            lines = [list(map(float, line.split())) for line in sys.stdin if line.strip()]
            h = int(lines[0][0])
            hidden = lines[1:h + 1]
            output = lines[h + 1]

            for a, b in lines[h + 2:]:
                values = [max(0.0, w1 * a + w2 * b + bias) for w1, w2, bias in hidden]
                z = sum(w * v for w, v in zip(output, values)) + output[-1]
                print(f"{1 / (1 + math.exp(-z)):.3f}")
            """,
            [
                "ReLU is `max(0.0, value)`. Apply it to each hidden neuron, not to the output.",
                "Sigmoid is `1 / (1 + math.exp(-z))`.",
            ],
            [
                Show("2\n1 1 0\n1 1 -1\n1 -2 -0.5\n0 0\n0 1\n1 1\n", "0.378\n0.622\n0.378"),
                Hide("1\n2 -1 0.5\n3 -2\n1 0\n0 3\n-1 -1\n", "0.996\n0.119\n0.119"),
                Hide("3\n1 0 0\n0 1 0\n-1 -1 1\n0.5 -1.5 2 0.25\n0 0\n2 1\n-3 0.5\n", "0.905\n0.438\n0.998"),
            ]),

        Task("machine-learning", "machine-learning-in-practice", "Check every group", Difficulty.Advanced,
            """
            A model's results are logged, one line each: `group actual predicted`. A single overall score
            can hide a group that does badly.

            Print the accuracy of each group (the share of its lines where predicted equals actual) in
            alphabetical order, as `group accuracy` with two decimals. Then print `gap` and the difference
            between the best and worst accuracy, also with two decimals. Last, print `REVIEW` if the gap is
            more than 0.10, otherwise `OK`.

            For this input:

            ```text
            south yes no
            north yes yes
            south no no
            north no no
            ```

            print:

            ```text
            north 1.00
            south 0.50
            gap 0.50
            REVIEW
            ```
            """,
            """
            import sys

            rows = [line.split() for line in sys.stdin if line.strip()]
            accuracy = sum(actual == predicted for _, actual, predicted in rows) / len(rows)
            print(f"all {accuracy:.2f}")
            """,
            """
            import sys

            groups = {}
            for line in sys.stdin:
                if line.strip():
                    group, actual, predicted = line.split()
                    groups.setdefault(group, []).append(actual == predicted)

            scores = {g: sum(hits) / len(hits) for g, hits in groups.items()}
            for g in sorted(scores):
                print(f"{g} {scores[g]:.2f}")
            gap = max(scores.values()) - min(scores.values())
            print(f"gap {gap:.2f}")
            print("REVIEW" if gap > 0.10 else "OK")
            """,
            [
                "Collect a list of `True`/`False` hits for each group in a dictionary.",
                "`sum(hits) / len(hits)` is the accuracy, because `True` counts as 1.",
                "Use `sorted(...)` for the group order, and `max` minus `min` for the gap.",
            ],
            [
                Show("south yes no\nnorth yes yes\nsouth no no\nnorth no no\n", "north 1.00\nsouth 0.50\ngap 0.50\nREVIEW"),
                Hide("b 1 1\nb 0 0\na 1 1\na 0 0\na 1 1\n", "a 1.00\nb 1.00\ngap 0.00\nOK"),
                Hide("east 1 1\neast 1 0\neast 0 0\neast 0 0\nwest 1 1\nwest 0 1\nmid 1 1\nmid 0 0\nmid 1 1\n", "east 0.75\nmid 1.00\nwest 0.50\ngap 0.50\nREVIEW"),
            ]),
    ];
}
