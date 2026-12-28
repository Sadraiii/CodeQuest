namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> CSharp = new()
    {
        ["csharp.hello-csharp"] = new(
            "Hils på helten",
            """
            Læs et navn med `Console.ReadLine()`, og hils på to linjer:

            ```text
            Hello, Ada!
            Welcome to the Sharp Citadel.
            ```
            """,
            [
                "Sæt et `$` foran en streng for at bruge `{name}` inde i den (strenginterpolation).",
                "Hver `Console.WriteLine` udskriver én linje.",
            ]),

        ["csharp.types-and-variables"] = new(
            "Handl for guld",
            """
            Læs dit guld (første linje) og prisen på en eliksir (anden linje), begge som heltal.
            Udskriv, hvor mange eliksirer du kan købe, og hvor meget guld der er tilbage:

            ```text
            50
            15
            ```

            ```text
            Potions: 3
            Gold left: 5
            ```
            """,
            [
                "Når du dividerer to `int`, får du et heltal: `50 / 15` er `3`.",
                "Operatoren `%` giver resten: `50 % 15` er `5`.",
            ]),

        ["csharp.control-flow"] = new(
            "Træningsregnskab",
            """
            Læs et heltal `n`. Brug et `for`-loop fra 1 til `n`, og udskriv summen af tallene, og hvor
            mange af dem der er lige:

            ```text
            5
            ```

            ```text
            Sum: 15
            Even: 2
            ```
            """,
            [
                "`for (int i = 1; i <= n; i++)` besøger 1, 2, ... op til `n`.",
                "Inde i loopet lægger du `i` til summen og bruger `if (i % 2 == 0)` til at tælle de lige tal.",
            ]),

        ["csharp.methods"] = new(
            "Titler som standard",
            """
            Skriv en metode `Hail(string name, string title = "Hero")`, der returnerer `Hail, <title> <name>!`.

            Hver linje i inputtet er enten et navn eller et navn og en titel adskilt af `|`. Kald `Hail`
            med et eller to argumenter, så det passer:

            ```text
            Ada           ->  Hail, Hero Ada!
            Ada|Captain   ->  Hail, Captain Ada!
            ```
            """,
            [
                "En valgfri parameter har en standardværdi: `string title = \"Hero\"`.",
                "Kald `Hail(parts[0], parts[1])`, når der er to dele, og `Hail(parts[0])`, når der er én.",
            ]),

        ["csharp.classes-and-records"] = new(
            "Bytte som records",
            """
            Hver linje i inputtet er en genstand og dens styrke, for eksempel `Sword 12`. Gem hver af dem som
            en `record Item(string Name, int Power)`, og udskriv den stærkeste genstand og styrken i alt:

            ```text
            Strongest: Sword (12)
            Total power: 19
            ```

            Hvis to genstande står lige, vinder den første.
            """,
            [
                "Læs linjerne i et loop: `while ((line = Console.ReadLine()) is not null)`.",
                "Opret en record med `new Item(name, power)`. Dens properties er `item.Name` og `item.Power`.",
                "Udskift kun den stærkeste genstand, når den nye er stærkere, ikke når de er lige stærke. Så vinder den første.",
            ]),

        ["csharp.collections"] = new(
            "Oppakning",
            """
            Hold styr på oppakningen i en `Dictionary<string, int>`. Hver linje er en kommando:

            - `add potion 3` lægger 3 eliksirer i
            - `use potion 1` fjerner 1. Når antallet når 0, skal genstanden helt væk

            Udskriv til sidst alle genstande som `name: count` i alfabetisk rækkefølge. Hvis der ikke er
            noget tilbage, udskriver du `Empty`.
            """,
            [
                "`bag.GetValueOrDefault(item)` giver 0 for en genstand, du ikke har endnu.",
                "`bag.Remove(item)` sletter en nøgle helt.",
                "`bag.Keys.Order()` giver navnene i alfabetisk rækkefølge.",
            ]),

        ["csharp.linq"] = new(
            "Statistik over missioner",
            """
            Læs heltal adskilt af mellemrum: den XP, hver mission gav. Brug LINQ til at udskrive:

            ```text
            3 8 5 10 1
            ```

            ```text
            Big quests: 8, 10
            Average: 5.4
            Best three: 10, 8, 5
            ```

            En stor mission giver mere end 5 XP. Udskriv gennemsnittet med én decimal.
            """,
            [
                "`Where` filtrerer, `OrderByDescending` sorterer fra høj til lav, og `Take(3)` beholder de tre første.",
                "`Average()` returnerer en `double`. Formatér den med `.ToString(\"0.0\")`.",
                "`string.Join(\", \", items)` samler en sekvens til én streng.",
            ]),

        ["csharp.generics"] = new(
            "Vælg med en reserve",
            """
            Skriv én **generisk** metode, der virker for alle typer:

            ```csharp
            static T Pick<T>(IReadOnlyList<T> items, int index, T fallback)
            ```

            Den returnerer elementet på pladsen `index`, eller `fallback`, når indekset ligger uden for listen.

            Programmet læser en linje med ord, en linje med tal og et indeks og udskriver
            `Pick(words, index, "(none)")` og `Pick(numbers, index, 0)`.
            """,
            [
                "Inde i metoden er `T` bare \"den type, som kalderen brugte\": `string` for ord og `int` for tal.",
                "Gyldige indeks går fra 0 til `items.Count - 1`.",
            ]),

        ["csharp.async-await"] = new(
            "Udforsk byerne",
            """
            `ScoutAsync(town)` lader, som om den spørger en by langt væk, hvor meget guld den har. Det er
            langsomt, så send **alle** spejderne af sted på én gang, og vent på dem samlet med `Task.WhenAll`.

            Læs navne på byer adskilt af mellemrum, og udskriv hver bys guld i samme rækkefølge og derefter
            summen:

            ```text
            Oakvale: 70
            Rook: 40
            Total: 110
            ```

            (En bys guld er 10 gange længden af dens navn.)
            """,
            [
                "`towns.Select(ScoutAsync)` starter én task pr. by uden at vente på nogen af dem.",
                "`await Task.WhenAll(tasks)` venter på dem alle og giver dig resultaterne i samme rækkefølge.",
                "Top-level statements kan bruge `await` direkte.",
            ]),

        ["csharp.dependency-injection"] = new(
            "Injicér terningen",
            """
            `Attack` bør ikke selv oprette sin terning, for så kan tests aldrig styre slaget. Giv `Attack`
            en constructor, der **tager imod en `IDice`** og bruger den i `Damage(bonus)`, som returnerer
            slaget plus bonussen.

            Programmet læser den værdi, terningen altid skal slå, og en bonus, sætter
            `new Attack(new FixedDice(roll))` sammen og udskriver `Damage: 7`.
            """,
            [
                "Bed om det, du har brug for, i constructoren: `class Attack(IDice dice)` (en primary constructor).",
                "Så bestemmer kalderen, hvilken terning der sendes med: `new Attack(new FixedDice(4))`.",
            ]),

        ["csharp.interfaces-and-polymorphism"] = new(
            "Lauget får løn",
            """
            Hver linje i inputtet er en rolle, et navn og et level: `knight`, `cleric` eller `squire`. Udskriv
            hver enheds udgift, summen, og hvor mange enheder der kan heale:

            ```text
            knight Bram 3
            cleric Ada 2
            squire Pip 1
            ```

            ```text
            Bram: 30
            Ada: 20
            Pip: 2
            Total: 52
            Healers: 1
            ```

            En knight koster `level * 10`, en cleric `level * level * 5`, og en squire altid `2`. Kun clerics healer.
            Lad hver klasse svare for sig selv: en abstrakt `Upkeep()` og et interface `IHealer`.
            """,
            [
                "Tilføj klasserne `Cleric` og `Squire`, der hver skriver `override` på `Upkeep()`. Et `switch`-udtryk på det første ord vælger, hvilken du opretter.",
                "Erklær `interface IHealer;`, og lad kun `Cleric` implementere det.",
                "`units.OfType<IHealer>().Count()` tæller healerne uden at tjekke klassenavne.",
            ]),

        ["csharp.delegates-and-events"] = new(
            "Alarmklokken",
            """
            Vagter melder sig til og fra klokken i et vagttårn. Hver linje i inputtet er en af disse:

            - `join <name>` tilmelder vagten (ignorér det, hvis vagten allerede lytter)
            - `leave <name>` afmelder vagten (ignorér det, hvis vagten ikke lytter)
            - `ring <word>` udløser eventet: hver lytter udskriver `<name> heard <word>` i den rækkefølge, de meldte sig

            En ringning uden lyttere udskriver `(silence)`.

            ```text
            join Ada
            join Bo
            ring wolves
            leave Ada
            ring fire
            leave Bo
            ring rain
            ```

            ```text
            Ada heard wolves
            Bo heard wolves
            Bo heard fire
            (silence)
            ```

            Startkoden får aldrig fjernet nogen. Find ud af hvorfor.
            """,
            [
                "`-=` fjerner kun den samme delegate-instans, som blev tilføjet. En ny lambda med identisk kode er en anden.",
                "Gem hver vagts handler i en `Dictionary<string, Action<string>>`, og afmeld netop den.",
                "Inde i `Bell` er et event uden tilmeldte `null`: udskriv `(silence)` i det tilfælde.",
            ]),

        ["csharp.exceptions-and-disposal"] = new(
            "Toldregnskabet",
            """
            Den første linje er guldet i kisten. Hver følgende linje er en af disse:

            - et tal: betal det, og udskriv `Paid <amount>`. Koster det mere, end du har, så kast din egen
              `ShortFundsException`, fang den, og udskriv `Short by <missing>`; guldet er uændret
            - `raid`: kast en `InvalidOperationException`, der afslutter hele sessionen
            - `stop`: udskriv `Left: <gold>`, og slut
            - alt andet: udskriv `Bad amount: <text>`

            `Ledger` er `IDisposable` og udskriver `Ledger closed`, når den ryddes op, **også** efter et raid.
            Et raid udskriver `Ledger closed` og derefter `Aborted: raid`.

            ```text
            100
            30
            ten
            90
            stop
            ```

            ```text
            Paid 30
            Bad amount: ten
            Short by 20
            Left: 70
            Ledger closed
            ```
            """,
            [
                "`int.TryParse` klarer tekst, der ikke er et tal, uden en exception.",
                "Fang `ShortFundsException` inde i loopet, så den næste linje stadig bliver behandlet.",
                "En `using var` inde i en `try`-blok ryddes op, før den tilhørende `catch` kører.",
            ]),

        ["csharp.testing-with-xunit"] = new(
            "Byg en lille theory-runner",
            """
            Vær testrunner for en theory. Hver linje i inputtet er en række: `value min max expected`.
            Metoden under test er `Clamp(value, min, max)`. Den skal **kaste** `ArgumentException`, når
            `min > max`; en række, der forventer det, har `throws` som sidste ord.

            For hver række udskriver du `PASS` eller `FAIL expected <expected>, got <actual>`, hvor `<actual>` er
            tallet eller `throws`. En række må aldrig stoppe de efterfølgende. Slut med `<n> passed, <m> failed`.

            ```text
            15 0 10 10
            -3 0 10 0
            7 0 10 8
            5 9 1 throws
            ```

            ```text
            PASS
            PASS
            FAIL expected 8, got 7
            PASS
            3 passed, 1 failed
            ```
            """,
            [
                "Giv `Clamp` en vagt, der kaster `ArgumentException`, når `min > max`.",
                "Fang den omkring hver række for sig, og gem udfaldet som teksten `throws`.",
                "Laver du resultatet om til en streng, klarer én sammenligning både tal og `throws`.",
            ]),

        ["csharp.ef-core"] = new(
            "Skriv en change tracker",
            """
            Lav en model af, hvordan EF Cores change tracker virker. Den første linje er databasen: par af
            `id:price`. Hver følgende linje er en kommando:

            - `load <id>` begynder at tracke rækken. Henter du den igen, beholdes de trackede værdier
            - `set <id> <price>` ændrer det trackede objekt (id'et er altid hentet først)
            - `peek <id>` udskriver værdien **i databasen** som `<id> = <price>`
            - `save` skriver kun trackede rækker, hvis pris er forskellig fra databasens, udskriver
              `UPDATE <id> price=<price>` for hver af dem i id-rækkefølge og derefter `Saved <count>`

            ```text
            1:10 2:20
            load 1
            load 2
            set 1 15
            peek 1
            save
            save
            ```

            ```text
            1 = 10
            UPDATE 1 price=15
            Saved 1
            Saved 0
            ```
            """,
            [
                "`TryAdd` tilføjer kun en nøgle, der ikke findes, så en ny `load` bevarer dine ændringer.",
                "En række er ændret, når den trackede pris er forskellig fra databasens. Saml dem, før du skriver.",
                "`SortedDictionary` giver dig allerede id'erne i rækkefølge.",
            ]),

        ["csharp.solid-and-patterns"] = new(
            "Rabatter i lag",
            """
            Hver linje i inputtet er en pris og en kommasepareret liste af rabatregler, der anvendes fra
            venstre mod højre:

            - `tenth`: træk `price / 10` fra (heltal)
            - `half`: `price / 2`
            - `flat5`: træk 5 fra, men aldrig under 0
            - `none`: ingen ændring

            Udskriv slutprisen. Er en regel ukendt, så udskriv `Unknown rule: <name>` for den linje i stedet.

            ```text
            100 tenth,flat5
            3 flat5
            80 half,gold
            ```

            ```text
            85
            0
            Unknown rule: gold
            ```

            Sæt hver regel bag `IDiscount`, og slå den op i en dictionary, så en ny regel ikke kræver en ny `if`.
            """,
            [
                "Erklær `interface IDiscount { int Apply(int price); }`, og gem ét objekt pr. regelnavn.",
                "Tjek alle navnene, før du anvender nogen: `names.FirstOrDefault(n => !rules.ContainsKey(n))`.",
                "Anvend dem i rækkefølge med et loop eller med `Aggregate`, der starter fra prisen.",
            ]),
    };
}
