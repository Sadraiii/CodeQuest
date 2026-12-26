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
    };
}
