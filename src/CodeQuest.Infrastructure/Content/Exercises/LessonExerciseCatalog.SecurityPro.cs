using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> SecurityPro =>
    [
        Task("cybersecurity", "hardening-and-privilege", "Which root scripts can others change?", Difficulty.Advanced,
            """
            A hardening check lists the files that root runs on a schedule. Each input line is a
            permission mode in octal, the owner and the path, separated by spaces:

            ```text
            755 root /opt/backup.sh
            775 root /opt/rotate.sh
            700 anna /opt/report.py
            ```

            A file is risky if its owner is not `root`, or if the group or others may write to it.
            Print one line per risky file in input order, then the number of risky files:

            ```text
            RISK /opt/rotate.sh: writable by group or others
            RISK /opt/report.py: owner is anna
            Risky files: 2
            ```

            If a file has both problems, print the owner line first and then the write line. It still
            counts as one file.
            """,
            """
            import sys

            risky = 0
            for line in sys.stdin.read().splitlines():
                mode, owner, path = line.split(maxsplit=2)
                # This only looks at "others", and never at the owner.
                if int(mode, 8) & 0o002:
                    print(f"RISK {path}: writable by group or others")
                    risky += 1
            print(f"Risky files: {risky}")
            """,
            """
            import sys

            risky = 0
            for line in sys.stdin.read().splitlines():
                mode, owner, path = line.split(maxsplit=2)
                problems = []
                if owner != "root":
                    problems.append(f"owner is {owner}")
                if int(mode, 8) & 0o022:
                    problems.append("writable by group or others")
                for problem in problems:
                    print(f"RISK {path}: {problem}")
                if problems:
                    risky += 1
            print(f"Risky files: {risky}")
            """,
            [
                "`int(\"775\", 8)` turns the octal text into a number you can test bit by bit.",
                "The write bit is `0o020` for the group and `0o002` for others.",
                "Collect the problems for a file in a list, then count the file once if the list is not empty.",
            ],
            [
                Show("755 root /opt/backup.sh\n775 root /opt/rotate.sh\n700 anna /opt/report.py", "RISK /opt/rotate.sh: writable by group or others\nRISK /opt/report.py: owner is anna\nRisky files: 2"),
                Show("700 root /root/clean.sh", "Risky files: 0"),
                Hide("777 www /srv/job.sh\n644 root /etc/cron.d/job\n757 root /usr/local/bin/sync", "RISK /srv/job.sh: owner is www\nRISK /srv/job.sh: writable by group or others\nRISK /usr/local/bin/sync: writable by group or others\nRisky files: 2"),
            ]),

        Task("cybersecurity", "identity-and-networks", "Spot password spraying", Difficulty.Advanced,
            """
            You get ten minutes of sign-in events from your own lab domain. Each line has an event ID,
            an account and a source address. `4625` is a failed sign-in and `4624` a successful one.

            ```text
            4625 anna 10.0.0.9
            4625 bo 10.0.0.9
            4625 carl 10.0.0.9
            4625 dina 10.0.0.9
            4625 erik 10.0.0.9
            4624 erik 10.0.0.9
            ```

            A source is spraying if it has failed sign-ins on **5 or more different accounts**. For
            each such source, in the order the sources first appear, print the number of different
            accounts that failed. Then, on separate lines, print every account that signed in
            successfully from that source at any point in the log, each once, in input order:

            ```text
            SPRAY 10.0.0.9: 5 accounts
            CHECK erik
            ```

            If no source is spraying, print `No spraying found`.
            """,
            """
            import sys

            failures = {}
            for line in sys.stdin.read().splitlines():
                event, account, source = line.split()
                if event == "4625":
                    # Counts attempts, so one forgotten password can look like spraying.
                    failures[source] = failures.get(source, 0) + 1

            found = False
            for source, count in failures.items():
                if count >= 5:
                    print(f"SPRAY {source}: {count} accounts")
                    found = True
            if not found:
                print("No spraying found")
            """,
            """
            import sys

            failed = {}
            succeeded = {}
            for line in sys.stdin.read().splitlines():
                event, account, source = line.split()
                failed.setdefault(source, set())
                succeeded.setdefault(source, {})
                if event == "4625":
                    failed[source].add(account)
                elif event == "4624":
                    succeeded[source][account] = True

            found = False
            for source, accounts in failed.items():
                if len(accounts) >= 5:
                    found = True
                    print(f"SPRAY {source}: {len(accounts)} accounts")
                    for account in succeeded[source]:
                        print(f"CHECK {account}")
            if not found:
                print("No spraying found")
            """,
            [
                "For each source, keep a `set` of the accounts that failed. A set ignores repeats.",
                "Keep the successful accounts per source too. A `dict` keeps insertion order and has no duplicates.",
                "A `dict` also remembers the order in which you first added each source, so add the source on every line.",
            ],
            [
                Show("4625 anna 10.0.0.9\n4625 bo 10.0.0.9\n4625 carl 10.0.0.9\n4625 dina 10.0.0.9\n4625 erik 10.0.0.9\n4624 erik 10.0.0.9", "SPRAY 10.0.0.9: 5 accounts\nCHECK erik"),
                Show("4625 anna 10.0.0.4\n4625 anna 10.0.0.4\n4625 anna 10.0.0.4\n4625 anna 10.0.0.4\n4625 anna 10.0.0.4\n4624 anna 10.0.0.4", "No spraying found"),
                Hide("4624 gry 10.0.0.7\n4625 a 10.0.0.8\n4625 a 10.0.0.7\n4625 b 10.0.0.7\n4625 c 10.0.0.7\n4625 d 10.0.0.7\n4625 e 10.0.0.7\n4625 f 10.0.0.7\n4624 gry 10.0.0.7\n4625 b 10.0.0.8", "SPRAY 10.0.0.7: 6 accounts\nCHECK gry"),
            ]),

        Task("cybersecurity", "authorized-assessment", "Check the scope before you test", Difficulty.Advanced,
            """
            Before a tool touches an address, check it against the written scope. The input starts
            with `allow` and `exclude` lines holding networks, followed by `check` lines:

            ```text
            allow 192.168.56.0/24
            exclude 192.168.56.1/32
            check 192.168.56.20
            check 192.168.56.1
            check 10.0.0.5
            ```

            Print `GO` only for an address that is inside an allowed network and outside every
            excluded one. Everything else is `STOP`, including text that is not an IP address:

            ```text
            GO 192.168.56.20
            STOP 192.168.56.1
            STOP 10.0.0.5
            ```
            """,
            """
            import ipaddress
            import sys

            allowed = []
            for line in sys.stdin.read().splitlines():
                word, value = line.split(maxsplit=1)
                if word == "allow":
                    allowed.append(ipaddress.ip_network(value))
                elif word == "check":
                    # Exclusions are ignored, and a host name crashes the script.
                    address = ipaddress.ip_address(value)
                    ok = any(address in net for net in allowed)
                    print("GO" if ok else "STOP", value)
            """,
            """
            import ipaddress
            import sys

            allowed = []
            excluded = []
            for line in sys.stdin.read().splitlines():
                word, value = line.split(maxsplit=1)
                if word == "allow":
                    allowed.append(ipaddress.ip_network(value))
                elif word == "exclude":
                    excluded.append(ipaddress.ip_network(value))
                elif word == "check":
                    try:
                        address = ipaddress.ip_address(value)
                    except ValueError:
                        print("STOP", value)
                        continue
                    ok = any(address in net for net in allowed)
                    ok = ok and not any(address in net for net in excluded)
                    print("GO" if ok else "STOP", value)
            """,
            [
                "`ipaddress.ip_network` reads a network, and `address in network` tests membership.",
                "An exclusion wins over an allow, so both lists must be checked.",
                "`ipaddress.ip_address` raises `ValueError` for text that is not an address. Answer `STOP` then.",
            ],
            [
                Show("allow 192.168.56.0/24\nexclude 192.168.56.1/32\ncheck 192.168.56.20\ncheck 192.168.56.1\ncheck 10.0.0.5", "GO 192.168.56.20\nSTOP 192.168.56.1\nSTOP 10.0.0.5"),
                Show("allow 10.20.30.0/28\ncheck 10.20.30.15\ncheck 10.20.30.16", "GO 10.20.30.15\nSTOP 10.20.30.16"),
                Hide("allow 10.0.0.0/16\nallow 172.16.5.0/24\nexclude 10.0.9.0/24\ncheck 10.0.9.200\ncheck 172.16.5.7\ncheck shop.example.com\ncheck 10.0.10.1", "STOP 10.0.9.200\nGO 172.16.5.7\nSTOP shop.example.com\nGO 10.0.10.1"),
                Hide("check 127.0.0.1", "STOP 127.0.0.1"),
            ]),
    ];
}
