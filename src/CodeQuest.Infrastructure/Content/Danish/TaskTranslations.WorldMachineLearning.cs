namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> WorldMachineLearning = new()
    {
        ["world.machine-learning.one-lap"] = new(
            "Én runde",
            """
            Epoch tager den samme runde hver gang, og det her program tager den forkert: det flytter `w` efter hvert eneste punkt i stedet for én gang pr. skridt. Ret det.

            Træn `y = w * x` med gradient descent, og start med `w = 0`. I hvert skridt er gradienten gennemsnittet af `2 * (w * x - y) * x` over **alle** punkter, og derefter `w -= rate * gradient`.

            Input: en linje med `x`-værdier, en linje med `y`-værdier (lige så mange som `x`-værdierne) og en linje med learning rate og antallet af skridt (mindst 1).

            Efter hvert skridt skal du udskrive `step N: w W, loss L`, hvor `L` er mean squared error med det nye `w`. Brug tre decimaler til `W` og `L`. En for stor learning rate får tallene til at vokse; udskriv dem som normalt.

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
            [
                "Hvor mange gange ændrer `w` sig lige nu i ét skridt?",
                "Gradienten kræver, at alle punkter måles med det samme `w`.",
                "Læg først `2 * (w * x - y) * x` sammen for alle punkter, divider med antallet, og ændr først derefter `w` én gang.",
            ]),

        ["world.machine-learning.keep-some"] = new(
            "Gem noget til senere",
            """
            Det her program skalerer dataene flot, men det kigger på testrækkerne imens, så scoren bliver løgn. Ret det, så testrækkerne holdes adskilt.

            Input: en linje `n k` og derefter `n` rækker med tal. Alle rækker har lige mange kolonner. Rækkerne er allerede blandet: de **sidste** `k` rækker er testdata, og resten er træningsdata (`k` er mindst 1 og mindre end `n`).

            For hver kolonne beregner du middelværdien og populationens standardafvigelse (`statistics.pstdev`) ud fra træningsdataene alene og udskriver `column C: mean M, std S`, hvor kolonnerne tælles fra 1. Udskriv derefter hver testrække skaleret med `(x - mean) / std`, med mellemrum mellem værdierne. Hvis en kolonnes `std` er 0, er dens skalerede værdier `0.00`. Brug to decimaler overalt.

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
            [
                "Hvilke rækker indgår i middelværdierne og standardafvigelserne?",
                "Opdelingen er der allerede. Bliver den brugt, før tallene beregnes?",
                "Alt, der er lært af data, både middelværdi og `std`, skal komme fra `train`. Testrækkerne får det kun anvendt.",
            ]),

        ["world.machine-learning.stop-in-time"] = new(
            "Stop i tide",
            """
            Epoch træner en model, og scoren på nye data er holdt op med at blive bedre. Skriv den early stopping, der siger, hvornår det er tid til at stoppe.

            Input: en linje med `patience` og derefter en linje med valideringsloss for hver epoch i rækkefølge. Epochs tælles fra 1.

            En epoch er kun en forbedring, hvis dens loss er **lavere** end den bedste hidtil (den første epoch er altid en forbedring). Stop lige efter den epoch, der giver `patience` epochs i træk uden forbedring. En forbedring starter tællingen forfra. Sker det aldrig, stopper du efter den sidste epoch.

            Udskriv den epoch, du stoppede efter, den bedste epoch og dens loss med tre decimaler. Loss efter stoppet tæller ikke, heller ikke hvis den er lavere.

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
            [
                "Hvad skal du huske fra den ene epoch til den næste?",
                "Gem den bedste loss, dens epoch og hvor mange epochs du har ventet siden.",
                "Loop med `enumerate(losses, 1)`: en lavere loss gemmer epochen og sætter ventetiden til 0, alt andet lægger 1 til, og `break`, når ventetiden når `patience`.",
            ]),

        ["world.machine-learning.secret"] = new(
            "Spørg naboerne",
            """
            Klassificér med k nearest neighbours, og lad et valideringssæt vælge `k`.

            Input i denne rækkefølge:

            - en linje med de værdier af `k`, der skal prøves, alle forskellige og i vilkårlig rækkefølge
            - antallet af træningspunkter og derefter en linje `x y label` for hvert
            - antallet af valideringspunkter og derefter en linje `x y label` for hvert
            - antallet af nye punkter og derefter en linje `x y` for hvert

            Koordinaterne er hele tal, afstanden måles i lige linje (`math.dist`), og intet `k` er større end antallet af træningspunkter.

            De `k` nærmeste træningspunkter stemmer med deres labels. Uafgjort afgøres sådan:

            - To træningspunkter lige langt væk: det, der står **først** i input, tæller som det nærmeste.
            - To labels med lige mange stemmer: den label, der hører til den nærmeste nabo blandt de lige labels, vinder.

            For hvert `k`, i den givne rækkefølge, udskriver du `k=K: C/V`, hvor `C` af de `V` valideringspunkter fik den rigtige label. Udskriv derefter `best k: K`: det `k` med flest rigtige, og det **mindste** `k`, hvis flere står lige. Udskriv til sidst labelen for hvert nyt punkt med det bedste `k`.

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
            [
                "Kan du skrive én funktion, der forudsiger labelen for et punkt med et givet `k`, og genbruge den?",
                "`sorted` beholder ens elementer i deres oprindelige rækkefølge. Hvad gør `Counter.most_common` ved lige mange?",
                "Tæl de rigtige forudsigelser på valideringssættet for hvert `k`, og vælg så med `min` og en key med (minus scoren, `k`).",
            ]),
    };
}
