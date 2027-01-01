namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> WorldPython = new()
    {
        ["world.python.one-egg"] = new(
            "Ét æg er ikke en tuple",
            """
            Dels menuprogram tror, at slangen spiser `e, g, g`. Nogen har glemt et komma, og så gjort det to gange til.

            **Input:** dyrenavne, ét pr. linje. Menuen står allerede i programmet:
            badger spiser worm, root og beetle, snake spiser egg, owl spiser mouse, bear spiser honey og fish.

            **Output:** for hvert navn én linje med navnet, antallet af retter i parentes og retterne adskilt
            af `, `. Et dyr, der ikke står på menuen, har én ret: `nothing`.

            ```text
            badger
            snake
            yeti
            ```

            ```text
            badger (3): worm, root, beetle
            snake (1): egg
            yeti (1): nothing
            ```
            """,
            [
                "Hvilken type er `foods` for slangen? Hvad får du, når du looper over den?",
                "Parenteser alene laver ikke en tuple. Tjek alle steder, der skal holde netop én ret, ikke kun menuen.",
                "En tuple med ét element skal have et komma til sidst, som i `(5,)`. Det mangler tre steder.",
            ]),

        ["world.python.two-names"] = new(
            "To navne, én liste",
            """
            Del tegner en plan for nye hylder i hulen, på en kopi. De rigtige hylder ændrer sig også.

            **Input:** første linje er hylderne adskilt af `|`, med tingene på en hylde adskilt af mellemrum.
            Hver af de næste linjer er en ændring i planen:

            - `add N item` lægger tingen bagerst på hylde nummer `N` (den første hylde er 1).
            - `new item` tilføjer en ny hylde til sidst med den ting på.

            **Output:** de rigtige hylder efter `before: ` og derefter planen efter `after: `, begge skrevet som
            første inputlinje, med ` | ` mellem hylderne. Ændringerne må ikke røre de rigtige hylder. Uden
            ændringer viser de to linjer de samme hylder.

            ```text
            worm root | egg
            add 1 beetle
            new honey
            ```

            ```text
            before: worm root | egg
            after: worm root beetle | egg | honey
            ```
            """,
            [
                "Se på linjen, der laver `plan`. Hvor mange lister findes der bagefter?",
                "`shelves.copy()` giver en ny ydre liste, men hver hylde i den er stadig den samme liste som før.",
                "Kopiér også hver hylde: byg planen med en comprehension, eller brug `copy.deepcopy`.",
            ]),

        ["world.python.left-open"] = new(
            "Stod åben",
            """
            Dels program åbner fire filer og lukker dem til sidst. Crasher det undervejs, når det aldrig så langt.

            Startkoden har en klasse `File`, der udskriver, hvad der sker med den. Lad klassen være, som den er.

            **Input:** første linje er fire filnavne. Hver af de næste linjer er `N text`: skriv teksten til fil
            nummer `N` (1 til 4).

            **Output:** `File` udskriver linjerne for `open`, skrivning og `close`. Din opgave er lukningen:

            - Alle filer, der blev åbnet, lukkes, den senest åbnede først.
            - Skrives teksten `boom`, går det galt: luk filerne, og udskriv så `error: NAME broke`. Resten af linjerne skrives ikke.
            - En fil med navnet `locked` kan ikke åbnes: luk dem, der allerede er åbne, og udskriv så `error: locked is locked`.
            - Går alt godt, udskriver du `done`, efter filerne er lukket.

            ```text
            log map loot list
            1 hi
            3 boom
            2 never
            ```

            ```text
            open log
            open map
            open loot
            open list
            log: hi
            close list
            close loot
            close map
            close log
            error: loot broke
            ```
            """,
            [
                "Hvilke linjer bliver aldrig kørt, når `write` kaster en fejl?",
                "`finally` kører på vej ud, med eller uden fejl. En context manager lavet med `@contextmanager` kan have den. Hvad hvis den tredje fil ikke kan åbnes?",
                "Start med en tom liste, læg hver fil i den inde i `try`, og luk listen i omvendt rækkefølge i `finally`.",
            ]),

        ["world.python.secret"] = new(
            "Den ufærdige funktion",
            """
            Nogen skrev testene til `memoize(maxsize)` og gik hjem. Decoratoren gør stadig ingenting.

            `memoize(maxsize)` husker resultater, så en funktion ikke kører igen med det samme argument. Testene kræver:

            - Hver dekoreret funktion har sin **egen** hukommelse med højst `maxsize` resultater (mindst 1).
            - Når der ikke er plads til et nyt resultat, glemmes det, der blev **brugt** for længst tid siden. At hente et husket resultat tæller som at bruge det.
            - Resultatet `None` huskes som alle andre.
            - Et kald, der kaster en fejl, gemmer intet og skubber intet ud.
            - Den dekorerede funktion beholder sit navn.

            **Input:** første linje er `maxsize`. Hver af de næste linjer er et funktionsnavn og et helt tal.
            Funktionerne `square`, `half` (`None` for ulige tal) og `inverse` (`100 // n`) står i programmet.

            **Output:** er allerede skrevet for dig. En funktion udskriver `run ...`, når den faktisk kører, og
            hvert kald udskriver sit resultat eller `error`.

            ```text
            2
            square 3
            square 3
            half 3
            inverse 0
            ```

            ```text
            run square 3
            square(3) = 9
            square(3) = 9
            run half 3
            half(3) = None
            run inverse 0
            inverse(0) = error
            ```
            """,
            [
                "Hvor skal dictionaryen oprettes, for at hver funktion får sin egen?",
                "En dict husker rækkefølgen, nøglerne blev tilføjet i. Hvad sker der med rækkefølgen, hvis du `pop`'er en nøgle og lægger den ind igen? Og test med `in`, for et gemt resultat kan være `None`.",
                "Den første nøgle er den, der blev brugt for længst tid siden. Slet den først, når `func` har returneret, og hukommelsen er fuld.",
            ]),
    };
}
