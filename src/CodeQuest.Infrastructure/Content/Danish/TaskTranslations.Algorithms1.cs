namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> Algorithms1 = new()
    {
        ["algorithms.counting-steps"] = new(
            "Tæl sammenligningerne",
            """
            Et laug med `n` helte kan hilse på hinanden to og to. Regn to omkostninger ud uden at simulere dem.

            Input: et tal `q` og derefter `q` linjer med ét `n` hver (`n` kan være en milliard).

            For hvert `n` skal du udskrive tre tal: `n` (trinnene for én gennemgang af listen), `n * (n - 1) // 2`
            (sammenligningerne, der skal til for at sammenligne alle par), og hvor mange gange `n` kan halveres med `//`,
            indtil det er 1 (trinnene i en binær søgning).

            ```text
            3
            4
            10
            1
            ```

            ```text
            4 6 2
            10 45 3
            1 0 0
            ```
            """,
            [
                "Et loop over alle par er alt for langsomt til en milliard. Der findes en formel for antallet af par.",
                "Halvering går hurtigt: selv en milliard når 1 efter cirka 30 halveringer, så et `while`-loop er fint.",
            ]),

        ["algorithms-counting-steps-csharp"] = new(
            "Tæl sammenligningerne (C#)",
            """
            Et laug med `n` helte kan hilse på hinanden to og to. Regn to omkostninger ud uden at simulere dem.

            Input: et tal `q` og derefter `q` linjer med ét `n` hver (`n` kan være en milliard).

            For hvert `n` skal du udskrive tre tal: `n` (trinnene for én gennemgang af listen), `n * (n - 1) / 2`
            (sammenligningerne, der skal til for at sammenligne alle par), og hvor mange gange `n` kan halveres med `/`,
            indtil det er 1 (trinnene i en binær søgning).

            ```text
            3
            4
            10
            1
            ```

            ```text
            4 6 2
            10 45 3
            1 0 0
            ```
            """,
            [
                "Et loop over alle par er alt for langsomt til en milliard. Der findes en formel for antallet af par.",
                "Halvering går hurtigt: selv en milliard når 1 efter cirka 30 halveringer, så et `while`-loop er fint.",
            ]),

        ["algorithms.arrays-and-lists"] = new(
            "Summer på et øjeblik",
            """
            Skatmesteren fører `n` daglige indtægter og bliver igen og igen spurgt om summen mellem to dage.

            Input: én linje `n q`. Koden, du får udleveret, bygger indtægterne og spørgsmålene. Hvert spørgsmål
            `(left, right)` beder om `sum(values[left:right])`. Udskriv summen af alle svarene.

            At lægge et udsnit sammen for hvert spørgsmål er for langsomt i de store tests. Læg sammen én gang, og
            besvar så hvert spørgsmål med ét minusstykke.

            ```text
            10 3
            ```

            ```text
            591
            ```
            """,
            [
                "Byg en liste `total`, hvor `total[i]` er summen af de første `i` værdier. Start den med `[0]`.",
                "Summen af `values[left:right]` er `total[right] - total[left]`.",
            ]),

        ["algorithms-arrays-and-lists-csharp"] = new(
            "Summer på et øjeblik (C#)",
            """
            Skatmesteren fører `n` daglige indtægter og bliver igen og igen spurgt om summen mellem to dage.

            Input: én linje `n q`. Koden, du får udleveret, bygger indtægterne og spørgsmålene. Hvert spørgsmål
            `(left, right)` beder om summen af `values[left..right]`. Udskriv summen af alle svarene.

            At lægge et udsnit sammen for hvert spørgsmål er for langsomt i de store tests. Læg sammen én gang, og
            besvar så hvert spørgsmål med ét minusstykke.

            ```text
            10 3
            ```

            ```text
            591
            ```
            """,
            [
                "Byg et array `total`, hvor `total[i]` er summen af de første `i` værdier. Det har én plads mere end `values`.",
                "Summen af `values[left..right]` er `total[right] - total[left]`.",
            ]),

        ["algorithms.searching"] = new(
            "Find det ved at halvere",
            """
            Arkivet har `n` skriftruller med numrene `0, 3, 6, 9, …` i rækkefølge. Besvar `q` forespørgsler på et nummer.

            Input: én linje `n q`. Koden, du får udleveret, bygger den sorterede liste og forespørgslerne.

            Udskriv to tal: hvor mange forespørgsler der blev fundet, og summen af de positioner, de blev fundet på.
            Brug binær søgning. At lede fra listens start er for langsomt i de store tests.

            ```text
            5 8
            ```

            ```text
            3 7
            ```
            """,
            [
                "Hold `low` og `high` omkring den del, der stadig kan indeholde tallet, og se på midten.",
                "Pythons `bisect.bisect_left(values, x)` giver den første position, hvor `x` kan stå. Tjek, hvad der står der.",
            ]),

        ["algorithms-searching-csharp"] = new(
            "Find det ved at halvere (C#)",
            """
            Arkivet har `n` skriftruller med numrene `0, 3, 6, 9, …` i rækkefølge. Besvar `q` forespørgsler på et nummer.

            Input: én linje `n q`. Koden, du får udleveret, bygger den sorterede liste og forespørgslerne.

            Udskriv to tal: hvor mange forespørgsler der blev fundet, og summen af de positioner, de blev fundet på.
            Brug binær søgning. At lede fra listens start er for langsomt i de store tests.

            ```text
            5 8
            ```

            ```text
            3 7
            ```
            """,
            [
                "Hold `low` og `high` omkring den del, der stadig kan indeholde tallet, og se på midten.",
                "`Array.BinarySearch(values, x)` giver positionen for `x`, eller et negativt tal, når det mangler.",
            ]),

        ["algorithms.sorting"] = new(
            "Hvor usorteret er den?",
            """
            Et par står **forkert**, når et større tal står før et mindre. Tæl de par.

            Input: én linje `n`. Koden, du får udleveret, bygger `n` tal.

            Udskriv antallet af forkerte par. At sammenligne alle par er for langsomt. Merge sort kan tælle dem, mens den
            sorterer: når det næste tal kommer fra højre halvdel, overhaler det alt, der er tilbage i venstre halvdel.

            ```text
            6
            ```

            ```text
            6
            ```
            """,
            [
                "Skriv en funktion, der returnerer både den sorterede liste og antallet af forkerte par i den.",
                "Når du fletter og tager fra højre halvdel, så læg `len(left) - i` til tælleren.",
            ]),

        ["algorithms-sorting-csharp"] = new(
            "Hvor usorteret er den? (C#)",
            """
            Et par står **forkert**, når et større tal står før et mindre. Tæl de par.

            Input: én linje `n`. Koden, du får udleveret, bygger `n` tal.

            Udskriv antallet af forkerte par. At sammenligne alle par er for langsomt. Merge sort kan tælle dem, mens den
            sorterer: når det næste tal kommer fra højre halvdel, overhaler det alt, der er tilbage i venstre halvdel.

            ```text
            6
            ```

            ```text
            6
            ```
            """,
            [
                "Skriv en metode, der sorterer en del af arrayet og returnerer antallet af forkerte par i den.",
                "Når du fletter og tager fra højre halvdel, så læg antallet af elementer, der stadig venter i venstre halvdel, til.",
            ]),
    };
}
