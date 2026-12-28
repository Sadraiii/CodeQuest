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
    };
}
