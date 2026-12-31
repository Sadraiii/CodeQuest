using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> SecurityFoundations =>
    [
        Task("cybersecurity", "never-trust-the-client", "Price the order on the server", Difficulty.Beginner,
            """
            A shop's server receives orders as lines of `item,quantity,price`. The price was sent by the
            client, so it must not be used.

            The server's own price list is:

            | item | price |
            |---|---|
            | `laptop` | 1200 |
            | `monitor` | 300 |
            | `mouse` | 25 |

            For each line print one result, checking in this order:

            - an item that is not on the list: `rejected: unknown item`
            - a quantity that is not a whole number from 1 to 5: `rejected: bad quantity`
            - otherwise `laptop x2 = 2400`, using the server's price
            """,
            """
            import sys

            PRICES = {"laptop": 1200, "monitor": 300, "mouse": 25}

            for line in sys.stdin.read().split():
                item, quantity, price = line.split(",")
                # This trusts what the client sent. Fix it.
                print(f"{item} x{quantity} = {int(price) * int(quantity)}")
            """,
            """
            import sys

            PRICES = {"laptop": 1200, "monitor": 300, "mouse": 25}

            for line in sys.stdin.read().split():
                item, quantity, _ = line.split(",")
                if item not in PRICES:
                    print("rejected: unknown item")
                    continue
                try:
                    count = int(quantity)
                except ValueError:
                    count = 0
                if not 1 <= count <= 5:
                    print("rejected: bad quantity")
                    continue
                print(f"{item} x{count} = {PRICES[item] * count}")
            """,
            [
                "Look the price up in `PRICES`. The third value on each line is not needed at all.",
                "Check that the item exists before you use it, then check the quantity.",
                "`int()` raises `ValueError` for text like `two` or `1.5`. A range check such as `1 <= n <= 5` covers negative and huge numbers.",
            ],
            [
                Show("laptop,2,1200\nlaptop,1,1\nmouse,-3,25", "laptop x2 = 2400\nlaptop x1 = 1200\nrejected: bad quantity"),
                Hide("car,1,5\nmonitor,6,300\nmonitor,5,0\nmouse,two,25\nmouse,0,25\nlaptop,1.5,1200", "rejected: unknown item\nrejected: bad quantity\nmonitor x5 = 1500\nrejected: bad quantity\nrejected: bad quantity\nrejected: bad quantity"),
            ]) with
            {
                Pieces = new(
                    """
                    import sys

                    PRICES = {"laptop": 1200, "monitor": 300, "mouse": 25}

                    for line in sys.stdin.read().split():
                        item, quantity, _ = line.split(",")
                        if «item not in PRICES»:
                            print("rejected: unknown item")
                            continue
                        try:
                            count = «int(quantity)»
                        except ValueError:
                            count = 0
                        if not «1 <= count <= 5»:
                            print("rejected: bad quantity")
                            continue
                        print(f"{item} x{count} = {«PRICES[item]» * count}")
                    """,
                    "price", "count <= 5"),
            },

        Task("cybersecurity", "how-machines-talk", "Evaluate firewall rules", Difficulty.Beginner,
            """
            Read firewall rules, then a blank line, then incoming connections.

            A rule is `action network port`, where action is `allow` or `deny`, network is a range such as
            `192.168.56.0/24`, and port is a number or `any`. A connection is `source port`.

            For each connection, the **first** rule whose network contains the source and whose port matches
            decides. If no rule matches, the connection is denied. Print `allow` or `deny` for each
            connection.

            The `ipaddress` module can tell you whether an address is in a network:
            `ip_address("10.0.0.5") in ip_network("10.0.0.0/8")`.
            """,
            """
            import sys
            from ipaddress import ip_address, ip_network

            rules_text, connections_text = sys.stdin.read().split("\n\n", 1)
            rules = [line.split() for line in rules_text.splitlines()]

            for line in connections_text.split("\n"):
                if not line.strip():
                    continue
                source, port = line.split()
                # Only the port is checked so far.
                allowed = any(action == "allow" and rule_port in (port, "any") for action, _, rule_port in rules)
                print("allow" if allowed else "deny")
            """,
            """
            import sys
            from ipaddress import ip_address, ip_network

            rules_text, connections_text = sys.stdin.read().split("\n\n", 1)
            rules = [line.split() for line in rules_text.splitlines()]

            for line in connections_text.split("\n"):
                if not line.strip():
                    continue
                source, port = line.split()
                verdict = "deny"
                for action, network, rule_port in rules:
                    if ip_address(source) in ip_network(network) and rule_port in (port, "any"):
                        verdict = action
                        break
                print(verdict)
            """,
            [
                "Go through the rules in order and stop at the first one that matches both source and port.",
                "Set the verdict to `deny` before the loop, so that no match means denied.",
                "A rule matches when `ip_address(source) in ip_network(network)` and `rule_port` is the port or `any`.",
            ],
            [
                Show("allow 192.168.56.0/24 22\nallow 0.0.0.0/0 443\n\n192.168.56.10 22\n203.0.113.7 22\n203.0.113.7 443", "allow\ndeny\nallow"),
                Hide("deny 10.0.0.66/32 any\nallow 10.0.0.0/8 80\n\n10.0.0.66 80\n10.1.2.3 80\n10.1.2.3 8080\n11.0.0.1 80", "deny\nallow\ndeny\ndeny"),
            ]) with
            {
                Pieces = new(
                    """
                    import sys
                    from ipaddress import ip_address, ip_network

                    rules_text, connections_text = sys.stdin.read().split("\n\n", 1)
                    rules = [line.split() for line in rules_text.splitlines()]

                    for line in connections_text.split("\n"):
                        if not line.strip():
                            continue
                        source, port = line.split()
                        verdict = «"deny"»
                        for action, network, rule_port in rules:
                            if «ip_address(source)» in «ip_network(network)» and rule_port in («port», "any"):
                                verdict = «action»
                                «break»
                        print(verdict)
                    """,
                    "\"allow\"", "continue"),
            },

        Task("cybersecurity", "linux-and-windows", "Audit file permissions", Difficulty.Beginner,
            """
            Each line is a Linux permission mode and a file name, such as `644 notes.txt`.

            The three digits are for the owner, the group and everyone else. Read is 4, write is 2 and
            execute is 1.

            For each file print one line, checking in this order:

            - everyone else can write: `name: world-writable`
            - the name ends in `.env` or `.key` and everyone else can read: `name: secret is readable`
            - otherwise: `name: ok`
            """,
            """
            import sys

            for line in sys.stdin.read().splitlines():
                mode, name = line.split()
                others = int(mode[2])
                # Only one exact value is caught here.
                if others == 2:
                    print(f"{name}: world-writable")
                else:
                    print(f"{name}: ok")
            """,
            """
            import sys

            for line in sys.stdin.read().splitlines():
                mode, name = line.split()
                others = int(mode[2])
                if others & 2:
                    print(f"{name}: world-writable")
                elif name.endswith((".env", ".key")) and others & 4:
                    print(f"{name}: secret is readable")
                else:
                    print(f"{name}: ok")
            """,
            [
                "The last digit is a sum of 4, 2 and 1, so several values include write.",
                "`others & 2` is non-zero when the write bit is set. `others & 4` tests read.",
                "`str.endswith` accepts a tuple, such as `(\".env\", \".key\")`.",
            ],
            [
                Show("644 notes.txt\n666 upload.log\n640 config.env\n644 server.key", "notes.txt: ok\nupload.log: world-writable\nconfig.env: ok\nserver.key: secret is readable"),
                Hide("777 run.sh\n646 app.env\n660 data.db\n604 db.env\n600 id.key\n755 tool\n642 a.txt", "run.sh: world-writable\napp.env: world-writable\ndata.db: ok\ndb.env: secret is readable\nid.key: ok\ntool: ok\na.txt: world-writable"),
            ]) with
            {
                Pieces = new(
                    """
                    import sys

                    for line in sys.stdin.read().splitlines():
                        mode, name = line.split()
                        others = int(«mode[2]»)
                        if «others & 2»:
                            print(f"{name}: world-writable")
                        elif «name.endswith((".env", ".key"))» and «others & 4»:
                            print(f"{name}: secret is readable")
                        else:
                            print(f"{name}: ok")
                    """,
                    "others == 2", "mode[0]"),
            },

        Task("cybersecurity", "threat-modelling", "Check the lab before you attack", Difficulty.Beginner,
            """
            Before practising, check how each VM in a lab is connected. Each line is a name, a role and the
            VM's network adapters separated by commas:

            ```text
            kali attacker nat,hostonly
            msf target hostonly
            ```

            The adapter modes are `hostonly`, `internal`, `nat` and `bridged`.

            - A `target` may only have `hostonly` or `internal` adapters.
            - An `attacker` may have anything except `bridged`.

            For each VM print `name: ok`, or `name: unsafe (modes)` listing the modes that are not allowed,
            in the order given, separated by `, `.
            """,
            """
            import sys

            for line in sys.stdin.read().splitlines():
                name, role, modes = line.split()
                # This only looks for bridged adapters.
                if "bridged" in modes:
                    print(f"{name}: unsafe (bridged)")
                else:
                    print(f"{name}: ok")
            """,
            """
            import sys

            ALLOWED = {
                "target": {"hostonly", "internal"},
                "attacker": {"hostonly", "internal", "nat"},
            }

            for line in sys.stdin.read().splitlines():
                name, role, modes = line.split()
                bad = [mode for mode in modes.split(",") if mode not in ALLOWED[role]]
                print(f"{name}: unsafe ({', '.join(bad)})" if bad else f"{name}: ok")
            """,
            [
                "Write down which modes each role is allowed to have, then look for anything else.",
                "A dictionary from role to a set of allowed modes keeps the rule in one place.",
                "Split the third word on `,`, keep the modes that are not allowed, and join them with `\", \"`.",
            ],
            [
                Show("kali attacker nat,hostonly\nmsf target hostonly\nweb target nat", "kali: ok\nmsf: ok\nweb: unsafe (nat)"),
                Hide("dvwa target internal\nold target bridged,hostonly,nat\nbox attacker bridged\nlab attacker internal,nat", "dvwa: ok\nold: unsafe (bridged, nat)\nbox: unsafe (bridged)\nlab: ok"),
            ]) with
            {
                Pieces = new(
                    """
                    import sys

                    ALLOWED = {
                        "target": «{"hostonly", "internal"}»,
                        "attacker": «{"hostonly", "internal", "nat"}»,
                    }

                    for line in sys.stdin.read().splitlines():
                        name, role, modes = line.split()
                        bad = [mode for mode in modes«.split(",")» if mode «not in» ALLOWED[role]]
                        print(f"{name}: unsafe ({', '.join(bad)})" if bad else f"{name}: ok")
                    """,
                    "in", "{\"hostonly\", \"nat\"}"),
            },
    ];
}
