namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> MachineLearning4 = new()
    {
        ["machine-learning.k-means-clustering"] = new(
            "Slå lejrene fast",
            """
            Kør k-means på punkter på et kort. Første linje er `k`. De næste `k` linjer er
            startcentroiderne, og hver linje derefter er et punkt. Hver centroid og hvert punkt skrives som `x y`.

            Gentag disse to trin, indtil centroiderne holder op med at ændre sig:

            1. Giv hvert punkt til den nærmeste centroid (`math.dist`).
            2. Flyt hver centroid til gennemsnittet af sine punkter. En centroid uden punkter bliver, hvor den er.

            Udskriv én linje pr. centroid, i startrækkefølgen: `x y antal`, med x og y med to decimaler.
            `antal` er, hvor mange punkter der hører til den centroid.
            """,
            [
                "Pak grupperingen ind i et `while True:`-loop, og byg grupperne forfra i hver runde.",
                "Den nye centroid er `(gennemsnit af x, gennemsnit af y)`. Behold den gamle, hvis gruppen er tom.",
                "Stop, når den nye liste af centroider er lig den gamle.",
            ]),

        ["machine-learning.neural-networks"] = new(
            "Forward pass",
            """
            Beregn output fra et lille netværk med to inputs, ét skjult lag med ReLU og én
            output-neuron med sigmoid.

            - Første linje er `h`, antallet af skjulte neuroner.
            - De næste `h` linjer er én skjult neuron hver: `w1 w2 bias`.
            - Den næste linje er output-neuronen: `h` vægte og derefter bias.
            - Hver resterende linje er et input: `a b`.

            Udskriv for hvert input outputtet, `1 / (1 + e^-z)`, med tre decimaler.
            """,
            [
                "ReLU er `max(0.0, value)`. Brug den på hver skjult neuron, ikke på outputtet.",
                "Sigmoid er `1 / (1 + math.exp(-z))`.",
            ]),

        ["machine-learning.machine-learning-in-practice"] = new(
            "Tjek hver gruppe",
            """
            En models resultater er logget, én linje hver: `group actual predicted`. En enkelt samlet
            score kan skjule en gruppe, der klarer sig dårligt.

            Udskriv accuracy for hver gruppe (andelen af gruppens linjer, hvor predicted er lig actual) i
            alfabetisk rækkefølge som `group accuracy` med to decimaler. Udskriv derefter `gap` og forskellen
            mellem den bedste og den dårligste accuracy, også med to decimaler. Udskriv til sidst `REVIEW`,
            hvis forskellen er større end 0.10, ellers `OK`.

            For dette input:

            ```text
            south yes no
            north yes yes
            south no no
            north no no
            ```

            skal du udskrive:

            ```text
            north 1.00
            south 0.50
            gap 0.50
            REVIEW
            ```
            """,
            [
                "Saml en liste med `True`/`False` for hver gruppe i en dictionary.",
                "`sum(hits) / len(hits)` er accuracy, fordi `True` tæller som 1.",
                "Brug `sorted(...)` til grupperækkefølgen og `max` minus `min` til forskellen.",
            ]),
    };
}
