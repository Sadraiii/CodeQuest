namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> MachineLearning2 = new()
    {
        ["machine-learning.linear-regression"] = new(
            "Tilpas linjen",
            """
            Tilpas en ret linje med **mindste kvadraters metode**, og brug den til at forudsige.

            Input har tre linjer: `x`-værdierne, `y`-værdierne (begge adskilt af mellemrum)
            og ét nyt `x`. Udskriv hældningen, skæringen og forudsigelsen for det nye `x`,
            hver med to decimaler:

            ```text
            slope: 4.10
            intercept: 47.70
            prediction: 72.30
            ```
            """,
            [
                "Start med gennemsnittet af `xs` og gennemsnittet af `ys`.",
                "Hældningen er summen af `(x - mean_x) * (y - mean_y)` divideret med summen af `(x - mean_x) ** 2`.",
                "Skæringen er `mean_y - slope * mean_x`.",
            ]),

        ["machine-learning.gradient-descent"] = new(
            "Skridt ned ad bakken",
            """
            Træn linjen `y = w * x + b` med **gradient descent** på mean squared error.

            Input har tre linjer: `x`-værdierne, `y`-værdierne og learning rate efterfulgt af
            antallet af skridt. Start med `w = 0` og `b = 0`, tag så mange skridt, og udskriv
            resultatet med tre decimaler:

            ```text
            w: 2.046
            b: 0.865
            mse: 0.003
            ```
            """,
            [
                "`errors` indeholder allerede `forudsigelse - facit` for hvert eksempel.",
                "Gradienten for `w` er `2 * sum(e * x) / n`, og for `b` er den `2 * sum(errors) / n`.",
                "Opdatér med `w -= rate * grad_w`, og gør det samme for `b`.",
            ]),

        ["machine-learning.logistic-regression"] = new(
            "Bestået eller dumpet",
            """
            En trænet model med logistisk regression har en vægt `w` og en bias `b`. Brug den til at
            afgøre, hvem der består.

            Input har tre linjer: `w` og `b`, tærsklen og det antal timer, nogle elever har læst.
            For hver elev udskriver du timerne, som de står, sandsynligheden med to decimaler og
            `pass`, hvis sandsynligheden mindst er tærsklen, ellers `fail`:

            ```text
            2 0.27 fail
            3 0.62 pass
            4 0.88 pass
            ```
            """,
            [
                "Sigmoid-funktionen er `1 / (1 + math.exp(-z))`.",
                "Brug `p >= threshold`, ikke et fast 0.5.",
            ]),
    };
}
