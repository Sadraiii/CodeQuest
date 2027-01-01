using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> MachineLearningDeep =>
    [
        Task("machine-learning", "cross-validation", "Take turns", Difficulty.Intermediate,
            """
            The first line is `k`. The second line is a list of numbers, the targets of the rows.

            For fold `i` (from 0), the test rows are positions `i`, `i + k`, `i + 2k` and so on. The
            "model" predicts the mean of the training targets. The score of a fold is the mean absolute
            error on its test rows.

            Print one line `Fold i: score` per fold and then `Mean: score`, with two decimals.
            """,
            """
            k = int(input())
            data = [float(x) for x in input().split()]

            # This trains on everything, including the rows it is tested on.
            guess = sum(data) / len(data)
            scores = []
            for i in range(k):
                test = data[i::k]
                score = sum(abs(x - guess) for x in test) / len(test)
                scores.append(score)
                print(f"Fold {i}: {score:.2f}")
            print(f"Mean: {sum(scores) / k:.2f}")
            """,
            """
            k = int(input())
            data = [float(x) for x in input().split()]

            scores = []
            for i in range(k):
                test = data[i::k]
                train = [x for pos, x in enumerate(data) if pos % k != i]
                guess = sum(train) / len(train)
                score = sum(abs(x - guess) for x in test) / len(test)
                scores.append(score)
                print(f"Fold {i}: {score:.2f}")
            print(f"Mean: {sum(scores) / k:.2f}")
            """,
            [
                "A row is in the test fold when `position % k == i`.",
                "Work out the guess inside the loop, from the training rows only.",
                "Use `enumerate` to get each row's position.",
            ],
            [
                Show("2\n1 2 3 4", "Fold 0: 1.00\nFold 1: 1.00\nMean: 1.00"),
                Show("3\n10 10 10 10 10 10", "Fold 0: 0.00\nFold 1: 0.00\nFold 2: 0.00\nMean: 0.00"),
                Hide("3\n1 2 3 4 5 9", "Fold 0: 2.25\nFold 1: 1.50\nFold 2: 3.00\nMean: 2.25"),
            ]),

        Task("machine-learning", "ensembles", "Boost the stumps", Difficulty.Advanced,
            """
            The first line holds the `x` values and the second the targets `y`. The third line is the
            number of rounds.

            Start by predicting the mean of `y`. In each round, take the errors (`y` minus prediction),
            find the split `x <= t` (with `t` one of the x values except the largest) whose two group
            means fit the errors with the smallest squared error, and add **half** of the group mean to
            each prediction.

            After each round print `Round n: split t` and at the end `Predictions:` followed by the
            predictions with two decimals.
            """,
            """
            xs = [int(v) for v in input().split()]
            ys = [float(v) for v in input().split()]
            rounds = int(input())

            pred = [sum(ys) / len(ys)] * len(ys)
            for n in range(1, rounds + 1):
                errors = [y - p for y, p in zip(ys, pred)]
                t = sorted(set(xs))[0]  # Always the first split: choose the best one.
                left = [e for x, e in zip(xs, errors) if x <= t]
                right = [e for x, e in zip(xs, errors) if x > t]
                means = (sum(left) / len(left), sum(right) / len(right))
                pred = [p + (means[0] if x <= t else means[1]) for x, p in zip(xs, pred)]
                print(f"Round {n}: split {t}")
            print("Predictions:", " ".join(f"{p:.2f}" for p in pred))
            """,
            """
            xs = [int(v) for v in input().split()]
            ys = [float(v) for v in input().split()]
            rounds = int(input())

            def fit(t, errors):
                left = [e for x, e in zip(xs, errors) if x <= t]
                right = [e for x, e in zip(xs, errors) if x > t]
                means = (sum(left) / len(left), sum(right) / len(right))
                loss = sum((e - means[x > t]) ** 2 for x, e in zip(xs, errors))
                return loss, means

            pred = [sum(ys) / len(ys)] * len(ys)
            for n in range(1, rounds + 1):
                errors = [y - p for y, p in zip(ys, pred)]
                t = min(sorted(set(xs))[:-1], key=lambda t: fit(t, errors)[0])
                means = fit(t, errors)[1]
                pred = [p + 0.5 * means[x > t] for x, p in zip(xs, pred)]
                print(f"Round {n}: split {t}")
            print("Predictions:", " ".join(f"{p:.2f}" for p in pred))
            """,
            [
                "Write a function that gives the squared error of one split.",
                "`min(candidates, key=...)` picks the split with the smallest error.",
                "`means[x > t]` picks the left mean for False and the right mean for True. Multiply it by 0.5.",
            ],
            [
                Show("1 2 3 4\n10 10 20 20\n1", "Round 1: split 2\nPredictions: 12.50 12.50 17.50 17.50"),
                Show("1 2 3\n5 5 14\n2", "Round 1: split 2\nRound 2: split 2\nPredictions: 5.75 5.75 12.50"),
                Hide("1 2 3 4 5\n1 9 9 9 2\n2", "Round 1: split 1\nRound 2: split 4\nPredictions: 4.08 7.20 7.20 7.20 4.31"),
            ]),

        Task("machine-learning", "naive-bayes", "Spam or ham", Difficulty.Intermediate,
            """
            The first line is the number of training messages. Each training line is a label (`spam` or
            `ham`) followed by words. The last line is a new message.

            Score each label with `log(messages with that label / all messages)` plus, for each word of
            the new message, `log((times the word occurs in that label + 1) / (words in that label +
            vocabulary size))`. The vocabulary is every different word in the training messages.

            Print the label with the highest score.
            """,
            """
            n = int(input())
            words = {"spam": [], "ham": []}
            for _ in range(n):
                label, *rest = input().split()
                words[label] += rest
            message = input().split()

            # This only counts matches: no prior, no smoothing.
            score = {label: sum(words[label].count(w) for w in message) for label in words}
            print(max(score, key=score.get))
            """,
            """
            import math

            n = int(input())
            words = {"spam": [], "ham": []}
            docs = {"spam": 0, "ham": 0}
            for _ in range(n):
                label, *rest = input().split()
                words[label] += rest
                docs[label] += 1
            message = input().split()
            vocabulary = len(set(words["spam"] + words["ham"]))

            def score(label):
                total = math.log(docs[label] / n)
                for w in message:
                    total += math.log((words[label].count(w) + 1) / (len(words[label]) + vocabulary))
                return total

            print(max(words, key=score))
            """,
            [
                "Count the messages per label as you read them: that gives the starting score.",
                "`math.log` turns the product into a sum.",
                "Add 1 to each word count and the vocabulary size to the number of words.",
            ],
            [
                Show("3\nspam free money now\nham lunch at noon\nham see you at noon\nfree money", "spam"),
                Show("3\nspam win win\nham hello there\nham see you\nhello you", "ham"),
                Hide("5\nspam offer offer offer offer offer offer\nham a b\nham c d\nham e f\nham g h\nzzz", "ham"),
            ]),

        Task("machine-learning", "principal-components", "Find the main direction", Difficulty.Advanced,
            """
            The first line holds the `x` values and the second the `y` values of some points.

            Centre both. The variances are `a = mean(x²)` and `c = mean(y²)` of the centred values, and
            the covariance is `b = mean(x·y)`. The largest variance along any direction is

            ```text
            top = (a + c) / 2 + sqrt(((a - c) / 2)² + b²)
            ```

            Print `Explained: p%`, where `p` is `top / (a + c)` as a percentage with one decimal.
            """,
            """
            xs = [float(v) for v in input().split()]
            ys = [float(v) for v in input().split()]

            def variance(values):
                return sum(v * v for v in values) / len(values)  # Not centred.

            a, c = variance(xs), variance(ys)
            top = max(a, c)  # The covariance is missing.
            print(f"Explained: {100 * top / (a + c):.1f}%")
            """,
            """
            import math

            xs = [float(v) for v in input().split()]
            ys = [float(v) for v in input().split()]
            n = len(xs)
            mx, my = sum(xs) / n, sum(ys) / n
            cx = [x - mx for x in xs]
            cy = [y - my for y in ys]

            a = sum(x * x for x in cx) / n
            c = sum(y * y for y in cy) / n
            b = sum(x * y for x, y in zip(cx, cy)) / n
            top = (a + c) / 2 + math.sqrt(((a - c) / 2) ** 2 + b * b)
            print(f"Explained: {100 * top / (a + c):.1f}%")
            """,
            [
                "Subtract the mean of `x` from every `x`, and the same for `y`.",
                "The covariance multiplies the centred values pair by pair.",
                "Use `math.sqrt` for the square root in the formula.",
            ],
            [
                Show("1 2 3\n2 4 6", "Explained: 100.0%"),
                Show("1 2 1 2\n1 1 2 2", "Explained: 50.0%"),
                Hide("10 12 13 15 20\n7 9 8 12 14", "Explained: 97.5%"),
            ]),

        Task("machine-learning", "attention-and-embeddings", "Pay attention", Difficulty.Advanced,
            """
            The first line is a query: numbers separated by spaces. The second line is the number of
            words. Each word line is a word, then its key (as many numbers as the query).

            The score of a word is the dot product of query and key, divided by the square root of the
            number of values in the query. Apply softmax to the scores and print `word weight` for each
            word with two decimals, then `Focus:` and the word with the largest weight (the first one if tied).
            """,
            """
            import math

            query = [float(v) for v in input().split()]
            words = []
            for _ in range(int(input())):
                word, *key = input().split()
                words.append((word, [float(v) for v in key]))

            # These are raw scores, not weights.
            scores = [sum(q * k for q, k in zip(query, key)) for _, key in words]
            for (word, _), score in zip(words, scores):
                print(f"{word} {score:.2f}")
            print("Focus:", words[0][0])
            """,
            """
            import math

            query = [float(v) for v in input().split()]
            words = []
            for _ in range(int(input())):
                word, *key = input().split()
                words.append((word, [float(v) for v in key]))

            scores = [sum(q * k for q, k in zip(query, key)) / math.sqrt(len(query)) for _, key in words]
            total = sum(math.exp(s) for s in scores)
            weights = [math.exp(s) / total for s in scores]
            for (word, _), weight in zip(words, weights):
                print(f"{word} {weight:.2f}")
            print("Focus:", words[weights.index(max(weights))][0])
            """,
            [
                "Divide every dot product by `math.sqrt(len(query))`.",
                "Softmax is `math.exp(score)` divided by the sum of all of them.",
                "`weights.index(max(weights))` gives the position of the largest weight.",
            ],
            [
                Show("1 0\n2\ncat 1 0\ncar 0 1", "cat 0.67\ncar 0.33\nFocus: cat"),
                Show("1 1\n2\na 0 0\nb 0 0", "a 0.50\nb 0.50\nFocus: a"),
                Hide("2 0 1 0\n3\nsun 0 1 0 1\nsea 1 0 1 0\nsky 1 1 0 0", "sun 0.12\nsea 0.55\nsky 0.33\nFocus: sea"),
            ]),
    ];
}
