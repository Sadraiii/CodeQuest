using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.World;

public static partial class WorldTasks
{
    private static IReadOnlyList<Challenge> MachineLearning() =>
    [
        Quest("one-lap", "One lap", CodeLanguage.Python, "machine-learning", Difficulty.Intermediate,
            """
            Epoch takes the same lap every time, and this program takes it wrong: it moves `w` after every single point instead of once per step. Fix it.

            Train `y = w * x` with gradient descent, starting at `w = 0`. In each step, the gradient is the average of `2 * (w * x - y) * x` over **all** points, and then `w -= rate * gradient`.

            Input: a line of `x` values, a line of `y` values (as many as the `x` values), and a line with the learning rate and the number of steps (at least 1).

            After each step, print `step N: w W, loss L`, where `L` is the mean squared error with the new `w`. Use three decimals for `W` and `L`. A learning rate that is too large makes the numbers grow; print them as usual.

            ```text
            1 2 3
            2 4 6
            0.1 3
            ```

            ```text
            step 1: w 1.867, loss 0.083
            step 2: w 1.991, loss 0.000
            step 3: w 1.999, loss 0.000
            ```
            """,
            """
            xs = [float(v) for v in input().split()]
            ys = [float(v) for v in input().split()]
            rate, steps = input().split()
            rate = float(rate)

            w = 0.0
            for step in range(1, int(steps) + 1):
                for x, y in zip(xs, ys):
                    gradient = 2 * (w * x - y) * x
                    w -= rate * gradient / len(xs)
                loss = sum((w * x - y) ** 2 for x, y in zip(xs, ys)) / len(xs)
                print(f"step {step}: w {w:.3f}, loss {loss:.3f}")
            """,
            """
            xs = [float(v) for v in input().split()]
            ys = [float(v) for v in input().split()]
            rate, steps = input().split()
            rate = float(rate)

            w = 0.0
            for step in range(1, int(steps) + 1):
                gradient = sum(2 * (w * x - y) * x for x, y in zip(xs, ys)) / len(xs)
                w -= rate * gradient
                loss = sum((w * x - y) ** 2 for x, y in zip(xs, ys)) / len(xs)
                print(f"step {step}: w {w:.3f}, loss {loss:.3f}")
            """,
            [
                "How many times does `w` change in one step right now?",
                "The gradient needs every point measured at the same `w`.",
                "Add up `2 * (w * x - y) * x` for all points first, divide by how many there are, and only then change `w` once.",
            ],
            [
                new("1 2 3\n2 4 6\n0.1 3\n", "step 1: w 1.867, loss 0.083\nstep 2: w 1.991, loss 0.000\nstep 3: w 1.999, loss 0.000"),
                new("1 2 3 4\n-3 -6 -9 -12\n0.04 4\n", "step 1: w -1.800, loss 10.800\nstep 2: w -2.520, loss 1.728\nstep 3: w -2.808, loss 0.276\nstep 4: w -2.923, loss 0.044"),
                new("1 2 3\n2 4 6\n0.25 3\n", "step 1: w 4.667, loss 33.185\nstep 2: w -1.556, loss 58.996\nstep 3: w 6.741, loss 104.882", Hidden: true),
                new("2\n7\n0.1 2\n", "step 1: w 2.800, loss 1.960\nstep 2: w 3.360, loss 0.078", Hidden: true),
                new("1 3 5 7 9\n2 5 8 11 13\n0.01 5\n", "step 1: w 1.004, loss 9.063\nstep 2: w 1.345, loss 1.256\nstep 3: w 1.461, loss 0.353\nstep 4: w 1.501, loss 0.249\nstep 5: w 1.514, loss 0.237", Hidden: true),
            ]),

        Quest("keep-some", "Keep some for later", CodeLanguage.Python, "machine-learning", Difficulty.Intermediate,
            """
            This program scales the data beautifully, but it looks at the test rows while doing it, so the score will be a lie. Fix it so the test rows are kept apart.

            Input: a line `n k`, then `n` rows of numbers. Every row has the same number of columns. The rows are already shuffled: the **last** `k` rows are the test data and the others are the training data (`k` is at least 1 and less than `n`).

            For each column, compute the mean and the population standard deviation (`statistics.pstdev`) from the training data only, and print `column C: mean M, std S`, counting columns from 1. Then print each test row scaled with `(x - mean) / std`, the values separated by spaces. If a column's `std` is 0, its scaled values are `0.00`. Use two decimals everywhere.

            ```text
            6 2
            10 1
            20 3
            30 5
            40 7
            100 9
            25 4
            ```

            ```text
            column 1: mean 25.00, std 11.18
            column 2: mean 4.00, std 2.24
            6.71 2.24
            0.00 0.00
            ```
            """,
            """
            from statistics import fmean, pstdev

            n, k = map(int, input().split())
            rows = [[float(v) for v in input().split()] for _ in range(n)]
            train, test = rows[:-k], rows[-k:]

            stats = [(fmean(column), pstdev(column)) for column in zip(*rows)]
            for number, (mean, std) in enumerate(stats, 1):
                print(f"column {number}: mean {mean:.2f}, std {std:.2f}")

            for row in test:
                print(" ".join(f"{(x - mean) / std if std else 0:.2f}" for x, (mean, std) in zip(row, stats)))
            """,
            """
            from statistics import fmean, pstdev

            n, k = map(int, input().split())
            rows = [[float(v) for v in input().split()] for _ in range(n)]
            train, test = rows[:-k], rows[-k:]

            stats = [(fmean(column), pstdev(column)) for column in zip(*train)]
            for number, (mean, std) in enumerate(stats, 1):
                print(f"column {number}: mean {mean:.2f}, std {std:.2f}")

            for row in test:
                print(" ".join(f"{(x - mean) / std if std else 0:.2f}" for x, (mean, std) in zip(row, stats)))
            """,
            [
                "Which rows go into the means and standard deviations?",
                "The split is already there. Is it used before the numbers are computed?",
                "Everything learned from data, mean and `std` alike, must come from `train`. The test rows only get it applied.",
            ],
            [
                new("6 2\n10 1\n20 3\n30 5\n40 7\n100 9\n25 4\n", "column 1: mean 25.00, std 11.18\ncolumn 2: mean 4.00, std 2.24\n6.71 2.24\n0.00 0.00"),
                new("6 2\n2 5\n4 5\n6 5\n8 5\n10 9\n0 5\n", "column 1: mean 5.00, std 2.24\ncolumn 2: mean 5.00, std 0.00\n2.24 0.00\n-2.24 0.00"),
                new("4 1\n-4\n0\n4\n12\n", "column 1: mean 0.00, std 3.27\n3.67", Hidden: true),
                new("7 3\n1 100 7\n2 200 7\n3 300 7\n6 600 7\n3 300 9\n9 100 7\n0 900 1\n", "column 1: mean 3.00, std 1.87\ncolumn 2: mean 300.00, std 187.08\ncolumn 3: mean 7.00, std 0.00\n0.00 0.00 0.00\n3.21 -1.07 0.00\n-1.60 3.21 0.00", Hidden: true),
            ]),

        Quest("stop-in-time", "Stop in time", CodeLanguage.Python, "machine-learning", Difficulty.Intermediate,
            """
            Epoch is training a model, and the score on new data has stopped getting better. Write the early stopping that tells when to quit.

            Input: a line with the `patience`, then a line with the validation loss of each epoch, in order. Epochs are counted from 1.

            An epoch is an improvement only if its loss is **lower** than the best so far (the first epoch always is). Stop right after the epoch that makes `patience` epochs in a row without an improvement. An improvement starts the count over. If that never happens, you stop after the last epoch.

            Print the epoch you stopped after, the best epoch and its loss with three decimals. Losses after the stop do not count, even if they are lower.

            ```text
            2
            0.9 0.7 0.5 0.6 0.55 0.4
            ```

            ```text
            stopped after epoch 5
            best epoch: 3
            best loss: 0.500
            ```
            """,
            """
            patience = int(input())
            losses = [float(v) for v in input().split()]

            # Go through the epochs and decide when to stop.
            """,
            """
            patience = int(input())
            losses = [float(v) for v in input().split()]

            best = float("inf")
            best_epoch = 0
            waited = 0
            for epoch, loss in enumerate(losses, 1):
                if loss < best:
                    best, best_epoch, waited = loss, epoch, 0
                else:
                    waited += 1
                    if waited == patience:
                        break

            print(f"stopped after epoch {epoch}")
            print(f"best epoch: {best_epoch}")
            print(f"best loss: {best:.3f}")
            """,
            [
                "What do you have to remember from one epoch to the next?",
                "Keep the best loss, its epoch, and how many epochs you have waited since then.",
                "Loop with `enumerate(losses, 1)`: a lower loss saves the epoch and sets the wait to 0, anything else adds 1, and `break` when the wait reaches the patience.",
            ],
            [
                new("2\n0.9 0.7 0.5 0.6 0.55 0.4\n", "stopped after epoch 5\nbest epoch: 3\nbest loss: 0.500"),
                new("3\n0.8 0.6 0.5 0.45\n", "stopped after epoch 4\nbest epoch: 4\nbest loss: 0.450"),
                new("2\n0.9 0.95 0.7 0.75 0.6 0.65 0.61 0.2\n", "stopped after epoch 7\nbest epoch: 5\nbest loss: 0.600", Hidden: true),
                new("1\n0.5 0.5 0.4\n", "stopped after epoch 2\nbest epoch: 1\nbest loss: 0.500", Hidden: true),
                new("3\n0.75\n", "stopped after epoch 1\nbest epoch: 1\nbest loss: 0.750", Hidden: true),
            ]),

        Secret("Ask the neighbours", CodeLanguage.Python, "machine-learning",
            """
            Classify with k nearest neighbours, and let a validation set choose `k`.

            Input, in this order:

            - a line with the values of `k` to try, all different and in any order
            - the number of training points, then one line `x y label` for each
            - the number of validation points, then one line `x y label` for each
            - the number of new points, then one line `x y` for each

            Coordinates are whole numbers, distance is the straight line (`math.dist`), and no `k` is larger than the number of training points.

            The `k` closest training points vote with their labels. Ties are settled like this:

            - Two training points equally far away: the one listed **first** in the input counts as closer.
            - Two labels with equally many votes: the label of the closest neighbour among the tied labels wins.

            For each `k`, in the order given, print `k=K: C/V`, where `C` of the `V` validation points got the right label. Then print `best k: K`: the one with the most correct, and the **smallest** `k` if several tie. Last, print the label of each new point using the best `k`.

            ```text
            1 3 5
            7
            1 1 moth
            2 1 moth
            1 2 moth
            3 3 snail
            6 5 snail
            5 6 snail
            6 6 snail
            3
            3 2 moth
            5 5 snail
            1 0 moth
            2
            0 0
            7 7
            ```

            ```text
            k=1: 2/3
            k=3: 3/3
            k=5: 3/3
            best k: 3
            moth
            snail
            ```
            """,
            """
            def read_rows():
                rows = [input().split() for _ in range(int(input()))]
                return [((int(x), int(y)), label) for x, y, label in rows]


            ks = [int(v) for v in input().split()]
            train = read_rows()
            validation = read_rows()
            new_points = [tuple(int(v) for v in input().split()) for _ in range(int(input()))]

            # Score every k on the validation set, pick the best one,
            # and only then label the new points.
            """,
            """
            import math
            from collections import Counter


            def read_rows():
                rows = [input().split() for _ in range(int(input()))]
                return [((int(x), int(y)), label) for x, y, label in rows]


            def predict(train, point, k):
                # sorted() and most_common() both keep the first one first on a tie.
                closest = sorted(train, key=lambda item: math.dist(point, item[0]))[:k]
                return Counter(label for _, label in closest).most_common(1)[0][0]


            ks = [int(v) for v in input().split()]
            train = read_rows()
            validation = read_rows()

            scores = {}
            for k in ks:
                scores[k] = sum(predict(train, point, k) == label for point, label in validation)
                print(f"k={k}: {scores[k]}/{len(validation)}")

            best = min(ks, key=lambda k: (-scores[k], k))
            print(f"best k: {best}")

            for _ in range(int(input())):
                point = tuple(int(v) for v in input().split())
                print(predict(train, point, best))
            """,
            [
                "Can you write one function that predicts the label of a point for a given `k`, and reuse it?",
                "`sorted` keeps equal items in their original order. What does `Counter.most_common` do with equal counts?",
                "Count the correct validation predictions for each `k`, then pick with `min` and a key of (minus the score, `k`).",
            ],
            [
                new("1 3 5\n7\n1 1 moth\n2 1 moth\n1 2 moth\n3 3 snail\n6 5 snail\n5 6 snail\n6 6 snail\n3\n3 2 moth\n5 5 snail\n1 0 moth\n2\n0 0\n7 7\n", "k=1: 2/3\nk=3: 3/3\nk=5: 3/3\nbest k: 3\nmoth\nsnail"),
                new("1\n3\n0 2 moss\n2 0 fern\n9 9 fern\n1\n0 0 moss\n2\n0 0\n2 2\n", "k=1: 1/1\nbest k: 1\nmoss\nmoss"),
                new("4 2\n5\n5 0 ant\n1 0 bee\n2 0 ant\n3 0 bee\n20 0 ant\n2\n0 0 bee\n6 0 ant\n2\n0 0\n4 0\n", "k=4: 2/2\nk=2: 2/2\nbest k: 2\nbee\nant", Hidden: true),
                new("5 3 1\n5\n0 0 red\n1 0 red\n0 1 red\n8 8 blue\n9 8 blue\n2\n1 1 red\n8 9 blue\n2\n5 5\n0 3\n", "k=5: 1/2\nk=3: 2/2\nk=1: 2/2\nbest k: 1\nblue\nred", Hidden: true),
                new("6 1\n6\n10 10 crab\n11 10 crab\n10 11 crab\n12 12 crab\n11 12 crab\n1 1 newt\n3\n0 0 newt\n2 2 newt\n12 11 crab\n1\n3 1\n", "k=6: 1/3\nk=1: 3/3\nbest k: 1\nnewt", Hidden: true),
            ]),
    ];
}
