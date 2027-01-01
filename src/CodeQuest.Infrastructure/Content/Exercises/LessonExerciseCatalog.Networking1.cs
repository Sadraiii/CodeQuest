using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> Networking1 =>
    [
        Task("networking", "layers-and-encapsulation", "Unwrap the frame", Difficulty.Beginner,
            """
            A frame has arrived as one line. Its headers come first, each followed by `|`, and the message is last.

            Print each layer on its own line, outermost first, as `layer: header`. Then print `data: message`. The layer names, in order, are `link`, `internet` and `transport`. The message itself may contain `|`.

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
            """
            frame = input()
            parts = frame.split("|")

            print("link:", parts[0])
            print("data:", parts[-1])
            """,
            """
            frame = input()
            link, internet, transport, data = frame.split("|", 3)

            print("link:", link)
            print("internet:", internet)
            print("transport:", transport)
            print("data:", data)
            """,
            [
                "`split(\"|\", 3)` cuts only at the first three bars, so bars in the message survive.",
                "Three headers and one message give four parts. Print them in the order they appear.",
            ],
            [
                Show("ETH|IP|TCP|GET /\n", "link: ETH\ninternet: IP\ntransport: TCP\ndata: GET /"),
                Hide("WIFI|IP|UDP|who is library.test?\n", "link: WIFI\ninternet: IP\ntransport: UDP\ndata: who is library.test?"),
                Hide("ETH|IPV6|TCP|cat log.txt | grep error | wc -l\n", "link: ETH\ninternet: IPV6\ntransport: TCP\ndata: cat log.txt | grep error | wc -l"),
            ]) with
            {
                Pieces = new(
                    """
                    frame = input()
                    link, internet, transport, data = frame.split(«"|"», «3»)

                    print("link:", «link»)
                    print("internet:", internet)
                    print("transport:", transport)
                    print("data:", «data»)
                    """,
                    "\"/\"", "2"),
            },

        Task("networking", "bits-and-addresses", "Address to number", Difficulty.Beginner,
            """
            Read one IPv4 address. Print it as one whole number, then in binary as four groups of 8 bits joined with dots.

            ```text
            192.168.1.20
            ```

            ```text
            3232235796
            11000000.10101000.00000001.00010100
            ```
            """,
            """
            address = input()
            octets = [int(part) for part in address.split(".")]

            # Just adds the parts together
            print(sum(octets))
            print(address)
            """,
            """
            address = input()
            octets = [int(part) for part in address.split(".")]

            number = 0
            for octet in octets:
                number = (number << 8) | octet

            print(number)
            print(".".join(format(octet, "08b") for octet in octets))
            """,
            [
                "Start from 0. For each octet, shift what you have 8 bits left and add the new one.",
                "`format(octet, \"08b\")` gives 8 bits with leading zeros. `\".\".join(...)` puts the dots in.",
            ],
            [
                Show("192.168.1.20\n", "3232235796\n11000000.10101000.00000001.00010100"),
                Hide("10.0.0.1\n", "167772161\n00001010.00000000.00000000.00000001"),
                Hide("255.255.255.255\n", "4294967295\n11111111.11111111.11111111.11111111"),
                Hide("0.0.0.7\n", "7\n00000000.00000000.00000000.00000111"),
            ]) with
            {
                Pieces = new(
                    """
                    address = input()
                    octets = [int(part) for part in address.split(".")]

                    number = 0
                    for octet in octets:
                        number = (number «<< 8») «|» octet

                    print(number)
                    print(".".join(format(octet, «"08b"») for octet in octets))
                    """,
                    ">> 8", "\"b\""),
            },

        Task("networking", "subnets-and-cidr", "Where does it live?", Difficulty.Intermediate,
            """
            Read an address with a prefix, such as `192.168.1.20/24`. Print the network address, the broadcast address and the number of usable host addresses, one per line. The prefix is between 8 and 30.

            ```text
            192.168.1.20/24
            ```

            ```text
            192.168.1.0
            192.168.1.255
            254
            ```
            """,
            """
            text = input()
            address, prefix = text.split("/")

            # Only works for /24
            first = address.rsplit(".", 1)[0]
            print(first + ".0")
            print(first + ".255")
            print(254)
            """,
            """
            import ipaddress

            network = ipaddress.ip_network(input(), strict=False)

            print(network.network_address)
            print(network.broadcast_address)
            print(network.num_addresses - 2)
            """,
            [
                "The prefix says how many bits stay. It is not always a whole number of octets.",
                "`ipaddress.ip_network(text, strict=False)` accepts a host address, or you can mask the 32-bit number yourself.",
            ],
            [
                Show("192.168.1.20/24\n", "192.168.1.0\n192.168.1.255\n254"),
                Hide("10.20.30.40/20\n", "10.20.16.0\n10.20.31.255\n4094"),
                Hide("172.16.5.130/26\n", "172.16.5.128\n172.16.5.191\n62"),
                Hide("10.200.1.9/30\n", "10.200.1.8\n10.200.1.11\n2"),
            ]),

        Task("networking", "subnetting-a-network", "Plan the subnets", Difficulty.Intermediate,
            """
            The first line is a `/24` network. The second line holds how many hosts each team needs, separated by spaces. The teams always fit.

            Give each team the smallest block that fits, **largest team first**, one after another from the start of the network. Print one line per team in that order: `hosts network/prefix`.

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
            """
            import ipaddress

            network = ipaddress.ip_network(input())
            teams = [int(n) for n in input().split()]

            # Gives everyone a /26, in the order they asked
            address = network.network_address
            for hosts in teams:
                print(hosts, f"{address}/26")
                address += 64
            """,
            """
            import ipaddress

            network = ipaddress.ip_network(input())
            teams = [int(n) for n in input().split()]

            address = network.network_address
            for hosts in sorted(teams, reverse=True):
                bits = 0
                while 2 ** bits < hosts + 2:
                    bits += 1
                print(hosts, f"{address}/{32 - bits}")
                address += 2 ** bits
            """,
            [
                "Sort the teams from largest to smallest before you hand out anything.",
                "For each team, find the smallest power of two that holds `hosts + 2`. Then move the address on by that much.",
            ],
            [
                Show("192.168.1.0/24\n20 100 50\n", "100 192.168.1.0/25\n50 192.168.1.128/26\n20 192.168.1.192/27"),
                Hide("10.0.5.0/24\n10 10 60 2\n", "60 10.0.5.0/26\n10 10.0.5.64/28\n10 10.0.5.80/28\n2 10.0.5.96/30"),
                Hide("172.16.9.0/24\n30 31 62\n", "62 172.16.9.0/26\n31 172.16.9.64/26\n30 172.16.9.128/27"),
                Hide("192.168.0.0/24\n126 126\n", "126 192.168.0.0/25\n126 192.168.0.128/25"),
            ]),

        Task("networking", "ethernet-and-arp", "Teach the switch", Difficulty.Intermediate,
            """
            Simulate a switch. Each input line is one frame: `port source destination`. Read until the input ends.

            For each frame, first learn that `source` is on `port`. Then print `to N` if the destination's port is known, or `flood` if it is not. If the destination is on the same port the frame came in on, print `drop`. The destination `ff` is the broadcast address and is always flooded.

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
            """
            import sys

            for line in sys.stdin.read().splitlines():
                port, source, destination = line.split()

                # A switch that never learns anything
                print("flood")
            """,
            """
            import sys

            table = {}
            for line in sys.stdin.read().splitlines():
                port, source, destination = line.split()
                table[source] = port

                if destination == "ff" or destination not in table:
                    print("flood")
                elif table[destination] == port:
                    print("drop")
                else:
                    print("to", table[destination])
            """,
            [
                "Keep a dictionary from address to port. Update it with the source before you look up the destination.",
                "Check the cases in order: broadcast or unknown, then same port, then a known port.",
            ],
            [
                Show("1 aa bb\n2 bb aa\n1 aa bb\n", "flood\nto 1\nto 2"),
                Hide("3 cc ff\n1 aa cc\n3 cc aa\n", "flood\nto 3\nto 1"),
                Hide("1 aa bb\n1 bb aa\n2 aa bb\n1 bb aa\n", "flood\ndrop\nto 1\nto 2"),
                Hide("4 dd ee\n5 ee dd\n6 dd ee\n5 ee dd\n", "flood\nto 4\nto 5\nto 6"),
            ]),
    ];
}
