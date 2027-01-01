namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> Algorithms3 = new()
    {
        ["algorithms.recursion"] = new(
            "Tårnets træk nummer k",
            """
            Hanois tårne: flyt `n` skiver fra pind `A` til pind `C`, én ad gangen og aldrig en større skive oven på en mindre.
            Den korteste løsning tager `2 ** n - 1` træk.

            Input: et tal `q` og derefter `q` linjer `n k`. Udskriv for hver linje træk nummer `k` (talt fra 1) som `from to`.

            `n` kan være 60, så det ville tage en evighed at lave alle trækkene. Brug rekursionens form: det midterste træk
            flytter den største skive, og på hver side af det ligger et mindre tårn.

            ```text
            3
            2 1
            2 2
            2 3
            ```

            ```text
            A B
            A C
            B C
            ```
            """,
            [
                "Det midterste træk er nummer `2 ** (n - 1)` og går fra startpinden til målpinden.",
                "Før midten flytter du `n - 1` skiver fra start til hjælpepinden. Efter midten fra hjælpepinden til målet, og `k` bliver mindre med midtertallet.",
            ]),

        ["algorithms-recursion-csharp"] = new(
            "Tårnets træk nummer k (C#)",
            """
            Hanois tårne: flyt `n` skiver fra pind `A` til pind `C`, én ad gangen og aldrig en større skive oven på en mindre.
            Den korteste løsning tager `(1L << n) - 1` træk.

            Input: et tal `q` og derefter `q` linjer `n k`. Udskriv for hver linje træk nummer `k` (talt fra 1) som `from to`.

            `n` kan være 60, så det ville tage en evighed at lave alle trækkene. Brug rekursionens form: det midterste træk
            flytter den største skive, og på hver side af det ligger et mindre tårn.

            ```text
            3
            2 1
            2 2
            2 3
            ```

            ```text
            A B
            A C
            B C
            ```
            """,
            [
                "Det midterste træk er nummer `1L << (n - 1)` og går fra startpinden til målpinden.",
                "Før midten flytter du `n - 1` skiver fra start til hjælpepinden. Efter midten fra hjælpepinden til målet, og `k` bliver mindre med midtertallet.",
            ]),

        ["algorithms.trees"] = new(
            "Lad et søgetræ vokse",
            """
            Plant tal i et binært søgetræ ét ad gangen: mindre går til venstre, større går til højre, og et tal, der
            allerede er der, springes over.

            Input: én linje `n`. Koden, du får udleveret, bygger de `n` tal.

            Udskriv tre ting på én linje: hvor mange forskellige tal der er i træet, højden (antallet af knuder på den
            længste vej ned fra roden) og antallet af blade.

            ```text
            5
            ```

            ```text
            5 4 2
            ```
            """,
            [
                "Gem børnene i to dictionaries, `left` og `right`, eller lav en lille `Node`-klasse.",
                "Notér hver knudes dybde, når du tilføjer den. Den største dybde er højden, og et blad har ingen børn.",
            ]),

        ["algorithms-trees-csharp"] = new(
            "Lad et søgetræ vokse (C#)",
            """
            Plant tal i et binært søgetræ ét ad gangen: mindre går til venstre, større går til højre, og et tal, der
            allerede er der, springes over.

            Input: én linje `n`. Koden, du får udleveret, bygger de `n` tal.

            Udskriv tre ting på én linje: hvor mange forskellige tal der er i træet, højden (antallet af knuder på den
            længste vej ned fra roden) og antallet af blade.

            ```text
            5
            ```

            ```text
            5 4 2
            ```
            """,
            [
                "Gem børnene i to dictionaries, `left` og `right`, eller lav en lille `Node`-klasse.",
                "Notér hver knudes dybde, når du tilføjer den. Den største dybde er højden, og et blad har ingen børn.",
            ]),

        ["algorithms.heaps"] = new(
            "Smed kæden",
            """
            Smeden svejser `n` kædestykker sammen til ét. At svejse to stykker koster summen af deres længder og giver ét
            stykke med den længde.

            Input: én linje `n`. Koden, du får udleveret, bygger længderne.

            Udskriv den laveste samlede pris. Svejs altid de to korteste stykker først. En heap giver dig hurtigt det korteste.

            ```text
            5
            ```

            ```text
            7068
            ```
            """,
            [
                "`heapq.heapify(lengths)` gør listen til en heap, og `heapq.heappop` tager den mindste.",
                "Pop to, læg deres sum til prisen, og push summen tilbage.",
            ]),

        ["algorithms-heaps-csharp"] = new(
            "Smed kæden (C#)",
            """
            Smeden svejser `n` kædestykker sammen til ét. At svejse to stykker koster summen af deres længder og giver ét
            stykke med den længde.

            Input: én linje `n`. Koden, du får udleveret, bygger længderne.

            Udskriv den laveste samlede pris. Svejs altid de to korteste stykker først. En heap giver dig hurtigt det korteste.

            ```text
            5
            ```

            ```text
            7068
            ```
            """,
            [
                "`PriorityQueue<long, long>` er en heap: `Enqueue(item, priority)`, og `Dequeue()` tager den mindste prioritet.",
                "Tag to ud, læg deres sum til prisen, og læg summen tilbage.",
            ]),

        ["algorithms.graph-search"] = new(
            "Ud af labyrinten",
            """
            Du står i feltet øverst til venstre i et gitter, og udgangen er feltet nederst til højre. Du kan gå op, ned, til
            venstre eller til højre, men ikke ind i en mur.

            Input: én linje `rows cols a b m`. Feltet `(r, c)` er en mur, når `(r * a + c * b) % m == 0`, bortset fra start
            og udgang.

            Udskriv det mindste antal skridt til udgangen, eller `no way`. Breadth-first search finder det.

            ```text
            4 5 1 2 5
            ```

            ```text
            7
            ```
            """,
            [
                "Brug en `deque` som kø, og husk afstanden til hvert felt, du har set.",
                "Tag forfra i køen, se på de fire naboer, og læg de nye bagest.",
            ]),

        ["algorithms-graph-search-csharp"] = new(
            "Ud af labyrinten (C#)",
            """
            Du står i feltet øverst til venstre i et gitter, og udgangen er feltet nederst til højre. Du kan gå op, ned, til
            venstre eller til højre, men ikke ind i en mur.

            Input: én linje `rows cols a b m`. Feltet `(r, c)` er en mur, når `(r * a + c * b) % m == 0`, bortset fra start
            og udgang.

            Udskriv det mindste antal skridt til udgangen, eller `no way`. Breadth-first search finder det.

            ```text
            4 5 1 2 5
            ```

            ```text
            7
            ```
            """,
            [
                "Brug en `Queue<(int, int)>`, og husk afstanden til hvert felt, du har set.",
                "Tag forfra i køen, se på de fire naboer, og læg de nye bagest.",
            ]),

        ["algorithms.shortest-paths"] = new(
            "Den billigste vej",
            """
            `n` landsbyer er nummereret fra 0. Ensrettede veje forbinder dem, hver med en told. Koden, du får udleveret,
            bygger vejene.

            Input: én linje `n`. Udskriv den laveste samlede told fra landsby 0 til landsby `n - 1`.

            En vej med få skridt er ikke altid billig. Dijkstras algoritme med en heap finder den laveste told.

            ```text
            10
            ```

            ```text
            40
            ```
            """,
            [
                "Hold den bedste kendte told for hver landsby og en heap med `(told, landsby)`.",
                "Pop den billigste. Er den dårligere end den bedste, du allerede har til landsbyen, så spring den over.",
            ]),

        ["algorithms-shortest-paths-csharp"] = new(
            "Den billigste vej (C#)",
            """
            `n` landsbyer er nummereret fra 0. Ensrettede veje forbinder dem, hver med en told. Koden, du får udleveret,
            bygger vejene.

            Input: én linje `n`. Udskriv den laveste samlede told fra landsby 0 til landsby `n - 1`.

            En vej med få skridt er ikke altid billig. Dijkstras algoritme med en heap finder den laveste told.

            ```text
            10
            ```

            ```text
            40
            ```
            """,
            [
                "Hold den bedste kendte told for hver landsby og en `PriorityQueue<int, long>` med landsbyer efter told.",
                "Tag den billigste. Er den dårligere end den bedste, du allerede har til landsbyen, så spring den over.",
            ]),

        ["algorithms.greedy-and-dynamic-programming"] = new(
            "Færrest mønter",
            """
            Betal et beløb med så få mønter som muligt. Du har ubegrænset af hver mønt.

            Input: første linje har mønternes værdier, anden linje beløbet.

            Udskriv to linjer: det mindste antal mønter, der betaler beløbet præcis (`none`, hvis det ikke kan lade sig
            gøre), og hvor mange mønter den grådige metode bruger, når den altid tager den største mønt, der passer
            (`none`, hvis den går i stå).

            ```text
            1 3 4
            6
            ```

            ```text
            2
            3
            ```
            """,
            [
                "Byg en liste `best`, hvor `best[a]` er det mindste antal mønter, der betaler `a`, og start med `best[0] = 0`.",
                "Prøv for hvert beløb alle mønter, der passer: `best[a - coin] + 1`.",
            ]),

        ["algorithms-greedy-and-dynamic-programming-csharp"] = new(
            "Færrest mønter (C#)",
            """
            Betal et beløb med så få mønter som muligt. Du har ubegrænset af hver mønt.

            Input: første linje har mønternes værdier, anden linje beløbet.

            Udskriv to linjer: det mindste antal mønter, der betaler beløbet præcis (`none`, hvis det ikke kan lade sig
            gøre), og hvor mange mønter den grådige metode bruger, når den altid tager den største mønt, der passer
            (`none`, hvis den går i stå).

            ```text
            1 3 4
            6
            ```

            ```text
            2
            3
            ```
            """,
            [
                "Byg et array `best`, hvor `best[a]` er det mindste antal mønter, der betaler `a`, og start med `best[0] = 0`.",
                "Prøv for hvert beløb alle mønter, der passer: `best[a - coin] + 1`.",
            ]),
    };
}
