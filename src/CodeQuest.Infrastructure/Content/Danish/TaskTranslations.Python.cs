namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> Python = new()
    {
        ["python.hello-python"] = new(
            "Dine første linjer",
            """
            Udskriv disse to linjer, præcis som de står:

            ```text
            Hello, world!
            I am ready to code.
            ```
            """,
            [
                "Hvert kald af `print()` udskriver én linje.",
                "Skriv teksten præcis af: store bogstaver, kommaer og punktum tæller alle med.",
            ]),

        ["python.variables-and-types"] = new(
            "Alder næste år",
            """
            Læs en helts **navn** (første linje) og **alder** (anden linje). Udskriv:

            ```text
            Ada is 36 years old.
            Next year: 37
            ```
            """,
            [
                "`input()` giver dig altid en streng, også når brugeren skriver tal.",
                "Lav alderen om til et tal med `int(...)`, før du lægger 1 til.",
            ]),

        ["python.strings-and-f-strings"] = new(
            "Et pænt navneskilt",
            """
            Gæsterne skriver deres navne sjusket. Læs én linje, fjern mellemrum i begge ender, giv hvert ord
            stort begyndelsesbogstav, og udskriv et navneskilt og længden af navnet:

            ```text
              ada lovelace
            ```

            ```text
            Welcome, Ada Lovelace!
            Your tag has 12 characters.
            ```

            Brug en f-string. Længden er af det rettede navn, inklusive mellemrum.
            """,
            [
                "`.strip()` fjerner mellemrum i begge ender, og `.title()` giver hvert ord stort begyndelsesbogstav.",
                "Du kan sætte dem i forlængelse af hinanden: `input().strip().title()`.",
                "`len(text)` tæller tegnene i en streng.",
            ]),

        ["python.making-decisions"] = new(
            "Helbredstjek",
            """
            Læs en helts HP (et heltal), og udskriv heltens tilstand:

            | HP | Udskriv |
            |---|---|
            | 0 eller mindre | `Defeated` |
            | 70 eller mere | `Healthy` |
            | 30 til 69 | `Hurt` |
            | 1 til 29 | `Critical` |
            """,
            [
                "Brug `if`, derefter `elif` for hvert ekstra tilfælde og til sidst `else`.",
                "Python tjekker betingelserne oppefra og ned og kører den første, der er sand, så rækkefølgen betyder noget.",
            ]),

        ["python.loops"] = new(
            "Nedtælling",
            """
            Læs et heltal `n`. Tæl ned fra `n` til 1 med ét tal pr. linje, og udskriv så `Liftoff!`.
            Hvis `n` er 0, skal du kun udskrive `Liftoff!`.

            ```text
            3
            2
            1
            Liftoff!
            ```
            """,
            [
                "`range(start, stop, step)` kan tælle baglæns, når `step` er negativ.",
                "Værdien `stop` er aldrig med, så for at nå til 1 stopper du ved 0.",
            ]),

        ["python.functions"] = new(
            "Formlen for skade",
            """
            Skriv en funktion `damage(attack, defense)`, der returnerer `attack - defense`, men aldrig
            mindre end **1**: hvert slag giver mindst en skramme.

            Programmet læser to tal på én linje og udskriver resultatet af din funktion.

            ```text
            12 5   ->   7
            3 10   ->   1
            ```
            """,
            [
                "`return` sender en værdi tilbage til den, der kaldte funktionen.",
                "`max(a, b)` giver dig den største af to værdier.",
            ]),

        ["python.lists-and-tuples"] = new(
            "Pointtavle",
            """
            Læs pointtal adskilt af mellemrum. Udskriv det bedste og det dårligste og derefter de tre
            højeste fra højest til lavest (eller færre, hvis der er færre tal):

            ```text
            7 2 9 5 4
            ```

            ```text
            Best: 9
            Worst: 2
            Top 3: 9, 7, 5
            ```
            """,
            [
                "Lav hvert stykke af `input().split()` om til et tal, ellers bliver `\"10\"` sorteret før `\"9\"`.",
                "`sorted(scores, reverse=True)` giver en ny liste med det højeste først, og et slice `[:3]` beholder de tre første.",
                "`\", \".join(...)` skal have strenge, så lav tallene om med `str()`.",
            ]),

        ["python.dictionaries-and-sets"] = new(
            "Navneopråb i lauget",
            """
            Den første linje er de helte, der har meldt sig (navne kan gå igen). Den anden linje er navnet på
            én helt, du skal lede efter. Udskriv, hvor mange **forskellige** helte der har meldt sig, dem alle
            i alfabetisk rækkefølge, og om den, du leder efter, er der:

            ```text
            ada linus ada grace
            grace
            ```

            ```text
            Unique: 3
            ada grace linus
            grace is here
            ```

            Hvis helten ikke er der, udskriver du `grace is missing`.
            """,
            [
                "Et `set` beholder kun ét eksemplar af hver værdi.",
                "`sorted(...)` virker på et set og giver dig en sorteret liste.",
                "`x in my_set` er en hurtig måde at spørge, om noget er der.",
            ]),

        ["python.comprehensions"] = new(
            "Kvadratet på lige tal",
            """
            Læs heltal adskilt af mellemrum. Brug en **list comprehension** til at bygge en liste med
            kvadratet på de lige tal i den oprindelige rækkefølge, og udskriv listen:

            ```text
            1 2 3 4   ->   [4, 16]
            ```
            """,
            [
                "Formen er `[expression for item in items if condition]`.",
                "Et tal er lige, når `n % 2 == 0`.",
            ]),

        ["python.errors-and-exceptions"] = new(
            "Sikker division",
            """
            Læs to linjer, og udskriv den første divideret med den anden med heltalsdivision (`//`).
            Programmet må ikke gå ned ved dårligt input:

            - Hvis en af linjerne ikke er et heltal, udskriver du `Please enter whole numbers.`
            - Hvis det andet tal er 0, udskriver du `Cannot divide by zero.`
            """,
            [
                "Sæt de risikable linjer ind i `try:`, og håndtér hvert problem i sin egen `except`-blok.",
                "`int(\"abc\")` udløser `ValueError`, og division med 0 udløser `ZeroDivisionError`.",
            ]),

        ["python.classes"] = new(
            "Klassen Hero",
            """
            Gør klassen `Hero` færdig. En helt starter med 100 HP. `take_damage(amount)` sænker heltens HP,
            men aldrig til under 0, og `is_alive()` fortæller, om helten har HP tilbage.

            Programmet læser et navn og derefter en linje med slag og udskriver enten
            `Ada has 40 HP left.` eller `Ada has fallen.`
            """,
            [
                "Sæt `self.hp = 100` i `__init__`, så alle nye helte har det.",
                "Ret `self.hp` i `take_damage`. `max(0, ...)` sørger for, at den ikke bliver negativ.",
            ]),

        ["python.testing-with-pytest"] = new(
            "Få testene til at bestå",
            """
            Dit team skrev disse pytest-tests til `is_valid_username(name)`, før koden blev skrevet:

            ```python
            def test_accepts_letters_digits_and_underscores():
                assert is_valid_username("ada_99")

            def test_must_start_with_a_letter():
                assert not is_valid_username("9lives")

            def test_length_is_3_to_12():
                assert not is_valid_username("al")
                assert not is_valid_username("a" * 13)

            def test_no_spaces_or_symbols():
                assert not is_valid_username("ada lovelace")
                assert not is_valid_username("ada!")
            ```

            Skriv funktionen, så de ville bestå. Programmet læser ét navn pr. linje og udskriver
            `True` eller `False` for hvert.
            """,
            [
                "Læs testene som en liste med regler, og tjek reglerne én efter én.",
                "`3 <= len(name) <= 12` tjekker begge ender af intervallet på én gang.",
                "`c.isalnum()` er sand for bogstaver og cifre. Understregninger skal have deres eget tjek.",
            ]),

        ["python.iterators-and-generators"] = new(
            "Bytte i hold",
            """
            Byttet bliver båret ud af hulen nogle få ting ad gangen. Gør generatoren `batches(items, size)`
            færdig, så den giver lister med højst `size` elementer, også et mindre sidste hold.

            Programmet læser størrelsen og derefter en linje med navne på ting. For `3` og `a b c d` udskriver det:

            ```text
            Batch 1: a b c
            Batch 2: d
            ```

            `batches` skal virke med enhver iterable, så brug ikke `len()` eller slicing på `items`.
            """,
            [
                "Hvad ligger der stadig i `batch`, når loopet over `items` slutter?",
                "Kode efter `for`-loopet kører, når inputtet er brugt op. Du kan også bruge `yield` der.",
                "Giv kun resten videre, hvis den ikke er tom.",
            ]),

        ["python.decorators"] = new(
            "Prøv låsen igen",
            """
            Låsen på en rusten kiste sætter sig nogle gange fast. Skriv decoratoren `retry(times)`: kald
            funktionen op til `times` gange. Efter hver `ConnectionError` udskriver du `attempt N failed`. Fejler
            det sidste forsøg, skal fejlen have lov at slippe igennem.

            Programmet læser antallet af forsøg og derefter, hvor mange gange låsen sætter sig fast. For `3` og `2`:

            ```text
            running open_chest
            attempt 1 failed
            attempt 2 failed
            loot: gold
            ```

            Den første linje kommer fra funktionens navn, så bevar det med `functools.wraps`.
            """,
            [
                "Loop over `range(1, times + 1)` inde i `wrapper`, med `try`/`except ConnectionError` i loopet.",
                "Brug `return` inde i `try`, når kaldet lykkes.",
                "Ved sidste forsøg sender et `raise` uden noget efter den samme fejl videre.",
            ]),

        ["python.context-managers-and-files"] = new(
            "Alt eller intet",
            """
            En butik tager imod flere køb som én ordre. Slipper guldet op undervejs, skal hele ordren fortrydes.
            Gør context manageren `transaction` færdig, så den gendanner `purse`, når der bliver udløst en `ValueError`,
            og derefter lader fejlen fortsætte.

            Den første linje er startguldet. Hver af de andre linjer er en ordre: en liste med priser. Efter hver
            ordre udskriver du `ok` eller `rolled back` og det guld, der er tilbage. For `100`, `30 20` og `40 40`:

            ```text
            ok 50
            rolled back 50
            ```
            """,
            [
                "Gem en kopi af `purse` før `yield`.",
                "En fejl i `with`-blokken bliver udløst ved `yield`, så sæt `try`/`except ValueError` omkring den.",
                "Gendan kopien, og brug så `raise` igen, så programmet kan udskrive `rolled back`.",
            ]),

        ["python.type-hints"] = new(
            "Nul er også en score",
            """
            Hver linje indeholder et navn og en score. `parse_score` lover `int | None`: tallet for et helt tal
            på 0 eller derover, ellers `None`. Ret programmet, så en score på 0 tæller med.

            Udskriv en linje for hver spiller og derefter den bedste (den første, hvis flere står lige).
            For `ada 40`, `bob x` og `cy 0`:

            ```text
            ada: 40
            bob: invalid
            cy: 0
            best: ada 40
            ```

            Er der ingen gyldig score, er den sidste linje `best: none`.
            """,
            [
                "`parse_score` er allerede rigtig. Kig på, hvordan resultatet bliver testet.",
                "`0` er falsy. Hvilken sammenligning er kun sand, når værdien mangler?",
                "Brug `if score is None:` til det ugyldige tilfælde.",
            ]),

        ["python.protocols-and-dunder-methods"] = new(
            "En mønt, der opfører sig ordentligt",
            """
            Gør klassen `Gold` færdig, så `+`, `==`, `<` og sets virker med den. To punge med samme beløb er lig
            hinanden og tæller som én i et set.

            Programmet læser beløb på én linje. For `10 30 20 10` udskriver det:

            ```text
            total: Gold(70)
            richest: Gold(30)
            distinct: 3
            ```
            """,
            [
                "`sum()` kræver `__add__`, og den skal returnere en ny `Gold`.",
                "`max()` kan nøjes med `__lt__` til at sammenligne.",
                "Et set kræver både `__eq__` og `__hash__`.",
            ]),

        ["python.asyncio"] = new(
            "Spejdere på samme tid",
            """
            Spejderne bliver sendt af sted samlet og melder sig, når de er færdige. Startkoden venter på én
            spejder, før den sender den næste. Kør dem samtidig med en `asyncio.TaskGroup`.

            Hver linje med input indeholder et navn og turens længde. Hver spejder udskriver `back: name` ved
            hjemkomsten, så den hurtigste kommer først. Når alle er tilbage, udskriver du rapporterne i samme
            rækkefølge som i **input**. For `ada 3`, `bob 1` og `cy 2`:

            ```text
            back: bob
            back: cy
            back: ada
            reports: ADA BOB CY
            ```
            """,
            [
                "Åbn `async with asyncio.TaskGroup() as group:`, og kald `group.create_task(...)` for hver tur.",
                "Gem dine tasks i en liste i samme rækkefølge som input.",
                "Efter `async with`-blokken er alle tasks færdige: læs `task.result()`.",
            ]),
    };
}
