namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> WorldGitDockerCloud = new()
    {
        ["world.git-docker-cloud.both-changed"] = new(
            "Begge har ændret den",
            """
            To personer tog en kopi af den samme liste, og begge skrev i den. Sæt deres kopier sammen igen.

            Hver linje i inputtet er `navn før min deres`: værdien af én indstilling, før nogen rørte den, i min kopi og i deres. `-` betyder, at indstillingen ikke findes.

            - Har begge kopier samme værdi, er det resultatet.
            - Har kun den ene ændret den, vinder ændringen.
            - Har begge ændret den, og ikke til det samme, er det en konflikt, som et menneske må afgøre.

            Udskriv én linje pr. indstilling i samme rækkefølge: `navn værdi`, eller `navn <min|deres>` med begge værdier ved en konflikt. En indstilling, hvis resultat er `-`, er væk, så den skal ikke udskrives. Udskriv til sidst `conflicts N`, hvor N er antallet af konflikter.

            ```text
            colour red red blue
            size 10 12 14
            crew 3 4 4
            flag yes - yes
            ```

            ```text
            colour blue
            size <12|14>
            crew 4
            conflicts 1
            ```
            """,
            [
                "Er deres værdi den samme som før, har de ikke ændret den. Hvis værdi bruger du så?",
                "Tjek i denne rækkefølge: er de to kopier ens, har kun jeg ændret den, har kun de ændret den? Resten er konflikter. At fjerne en indstilling er også en ændring.",
            ]),

        ["world.git-docker-cloud.start-from-where"] = new(
            "Forfra?",
            """
            Det tog fire minutter at bygge et image, og du havde kun rettet et komma. Find ud af, hvilke trin der skal køre igen.

            Et image bygges ét trin ad gangen, og et færdigt trin bliver genbrugt, så længe intet af det, det bruger, er ændret. Men når først ét trin skal køre igen, skal alle trin efter det også.

            Den første linje i inputtet har de filer, der er ændret, med mellemrum imellem. Den kan være tom. Alle andre linjer er et trin, i rækkefølge: `sekunder navn` efterfulgt af det, trinnet bruger. Det er et vilkårligt antal af disse med mellemrum imellem:

            - en fil, for eksempel `package.json`, som betyder præcis den sti
            - en mappe, som slutter på `/`. `src/` betyder alle filer, hvis sti begynder med `src/`.
            - `.`, som betyder alle filer

            Udskriv `reused N`, antallet af trin, der bliver genbrugt, og derefter `wait S`, det samlede antal sekunder for de trin, der kører igen.

            ```text
            src/app.js
            5 base
            40 install package.json
            3 copy src/ public/
            60 build
            ```

            ```text
            reused 2
            wait 63
            ```
            """,
            [
                "Når svaret er ja for ét trin, er det ja for resten. Hvad kan huske det fra den ene runde i løkken til den næste?",
                "Skriv en lille funktion, der siger, om én ting, et trin bruger, dækker én ændret fil. Sæt `again = True`, når det gælder for nogen af dem, og sæt den aldrig tilbage.",
            ]),

        ["world.git-docker-cloud.which-version"] = new(
            "Nyeste hvad?",
            """
            Der står `latest` på kassen. Der står ikke nyeste hvad, og det blev skrevet i foråret.

            Inputtet er en liste af tags, ét pr. linje, i tilfældig rækkefølge. En udgivelse er et tag, der er præcis et `v` og tre hele tal med punktummer imellem, for eksempel `v1.10.0`. Intet tal begynder med et ekstra 0. Alt andet er ikke en udgivelse: `latest`, `v2.0.0-rc.1`, `1.4.2`, `v3.1`.

            Versioner sammenlignes på det første tal, så på det andet og så på det tredje. Hver del er et tal, så `v1.10.0` er nyere end `v1.9.3`.

            Udskriv den nyeste udgivelse. På næste linje udskriver du `skipped N`, hvor N er antallet af tags, der ikke er udgivelser. Er der slet ingen udgivelse, så udskriv `no release` i stedet for tagget.

            ```text
            v1.9.3
            latest
            v1.10.0
            v2.0.0-rc.1
            ```

            ```text
            v1.10.0
            skipped 2
            ```
            """,
            [
                "Som tekst kommer `v1.9.3` efter `v1.10.0`, fordi `9` kommer efter `1`. Hvad skal du sammenligne i stedet?",
                "Lav `v1.10.0` om til listen `[1, 10, 0]`. Python sammenligner to lister ét element ad gangen, så `max(releases, key=...)` klarer resten.",
            ]),

        ["world.git-docker-cloud.secret"] = new(
            "Der, hvor de skiltes",
            """
            To brancher har ligget herinde så længe, at ingen kan huske, hvor de skiltes. Det kan deres commits.

            Hvert commit kender sine forældre: normalt én, to eller flere efter et merge og ingen for det allerførste. En branch er et navn, der peger på branchens nyeste commit, og dens historik er det commit, dets forældre, deres forældre og så videre helt tilbage.

            Inputtet har en af to former:

            - Den første linje er `list vores deres`, de nyeste commits på de to brancher. Alle andre linjer er et commit efterfulgt af dets forældre, i tilfældig rækkefølge.
            - Den eneste linje er `gen n`, en historik med `n` commits (mindst 10). Den givne kode bygger den.

            Find de commits, der er i begge historikker. Af dem udelader du hvert commit, der er i historikken for et andet, som begge har. Det, der er tilbage, er stedet, hvor de to brancher skiltes. Det er normalt ét commit, men der kan være flere.

            Udskriv navnene på de commits i alfabetisk rækkefølge med mellemrum imellem, eller `never met`, hvis historikkerne intet har til fælles. På næste linje udskriver du `ours A, theirs B`: hvor mange commits der kun er i vores historik, og hvor mange der kun er i deres.

            ```text
            list e d
            a
            b a
            c b
            d b
            e c
            ```

            ```text
            b
            ours 2, theirs 1
            ```
            """,
            [
                "En historik kan være meget lang. Hvad kan du bruge i stedet for en funktion, der kalder sig selv én gang pr. commit?",
                "Brug en liste over commits, du skal besøge, og et set med dem, du har set. Når de to historikker er sets, svarer `&` og `-` på det meste af spørgsmålet.",
                "Har begge et commit, har begge også dets forældre. Derfor er et fælles commit i historikken for et andet fælles, præcis når det er forælder til et fælles commit.",
            ]),
    };
}
