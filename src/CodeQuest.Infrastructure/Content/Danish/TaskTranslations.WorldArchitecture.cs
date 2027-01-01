namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> WorldArchitecture = new()
    {
        ["world.architecture.leaning-rooms"] = new(
            "To, der læner sig op ad hinanden",
            """
            Bæveren Seam vil bygge ét rum om ad gangen. Det går ikke med to rum, der har brug for hinanden.

            Hver linje i inputtet er et rum, et kolon og de rum, det bruger, med mellemrum imellem. Det kan være ingen. Et rum kan blive brugt uden at have sin egen linje, og et rum kan bruge sig selv, men det tæller ikke.

            Udskriv hvert par af rum, der bruger hinanden, som `a <> b` med de to navne i alfabetisk rækkefølge. Hvert par udskrives én gang, og parrene står i alfabetisk rækkefølge, først efter det første navn og så efter det andet. Er der ikke et sådant par, så udskriv `nothing leans`.

            ```text
            shop: stock mail
            stock: shop
            mail: clock
            ```

            ```text
            shop <> stock
            ```
            """,
            [
                "Kig for hvert rum på de rum, det bruger. Hvad skal gælde for et af dem, for at de to er et par?",
                "Behold kun et par, når det første navn kommer før det andet. Så bliver hvert par fundet én gang, og et rum danner aldrig par med sig selv. `uses.get(other, [])` hjælper med rum, der ikke har en linje.",
            ]),

        ["world.architecture.wrong-way-up"] = new(
            "Den forkerte vej op",
            """
            Vand løber nedad, og det bør pilene mellem lag også gøre. Et lag må bruge sig selv og alt under sig, men aldrig noget over sig. Find de filer, der bryder reglen.

            Den første linje i inputtet nævner lagene fra top til bund. Alle andre linjer er en fil: dens navn, dens lag og de filer, den bruger, med mellemrum imellem. Det kan være ingen. Alle filer, der bliver brugt, har deres egen linje, nogle gange længere nede.

            Udskriv `fil -> brugt` for hver brug, der går opad. Gå filerne igennem i inputtets rækkefølge og det, de bruger, i den rækkefølge, det står. Udskriv til sidst `N to move`, hvor N er antallet af linjer, du har udskrevet.

            ```text
            web rules data
            page web prices
            prices rules table
            table data prices
            ```

            ```text
            table -> prices
            1 to move
            ```
            """,
            [
                "En fil kan bruge en anden, der først står længere nede i inputtet. Hvad skal du vide om alle filer, før du kan dømme den første?",
                "Gå linjerne igennem to gange. Første gang gemmer du hver fils lag som et tal, `layers.index(layer)`. Anden gang sammenligner du tallene.",
            ]),

        ["world.architecture.when-one-falls"] = new(
            "Når én falder",
            """
            En service er gået ned. Spørgsmålet er ikke, om den kan repareres, men hvem den tager med sig.

            Den første linje i inputtet er den service, der gik ned. Alle andre linjer er en service efterfulgt af de services, den har brug for, med mellemrum imellem. Det kan være ingen. Slutter en af dem på `?`, er der en plan B for den. Alle services, som nogen har brug for, har deres egen linje.

            - En service går ned, når noget, den har brug for, er nede, og der ikke er en plan B for det.
            - En service halter, når den stadig er oppe, men noget, den har brug for, er nede, og den kører på plan B.

            Udskriv to linjer: `down: ` efterfulgt af alle services, der er nede, også den første, og `limping: ` efterfulgt af alle services, der halter. Begge lister står i alfabetisk rækkefølge med mellemrum imellem, og en tom liste skrives `nobody`.

            ```text
            bank
            shop cart bank?
            cart bank
            bank
            blog
            home blog shop?
            ```

            ```text
            down: bank cart shop
            limping: home
            ```

            `shop` har en plan B for `bank`, men ikke for `cart`, så den går ned.
            """,
            [
                "Når en service mere går ned, kan andre følge efter, også nogle, du allerede har kigget på. Hvornår kan du være sikker på, at ikke flere falder?",
                "Gå alle services igennem igen og igen, indtil en hel runde ikke føjer nogen til `down`. Find først bagefter dem, der halter. `cart?` er ikke samme tekst som `cart`, så et behov med en plan B matcher aldrig af sig selv.",
            ]),

        ["world.architecture.secret"] = new(
            "Planen uden dato",
            """
            På væggen hænger en plan for at bygge hele huset om. Der står, hvilket rum der skal være færdigt før hvilket, men ikke, hvor man begynder. Ingen har skrevet under.

            Hver linje i inputtet er et rum, et kolon og de rum, der skal være færdige først, med mellemrum imellem. Det kan være ingen. Et rum uden sin egen linje har ikke brug for noget.

            Byg om i runder. I hver runde arbejder du på alle rum, der ikke er færdige, og hvor alle de rum, de har brug for, blev færdige i tidligere runder. Udskriv én linje pr. runde, `round N: ` og rummene i alfabetisk rækkefølge med mellemrum imellem.

            Stop, når der ikke kan begyndes på flere rum. Er der nogen tilbage, så udskriv to linjer mere:

            - `circle: ` og de rum, der aldrig kan begynde, fordi de venter på sig selv, direkte eller gennem andre rum
            - `behind: ` og resten af de rum, der er tilbage. Er der ingen, skriver du `nobody`.

            Begge lister står i alfabetisk rækkefølge med mellemrum imellem.

            ```text
            roof: walls
            walls: floor
            door: lock walls
            lock: key
            key: lock
            ```

            ```text
            round 1: floor
            round 2: walls
            round 3: roof
            circle: key lock
            behind: door
            ```
            """,
            [
                "Tilføj de rum, der kun står efter et kolon, før du går i gang. Hvilke rum kan komme med i første runde?",
                "Find alle rum til en runde, før du markerer nogen af dem som færdige. Ellers kan et rum snige sig med i samme runde som det, det venter på.",
                "Blandt de rum, der er tilbage, kan du følge behovene fra ét rum og se, om du kommer tilbage til det. Gør du det, er det i en cirkel. Ellers venter det bare bag en cirkel.",
            ]),
    };
}
