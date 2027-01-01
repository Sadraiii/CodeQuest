namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> Networking2 = new()
    {
        ["networking.routing"] = new(
            "Vælg ruten",
            """
            Første linje er antallet af ruter `r`. Derefter kommer `r` linjer `netværk/præfiks hop` og så én destinationsadresse pr. linje, til inputtet slutter.

            Udskriv for hver destination hoppet for den rute, der passer og har det længste præfiks. Udskriv `unreachable`, hvis ingen passer.

            ```text
            3
            0.0.0.0/0 internet
            10.0.0.0/8 core
            10.1.0.0/16 lab
            10.1.2.3
            10.9.9.9
            8.8.8.8
            ```

            ```text
            lab
            core
            internet
            ```
            """,
            [
                "Saml alle ruter, der indeholder adressen, før du vælger.",
                "`network.prefixlen` er længden. Tag den rute med den største, og husk en tom liste.",
            ]),

        ["networking.ipv6"] = new(
            "Forkort adressen",
            """
            Hver inputlinje er en IPv6-adresse skrevet helt ud, otte grupper på fire cifre. Læs, til inputtet slutter.

            Udskriv for hver den korte form, et mellemrum og så dens slags: `loopback`, `link-local`, `multicast` eller `other`.

            ```text
            2001:0db8:0000:0000:0000:ff00:0042:8329
            0000:0000:0000:0000:0000:0000:0000:0001
            ```

            ```text
            2001:db8::ff00:42:8329 other
            ::1 loopback
            ```
            """,
            [
                "`ipaddress.IPv6Address(line)` udskriver sig selv i den korte form.",
                "Det samme objekt kan svare på `is_loopback`, `is_link_local` og `is_multicast`.",
            ]),

        ["networking.udp-and-ports"] = new(
            "Læs UDP-headeren",
            """
            Læs ét datagram som en linje hexadecimale cifre: headeren på 8 byte efterfulgt af dataene.

            Udskriv `source`, `destination` og `data`, hver på sin egen linje, som i eksemplet. `data` er antallet af databyte, taget fra længdefeltet. Udskriv derefter tjenesten på modtagerporten: `dns` for 53, `dhcp` for 67, `ntp` for 123, ellers `unknown`.

            ```text
            d4310035000c0000aabbccdd
            ```

            ```text
            source 54321
            destination 53
            data 4
            dns
            ```
            """,
            [
                "Hvert felt er to byte. `int.from_bytes(datagram[0:2], \"big\")` læser det første.",
                "Længdefeltet tæller headerens 8 byte med, så træk dem fra.",
            ]),

        ["networking.tcp-connections"] = new(
            "Følg forbindelsen",
            """
            Simulér klientsiden af TCP. Hver inputlinje er én hændelse. Start i `CLOSED`, og udskriv tilstanden efter hver hændelse. Disse skift er tilladt:

            | Tilstand | Hændelse | Ny tilstand |
            | --- | --- | --- |
            | CLOSED | connect | SYN-SENT |
            | SYN-SENT | SYN-ACK | ESTABLISHED |
            | ESTABLISHED | close | FIN-WAIT-1 |
            | FIN-WAIT-1 | ACK | FIN-WAIT-2 |
            | FIN-WAIT-2 | FIN | TIME-WAIT |
            | TIME-WAIT | timeout | CLOSED |

            `RST` sender enhver tilstand til `CLOSED`. Alle andre hændelser lader tilstanden være. Det er en forenklet, simuleret forbindelse.

            ```text
            connect
            SYN-ACK
            close
            ACK
            FIN
            timeout
            ```

            ```text
            SYN-SENT
            ESTABLISHED
            FIN-WAIT-1
            FIN-WAIT-2
            TIME-WAIT
            CLOSED
            ```
            """,
            [
                "Læg tabellen i en dictionary med `(tilstand, hændelse)` som nøgle.",
                "`moves.get((state, event), state)` beholder tilstanden, når et skift ikke står i tabellen. Tag `RST` først.",
            ]),
    };
}
