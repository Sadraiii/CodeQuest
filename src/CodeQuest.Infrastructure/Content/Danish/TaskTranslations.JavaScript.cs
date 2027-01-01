namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> JavaScript = new()
    {
        ["javascript.hello-javascript"] = new(
            "Hils på den nye",
            """
            Læs et navn. Hils på personen på én linje, og udskriv derefter `Welcome to JavaScript.` på den næste.

            ```text
            Ada
            ```

            ```text
            Hello, Ada
            Welcome to JavaScript.
            ```
            """,
            [
                "Giv `console.log` to værdier med et komma imellem, så sætter den selv mellemrummet.",
                "Hver `console.log` udskriver sin egen linje. Den anden udskriver almindelig tekst i anførselstegn.",
            ]),

        ["javascript.variables-and-types"] = new(
            "Tæl guldet",
            """
            Du har noget guld og får en belønning. Inputtet er to heltal, et pr. linje: dit guld og derefter belønningen. Udskriv den nye total og derefter totalens type.

            ```text
            100
            30
            ```

            ```text
            Total: 130
            number
            ```
            """,
            [
                "`readLine()` giver tekst. Lav hver linje om til et tal, før du lægger sammen.",
                "`Number(\"100\")` giver tallet 100.",
            ]),

        ["javascript.strings-and-input"] = new(
            "Et pænt navneskilt",
            """
            Et navn er skrevet sjusket, med mellemrum omkring og tilfældige store bogstaver. Udskriv det med stort begyndelsesbogstav og resten med små bogstaver, efterfulgt af antallet af bogstaver.

            ```text
              mERLIN  
            ```

            ```text
            Merlin (6 letters)
            ```
            """,
            [
                "Fjern først mellemrummene med `trim()`, og lav alt om til små bogstaver.",
                "Gør `clean[0]` stort, og læg `clean.slice(1)` til, som er resten af teksten.",
            ]),

        ["javascript.making-decisions"] = new(
            "Uddel medaljen",
            """
            Læs en score fra 0 til 100, og udskriv medaljen: `gold` ved 90 eller mere, `silver` ved 70 eller mere, `bronze` ved 50 eller mere, ellers `no medal`.

            ```text
            75
            ```

            ```text
            silver
            ```
            """,
            [
                "Den første sande betingelse vinder, så test den højeste grænse først.",
                "Brug `else if` til hver af de næste medaljer og en almindelig `else` til ingen medalje.",
            ]),

        ["javascript.loops"] = new(
            "Nedtælling til affyring",
            """
            Læs et heltal `n` (1 eller mere). Tæl ned fra `n` til 1, et tal pr. linje, og udskriv derefter `Lift off!`.

            ```text
            3
            ```

            ```text
            3
            2
            1
            Lift off!
            ```
            """,
            [
                "Start `i` ved `n`, fortsæt så længe `i >= 1`, og brug `i--` til at tælle ned.",
                "`Lift off!` står efter loopet, så den kun udskrives én gang.",
            ]),

        ["javascript.functions"] = new(
            "Skadeberegner",
            """
            Skriv funktionen `damage(attack, defence)`. Den returnerer angrebet minus forsvaret, men aldrig mindre end 0. Programmet læser de to tal og udskriver resultatet.

            ```text
            15
            4
            ```

            ```text
            Damage: 11
            ```
            """,
            [
                "Træk først fra. Sørg derefter for, at et negativt resultat bliver til 0.",
                "`Math.max(hit, 0)` giver den største af de to, så resultatet aldrig er under 0.",
            ]),

        ["javascript.arrays"] = new(
            "Pak tasken",
            """
            Hver linje i inputtet er en genstand. Læs dem alle ind i et array. Udskriv, hvor mange der er, den første, den sidste og derefter dem alle adskilt af `, `. Der er mindst én genstand.

            ```text
            rope
            torch
            map
            ```

            ```text
            Items: 3
            First: rope
            Last: map
            rope, torch, map
            ```
            """,
            [
                "Loop `while (item !== undefined)`: tilføj genstanden med push, og læs så den næste linje.",
                "`bag[0]` er den første, `bag.at(-1)` er den sidste, og `bag.join(\", \")` laver én linje.",
            ]),

        ["javascript.objects"] = new(
            "Tæl byttet",
            """
            Hver linje i inputtet er navnet på en genstand, du har samlet op. Tæl dem med et object, og udskriv hver genstand én gang som `name x count` i den rækkefølge, den først blev samlet op. Udskriv derefter `Kinds: ` og antallet af forskellige genstande.

            ```text
            gem
            rope
            gem
            ```

            ```text
            gem x 2
            rope x 1
            Kinds: 2
            ```
            """,
            [
                "Et navn, du ikke har set før, giver `undefined`. `counts[item] ?? 0` gør det til 0.",
                "`Object.entries(counts)` giver par af navn og antal, og `Object.keys(counts).length` tæller, hvor mange forskellige der er.",
            ]),

        ["javascript.array-methods"] = new(
            "Resultattavlen",
            """
            Hver linje er en spiller som `name,score`. Udskriv navnene på spillerne med en score på 50 eller mere, højeste score først, adskilt af `, ` (eller `nobody`). Udskriv derefter `Total: ` og summen af alle scorer. Ingen to spillere har samme score.

            ```text
            Ada,72
            Bo,31
            Cy,90
            ```

            ```text
            Cy, Ada
            Total: 193
            ```
            """,
            [
                "Brug `filter` først og derefter `sort((a, b) => b.score - a.score)` for at få den højeste først.",
                "En tom streng er falsy, så `text || \"nobody\"` dækker en tom liste. `reduce` med startværdien 0 lægger scorerne sammen.",
            ]),

        ["javascript.errors-and-json"] = new(
            "Læs gemmefilerne",
            """
            Hver linje skal være en gemt helt som JSON, for eksempel `{"name":"Ada","hp":80}`. Udskriv `name: hp` for hver linje. Hvis linjen ikke er gyldig JSON, så udskriv `bad line`. Hvis den er gyldig, men `hp` ikke er et tal, så udskriv `missing hp`. Hver gyldig linje er et object med et `name`.

            ```text
            {"name":"Ada","hp":80}
            oops
            {"name":"Bo"}
            ```

            ```text
            Ada: 80
            bad line
            missing hp
            ```
            """,
            [
                "Sæt `try` og `catch` inde i loopet, så én dårlig linje ikke stopper resten.",
                "`JSON.parse` kaster en `SyntaxError`. Kast din egen `Error`, når `typeof hero.hp !== \"number\"`.",
            ]),

        ["javascript.promises-and-async"] = new(
            "Indlæs holdet",
            """
            Hver linje er en helt og en indlæsningstid i millisekunder, for eksempel `Ada 60`. `load` er klar til dig: den returnerer et promise, der udskriver `loaded NAME`, når det er færdigt, og giver navnet.

            Indlæs alle helte på samme tid. Når alle er indlæst, så udskriv `Party: ` og navnene i inputrækkefølge adskilt af `, `.

            ```text
            Ada 60
            Bo 20
            ```

            ```text
            loaded Bo
            loaded Ada
            Party: Ada, Bo
            ```
            """,
            [
                "Kald først `load` for hver helt, så timerne kører side om side. Brug ikke `await` inde i et loop.",
                "`await Promise.all(promises)` giver navnene i samme rækkefølge som promises.",
            ]),

        ["javascript.typescript-types"] = new(
            "Gennemsnitlig score",
            """
            Hver linje i inputtet er en score. Gør `average` færdig: den returnerer gennemsnittet af tallene, eller `null`, når der ikke er nogen. Udskriv `Average: ` med én decimal eller `No scores`.

            ```text
            4
            5
            ```

            ```text
            Average: 4.5
            ```
            """,
            [
                "Håndtér det tomme array først: `scores.length === 0`.",
                "Læg scorerne sammen med `reduce`, og divider med `scores.length`.",
            ]),

        ["javascript.interfaces-and-unions"] = new(
            "Arealet af figurer",
            """
            Hver linje er en figur: `circle r`, `rect w h` eller `square s`. Udskriv arealet af hver med to decimaler og derefter `Total: ` og summen af arealerne med to decimaler. Brug `Math.PI` til cirkler.

            ```text
            circle 1
            rect 2 3
            ```

            ```text
            3.14
            6.00
            Total: 9.14
            ```
            """,
            [
                "Tilføj `| { kind: \"square\"; s: number }` til `Shape`, og lad `parse` lave en.",
                "I `area` indsnævrer `switch (shape.kind)` typen med en `case` for hver slags, så hver `case` ser sine egne properties.",
            ]),

        ["javascript.generics-and-modules"] = new(
            "Parentestjekker",
            """
            Tjek, om parenteserne i hver linje passer sammen. Parenteserne er `()`, `[]` og `{}`, og andre tegn ignoreres. For hver linje udskriver du `ok` og den største dybde af parenteser inden i hinanden, eller `broken`.

            Gør begge filer færdige: den generiske klasse `Stack<T>` i `stack.ts` og `check` i `main.ts`, som bruger den.

            ```text
            f(a[0])
            (]
            ```

            ```text
            ok 2
            broken
            ```
            """,
            [
                "En stack giver det nyeste element tilbage først, og det er netop den parentes, der skal lukkes næst.",
                "`pop()` returnerer `undefined` på en tom stack, så en lukkeparentes uden makker passer ikke.",
                "Ved linjens slutning skal stacken være tom. Ellers blev noget aldrig lukket.",
            ]),
    };
}
