using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> Networking3 =>
    [
        Task("networking", "reliable-delivery", "Rebuild the stream", Difficulty.Advanced,
            """
            Each input line is a segment that arrived: `sequence text`. The text has no spaces. The stream starts at byte 1, each character is one byte, and some segments may arrive twice.

            After every segment, print the ACK number: the first byte still missing. When the input ends, print the text received without gaps.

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
            """
            import sys

            text = ""
            for line in sys.stdin.read().splitlines():
                sequence, data = line.split()
                # Assumes everything arrives once and in order
                text += data
                print(len(text) + 1)

            print(text)
            """,
            """
            import sys

            waiting = {}
            text = ""
            for line in sys.stdin.read().splitlines():
                sequence, data = line.split()
                waiting[int(sequence)] = data

                while len(text) + 1 in waiting:
                    text += waiting[len(text) + 1]
                print(len(text) + 1)

            print(text)
            """,
            [
                "Keep segments that are too early in a dictionary, keyed by sequence number.",
                "After each arrival, add waiting segments to the text as long as one starts at `len(text) + 1`.",
            ],
            [
                Show("1 hel\n7 net\n4 lo-\n", "4\n4\n10\nhello-net"),
                Hide("1 ping\n1 ping\n5 pong\n", "5\n5\n9\npingpong"),
                Hide("9 ing\n4 let\n7 ti\n1 pac\n", "1\n1\n1\n12\npaclettiing"),
                Hide("1 ab\n5 ef\n9 ij\n3 cd\n", "3\n3\n3\n7\nabcdef"),
            ]),

        Task("networking", "dns", "Resolve the name", Difficulty.Intermediate,
            """
            The first line is the number of records `r`. Then come `r` lines `name type value`, where type is `A` or `CNAME`. The remaining lines are names to look up. These records are simulated.

            For each name, follow `CNAME` records until you reach an `A` record and print its address. Print `not found` if the chain ends without one, and `loop` if it comes back to a name it has already visited.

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
            """
            import sys

            lines = sys.stdin.read().split("\n")
            count = int(lines[0])
            records = {}
            for line in lines[1:count + 1]:
                name, kind, value = line.split()
                records[(name, kind)] = value

            for name in filter(None, lines[count + 1:]):
                # Never follows a CNAME
                print(records.get((name, "A"), "not found"))
            """,
            """
            import sys

            lines = sys.stdin.read().split("\n")
            count = int(lines[0])
            records = {}
            for line in lines[1:count + 1]:
                name, kind, value = line.split()
                records[(name, kind)] = value

            for name in filter(None, lines[count + 1:]):
                seen = set()
                while (name, "A") not in records and (name, "CNAME") in records and name not in seen:
                    seen.add(name)
                    name = records[(name, "CNAME")]

                if name in seen:
                    print("loop")
                else:
                    print(records.get((name, "A"), "not found"))
            """,
            [
                "While the name has a `CNAME` record, replace the name with its value.",
                "Keep a set of the names you have visited. Seeing one again means the records go in a circle.",
            ],
            [
                Show("3\nweb.test A 203.0.113.7\nshop.test CNAME web.test\nblog.test CNAME shop.test\nblog.test\nweb.test\nmail.test\n", "203.0.113.7\n203.0.113.7\nnot found"),
                Hide("2\na.test CNAME b.test\nb.test CNAME a.test\na.test\nc.test\n", "loop\nnot found"),
                Hide("3\nx.test CNAME y.test\nz.test A 198.51.100.4\nq.test CNAME q.test\nx.test\nq.test\nz.test\n", "not found\nloop\n198.51.100.4"),
            ]),

        Task("networking", "dhcp-and-nat", "Run the NAT table", Difficulty.Advanced,
            """
            Simulate a router with the public address `203.0.113.1`. Each input line is one of these:

            - `out address port`: a device sends a packet. Give each new pair of address and port the next public port, starting at 40000, and reuse it for the same pair. Print `203.0.113.1:publicport`.
            - `in publicport`: a reply arrives. Print `address:port` of the device it belongs to, or `drop` if no entry has that port.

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
            """
            import sys

            next_port = 40000
            for line in sys.stdin.read().splitlines():
                parts = line.split()
                if parts[0] == "out":
                    # A new port every time, and nothing is remembered
                    print(f"203.0.113.1:{next_port}")
                    next_port += 1
                else:
                    print("drop")
            """,
            """
            import sys

            outgoing = {}
            incoming = {}
            for line in sys.stdin.read().splitlines():
                parts = line.split()
                if parts[0] == "out":
                    device = f"{parts[1]}:{parts[2]}"
                    if device not in outgoing:
                        public = 40000 + len(outgoing)
                        outgoing[device] = public
                        incoming[public] = device
                    print(f"203.0.113.1:{outgoing[device]}")
                else:
                    print(incoming.get(int(parts[1]), "drop"))
            """,
            [
                "Keep two dictionaries: one from the device to its public port, one back.",
                "A new pair gets `40000 + len(outgoing)`. Store it in both directions.",
            ],
            [
                Show("out 192.168.1.10 51000\nout 192.168.1.11 51000\nin 40001\nin 40000\n", "203.0.113.1:40000\n203.0.113.1:40001\n192.168.1.11:51000\n192.168.1.10:51000"),
                Hide("out 10.0.0.2 3000\nout 10.0.0.2 3000\nin 40000\nin 40005\n", "203.0.113.1:40000\n203.0.113.1:40000\n10.0.0.2:3000\ndrop"),
                Hide("in 40000\nout 172.16.0.3 80\nout 172.16.0.3 81\nout 172.16.0.3 80\nin 40001\n", "drop\n203.0.113.1:40000\n203.0.113.1:40001\n203.0.113.1:40000\n172.16.0.3:81"),
                Hide("out 10.1.1.1 1\nout 10.1.1.2 2\nout 10.1.1.3 3\nin 40002\nin 39999\n", "203.0.113.1:40000\n203.0.113.1:40001\n203.0.113.1:40002\n10.1.1.3:3\ndrop"),
            ]),

        Task("networking", "troubleshooting", "Diagnose the fault", Difficulty.Advanced,
            """
            Read five lines of test results for one computer: `address value`, then `gateway`, `server`, `dns` and `service`, each followed by `ok` or `fail`.

            Print the first problem you find, checking in this order: an address starting `169.254.` is `no dhcp`; then a failed `gateway` is `local network`, a failed `server` is `route`, a failed `dns` is `name lookup` and a failed `service` is `service`. If nothing is wrong, print `ok`.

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
            """
            import sys

            results = dict(line.split() for line in sys.stdin.read().splitlines())

            # Only ever checks the service
            if results["service"] == "fail":
                print("service")
            else:
                print("ok")
            """,
            """
            import sys

            results = dict(line.split() for line in sys.stdin.read().splitlines())
            checks = [("gateway", "local network"), ("server", "route"), ("dns", "name lookup"), ("service", "service")]

            if results["address"].startswith("169.254."):
                print("no dhcp")
            else:
                print(next((problem for name, problem in checks if results[name] == "fail"), "ok"))
            """,
            [
                "`dict(line.split() for line in ...)` turns the five lines into a dictionary.",
                "Check the address first. Then walk a list of `(test, problem)` pairs and stop at the first failure.",
            ],
            [
                Show("address 192.168.1.20\ngateway ok\nserver ok\ndns fail\nservice fail\n", "name lookup"),
                Hide("address 169.254.10.7\ngateway fail\nserver fail\ndns fail\nservice fail\n", "no dhcp"),
                Hide("address 10.0.0.5\ngateway ok\nserver fail\ndns fail\nservice fail\n", "route"),
                Hide("address 10.0.0.5\ngateway ok\nserver ok\ndns ok\nservice ok\n", "ok"),
                Hide("address 192.168.0.9\ngateway fail\nserver fail\ndns fail\nservice fail\n", "local network"),
            ]),
    ];
}
