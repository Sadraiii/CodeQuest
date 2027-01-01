namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> Architecture2 = new()
    {
        ["architecture.domain-modelling"] = new(
            "Hold gruppen gyldig",
            """
            En `Party` skal overholde to invarianter: højst 4 helte, og ingen helt to gange. `Hero` er en værdi med et navn og
            en klasse.

            Input: et tal `n` og derefter `n` linjer `join navn klasse` eller `leave navn`.

            Udskriv `joined navn` eller `refused navn` for hvert `join`. Hvis en, der ikke er i gruppen, forlader den, sker der intet.
            Udskriv til sidst navnene i den rækkefølge, de kom med, adskilt af mellemrum (eller `empty`).

            ```text
            3
            join Ada mage
            join Ada knight
            join Bo archer
            ```

            ```text
            joined Ada
            refused Ada
            joined Bo
            Ada Bo
            ```
            """,
            [
                "Tjek begge regler, før du tilføjer noget.",
                "Det samme navn med en anden klasse er stadig den samme helt her. Sammenlign navne.",
            ]),

        ["architecture.events"] = new(
            "Reagér på det, der skete",
            """
            Skriv en eventbus, så en ny reaktion aldrig ændrer koden, der udgiver hændelsen.

            Input: et tal `n` og derefter `n` linjer `navn antal_lektioner`, som hver betyder, at helten har klaret en lektion.

            For hver hændelse udskriver XP-handleren `navn +10 XP`. Derefter udskriver badge-handleren `navn earned a badge`,
            men kun når antallet af lektioner kan deles med 5. Handlerne skal køre i den rækkefølge, de abonnerede.

            ```text
            2
            Ada 5
            Bo 2
            ```

            ```text
            Ada +10 XP
            Ada earned a badge
            Bo +10 XP
            ```
            """,
            [
                "`publish` går `handlers` igennem og kalder hver af dem med de samme argumenter.",
                "`done % 5 == 0` er sandt for 5, 10, 15 og så videre.",
            ]),

        ["architecture.commands-and-queries"] = new(
            "Spørg uden at ændre",
            """
            `next_ticket` både ændrer køen og svarer, så at tjekke, hvem der er den næste, fjerner vedkommende. Del den i en
            query, `peek()`, der kun kigger, og en command, `advance()`, der kun fjerner.

            Input: et tal `n` og derefter `n` linjer: `add navn`, `peek` eller `serve`.

            `peek` udskriver det næste navn eller `none`. `serve` udskriver det næste navn og fjerner det, eller udskriver `none`.

            ```text
            4
            add Ada
            peek
            peek
            serve
            ```

            ```text
            Ada
            Ada
            Ada
            ```
            """,
            [
                "`peek` læser `queue[0]` og lader listen være.",
                "`advance` fjerner det første navn, men må ikke gøre noget, når køen er tom.",
            ]),

        ["architecture.monoliths-and-services"] = new(
            "Hold grænsen",
            """
            I en modulær monolit må `orders` ikke læse lagermodulets data. Det må kun spørge modulet `Stock`.
            Giv `Stock` metoderne `available(item)` og `reserve(item, amount)`.

            Input: et antal varer `k`, derefter `k` linjer `vare antal`, så `n` og derefter `n` linjer `vare antal` (ordrer).

            En ordre accepteres, når der er nok: reservér den og udskriv `ok vare antal`. Ellers udskriv `no <vare> <ledige>`,
            hvor `<ledige>` er det, der er ledigt. Ukendte varer har 0.

            ```text
            1
            rope 3
            3
            rope 2
            rope 2
            rope 1
            ```

            ```text
            ok rope 2
            no rope 1
            ok rope 1
            ```
            """,
            [
                "`dict.get(item, 0)` svarer 0 for en ukendt vare.",
                "`place_order` må kun tilgå lageret gennem de to metoder i `Stock`.",
            ]),

        ["architecture.designing-for-failure"] = new(
            "Afbryd kredsløbet",
            """
            Byg en circuit breaker. Efter **3 fejl i træk** åbner den og **springer de næste 2 kald over**. Derefter slipper den
            ét kald igennem: lykkes det, lukker den; fejler det, åbner den igen og springer 2 kald mere over.

            Input: et tal `n` og derefter `n` linjer `ok` eller `fail`: det, servicen ville svare, hvis den blev kaldt.

            Udskriv `called ok`, `called fail` eller `skipped` for hver linje. Et oversprunget kald når aldrig servicen.

            ```text
            6
            fail
            fail
            fail
            ok
            ok
            ok
            ```

            ```text
            called fail
            called fail
            called fail
            skipped
            skipped
            called ok
            ```
            """,
            [
                "Klar overspringningen først: er `to_skip` over 0, så tæl ned og returnér `skipped`.",
                "Kun en succes nulstiller fejltælleren, så prøvekaldet efter pausen åbner den igen, hvis det fejler.",
            ]),

        ["architecture.caching-and-scaling"] = new(
            "Hold cachen ærlig",
            """
            En rangliste læser scorer gennem en cache. Skrivninger må ikke efterlade gamle værdier.

            Input: et tal `n` og derefter `n` linjer: `set navn score` eller `get navn`.

            `set` gemmer scoren i databasen og fjerner navnet fra cachen. `get` udskriver scoren, og hvor den kom fra: `12 db` ved et miss (gem den så i
            cachen) eller `12 cache` ved et træf. Et navn, der aldrig er sat, udskriver `0 db` og caches ikke.

            ```text
            5
            set ada 12
            get ada
            get ada
            set ada 20
            get ada
            ```

            ```text
            12 db
            12 cache
            20 db
            ```
            """,
            [
                "Fjern navnet fra cachen, når du skriver. `cache.pop(name, None)` er sikkert, hvis det ikke er der.",
                "Gem kun et navn i cachen, hvis det står i databasen.",
            ]),

        ["architecture.decisions-and-change"] = new(
            "Kvæl den gamle kode",
            """
            Flyt en prisberegning over i ny kode, én varetype ad gangen, og hold svarene ens.
            `new_price` overtager `book`; `old_price` klarer stadig resten. Routeren bestemmer, hvilken der kører.

            Input: et tal `n` og derefter `n` linjer `type antal`.

            Bøger koster 10 pr. stk., og for hver 5, man køber, er 1 gratis. Alt andet klares af `old_price`.
            Udskriv `pris via new` eller `pris via old` for hver linje.

            ```text
            3
            book 5
            pen 3
            map 2
            ```

            ```text
            40 via new
            6 via old
            10 via old
            ```
            """,
            [
                "Den nye kode skal give de samme svar som den gamle gren for bøger.",
                "`MIGRATED` må kun indeholde de typer, der er flyttet: kun `book`.",
            ]),
    };
}
