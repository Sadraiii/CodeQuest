namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> MachineLearning1 = new()
    {
        ["machine-learning.what-is-machine-learning"] = new(
            "Lær grænsen",
            """
            Et orakel har målt lyset fra stjerner, det allerede kender. Lær en regel af de eksempler.

            Input: første linje har målinger fra dværgstjerner, anden linje målinger fra kæmpestjerner
            (dværge lyser i gennemsnit svagere), og tredje linje har nye målinger, der skal klassificeres.

            Grænsen ligger midt mellem de to gennemsnit. Udskriv den med to decimaler og derefter én linje for
            hver ny måling: `giant`, hvis den er over grænsen, ellers `dwarf`.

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
            [
                "Gennemsnittet af en liste er `sum(values) / len(values)`.",
                "Midt mellem to tal ligger deres sum divideret med 2.",
            ]),

        ["machine-learning.data-and-splits"] = new(
            "Del først, skalér bagefter",
            """
            Læs én linje med hele tal. De er allerede blandet. De første tre fjerdedele
            (`len(values) * 3 // 4`) er træningsdata, og resten er testdata.

            Skalér testværdierne med `(x - low) / (high - low)`, hvor `low` og `high` er den mindste og den
            største værdi i **træningsdataene**. Udskriv:

            ```text
            10 20 30 40 50 60 70 20
            ```

            ```text
            Train: 6, test: 2
            Low: 10, high: 60
            Scaled test: 1.20 0.20
            ```

            En skaleret testværdi kan godt være over 1 eller under 0. Det er helt fint.
            """,
            [
                "Se på, hvilken liste `low` og `high` bliver beregnet ud fra.",
                "Alt, der er lært af data, også et minimum, skal komme fra træningsdataene alene.",
            ]),

        ["machine-learning.nearest-neighbours"] = new(
            "Spørg k naboer",
            """
            Klassificér en ny fugleobservation med k nearest neighbours.

            Input: `k`, derefter antallet af kendte observationer `n`, så `n` linjer `x y label` og til sidst
            det nye punkt `x y`. Udskriv afstandene til de `k` nærmeste observationer, mindste først, og den
            label, de fleste af dem har.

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

            `k` er ulige, der er kun to labels, og ingen afstande er ens.
            """,
            [
                "Når listen er sorteret efter afstand, er de første `k` elementer naboerne: brug en slice.",
                "`Counter(...).most_common(1)[0][0]` giver den label, der har flest stemmer.",
            ]),
    };
}
