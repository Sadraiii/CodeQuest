namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> MachineLearningDeep = new()
    {
        ["machine-learning.cross-validation"] = new(
            "Skiftes til at være test",
            """
            Den første linje er `k`. Den anden linje er en liste af tal, rækkernes målværdier.

            For fold `i` (fra 0) er testrækkerne positionerne `i`, `i + k`, `i + 2k` og så videre. "Modellen"
            forudsiger gennemsnittet af træningsværdierne. Et folds score er den gennemsnitlige absolutte fejl
            på dets testrækker.

            Udskriv en linje `Fold i: score` for hvert fold og derefter `Mean: score` med to decimaler.
            """,
            [
                "En række er i testfoldet, når `position % k == i`.",
                "Regn gættet ud inde i løkken, kun ud fra træningsrækkerne.",
                "Brug `enumerate` til at få hver rækkes position.",
            ]),

        ["machine-learning.ensembles"] = new(
            "Boost stubbene",
            """
            Den første linje rummer `x`-værdierne og den anden målværdierne `y`. Den tredje linje er antallet
            af runder.

            Start med at forudsige gennemsnittet af `y`. Tag i hver runde fejlene (`y` minus forudsigelsen), find
            den opdeling `x <= t` (hvor `t` er en af x-værdierne undtagen den største), hvis to gruppegennemsnit
            passer til fejlene med den mindste kvadrerede fejl, og læg **halvdelen** af gruppens gennemsnit til
            hver forudsigelse.

            Udskriv efter hver runde `Round n: split t` og til sidst `Predictions:` efterfulgt af
            forudsigelserne med to decimaler.
            """,
            [
                "Skriv en funktion, der giver den kvadrerede fejl for én opdeling.",
                "`min(candidates, key=...)` vælger opdelingen med den mindste fejl.",
                "`means[x > t]` vælger venstre gennemsnit ved False og højre ved True. Gang det med 0.5.",
            ]),

        ["machine-learning.naive-bayes"] = new(
            "Spam eller ham",
            """
            Den første linje er antallet af træningsbeskeder. Hver træningslinje er en label (`spam` eller
            `ham`) efterfulgt af ord. Den sidste linje er en ny besked.

            Giv hver label scoren `log(beskeder med den label / alle beskeder)` plus, for hvert ord i den nye
            besked, `log((antal gange ordet forekommer under den label + 1) / (ord under den label +
            ordforrådets størrelse))`. Ordforrådet er alle forskellige ord i træningsbeskederne.

            Udskriv den label, der har den højeste score.
            """,
            [
                "Tæl beskederne pr. label, mens du læser dem: Det giver startscoren.",
                "`math.log` laver produktet om til en sum.",
                "Læg 1 til hver ordoptælling og ordforrådets størrelse til antallet af ord.",
            ]),

        ["machine-learning.principal-components"] = new(
            "Find hovedretningen",
            """
            Den første linje rummer `x`-værdierne og den anden `y`-værdierne for nogle punkter.

            Centrér begge. Varianserne er `a = mean(x²)` og `c = mean(y²)` af de centrerede værdier, og
            kovariansen er `b = mean(x·y)`. Den største varians i nogen retning er

            ```text
            top = (a + c) / 2 + sqrt(((a - c) / 2)² + b²)
            ```

            Udskriv `Explained: p%`, hvor `p` er `top / (a + c)` i procent med én decimal.
            """,
            [
                "Træk gennemsnittet af `x` fra hvert `x`, og gør det samme for `y`.",
                "Kovariansen ganger de centrerede værdier parvis.",
                "Brug `math.sqrt` til kvadratroden i formlen.",
            ]),

        ["machine-learning.attention-and-embeddings"] = new(
            "Vær opmærksom",
            """
            Den første linje er en query: tal adskilt af mellemrum. Den anden linje er antallet af ord. Hver
            ordlinje er et ord efterfulgt af dets key (lige så mange tal som queryen).

            Et ords score er prikproduktet af query og key divideret med kvadratroden af antallet af værdier i
            queryen. Brug softmax på scorerne, og udskriv `ord vægt` for hvert ord med to decimaler og derefter
            `Focus:` og ordet med den største vægt (det første ved lige store vægte).
            """,
            [
                "Divider hvert prikprodukt med `math.sqrt(len(query))`.",
                "Softmax er `math.exp(score)` divideret med summen af dem alle.",
                "`weights.index(max(weights))` giver positionen for den største vægt.",
            ]),
    };
}
