namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> Forge = new()
    {
        // ---------- Several files ----------
        ["market-basket"] = new(
            "Markedskurven",
            """
            Markedet har sine priser i `prices.csv`, én `vare,pris` pr. linje. Læs en kurv fra input: varenavne
            adskilt af mellemrum. Udskriv den samlede pris og derefter én linje for hver vare i kurven, som
            markedet ikke sælger, i den rækkefølge de står:

            ```text
            Total: 8
            Not sold here: sword
            ```

            Læg arbejdet i `shop.py`, og lad `main.py` læse input og udskrive.
            """,
            [
                "`line.split(\",\")` laver `apple,3` om til `[\"apple\", \"3\"]`. Prisen er stadig tekst.",
                "`prices.get(item, 0)` giver 0 for en vare, der ikke findes i opslagsværket.",
                "Udskriv totalen først, og løb så kurven igennem igen efter de varer, der ikke er i `prices`.",
            ]),

        // ---------- Python ----------
        ["welcome-the-hero"] = new(
            "Byd helten velkommen",
            """
            En ny helt ankommer til laugshuset. Læs heltens navn fra input, og sig velkommen:

            ```text
            Welcome, Ada!
            ```

            Gæsterne taster sjusket, så se bort fra mellemrum omkring navnet.
            """,
            [
                "`input()` returnerer den linje, brugeren skrev, som en streng.",
                "`.strip()` fjerner mellemrum i begge ender af en streng.",
                "En f-string som `f\"Welcome, {name}!\"` sætter værdien af `name` ind i teksten.",
            ]),

        ["xp-to-level"] = new(
            "Fra XP til niveau",
            """
            I dette laug kræver hvert niveau præcis **100 XP**, og alle starter på niveau 1. Læs en helts
            samlede XP (et heltal), og udskriv heltens niveau.

            | XP | Niveau |
            |---|---|
            | 0 | 1 |
            | 99 | 1 |
            | 100 | 2 |
            | 250 | 3 |
            """,
            [
                "`input()` giver dig en streng. Lav den om med `int()`, før du regner.",
                "`//` er heltalsdivision: `250 // 100` er `2`.",
                "Niveauerne starter ved 1, ikke 0. Hvad skal du lægge til?",
            ]),

        ["loot-counter"] = new(
            "Tæl byttet",
            """
            Efter en tur i fangekælderen hælder gruppen sit bytte ud på bordet som én linje med navne på
            genstande, adskilt af mellemrum. Tæl hver slags, og udskriv én linje pr. genstand **i den
            rækkefølge, de først dukkede op**:

            ```text
            sword sword potion gem potion sword
            ```

            udskriver

            ```text
            sword: 3
            potion: 2
            gem: 1
            ```
            """,
            [
                "En dictionary er perfekt til at tælle: genstanden er nøglen, og antallet er værdien.",
                "`counts.get(item, 0)` returnerer det nuværende antal, eller 0 hvis genstanden ikke er der endnu.",
                "Dictionaries husker rækkefølgen, så et loop over `counts.items()` giver genstandene, som de først dukkede op.",
            ]),

        ["fizzbuzz-drill"] = new(
            "FizzBuzz-eksercits",
            """
            Sergenten råber tallene fra 1 til **n** (læs `n` fra input), ét pr. linje. Men ved tal, der kan
            deles med 3, råber rekrutterne `Fizz`, ved tal, der kan deles med 5, `Buzz`, og ved tal, der kan
            deles med begge, `FizzBuzz`.

            For `n = 5`:

            ```text
            1
            2
            Fizz
            4
            Buzz
            ```
            """,
            [
                "`i % 3 == 0` er sand, når `i` kan deles med 3.",
                "Rækkefølgen betyder noget: tjek for tal, der kan deles med både 3 og 5 (altså med 15), før du tjekker 3 eller 5 alene.",
            ]),

        // ---------- C# ----------
        ["citadel-gate"] = new(
            "Citadellets port",
            """
            Vagten ved Det Skarpe Citadel spørger alle gæster om deres navn. Læs det fra konsollen, og udskriv:

            ```text
            Welcome, Ada!
            ```

            Se bort fra mellemrum omkring navnet.
            """,
            [
                "`Console.ReadLine()` returnerer den næste linje input (eller `null`, når der ikke er mere input).",
                "`.Trim()` fjerner mellemrum i begge ender af en streng.",
                "Strenginterpolation: `$\"Welcome, {name}!\"`.",
            ]),

        ["count-the-gold"] = new(
            "Tæl guldet",
            """
            Skatmesteren giver dig én linje med bunker af mønter som heltal adskilt af mellemrum. Udskriv
            summen og derefter den største bunke:

            ```text
            Total: 60
            Largest: 30
            ```

            for inputtet `10 20 30`.
            """,
            [
                "`line.Split(' ', StringSplitOptions.RemoveEmptyEntries)` giver dig stykkerne uden tomme strenge.",
                "`.Select(int.Parse)` laver hvert stykke om til en `int`.",
                "LINQ har `.Sum()` og `.Max()` til præcis det her.",
            ]),

        ["quest-grade"] = new(
            "Giv missionen karakter",
            """
            Lauget giver hver fuldført mission en karakter ud fra dens point (et heltal fra 0 til 100):

            | Point | Karakter |
            |---|---|
            | 90 eller mere | `S` |
            | 75 til 89 | `A` |
            | 50 til 74 | `B` |
            | under 50 | `C` |

            Læs pointene, og udskriv karakteren. Et `switch`-udtryk med relationelle patterns passer godt her.
            """,
            [
                "Grenene i et switch-udtryk tjekkes oppefra og ned, og den første, der passer, vinder.",
                "Så begynd med den højeste karakter: `>= 90 => \"S\"`, derefter `>= 75` og så videre.",
                "Slut med `_ => \"C\"` for at fange alt andet.",
            ]),

        ["rumour-mill"] = new(
            "Rygtemøllen",
            """
            Kroen er fuld af sladder. Læs én linje med ord (adskilt af mellemrum), og udskriv det ord, der
            optræder **flest gange**, med små bogstaver og efterfulgt af antallet:

            ```text
            dragon 3
            ```

            Regn `Dragon` og `dragon` for det samme ord. Hvis to ord står lige, udskriver du det, der kommer
            først i alfabetet.
            """,
            [
                "`GroupBy` samler ens ord. Gruppér efter ordet med små bogstaver, så store og små ikke gør forskel.",
                "Sortér grupperne med `OrderByDescending(g => g.Count())`.",
                "Afgør uafgjort med `.ThenBy(g => g.Key)`, og tag så `.First()`.",
            ]),

        // ---------- Bug hunts ----------
        ["fix-average-damage"] = new(
            "Fejljagt: Gennemsnitlig skade",
            """
            En spejder skrev dette for at vise den gennemsnitlige skade af en salve. Læs heltal adskilt af
            mellemrum, og udskriv gennemsnittet med én decimal:

            ```text
            Average: 20.0
            ```

            Programmet kører, men tallene er forkerte, og en enkelt pil får det til at gå ned. Find fejlen.
            """,
            [
                "Regn det første eksempel ud i hånden: hvad skal summen divideres med?",
                "`len(nums)` er, hvor mange tal der er. Bliver der trukket noget fra?",
            ]),

        ["fix-battle-countdown"] = new(
            "Fejljagt: Nedtælling til kamp",
            """
            Læs et heltal `n`, tæl ned fra `n` til 1 med ét tal pr. linje, og udskriv til sidst `Charge!`.
            Denne version udskriver kun den sidste linje. Hvorfor?
            """,
            [
                "Prøv `list(range(3, 0))` i smedjen. Hvad får du?",
                "`range` tæller opad, medmindre du giver den et tredje argument, step.",
            ]),

        ["fix-longest-name"] = new(
            "Fejljagt: Det længste navn",
            """
            Læs navne adskilt af mellemrum, og udskriv det længste. Hvis flere navne er lige lange, skal du
            udskrive det **første** af dem. Denne version vælger det forkerte, når det står lige.
            """,
            [
                "I det første eksempel er `linus` og `grace` begge på 5 bogstaver. Hvilket af dem beholder loopet, og hvorfor?",
                "Skal et navn af *samme* længde erstatte det, du allerede har?",
            ]),

        ["fix-gold-total"] = new(
            "Fejljagt: Guld i alt",
            """
            Læs beløb i guld adskilt af mellemrum, og udskriv summen:

            ```text
            Total: 60
            ```

            Denne version går ned hver gang. Læs fejlen, og find så linjen.
            """,
            [
                "Programmet går ned med en `IndexOutOfRangeException`. Hvis et array har 3 elementer, hvilke indeks har de så?",
                "Se på loopets betingelse. Hvad er `i` i den sidste omgang?",
            ]),

        ["fix-rank-check"] = new(
            "Fejljagt: Rangtjek",
            """
            Læs et pointtal fra 0 til 100, og udskriv heltens rang: `S` fra 90 og op, `A` fra 70 og op,
            `B` fra 50 og op, og ellers `C`. Alle, der består, ser ud til at få et `B`.
            """,
            [
                "Følg et pointtal på 95 gennem `if`-sætningerne. Hvilken betingelse tjekkes først, og er den sand?",
                "I en kæde af `if`/`else if` kører kun den første gren, der er sand. Hvilken rækkefølge giver det strengeste tjek først?",
            ]),

        ["fix-reverse-words"] = new(
            "Fejljagt: Vend ordene om",
            """
            Læs en sætning, og udskriv dens ord i omvendt rækkefølge med ét mellemrum imellem. Ordene kommer
            ud i den rigtige rækkefølge, men er klistret sammen.
            """,
            [
                "Rækkefølgen er rigtig, så loopet er i orden. Hvad sætter ordene sammen igen?",
                "`string.Join(separator, values)` sætter separatoren ind mellem alle værdierne.",
            ]),
    };
}
