namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> Algorithms2 = new()
    {
        ["algorithms.hashing"] = new(
            "Par der giver prisen",
            """
            En købmand vil have to forskellige mønter fra bunken, der tilsammen giver præcis prisen.

            Input: én linje `n price`. Koden, du får udleveret, bygger bunken med `n` mønter.

            Udskriv, hvor mange par af positioner `i < j` der har `coins[i] + coins[j] == price`. At prøve alle par er for
            langsomt. Husk det, du allerede har set, i en dictionary.

            ```text
            8 217
            ```

            ```text
            4
            ```
            """,
            [
                "Gå mønterne igennem én gang. For hver mønt er den makker, den skal bruge, `price - coin`.",
                "Hold en dictionary fra møntværdi til, hvor mange gange du har set den. Læg makkerens antal til, og registrér så mønten.",
            ]),

        ["algorithms-hashing-csharp"] = new(
            "Par der giver prisen (C#)",
            """
            En købmand vil have to forskellige mønter fra bunken, der tilsammen giver præcis prisen.

            Input: én linje `n price`. Koden, du får udleveret, bygger bunken med `n` mønter.

            Udskriv, hvor mange par af positioner `i < j` der har `coins[i] + coins[j] == price`. At prøve alle par er for
            langsomt. Husk det, du allerede har set, i en dictionary.

            ```text
            8 217
            ```

            ```text
            4
            ```
            """,
            [
                "Gå mønterne igennem én gang. For hver mønt er den makker, den skal bruge, `price - coin`.",
                "Hold en `Dictionary<int, int>` fra møntværdi til, hvor mange gange du har set den. `GetValueOrDefault` giver 0 for en ny.",
            ]),

        ["algorithms.stacks-and-queues"] = new(
            "Det næste højere tårn",
            """
            Tårne står på række. Find for hvert tårn det første **højere** tårn til højre, og hvor mange skridt der er derhen.

            Input: én linje `n`. Koden, du får udleveret, bygger højderne.

            Udskriv summen af alle afstandene. Et tårn uden et højere til højre tæller 0. At gå mod højre fra hvert tårn
            er for langsomt. Hold en stak med de tårne, der stadig venter på et højere.

            ```text
            8
            ```

            ```text
            12
            ```
            """,
            [
                "Læg positioner på stakken, ikke højder.",
                "Når et nyt tårn er højere end det øverste på stakken, så pop det, og læg forskellen i positioner til.",
            ]),

        ["algorithms-stacks-and-queues-csharp"] = new(
            "Det næste højere tårn (C#)",
            """
            Tårne står på række. Find for hvert tårn det første **højere** tårn til højre, og hvor mange skridt der er derhen.

            Input: én linje `n`. Koden, du får udleveret, bygger højderne.

            Udskriv summen af alle afstandene. Et tårn uden et højere til højre tæller 0. At gå mod højre fra hvert tårn
            er for langsomt. Hold en stak med de tårne, der stadig venter på et højere.

            ```text
            8
            ```

            ```text
            12
            ```
            """,
            [
                "Læg positioner på stakken, ikke højder.",
                "Når et nyt tårn er højere end det øverste på stakken, så pop det, og læg forskellen i positioner til.",
            ]),

        ["algorithms.linked-lists"] = new(
            "Marchordenen",
            """
            Helte slutter sig til en marchkolonne. Helt 0 marcherer først alene. Derefter træder hver helt `i` fra 1 til
            `n - 1` ind **lige bag** en helt, der allerede står der, nemlig den, den udleverede kode kalder `ahead`. Til sidst går alle helte, hvis nummer kan
            deles med 3, undtagen helt 0.

            Input: én linje `n`.

            Udskriv, hvor mange helte der er tilbage, og derefter de første fem af dem, forfra og bagud. At søge efter en
            helt i en liste er for langsomt. Giv hver helt et link til den bagved og et til den foran.

            ```text
            10
            ```

            ```text
            7
            0 1 8 2 7
            ```
            """,
            [
                "Hold `after[h]` og `before[h]` for hver helt, med `None` i enderne.",
                "For at fjerne en helt kobler du den foran sammen med den bagved. Intet andet flytter sig.",
            ]),

        ["algorithms-linked-lists-csharp"] = new(
            "Marchordenen (C#)",
            """
            Helte slutter sig til en marchkolonne. Helt 0 marcherer først alene. Derefter træder hver helt `i` fra 1 til
            `n - 1` ind **lige bag** en helt, der allerede står der, nemlig den, den udleverede kode kalder `ahead`. Til sidst går alle helte, hvis nummer kan
            deles med 3, undtagen helt 0.

            Input: én linje `n`.

            Udskriv, hvor mange helte der er tilbage, og derefter de første fem af dem, forfra og bagud. At søge efter en
            helt i en liste er for langsomt. Giv hver helt et link til den bagved og et til den foran.

            ```text
            10
            ```

            ```text
            7
            0 1 8 2 7
            ```
            """,
            [
                "`LinkedList<int>` er lige til at bruge. Gem hver helts `LinkedListNode<int>` i et array.",
                "`AddAfter(node, value)` og `Remove(node)` tager lige kort tid, uanset hvor lang kolonnen er.",
            ]),
    };
}
