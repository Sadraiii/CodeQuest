using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> MachineLearning1 =>
    [
        Task("machine-learning", "what-is-machine-learning", "Learn the boundary", Difficulty.Beginner,
            """
            An oracle has measured the glow of stars it already knows. Learn a rule from those examples.

            Input: the first line holds readings from dwarf stars, the second readings from giant stars
            (dwarfs glow less on average), and the third holds new readings to classify.

            The threshold is halfway between the two averages. Print it with two decimals, then one line per
            new reading: `giant` if it is above the threshold, otherwise `dwarf`.

            ```text
            2 4 6
            10 12 14
            7 9
            ```

            ```text
            Threshold: 8.00
            dwarf
            giant
            ```
            """,
            """
            dwarfs = [float(x) for x in input().split()]
            giants = [float(x) for x in input().split()]
            new = [float(x) for x in input().split()]

            # Learn this from the examples instead of guessing
            threshold = 10

            print(f"Threshold: {threshold:.2f}")
            for reading in new:
                print("giant" if reading > threshold else "dwarf")
            """,
            """
            dwarfs = [float(x) for x in input().split()]
            giants = [float(x) for x in input().split()]
            new = [float(x) for x in input().split()]

            threshold = (sum(dwarfs) / len(dwarfs) + sum(giants) / len(giants)) / 2

            print(f"Threshold: {threshold:.2f}")
            for reading in new:
                print("giant" if reading > threshold else "dwarf")
            """,
            [
                "The average of a list is `sum(values) / len(values)`.",
                "Halfway between two numbers is their sum divided by 2.",
            ],
            [
                Show("2 4 6\n10 12 14\n7 9\n", "Threshold: 8.00\ndwarf\ngiant"),
                Hide("1 2 3 4\n20 30\n13 14 2\n", "Threshold: 13.75\ndwarf\ngiant\ndwarf"),
            ]) with
            {
                Pieces = new(
                    """
                    dwarfs = [float(x) for x in input().split()]
                    giants = [float(x) for x in input().split()]
                    new = [float(x) for x in input().split()]

                    threshold = (sum(dwarfs) / «len(dwarfs)» + «sum(giants)» / len(giants)) / «2»

                    print(f"Threshold: {threshold:.2f}")
                    for reading in new:
                        print("giant" if reading «>» threshold else "dwarf")
                    """,
                    "<", "len(giants)"),
            },

        Task("machine-learning", "data-and-splits", "Split first, then scale", Difficulty.Beginner,
            """
            Read one line of whole numbers. They are already shuffled. The first three quarters
            (`len(values) * 3 // 4`) are the training set and the rest is the test set.

            Scale the test values with `(x - low) / (high - low)`, where `low` and `high` are the smallest and
            largest **training** values. Print:

            ```text
            10 20 30 40 50 60 70 20
            ```

            ```text
            Train: 6, test: 2
            Low: 10, high: 60
            Scaled test: 1.20 0.20
            ```

            A scaled test value can be above 1 or below 0. That is fine.
            """,
            """
            values = [int(x) for x in input().split()]
            cut = len(values) * 3 // 4
            train, test = values[:cut], values[cut:]

            # This peeks at the test set
            low, high = min(values), max(values)

            print(f"Train: {len(train)}, test: {len(test)}")
            print(f"Low: {low}, high: {high}")
            scaled = [f"{(x - low) / (high - low):.2f}" for x in test]
            print("Scaled test:", " ".join(scaled))
            """,
            """
            values = [int(x) for x in input().split()]
            cut = len(values) * 3 // 4
            train, test = values[:cut], values[cut:]

            low, high = min(train), max(train)

            print(f"Train: {len(train)}, test: {len(test)}")
            print(f"Low: {low}, high: {high}")
            scaled = [f"{(x - low) / (high - low):.2f}" for x in test]
            print("Scaled test:", " ".join(scaled))
            """,
            [
                "Look at which list `low` and `high` are computed from.",
                "Anything learned from data, including a minimum, must come from the training set only.",
            ],
            [
                Show("10 20 30 40 50 60 70 20\n", "Train: 6, test: 2\nLow: 10, high: 60\nScaled test: 1.20 0.20"),
                Hide("5 8 9 13 21 25 40 1 17 30\n", "Train: 7, test: 3\nLow: 5, high: 40\nScaled test: -0.11 0.34 0.71"),
            ]) with
            {
                Pieces = new(
                    """
                    values = [int(x) for x in input().split()]
                    cut = len(values) * 3 // 4
                    train, test = values[«:cut»], values[«cut:»]

                    low, high = «min(train)», «max(train)»

                    print(f"Train: {len(train)}, test: {len(test)}")
                    print(f"Low: {low}, high: {high}")
                    scaled = [f"{(x - «low») / (high - low):.2f}" for x in test]
                    print("Scaled test:", " ".join(scaled))
                    """,
                    "min(values)", "max(values)"),
            },

        Task("machine-learning", "nearest-neighbours", "Ask k neighbours", Difficulty.Beginner,
            """
            Classify a new bird sighting with k nearest neighbours.

            Input: `k`, then the number of known sightings `n`, then `n` lines `x y label`, and last the new
            point `x y`. Print the distances to the `k` closest sightings, smallest first, and the label most
            of them have.

            ```text
            3
            5
            1 1 owl
            2 1 owl
            3 3 raven
            6 6 raven
            7 5 raven
            2.8 2.8
            ```

            ```text
            Nearest: 0.28 1.97 2.55
            Prediction: owl
            ```

            `k` is odd, there are only two labels, and no two distances are equal.
            """,
            """
            import math
            from collections import Counter

            k = int(input())
            known = []
            for _ in range(int(input())):
                x, y, label = input().split()
                known.append(((float(x), float(y)), label))
            point = tuple(float(v) for v in input().split())

            known.sort(key=lambda item: math.dist(point, item[0]))
            closest = known[:1]  # only asks one neighbour

            print("Nearest:", " ".join(f"{math.dist(point, p):.2f}" for p, _ in closest))
            print("Prediction:", closest[0][1])
            """,
            """
            import math
            from collections import Counter

            k = int(input())
            known = []
            for _ in range(int(input())):
                x, y, label = input().split()
                known.append(((float(x), float(y)), label))
            point = tuple(float(v) for v in input().split())

            known.sort(key=lambda item: math.dist(point, item[0]))
            closest = known[:k]
            votes = Counter(label for _, label in closest)

            print("Nearest:", " ".join(f"{math.dist(point, p):.2f}" for p, _ in closest))
            print("Prediction:", votes.most_common(1)[0][0])
            """,
            [
                "After sorting by distance, the first `k` items are the neighbours: slice the list.",
                "`Counter(...).most_common(1)[0][0]` gives the label with the most votes.",
            ],
            [
                Show("3\n5\n1 1 owl\n2 1 owl\n3 3 raven\n6 6 raven\n7 5 raven\n2.8 2.8\n", "Nearest: 0.28 1.97 2.55\nPrediction: owl"),
                Hide("5\n7\n0 0 owl\n1 0 owl\n5 5 raven\n6 5 raven\n5 6 raven\n0 9 owl\n9 0 owl\n4.2 4\n", "Nearest: 1.28 2.06 2.15 5.12 5.80\nPrediction: raven"),
                Hide("1\n3\n0 0 raven\n5 5 owl\n9 9 raven\n6 5.5\n", "Nearest: 1.12\nPrediction: owl"),
            ]) with
            {
                Pieces = new(
                    """
                    import math
                    from collections import Counter

                    k = int(input())
                    known = []
                    for _ in range(int(input())):
                        x, y, label = input().split()
                        known.append(((float(x), float(y)), label))
                    point = tuple(float(v) for v in input().split())

                    known.sort(key=«lambda item: math.dist(point, item[0])»)
                    closest = known[«:k»]
                    votes = «Counter»(label for _, label in closest)

                    print("Nearest:", " ".join(f"{math.dist(point, p):.2f}" for p, _ in closest))
                    print("Prediction:", votes.«most_common»(1)[0][0])
                    """,
                    ":1", "k:"),
            },
    ];
}
