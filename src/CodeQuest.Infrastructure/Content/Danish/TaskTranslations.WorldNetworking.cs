namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> WorldNetworking = new()
    {
        ["world.networking.anybody-there"] = new(
            "Er der nogen?",
            """
            Flagermusen Ping råber et tal ud i mørket og venter på ekkoet. Find ud af, hvor godt det gik.

            Hver linje i inputtet er `<tid> shout <tal>` (et råb) eller `<tid> echo <tal>` (et ekko). Tiderne er hele millisekunder, og linjerne står i tidsrækkefølge. Hvert råb har sit eget tal.

            Et ekko tæller, når det kommer tilbage højst 1000 ms efter råbet med samme tal. Kun det første ekko af et råb tæller. Ignorer et ekko af et tal, som ingen har råbt.

            Udskriv tre linjer som i eksemplet: hvor mange råb der blev sendt, og hvor mange der kom tilbage, hvor mange procent der gik tabt (rundet ned), og det hurtigste og det langsomste ekko i ms. Kom intet tilbage, er den tredje linje `nobody there`. Der er altid mindst ét råb.

            ```text
            0 shout 1
            20 echo 1
            1000 shout 2
            1085 echo 2
            2000 shout 3
            3000 shout 4
            3012 echo 4
            ```

            ```text
            sent 4, back 3
            lost 25%
            fastest 12, slowest 85
            ```
            """,
            [
                "Et ekko siger kun sit tal. Hvad skal du have skrevet ned for at vide, hvor lang tid det tog?",
                "Brug to dictionaries: én fra tal til råbets tid og én fra tal til ventetid. Spring et ekko over, hvis dets tal allerede er i den anden.",
            ]),

        ["world.networking.round-and-round"] = new(
            "Rundt og rundt",
            """
            To routere tror hver især, at den anden kender vejen. Uden en grænse ville en pakke mellem dem aldrig stoppe. Den grænse er TTL, et tal, som hver router trækker 1 fra.

            Den første linje i inputtet er `ttl start mål`, hvor `ttl` er mindst 1. Alle andre linjer er `router næste`: hvor den router sender pakker til målet hen.

            Følg pakken fra `start`. Hver router, den når, gør sådan her, i denne rækkefølge:

            1. Er routeren målet, er pakken nået frem.
            2. Træk 1 fra TTL. Er den nu 0, bliver pakken smidt væk her.
            3. Send pakken til den næste router. Har denne router ingen linje på listen, er der ingen rute.

            Udskriv de routere, pakken nåede, med ` > ` imellem. På næste linje udskriver du `arrived` (nået frem), `thrown away at <router>` (smidt væk) eller `no route at <router>` (ingen rute). Nåede pakken en router mere end én gang, så udskriv `going in circles` som tredje linje.

            ```text
            5 hut mast
            hut pier
            pier rock
            rock pier
            ```

            ```text
            hut > pier > rock > pier > rock
            thrown away at rock
            going in circles
            ```
            """,
            [
                "Skriv de tre regler som tre `if`-sætninger i samme rækkefølge som i teksten. Hvilke af dem slutter løkken?",
                "Det sidste element i `path` er der, hvor pakken er. Kør i en uendelig løkke, brug `break` med en besked, når en regel slutter rejsen, og tilføj ellers `way[here]`.",
            ]),

        ["world.networking.yesterdays-page"] = new(
            "Siden fra i går",
            """
            Man spørger ikke om den samme adresse hver gang. Man skriver svaret ned, og det gælder i så mange sekunder, som DNS-postens TTL siger. Derefter kan det være forkert, og så må man spørge igen.

            Den første linje i inputtet er antallet af navne `n`. Så følger `n` linjer `navn ttl`. Resten af linjerne er opslag, `<sekund> <navn>`, i tidsrækkefølge.

            Udskriv en af disse for hvert opslag:

            - `no such name`, hvis navnet ikke er på listen
            - `remembered, N left`, hvis svaret allerede er skrevet ned og stadig gælder, hvor N er det antal sekunder, det har tilbage
            - `asked`, hvis nogen må spørge. Svaret bliver så skrevet ned, og det gælder fra det sekund.

            Et svar med en TTL på 60, som der blev spurgt om i sekund 100, gælder til og med sekund 159. At kigge på et nedskrevet svar får det ikke til at gælde længere.

            ```text
            2
            map.isles 60
            mail.isles 300
            100 map.isles
            159 map.isles
            160 map.isles
            161 mail.isles
            170 fish.isles
            ```

            ```text
            asked
            remembered, 1 left
            asked
            asked
            no such name
            ```
            """,
            [
                "Hvilket ene tal skal du skrive ned for hvert navn, så du senere kan se, om svaret stadig gælder?",
                "Brug en dictionary fra navn til det sekund, hvor svaret holder op med at gælde, `now + ttl`. Svaret gælder, så længe det sekund er større end `now`.",
            ]),

        ["world.networking.secret"] = new(
            "Et kabel for meget",
            """
            Nogen så et løst kabel og satte det i for at være hjælpsom. Nu er der en ring, og ét råb til alle kører rundt i den for evigt.

            Træk kabler ud, indtil der ikke er en ring nogen steder. Alle par af switche, der kunne nå hinanden før, skal stadig kunne det, og de kabler, der bliver siddende, skal koste så lidt som muligt i alt.

            Inputtet beskriver kablerne. Enten er den første linje `list`, og alle andre linjer er et kabel `switch switch pris`. Eller også er den eneste linje `gen n m`, som står for `m` kabler mellem `n` switche; den givne kode bygger dem. Et kabel kan have begge ender i samme switch, og der kan være flere kabler mellem de samme to switche.

            Udskriv tre linjer:

            - `unplug U`, antallet af kabler, du trækker ud
            - `cost C`, den samlede pris for de kabler, der bliver siddende
            - `groups G`, antallet af grupper af switche, der kan nå hinanden. Tæl kun switche, der har et kabel.

            ```text
            list
            hut mast 4
            mast rock 1
            rock hut 3
            pier boat 2
            ```

            ```text
            unplug 1
            cost 6
            groups 2
            ```
            """,
            [
                "Begynd med alle kabler trukket ud, og sæt dem i igen ét ad gangen. I hvilken rækkefølge, hvis det skal være billigt?",
                "Tag kablerne fra det billigste til det dyreste. Et kabel laver en ring, præcis når dets to ender allerede er i samme gruppe, så lad det være ude.",
                "Giv hver switch en `boss`, til at begynde med sig selv. Følger du cheferne til enden, finder du gruppens leder. To grupper bliver til én, når den ene leder får den anden som chef.",
            ]),
    };
}
