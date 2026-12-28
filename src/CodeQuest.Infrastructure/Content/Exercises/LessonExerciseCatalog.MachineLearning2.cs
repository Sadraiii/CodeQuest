using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> MachineLearning2 =>
    [
        Task("machine-learning", "linear-regression", "Fit the line", Difficulty.Intermediate,
            """
            Fit a straight line with **least squares** and use it to predict.

            The input has three lines: the `x` values, the `y` values (both separated by spaces),
            and one new `x`. Print the slope, the intercept and the prediction for the new `x`,
            each with two decimals:

            ```text
            slope: 4.10
            intercept: 47.70
            prediction: 72.30
            ```
            """,
            """
            xs = [float(v) for v in input().split()]
            ys = [float(v) for v in input().split()]
            new_x = float(input())

            # TODO: work out the slope and intercept with least squares
            slope = 0.0
            intercept = 0.0

            print(f"slope: {slope:.2f}")
            print(f"intercept: {intercept:.2f}")
            print(f"prediction: {slope * new_x + intercept:.2f}")
            """,
            """
            xs = [float(v) for v in input().split()]
            ys = [float(v) for v in input().split()]
            new_x = float(input())

            mean_x = sum(xs) / len(xs)
            mean_y = sum(ys) / len(ys)
            top = sum((x - mean_x) * (y - mean_y) for x, y in zip(xs, ys))
            bottom = sum((x - mean_x) ** 2 for x in xs)
            slope = top / bottom
            intercept = mean_y - slope * mean_x

            print(f"slope: {slope:.2f}")
            print(f"intercept: {intercept:.2f}")
            print(f"prediction: {slope * new_x + intercept:.2f}")
            """,
            [
                "Start with the mean of `xs` and the mean of `ys`.",
                "The slope is the sum of `(x - mean_x) * (y - mean_y)` divided by the sum of `(x - mean_x) ** 2`.",
                "The intercept is `mean_y - slope * mean_x`.",
            ],
            [
                Show("1 2 3 4 5\n52 55 61 64 68\n6\n", "slope: 4.10\nintercept: 47.70\nprediction: 72.30"),
                Hide("0 2 4 6\n20 16 13 7\n3\n", "slope: -2.10\nintercept: 20.30\nprediction: 14.00"),
            ]),

        Task("machine-learning", "gradient-descent", "Step downhill", Difficulty.Intermediate,
            """
            Train the line `y = w * x + b` with **gradient descent** on the mean squared error.

            The input has three lines: the `x` values, the `y` values, and the learning rate
            followed by the number of steps. Start with `w = 0` and `b = 0`, take that many steps,
            and print the result with three decimals:

            ```text
            w: 2.046
            b: 0.865
            mse: 0.003
            ```
            """,
            """
            xs = [float(v) for v in input().split()]
            ys = [float(v) for v in input().split()]
            rate_text, steps_text = input().split()
            rate = float(rate_text)
            steps = int(steps_text)
            n = len(xs)

            w = 0.0
            b = 0.0
            for _ in range(steps):
                errors = [w * x + b - y for x, y in zip(xs, ys)]
                # TODO: compute both gradients and update w and b

            mse = sum((w * x + b - y) ** 2 for x, y in zip(xs, ys)) / n
            print(f"w: {w:.3f}")
            print(f"b: {b:.3f}")
            print(f"mse: {mse:.3f}")
            """,
            """
            xs = [float(v) for v in input().split()]
            ys = [float(v) for v in input().split()]
            rate_text, steps_text = input().split()
            rate = float(rate_text)
            steps = int(steps_text)
            n = len(xs)

            w = 0.0
            b = 0.0
            for _ in range(steps):
                errors = [w * x + b - y for x, y in zip(xs, ys)]
                grad_w = 2 * sum(e * x for e, x in zip(errors, xs)) / n
                grad_b = 2 * sum(errors) / n
                w -= rate * grad_w
                b -= rate * grad_b

            mse = sum((w * x + b - y) ** 2 for x, y in zip(xs, ys)) / n
            print(f"w: {w:.3f}")
            print(f"b: {b:.3f}")
            print(f"mse: {mse:.3f}")
            """,
            [
                "`errors` already holds `prediction - truth` for every example.",
                "The gradient for `w` is `2 * sum(e * x) / n`, and for `b` it is `2 * sum(errors) / n`.",
                "Update with `w -= rate * grad_w`, and the same for `b`.",
            ],
            [
                Show("1 2 3 4\n3 5 7 9\n0.05 50\n", "w: 2.046\nb: 0.865\nmse: 0.003"),
                Hide("0 1 2 3 4\n10 8 7 5 2\n0.1 50\n", "w: -1.744\nb: 9.754\nmse: 0.287"),
            ]),

        Task("machine-learning", "logistic-regression", "Pass or fail", Difficulty.Intermediate,
            """
            A trained logistic regression model has a weight `w` and a bias `b`. Use it to decide
            who passes.

            The input has three lines: `w` and `b`, the threshold, and the hours studied by a
            number of students. For each student, print the hours as given, the probability with
            two decimals, and `pass` if the probability is at least the threshold, otherwise `fail`:

            ```text
            2 0.27 fail
            3 0.62 pass
            4 0.88 pass
            ```
            """,
            """
            import math

            w, b = [float(v) for v in input().split()]
            threshold = float(input())

            for hours in input().split():
                z = w * float(hours) + b
                p = z  # TODO: turn the score into a probability
                label = "pass"  # TODO: compare with the threshold
                print(hours, f"{p:.2f}", label)
            """,
            """
            import math

            w, b = [float(v) for v in input().split()]
            threshold = float(input())

            for hours in input().split():
                z = w * float(hours) + b
                p = 1 / (1 + math.exp(-z))
                label = "pass" if p >= threshold else "fail"
                print(hours, f"{p:.2f}", label)
            """,
            [
                "The sigmoid function is `1 / (1 + math.exp(-z))`.",
                "Use `p >= threshold`, not a fixed 0.5.",
            ],
            [
                Show("1.5 -4\n0.5\n2 3 4\n", "2 0.27 fail\n3 0.62 pass\n4 0.88 pass"),
                Hide("0.8 -3\n0.7\n1 4 5 8\n", "1 0.10 fail\n4 0.55 fail\n5 0.73 pass\n8 0.97 pass"),
            ]),
    ];
}
