namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> Networking1 = new()
    {
        ["networking.layers-and-encapsulation"] = new(
            "Pak framen ud",
            """
            En frame er kommet ind som én linje. Headerne kommer først, hver efterfulgt af `|`, og beskeden står til sidst.

            Udskriv hvert lag på sin egen linje, yderst først, som `lag: header`. Udskriv derefter `data: beskeden`. Lagenes navne er i rækkefølge `link`, `internet` og `transport`. Selve beskeden kan indeholde `|`.

            ```text
            ETH|IP|TCP|GET /
            ```

            ```text
            link: ETH
            internet: IP
            transport: TCP
            data: GET /
            ```
            """,
            [
                "`split(\"|\", 3)` deler kun ved de første tre streger, så streger i beskeden bliver stående.",
                "Tre headere og én besked giver fire dele. Udskriv dem i den rækkefølge, de står.",
            ]),

        ["networking.bits-and-addresses"] = new(
            "Fra adresse til tal",
            """
            Læs én IPv4-adresse. Udskriv den som ét heltal og derefter binært som fire grupper på 8 bit adskilt af punktummer.

            ```text
            192.168.1.20
            ```

            ```text
            3232235796
            11000000.10101000.00000001.00010100
            ```
            """,
            [
                "Start med 0. For hver oktet skubber du det, du har, 8 bit til venstre og lægger den nye til.",
                "`format(octet, \"08b\")` giver 8 bit med foranstillede nuller. `\".\".join(...)` sætter punktummerne ind.",
            ]),

        ["networking.subnets-and-cidr"] = new(
            "Hvor bor den?",
            """
            Læs en adresse med præfiks, fx `192.168.1.20/24`. Udskriv netværksadressen, broadcastadressen og antallet af værtsadresser, der kan bruges, én pr. linje. Præfikset ligger mellem 8 og 30.

            ```text
            192.168.1.20/24
            ```

            ```text
            192.168.1.0
            192.168.1.255
            254
            ```
            """,
            [
                "Præfikset siger, hvor mange bit der bliver. Det er ikke altid et helt antal oktetter.",
                "`ipaddress.ip_network(text, strict=False)` tager imod en værtsadresse, eller du kan selv maskere tallet på 32 bit.",
            ]),

        ["networking.subnetting-a-network"] = new(
            "Planlæg subnettene",
            """
            Første linje er et `/24`-netværk. Anden linje siger, hvor mange værter hvert hold har brug for, adskilt af mellemrum. Der er altid plads til holdene.

            Giv hvert hold den mindste blok, der passer, **det største hold først**, i forlængelse af hinanden fra netværkets start. Udskriv én linje pr. hold i den rækkefølge: `værter netværk/præfiks`.

            ```text
            192.168.1.0/24
            20 100 50
            ```

            ```text
            100 192.168.1.0/25
            50 192.168.1.128/26
            20 192.168.1.192/27
            ```
            """,
            [
                "Sortér holdene fra størst til mindst, før du deler noget ud.",
                "Find for hvert hold den mindste toerpotens, der rummer `værter + 2`. Flyt derefter adressen så langt frem.",
            ]),

        ["networking.ethernet-and-arp"] = new(
            "Lær switchen op",
            """
            Simulér en switch. Hver inputlinje er én frame: `port afsender modtager`. Læs, til inputtet slutter.

            For hver frame lærer du først, at `afsender` sidder på `port`. Udskriv derefter `to N`, hvis modtagerens port er kendt, ellers `flood`. Sidder modtageren på samme port, som framen kom ind på, udskriver du `drop`. Modtageren `ff` er broadcastadressen og oversvømmes altid.

            ```text
            1 aa bb
            2 bb aa
            1 aa bb
            ```

            ```text
            flood
            to 1
            to 2
            ```
            """,
            [
                "Hold en dictionary fra adresse til port. Opdatér den med afsenderen, før du slår modtageren op.",
                "Tjek tilfældene i rækkefølge: broadcast eller ukendt, så samme port, så en kendt port.",
            ]),
    };
}
