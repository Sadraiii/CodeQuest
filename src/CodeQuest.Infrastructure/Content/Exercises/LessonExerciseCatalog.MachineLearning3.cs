using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> MachineLearning3 =>
    [
        Task("machine-learning", "measuring-models", "Score the spam filter", Difficulty.Intermediate,
            """
            Judge a filter from its predictions. The first line holds the true answers, the second what the model predicted, separated by spaces. `1` means spam (positive), `0` means not spam.

            For this input:

            ```text
            1 1 1 0 0 0 0 0 0 0
            1 1 0 1 0 0 0 0 0 0
            ```

            print the four counts, then accuracy, precision and recall with two decimals:

            ```text
            TP=2 FP=1 FN=1 TN=6
            accuracy: 0.80
            precision: 0.67
            recall: 0.67
            ```

            If precision or recall would divide by zero, print `0.00` for it.
            """,
            """
            actual = input().split()
            predicted = input().split()

            correct = 0
            for a, p in zip(actual, predicted):
                if a == p:
                    correct += 1

            print(f"accuracy: {correct / len(actual):.2f}")
            # Count TP, FP, FN and TN, then print all four lines.
            """,
            """
            actual = input().split()
            predicted = input().split()

            tp = fp = fn = tn = 0
            for a, p in zip(actual, predicted):
                if p == "1" and a == "1":
                    tp += 1
                elif p == "1":
                    fp += 1
                elif a == "1":
                    fn += 1
                else:
                    tn += 1

            accuracy = (tp + tn) / len(actual)
            precision = tp / (tp + fp) if tp + fp else 0
            recall = tp / (tp + fn) if tp + fn else 0

            print(f"TP={tp} FP={fp} FN={fn} TN={tn}")
            print(f"accuracy: {accuracy:.2f}")
            print(f"precision: {precision:.2f}")
            print(f"recall: {recall:.2f}")
            """,
            [
                "Walk through both lists together with `zip(actual, predicted)`. The values are strings, so compare with `\"1\"`.",
                "Precision is `tp / (tp + fp)` and recall is `tp / (tp + fn)`.",
                "A conditional expression guards the division: `tp / (tp + fp) if tp + fp else 0`.",
            ],
            [
                Show("1 1 1 0 0 0 0 0 0 0\n1 1 0 1 0 0 0 0 0 0\n", "TP=2 FP=1 FN=1 TN=6\naccuracy: 0.80\nprecision: 0.67\nrecall: 0.67"),
                Show("1 0 0 0 0\n0 0 0 0 0\n", "TP=0 FP=0 FN=1 TN=4\naccuracy: 0.80\nprecision: 0.00\nrecall: 0.00"),
                Hide("1 1 1 1 1 1 0 0\n1 1 1 0 0 0 1 0\n", "TP=3 FP=1 FN=3 TN=1\naccuracy: 0.50\nprecision: 0.75\nrecall: 0.50"),
                Hide("0 0 0\n1 0 0\n", "TP=0 FP=1 FN=0 TN=2\naccuracy: 0.67\nprecision: 0.00\nrecall: 0.00"),
            ]),

        Task("machine-learning", "overfitting", "Pick the penalty", Difficulty.Intermediate,
            """
            Choose the best `lambda` for the line `y = w * x` with an L2 penalty.

            The input has five lines of numbers: training x, training y, validation x, validation y, and the lambdas to try. For each lambda:

            1. fit `w = sum(x * y) / (sum(x * x) + lambda)` on the **training** data
            2. measure the mean squared error on the **validation** data

            Then name the lambda with the lowest validation error (in the tests there is always exactly one). Print `w` and the error with two decimals. For this input:

            ```text
            1 2 3
            3 5 6.5
            1.5 2.5 4
            3 5.2 7.9
            0 2 20
            ```

            print:

            ```text
            lambda=0 w=2.32 val=0.84
            lambda=2 w=2.03 val=0.02
            lambda=20 w=0.96 val=8.99
            best lambda: 2
            ```

            Print each lambda exactly as it was typed.
            """,
            """
            def numbers():
                return [float(v) for v in input().split()]

            train_x, train_y = numbers(), numbers()
            val_x, val_y = numbers(), numbers()
            lambdas = input().split()

            for text in lambdas:
                lam = float(text)
                # This ignores lam. Add the penalty, measure the validation error,
                # and remember which lambda did best.
                w = sum(x * y for x, y in zip(train_x, train_y)) / sum(x * x for x in train_x)
                print(f"lambda={text} w={w:.2f}")
            """,
            """
            def numbers():
                return [float(v) for v in input().split()]

            train_x, train_y = numbers(), numbers()
            val_x, val_y = numbers(), numbers()
            lambdas = input().split()

            best_lambda, best_error = None, None
            for text in lambdas:
                lam = float(text)
                top = sum(x * y for x, y in zip(train_x, train_y))
                bottom = sum(x * x for x in train_x) + lam
                w = top / bottom
                error = sum((y - w * x) ** 2 for x, y in zip(val_x, val_y)) / len(val_x)
                print(f"lambda={text} w={w:.2f} val={error:.2f}")
                if best_error is None or error < best_error:
                    best_lambda, best_error = text, error

            print(f"best lambda: {best_lambda}")
            """,
            [
                "The penalty only changes the denominator: add `lam` to the sum of the squared x values.",
                "Mean squared error is the average of `(y - w * x) ** 2` over the validation pairs.",
                "Keep two variables, the best lambda so far and its error, and replace them when you find a lower error.",
            ],
            [
                Show("1 2 3\n3 5 6.5\n1.5 2.5 4\n3 5.2 7.9\n0 2 20\n", "lambda=0 w=2.32 val=0.84\nlambda=2 w=2.03 val=0.02\nlambda=20 w=0.96 val=8.99\nbest lambda: 2"),
                Hide("1 2 4\n1 3 5\n2 3 5\n2.8 4.1 7\n0 1 5\n", "lambda=0 w=1.29 val=0.15\nlambda=1 w=1.23 val=0.35\nlambda=5 w=1.04 val=1.59\nbest lambda: 0"),
                Hide("2 4\n9 15\n1 3\n3.2 9.6\n0 4 10 30\n", "lambda=0 w=3.90 val=2.45\nlambda=4 w=3.25 val=0.01\nlambda=10 w=2.60 val=1.80\nlambda=30 w=1.56 val=13.45\nbest lambda: 4"),
            ]),

        Task("machine-learning", "decision-trees", "Find the best question", Difficulty.Advanced,
            """
            Find the first question a decision tree would ask about one number feature.

            The first line holds the values (whole numbers, in any order), the second the label of each value. Try a threshold halfway between each pair of neighbouring **different** values. Send examples with `value <= threshold` left and the rest right. The best threshold has the lowest weighted Gini impurity. In the tests there is always exactly one best. Print the threshold with one decimal and the two impurities with three.

            For this input:

            ```text
            1 2 3 4 5 6 7
            no no no yes no yes yes
            ```

            print:

            ```text
            gini before: 0.490
            split: value <= 3.5
            gini after: 0.214
            ```
            """,
            """
            def gini(labels):
                total = len(labels)
                return 1 - sum((labels.count(c) / total) ** 2 for c in set(labels))

            values = [int(v) for v in input().split()]
            labels = input().split()

            print(f"gini before: {gini(labels):.3f}")
            # Try a threshold halfway between each pair of neighbouring values
            # and print the best split and its weighted Gini impurity.
            """,
            """
            def gini(labels):
                total = len(labels)
                return 1 - sum((labels.count(c) / total) ** 2 for c in set(labels))

            values = [int(v) for v in input().split()]
            labels = input().split()

            distinct = sorted(set(values))
            best_threshold, best_score = None, None
            for low, high in zip(distinct, distinct[1:]):
                threshold = (low + high) / 2
                left = [c for v, c in zip(values, labels) if v <= threshold]
                right = [c for v, c in zip(values, labels) if v > threshold]
                score = (len(left) * gini(left) + len(right) * gini(right)) / len(labels)
                if best_score is None or score < best_score:
                    best_threshold, best_score = threshold, score

            print(f"gini before: {gini(labels):.3f}")
            print(f"split: value <= {best_threshold:.1f}")
            print(f"gini after: {best_score:.3f}")
            """,
            [
                "`sorted(set(values))` gives the different values in order, and `zip(distinct, distinct[1:])` gives each neighbouring pair.",
                "Build each side with a comprehension over `zip(values, labels)`, so every label stays with its value.",
                "The weighted impurity is `(len(left) * gini(left) + len(right) * gini(right)) / len(labels)`.",
            ],
            [
                Show("1 2 3 4 5 6 7\nno no no yes no yes yes\n", "gini before: 0.490\nsplit: value <= 3.5\ngini after: 0.214"),
                Show("50 20 40 10 30\nhot cold hot cold cold\n", "gini before: 0.480\nsplit: value <= 35.0\ngini after: 0.000"),
                Hide("3 3 5 9 9 12 15\ncat cat cat dog cat dog dog\n", "gini before: 0.490\nsplit: value <= 7.0\ngini after: 0.214"),
                Hide("7 1 9 4 2 8\nb a c a a c\n", "gini before: 0.611\nsplit: value <= 5.5\ngini after: 0.222"),
            ]),
    ];
}
