namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> Networking3 = new()
    {
        ["networking.reliable-delivery"] = new(
            "Saml strømmen",
            """
            Hver inputlinje er et segment, der er kommet frem: `sekvensnummer tekst`. Teksten har ingen mellemrum. Strømmen starter ved byte 1, hvert tegn er én byte, og nogle segmenter kan komme to gange.

            Udskriv efter hvert segment ACK-nummeret: den første byte, der stadig mangler. Når inputtet slutter, udskriver du den tekst, der er modtaget uden huller.

            ```text
            1 hel
            7 net
            4 lo-
            ```

            ```text
            4
            4
            10
            hello-net
            ```
            """,
            [
                "Gem segmenter, der kommer for tidligt, i en dictionary med sekvensnummeret som nøgle.",
                "Læg efter hver ankomst ventende segmenter til teksten, så længe et starter ved `len(text) + 1`.",
            ]),

        ["networking.dns"] = new(
            "Slå navnet op",
            """
            Første linje er antallet af poster `r`. Derefter kommer `r` linjer `navn type værdi`, hvor type er `A` eller `CNAME`. Resten af linjerne er navne, der skal slås op. Posterne er simulerede.

            Følg for hvert navn `CNAME`-posterne, til du når en `A`-post, og udskriv dens adresse. Udskriv `not found`, hvis kæden slutter uden en, og `loop`, hvis den vender tilbage til et navn, den allerede har besøgt.

            ```text
            3
            web.test A 203.0.113.7
            shop.test CNAME web.test
            blog.test CNAME shop.test
            blog.test
            web.test
            mail.test
            ```

            ```text
            203.0.113.7
            203.0.113.7
            not found
            ```
            """,
            [
                "Så længe navnet har en `CNAME`-post, skifter du navnet ud med dens værdi.",
                "Hold et set med de navne, du har besøgt. Ser du et igen, kører posterne i ring.",
            ]),

        ["networking.dhcp-and-nat"] = new(
            "Styr NAT-tabellen",
            """
            Simulér en router med den offentlige adresse `203.0.113.1`. Hver inputlinje er en af disse:

            - `out adresse port`: en enhed sender en pakke. Giv hvert nyt par af adresse og port den næste offentlige port fra 40000, og brug den igen for det samme par. Udskriv `203.0.113.1:offentligport`.
            - `in offentligport`: et svar kommer ind. Udskriv `adresse:port` for den enhed, det hører til, eller `drop`, hvis ingen post har den port.

            ```text
            out 192.168.1.10 51000
            out 192.168.1.11 51000
            in 40001
            in 40000
            ```

            ```text
            203.0.113.1:40000
            203.0.113.1:40001
            192.168.1.11:51000
            192.168.1.10:51000
            ```
            """,
            [
                "Hold to dictionaries: én fra enheden til dens offentlige port og én den anden vej.",
                "Et nyt par får `40000 + len(outgoing)`. Gem det i begge retninger.",
            ]),

        ["networking.troubleshooting"] = new(
            "Stil diagnosen",
            """
            Læs fem linjer med testresultater for én computer: `address værdi` og derefter `gateway`, `server`, `dns` og `service`, hver efterfulgt af `ok` eller `fail`.

            Udskriv det første problem, du finder, tjekket i denne rækkefølge: en adresse, der starter med `169.254.`, er `no dhcp`; derefter er en fejlet `gateway` `local network`, en fejlet `server` `route`, en fejlet `dns` `name lookup` og en fejlet `service` `service`. Er intet galt, udskriver du `ok`.

            ```text
            address 192.168.1.20
            gateway ok
            server ok
            dns fail
            service fail
            ```

            ```text
            name lookup
            ```
            """,
            [
                "`dict(line.split() for line in ...)` laver de fem linjer til en dictionary.",
                "Tjek adressen først. Gå derefter en liste af `(test, problem)`-par igennem, og stop ved den første fejl.",
            ]),
    };
}
