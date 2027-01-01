using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> Networking2 =>
    [
        Task("networking", "routing", "Choose the route", Difficulty.Intermediate,
            """
            The first line is the number of routes `r`. Then come `r` lines `network/prefix hop`, and then one destination address per line until the input ends.

            For each destination, print the hop of the matching route with the longest prefix. Print `unreachable` if none matches.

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
            """
            import ipaddress
            import sys

            lines = sys.stdin.read().split("\n")
            count = int(lines[0])
            routes = [line.split() for line in lines[1:count + 1]]

            for destination in filter(None, lines[count + 1:]):
                address = ipaddress.ip_address(destination)
                # Takes the first match, not the best one
                for network, hop in routes:
                    if address in ipaddress.ip_network(network):
                        print(hop)
                        break
            """,
            """
            import ipaddress
            import sys

            lines = sys.stdin.read().split("\n")
            count = int(lines[0])
            routes = [(ipaddress.ip_network(n), hop) for n, hop in (line.split() for line in lines[1:count + 1])]

            for destination in filter(None, lines[count + 1:]):
                address = ipaddress.ip_address(destination)
                matches = [(network.prefixlen, hop) for network, hop in routes if address in network]
                print(max(matches)[1] if matches else "unreachable")
            """,
            [
                "Collect every route that contains the address before you choose.",
                "`network.prefixlen` is the length. Take the match with the largest one, and handle an empty list.",
            ],
            [
                Show("3\n0.0.0.0/0 internet\n10.0.0.0/8 core\n10.1.0.0/16 lab\n10.1.2.3\n10.9.9.9\n8.8.8.8\n", "lab\ncore\ninternet"),
                Hide("2\n192.168.0.0/16 office\n192.168.5.0/24 printer\n192.168.5.20\n192.168.6.20\n172.16.0.1\n", "printer\noffice\nunreachable"),
                Hide("4\n10.0.0.0/8 a\n10.0.0.0/24 c\n10.0.0.0/16 b\n10.0.0.128/25 d\n10.0.0.200\n10.0.0.5\n10.0.3.3\n10.3.0.3\n11.0.0.1\n", "d\nc\nb\na\nunreachable"),
            ]),

        Task("networking", "ipv6", "Shorten the address", Difficulty.Intermediate,
            """
            Each input line is an IPv6 address written in full, eight groups of four digits. Read until the input ends.

            For each, print the short form, then a space, then its kind: `loopback`, `link-local`, `multicast` or `other`.

            ```text
            2001:0db8:0000:0000:0000:ff00:0042:8329
            0000:0000:0000:0000:0000:0000:0000:0001
            ```

            ```text
            2001:db8::ff00:42:8329 other
            ::1 loopback
            ```
            """,
            """
            import sys

            for line in sys.stdin.read().split():
                # Drops leading zeros, but nothing else
                groups = [format(int(g, 16), "x") for g in line.split(":")]
                print(":".join(groups), "other")
            """,
            """
            import ipaddress
            import sys

            for line in sys.stdin.read().split():
                address = ipaddress.IPv6Address(line)
                if address.is_loopback:
                    kind = "loopback"
                elif address.is_link_local:
                    kind = "link-local"
                elif address.is_multicast:
                    kind = "multicast"
                else:
                    kind = "other"
                print(address, kind)
            """,
            [
                "`ipaddress.IPv6Address(line)` prints itself in the short form.",
                "The same object answers `is_loopback`, `is_link_local` and `is_multicast`.",
            ],
            [
                Show("2001:0db8:0000:0000:0000:ff00:0042:8329\n0000:0000:0000:0000:0000:0000:0000:0001\n", "2001:db8::ff00:42:8329 other\n::1 loopback"),
                Hide("fe80:0000:0000:0000:0202:b3ff:fe1e:8329\nff02:0000:0000:0000:0000:0000:0000:0001\n", "fe80::202:b3ff:fe1e:8329 link-local\nff02::1 multicast"),
                Hide("2001:0db8:0000:0000:0001:0000:0000:0001\n2001:0db8:0000:0001:0001:0001:0001:0001\n", "2001:db8::1:0:0:1 other\n2001:db8:0:1:1:1:1:1 other"),
                Hide("2001:0000:0000:0001:0000:0000:0000:0001\n", "2001:0:0:1::1 other"),
            ]),

        Task("networking", "udp-and-ports", "Read the UDP header", Difficulty.Intermediate,
            """
            Read one datagram as a line of hexadecimal digits: the 8-byte header followed by the data.

            Print `source`, `destination` and `data`, each on its own line, as in the example. `data` is the number of data bytes, taken from the length field. Then print the service on the destination port: `dns` for 53, `dhcp` for 67, `ntp` for 123, otherwise `unknown`.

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
            """
            datagram = bytes.fromhex(input())

            # Reads only one byte of each field
            print("source", datagram[0])
            print("destination", datagram[2])
            print("data", datagram[4])
            print("unknown")
            """,
            """
            datagram = bytes.fromhex(input())


            def field(start):
                return int.from_bytes(datagram[start:start + 2], "big")


            print("source", field(0))
            print("destination", field(2))
            print("data", field(4) - 8)
            print({53: "dns", 67: "dhcp", 123: "ntp"}.get(field(2), "unknown"))
            """,
            [
                "Each field is two bytes. `int.from_bytes(datagram[0:2], \"big\")` reads the first.",
                "The length field includes the 8 header bytes, so take them off.",
            ],
            [
                Show("d4310035000c0000aabbccdd\n", "source 54321\ndestination 53\ndata 4\ndns"),
                Hide("00440043000a00000102\n", "source 68\ndestination 67\ndata 2\ndhcp"),
                Hide("c000007b0008ffff\n", "source 49152\ndestination 123\ndata 0\nntp"),
                Hide("ffff1f90000d000068656c6c6f\n", "source 65535\ndestination 8080\ndata 5\nunknown"),
            ]),

        Task("networking", "tcp-connections", "Follow the connection", Difficulty.Intermediate,
            """
            Simulate the client side of TCP. Each input line is one event. Start in `CLOSED` and print the state after every event. These moves are allowed:

            | State | Event | New state |
            | --- | --- | --- |
            | CLOSED | connect | SYN-SENT |
            | SYN-SENT | SYN-ACK | ESTABLISHED |
            | ESTABLISHED | close | FIN-WAIT-1 |
            | FIN-WAIT-1 | ACK | FIN-WAIT-2 |
            | FIN-WAIT-2 | FIN | TIME-WAIT |
            | TIME-WAIT | timeout | CLOSED |

            `RST` sends any state to `CLOSED`. Any other event leaves the state as it is. This is a simplified, simulated connection.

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
            """
            import sys

            state = "CLOSED"
            for event in sys.stdin.read().split():
                if event == "connect":
                    state = "SYN-SENT"
                print(state)
            """,
            """
            import sys

            moves = {
                ("CLOSED", "connect"): "SYN-SENT",
                ("SYN-SENT", "SYN-ACK"): "ESTABLISHED",
                ("ESTABLISHED", "close"): "FIN-WAIT-1",
                ("FIN-WAIT-1", "ACK"): "FIN-WAIT-2",
                ("FIN-WAIT-2", "FIN"): "TIME-WAIT",
                ("TIME-WAIT", "timeout"): "CLOSED",
            }

            state = "CLOSED"
            for event in sys.stdin.read().split():
                state = "CLOSED" if event == "RST" else moves.get((state, event), state)
                print(state)
            """,
            [
                "Put the table in a dictionary with `(state, event)` as the key.",
                "`moves.get((state, event), state)` keeps the state when a move is not listed. Handle `RST` first.",
            ],
            [
                Show("connect\nSYN-ACK\nclose\nACK\nFIN\ntimeout\n", "SYN-SENT\nESTABLISHED\nFIN-WAIT-1\nFIN-WAIT-2\nTIME-WAIT\nCLOSED"),
                Hide("connect\nRST\nconnect\n", "SYN-SENT\nCLOSED\nSYN-SENT"),
                Hide("FIN\nconnect\nACK\nSYN-ACK\nFIN\nclose\n", "CLOSED\nSYN-SENT\nSYN-SENT\nESTABLISHED\nESTABLISHED\nFIN-WAIT-1"),
                Hide("connect\nSYN-ACK\nRST\nclose\n", "SYN-SENT\nESTABLISHED\nCLOSED\nCLOSED"),
            ]),
    ];
}
