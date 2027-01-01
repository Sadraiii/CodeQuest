namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> WorldCSharp = new()
    {
        ["world.csharp.ask-later"] = new(
            "Spørg senere",
            """
            Linq styrer ventelisten på kroen, og de grupper, der bliver udskrevet, er ikke dem, der blev kaldt. Find fejlen, og ret den.

            Input er én kommando pr. linje, indtil input slutter:

            - `add <name> <level>`: en helt ankommer og bliver stående på listen.
            - `min <level>`: ændrer minimumsniveauet, som er `1` fra start.
            - `call`: laver en gruppe af de helte, der står på listen **lige nu** og mindst har det **nuværende** minimumsniveau, i den rækkefølge de ankom. Hvert medlem får det næste billetnummer (`1`, `2`, `3`, ...). En helt, der er med i flere grupper, får et nyt nummer hver gang.

            Der udskrives intet, før input slutter. Udskriv så én linje pr. `call`, i rækkefølge, med medlemmerne som `ticket:name` adskilt af mellemrum, eller `-`, hvis gruppen er tom. Udskriv til sidst `Tickets: ` og antallet af numre, der er delt ud.

            ```text
            add Ada 5
            add Bo 2
            call
            min 3
            add Cy 9
            call
            ```

            ```text
            1:Ada 2:Bo
            3:Ada 4:Cy
            Tickets: 4
            ```
            """,
            [
                "Hvornår kører koden i `Where` og `Select` egentlig: ved `call` eller et andet sted?",
                "En LINQ-forespørgsel kører igen, hver gang noget beder den om elementer. Tæl, hvor mange gange det sidste loop spørger hver gruppe.",
                "Gem resultatet af forespørgslen på det tidspunkt, hvor `call` kommer, ikke selve forespørgslen.",
            ]),

        ["world.csharp.first-or-nothing"] = new(
            "Den første, eller ingenting",
            """
            Linq fører regnskab ved terningebordet. Programmet går ned, så snart nogen spørger til en spiller, der aldrig har spillet, fordi `First()` ikke fandt noget.

            Første linje i input er runderne i den rækkefølge, de blev spillet, som `name:score` adskilt af mellemrum. Den kan være tom. En score er et heltal og kan være `0` eller negativ. Hver af de følgende linjer er et navn, der skal slås op. Store og små bogstaver tæller som forskellige i navne.

            Udskriv for hvert navn `name: ` og spillerens **første** score, eller `name: never played`. Udskriv efter alle navnene `Best: ` og den højeste score i hele regnskabet, eller `Best: none`, hvis regnskabet er tomt.

            ```text
            Ada:7 Bo:0 Ada:12
            Ada
            Bo
            Cy
            ```

            ```text
            Ada: 7
            Bo: 0
            Cy: never played
            Best: 12
            ```
            """,
            [
                "Hvad giver `FirstOrDefault()` tilbage for en tom sekvens af `int`? Kunne en spiller faktisk have fået den score?",
                "En `int?` kan være `null`, og det kan ingen rigtig score. Hvad sker der, hvis du laver hver score om til en `int?`, før du vælger en?",
                "Vælg `(int?)r.Score` med `Select`, så giver `FirstOrDefault()` `null`, når der ikke er noget. `Max` over `int?`-værdier giver også `null` for en tom liste.",
            ]),

        ["world.csharp.group-photo"] = new(
            "Gruppebilledet",
            """
            Linq tager laugets årlige gruppebillede, og holdene stiller sig ikke selv op. Få alle på den rigtige række, og tæl hoveder.

            Hver linje i input er en helts navn og hold adskilt af et mellemrum, indtil input slutter. Holdnavne kan være skrevet med vilkårlig blanding af store og små bogstaver: `Red` og `red` er samme hold. Navne starter med stort bogstav efterfulgt af små, og to helte kan hedde det samme (begge tælles med).

            Udskriv én række pr. hold som `team (count): name, name`:

            - holdnavnet med små bogstaver,
            - det største hold først, og lige store hold i alfabetisk rækkefølge,
            - navnene på hver række i alfabetisk rækkefølge.

            Udskriv derefter `Biggest: ` efterfulgt af alle hold med den største størrelse, i alfabetisk rækkefølge, adskilt af `, `. Hvis der slet ikke er noget input, skal du kun udskrive `Nobody came`.

            ```text
            Cy red
            Ada Blue
            Bo RED
            Dee blue
            Eve green
            ```

            ```text
            blue (2): Ada, Dee
            red (2): Bo, Cy
            green (1): Eve
            Biggest: blue, red
            ```
            """,
            [
                "Hvilken LINQ-metode samler elementer med samme nøgle? Og hvad skal nøglen være, så `Red` og `RED` havner sammen?",
                "Sortér grupperne med `OrderByDescending` på størrelsen, og afgør uafgjort med `ThenBy` på nøglen.",
                "Efter sorteringen har den første gruppe den største størrelse. Alle grupper med samme antal hører til på `Biggest:`-linjen.",
            ]),

        ["world.csharp.secret"] = new(
            "Nogen må stoppe den",
            """
            Linq har fundet en maskine, der tæller opad, og ingen har skrevet slutningen. Byg en lazy pipeline, der kun tager det, den skal bruge.

            Første linje i input er tallet, optællingen starter fra (`0` eller mere). Hver af de følgende linjer er et trin, der anvendes i den givne rækkefølge:

            - `keep k`: lader kun multipla af `k` slippe igennem (`k` er mindst 1)
            - `times k`: ganger hvert tal med `k` (`k` er mindst 1)
            - `limit n`: lader de første `n` tal slippe igennem og stopper så (`n` kan være `0`)
            - `until x`: lader tal slippe igennem, så længe de højst er `x`, og stopper ved det første over `x`

            Der er altid mindst ét `limit` eller `until`.

            Maskinen er en uendelig sekvens `start`, `start + 1`, `start + 2`, ... Hver gang den laver et tal, skal du udskrive `make <number>` med det samme. Hver gang et tal kommer ud af det sidste trin, skal du udskrive `got <number>` med det samme. Udskriv til sidst `done`.

            Der må ikke laves noget, der ikke er brug for: når `limit n` har sluppet sit sidste tal igennem, må den ikke bede om et til, og `limit 0` beder ikke om noget. `until` er nødt til at se ét tal over `x` for at vide, at den skal stoppe, og beder ikke om mere derefter.

            Skriv maskinen med `yield return`, og skriv trinene som dine egne lazy extension-metoder.

            ```text
            1
            keep 2
            times 10
            limit 2
            ```

            ```text
            make 1
            make 2
            got 20
            make 3
            make 4
            got 40
            done
            ```
            """,
            [
                "Hvem bestemmer, hvornår maskinen laver sit næste tal: maskinen eller den `foreach`, der spørger den?",
                "Hvert trin kan være en iterator, der looper over den forrige og bruger `yield return`. `yield break` afslutter den.",
                "I `limit` skal du tjekke antallet lige efter `yield return`, før loopet beder om det næste tal. Håndtér `0`, før loopet starter.",
            ]),
    };
}
