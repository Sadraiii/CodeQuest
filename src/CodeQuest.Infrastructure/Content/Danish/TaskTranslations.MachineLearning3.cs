namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> MachineLearning3 = new()
    {
        ["machine-learning.measuring-models"] = new(
            "Bedøm spamfilteret",
            """
            Bedøm et filter ud fra dets forudsigelser. Første linje indeholder de rigtige svar, anden linje det, modellen forudsagde, adskilt af mellemrum. `1` betyder spam (positiv), `0` betyder ikke spam.

            For dette input:

            ```text
            1 1 1 0 0 0 0 0 0 0
            1 1 0 1 0 0 0 0 0 0
            ```

            skal du udskrive de fire antal og derefter accuracy, precision og recall med to decimaler:

            ```text
            TP=2 FP=1 FN=1 TN=6
            accuracy: 0.80
            precision: 0.67
            recall: 0.67
            ```

            Hvis precision eller recall ville dividere med nul, så udskriv `0.00` for den.
            """,
            [
                "Gå de to lister igennem sammen med `zip(actual, predicted)`. Værdierne er strenge, så sammenlign med `\"1\"`.",
                "Precision er `tp / (tp + fp)`, og recall er `tp / (tp + fn)`.",
                "Et betinget udtryk kan beskytte divisionen: `tp / (tp + fp) if tp + fp else 0`.",
            ]),

        ["machine-learning.overfitting"] = new(
            "Vælg straffen",
            """
            Vælg den bedste `lambda` til linjen `y = w * x` med en L2-straf.

            Inputtet har fem linjer med tal: x i træningsdata, y i træningsdata, x i valideringsdata, y i valideringsdata og de lambda-værdier, der skal prøves. For hver lambda:

            1. tilpas `w = sum(x * y) / (sum(x * x) + lambda)` på **træningsdata**
            2. mål mean squared error på **valideringsdata**

            Nævn til sidst den lambda, der giver den laveste valideringsfejl (i testene er der altid præcis én). Udskriv `w` og fejlen med to decimaler. For dette input:

            ```text
            1 2 3
            3 5 6.5
            1.5 2.5 4
            3 5.2 7.9
            0 2 20
            ```

            skal du udskrive:

            ```text
            lambda=0 w=2.32 val=0.84
            lambda=2 w=2.03 val=0.02
            lambda=20 w=0.96 val=8.99
            best lambda: 2
            ```

            Udskriv hver lambda, præcis som den blev skrevet.
            """,
            [
                "Straffen ændrer kun nævneren: læg `lam` til summen af de kvadrerede x-værdier.",
                "Mean squared error er gennemsnittet af `(y - w * x) ** 2` over parrene i valideringsdata.",
                "Hav to variabler, den bedste lambda indtil nu og dens fejl, og udskift dem, når du finder en lavere fejl.",
            ]),

        ["machine-learning.decision-trees"] = new(
            "Find det bedste spørgsmål",
            """
            Find det første spørgsmål, et beslutningstræ ville stille om én talfeature.

            Første linje indeholder værdierne (hele tal, i vilkårlig rækkefølge), anden linje hver værdis label. Prøv en grænse midt mellem hvert par af **forskellige** naboværdier. Send eksempler med `value <= threshold` til venstre og resten til højre. Den bedste grænse giver den laveste vægtede Gini impurity. I testene er der altid præcis én bedste. Udskriv grænsen med én decimal og de to impurity-værdier med tre.

            For dette input:

            ```text
            1 2 3 4 5 6 7
            no no no yes no yes yes
            ```

            skal du udskrive:

            ```text
            gini before: 0.490
            split: value <= 3.5
            gini after: 0.214
            ```
            """,
            [
                "`sorted(set(values))` giver de forskellige værdier i rækkefølge, og `zip(distinct, distinct[1:])` giver hvert par af naboer.",
                "Byg hver side med en comprehension over `zip(values, labels)`, så hver label følger sin værdi.",
                "Den vægtede impurity er `(len(left) * gini(left) + len(right) * gini(right)) / len(labels)`.",
            ]),
    };
}
