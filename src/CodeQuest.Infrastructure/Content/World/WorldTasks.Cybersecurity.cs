using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.World;

public static partial class WorldTasks
{
    private static IReadOnlyList<Challenge> Cybersecurity() =>
    [
        Quest("pinch-of-salt", "A pinch of salt", CodeLanguage.Python, "cybersecurity", Difficulty.Intermediate,
            """
            Two people chose the same password. Nobody should be able to see that. Store a salted hash instead of the password, and check logins against it.

            Each input line is one of these, and none of the words contain spaces:

            - `register <user> <salt> <password>`: hash the salt followed directly by the password (`salt + password`, UTF-8) with SHA-256 and store it. Print `<user> <first 16 hex characters of the hash>`. Registering a user again replaces the old salt and password.
            - `login <user> <password>`: print `ok` if the password is right and `denied` if it is not, or if the user does not exist.

            The salt comes in the input so that the output is the same every time. A real system makes a random salt for each password and uses a slow password hash such as Argon2 or PBKDF2, not plain SHA-256.

            ```text
            register anna x9 hunter2
            register bo q4 hunter2
            login anna hunter2
            login bo Hunter2
            ```

            ```text
            anna bc099fbe522ee25b
            bo 042ae72e0fee59c7
            ok
            denied
            ```
            """,
            """
            import hashlib
            import sys

            users = {}
            for line in sys.stdin.read().splitlines():
                parts = line.split()
                if parts[0] == "register":
                    user, salt, password = parts[1:]
                    users[user] = hashlib.sha256(password.encode()).hexdigest()
                    print(user, users[user][:16])
                else:
                    user, password = parts[1:]
                    digest = hashlib.sha256(password.encode()).hexdigest()
                    print("ok" if users.get(user) == digest else "denied")
            """,
            """
            import hashlib
            import hmac
            import sys


            def salted_hash(salt, password):
                return hashlib.sha256((salt + password).encode()).hexdigest()


            users = {}
            for line in sys.stdin.read().splitlines():
                parts = line.split()
                if parts[0] == "register":
                    user, salt, password = parts[1:]
                    users[user] = (salt, salted_hash(salt, password))
                    print(user, users[user][1][:16])
                else:
                    user, password = parts[1:]
                    ok = False
                    if user in users:
                        salt, stored = users[user]
                        ok = hmac.compare_digest(salted_hash(salt, password), stored)
                    print("ok" if ok else "denied")
            """,
            [
                "Compare the two hashes your program prints for `hunter2`. What is missing from them?",
                "A login has to hash with the same salt as the registration did. Where can you keep it?",
                "Store a pair per user, the salt and the hash of `salt + password`. At login, take the salt from the pair and hash the attempt the same way.",
            ],
            [
                new("register anna x9 hunter2\nregister bo q4 hunter2\nlogin anna hunter2\nlogin bo Hunter2\n", "anna bc099fbe522ee25b\nbo 042ae72e0fee59c7\nok\ndenied"),
                new("login zz hunter2\nregister zz zz hunter2\nlogin zz hunter2\nlogin yy hunter2\n", "denied\nzz d114de27cb4db374\nok\ndenied"),
                new("register ib a1 Secret\nlogin ib secret\nregister ib b2 new-pass\nlogin ib Secret\nlogin ib new-pass\n", "ib 7030983ba3d100fa\ndenied\nib 6fed2d56e47b24ec\ndenied\nok", Hidden: true),
                new("register åse k7 blåbærgrød\nregister per m1 acorn\nlogin åse blåbærgrød\nlogin per blåbærgrød\nlogin per acorn\n", "åse 4e369939b5030c14\nper 216f423a0d3c9425\nok\ndenied\nok", Hidden: true),
            ]),

        Quest("who-knocked", "Who knocked?", CodeLanguage.Python, "cybersecurity", Difficulty.Intermediate,
            """
            Somebody tried forty passwords in a minute. Find the address in the log.

            The first input line is `limit window`, two whole numbers. Every other line is `<second> <address> <result>`, where the result is `FAIL` or `OK`. The lines are in time order, and several may have the same second.

            Flag an address when it has at least `limit` failed logins less than `window` seconds apart: at the time `t` of a failure, count its failures with a time greater than `t - window`, that one included. With a window of 60, failures at second 0 and second 60 are not in the same window. `OK` lines do not count and do not reset anything.

            Print `<address> <second>` at the moment each address is flagged, only the first time for each address. If no address is flagged, print `quiet`.

            ```text
            3 60
            0 10.0.0.5 FAIL
            10 10.0.0.9 FAIL
            20 10.0.0.5 FAIL
            30 10.0.0.5 OK
            40 10.0.0.5 FAIL
            ```

            ```text
            10.0.0.5 40
            ```
            """,
            """
            import sys

            lines = sys.stdin.read().splitlines()
            limit, window = map(int, lines[0].split())

            failures = {}
            flagged = set()
            for line in lines[1:]:
                second, address, result = line.split()
                if result == "FAIL":
                    # Collect the failures for each address
                    failures.setdefault(address, []).append(int(second))
                    if len(failures[address]) >= limit and address not in flagged:
                        flagged.add(address)
                        print(address, second)

            if not flagged:
                print("quiet")
            """,
            """
            import sys

            lines = sys.stdin.read().splitlines()
            limit, window = map(int, lines[0].split())

            failures = {}
            flagged = set()
            for line in lines[1:]:
                second, address, result = line.split()
                if result == "FAIL":
                    now = int(second)
                    recent = [t for t in failures.get(address, []) if t > now - window]
                    recent.append(now)
                    failures[address] = recent
                    if len(recent) >= limit and address not in flagged:
                        flagged.add(address)
                        print(address, now)

            if not flagged:
                print("quiet")
            """,
            [
                "Should a failure from an hour ago still count against an address now?",
                "Keep a list of failure times for each address. Which of them are still inside the window when a new one arrives?",
                "On every failure, throw away the times that are `now - window` or older, add `now`, and then check the length.",
            ],
            [
                new("3 60\n0 10.0.0.5 FAIL\n10 10.0.0.9 FAIL\n20 10.0.0.5 FAIL\n30 10.0.0.5 OK\n40 10.0.0.5 FAIL\n", "10.0.0.5 40"),
                new("2 60\n0 a FAIL\n60 a FAIL\n100 b FAIL\n159 b FAIL\n", "b 159"),
                new("3 10\n0 x FAIL\n20 x FAIL\n40 x FAIL\n50 y FAIL\n50 y FAIL\n50 y FAIL\n51 x FAIL\n52 x FAIL\n53 x FAIL\n54 y FAIL\n200 y FAIL\n200 y FAIL\n200 y FAIL\n", "y 50\nx 53", Hidden: true),
                new("2 30\n1 a OK\n2 a OK\n3 a FAIL\n40 a OK\n50 b FAIL\n", "quiet", Hidden: true),
                new("3 100\n0 c FAIL\n1 c OK\n2 c FAIL\n3 c OK\n99 c FAIL\n", "c 99", Hidden: true),
            ]),

        Quest("stay-inside", "Stay inside", CodeLanguage.Python, "cybersecurity", Difficulty.Intermediate,
            """
            The file name says `../../etc`. Keep everyone in the folder.

            Each input line is a path that someone asks for, relative to the shared folder, with `/` between the parts. Work on the text only, without touching a file system. Read the parts from left to right:

            - Empty parts (from `//` or a `/` at the end) and `.` are skipped.
            - `..` removes the part before it. If there is nothing to remove, the path has left the folder and is blocked, even if later parts would lead back in.
            - Any other part is an ordinary name, also `...` or `..notes`.

            A path that starts with `/` is blocked too. For each line print `blocked`, or the cleaned path with its parts joined by `/`. If no parts are left, the path is the folder itself: print `.`.

            A real server must also watch out for symbolic links, which text alone cannot reveal.

            ```text
            notes/todo.txt
            ../../etc/passwd
            img/./cats//tom.png
            docs/../readme.md
            ```

            ```text
            notes/todo.txt
            blocked
            img/cats/tom.png
            readme.md
            ```
            """,
            """
            import sys

            for path in sys.stdin.read().splitlines():
                # Removing "../" is supposed to keep everyone inside
                print(path.replace("../", ""))
            """,
            """
            import sys


            def clean(path):
                if path.startswith("/"):
                    return "blocked"
                parts = []
                for part in path.split("/"):
                    if part == "..":
                        if not parts:
                            return "blocked"
                        parts.pop()
                    elif part not in ("", "."):
                        parts.append(part)
                return "/".join(parts) or "."


            for path in sys.stdin.read().splitlines():
                print(clean(path))
            """,
            [
                "What does the starter print for `....//secret`? Removing text is not the same as understanding the path.",
                "Split the path on `/` and keep a list of the folders you are inside. What should `..` do to that list?",
                "Use the list as a stack: a name is pushed, `..` pops, and popping an empty list means `blocked`.",
            ],
            [
                new("notes/todo.txt\n../../etc/passwd\nimg/./cats//tom.png\ndocs/../readme.md\n", "notes/todo.txt\nblocked\nimg/cats/tom.png\nreadme.md"),
                new("/etc/passwd\na/b/../..\n./\na/../../a/b\n", "blocked\n.\n.\nblocked"),
                new("....//secret\n.../x\n..notes/a..\na/b/c/../../d/\n", "..../secret\n.../x\n..notes/a..\na/d", Hidden: true),
                new("..\na/..\na/../..\nx/./../y/.\nsafe/../../../etc\n", "blocked\n.\nblocked\ny\nblocked", Hidden: true),
            ]),

        Secret("The signed note", CodeLanguage.Python, "cybersecurity",
            """
            Check the signature before you believe a word. A server hands out signed tokens and gets them back from people who may have edited them.

            The first three input lines are the secret key, the current time `now` (a whole number) and the role that is required. Every line after them is a token:

            ```text
            <payload>.<signature>
            ```

            The signature is the HMAC-SHA256 of the payload, keyed with the secret key (both UTF-8), written as lowercase hex. Split at the last `.`. A correctly signed payload is `user:role:expires`, for example `nora:admin:2000`. Tokens contain only ASCII characters.

            For each token, check in this order and print the first answer that fits:

            1. `bad signature` if the signature does not match, or the line has no `.`. Do not read anything in the payload before this check has passed: it may be any garbage.
            2. `expired` if `now` is greater than or equal to `expires`.
            3. `forbidden` if the role is not exactly the required role.
            4. `ok <user>` otherwise.

            Compare signatures with `hmac.compare_digest`, which takes the same time however much of a guess is right.

            ```text
            hedgehog-key
            1000
            admin
            nora:admin:2000.80fd7470bc297fecc8ae63eb5a597a1663de18717b29980951c649749666dd93
            bo:admin:2000.811f1cb4b7012b6997589f27bf10acd7b32dfc4648afef2a39fd86ad0ab82e54
            ib:admin:900.8df5ef1fa11990610d8919cb7ca7487e0d83d99890200da701bbcbaebcd6636e
            bo:reader:2000.811f1cb4b7012b6997589f27bf10acd7b32dfc4648afef2a39fd86ad0ab82e54
            ```

            ```text
            ok nora
            bad signature
            expired
            forbidden
            ```
            """,
            """
            import hashlib
            import hmac
            import sys

            lines = sys.stdin.read().splitlines()
            key = lines[0].encode()
            now = int(lines[1])
            required_role = lines[2]

            for token in lines[3:]:
                payload, _, signature = token.rpartition(".")
                # Check the token before you trust it. Right now everyone gets in.
                print("ok", payload.split(":")[0])
            """,
            """
            import hashlib
            import hmac
            import sys

            lines = sys.stdin.read().splitlines()
            key = lines[0].encode()
            now = int(lines[1])
            required_role = lines[2]


            def check(token):
                payload, dot, signature = token.rpartition(".")
                expected = hmac.new(key, payload.encode(), hashlib.sha256).hexdigest()
                if not dot or not hmac.compare_digest(expected, signature):
                    return "bad signature"
                user, role, expires = payload.split(":")
                if now >= int(expires):
                    return "expired"
                if role != required_role:
                    return "forbidden"
                return f"ok {user}"


            for token in lines[3:]:
                print(check(token))
            """,
            [
                "Which parts of a token could the sender have made up, and what is the one thing they cannot make without the key?",
                "`hmac.new(key, payload.encode(), hashlib.sha256).hexdigest()` gives the signature the payload should have.",
                "Write a function that returns early: wrong signature, then split the payload on `:`, then the expiry, then the role.",
            ],
            [
                new("hedgehog-key\n1000\nadmin\nnora:admin:2000.80fd7470bc297fecc8ae63eb5a597a1663de18717b29980951c649749666dd93\nbo:admin:2000.811f1cb4b7012b6997589f27bf10acd7b32dfc4648afef2a39fd86ad0ab82e54\nib:admin:900.8df5ef1fa11990610d8919cb7ca7487e0d83d99890200da701bbcbaebcd6636e\nbo:reader:2000.811f1cb4b7012b6997589f27bf10acd7b32dfc4648afef2a39fd86ad0ab82e54\n", "ok nora\nbad signature\nexpired\nforbidden"),
                new("hedgehog-key\n1000\neditor\nida:editor:1000.201a4a8495d0028acadd2680b0b162d0096eb9655648bb190216a1a81337e8ad\nj.p.hansen:editor:1001.9a5533d6c72c43abcae1ca33fc082180cc4da3362d33cbe8cc670f5c69f07e72\nkim:editors:5000.a6270c76260dbd0f02ad8f1b2198be1e1295e4db0ade520c58d6ab4e5b002d46\nole:reader:10.41742e1133925de3f59fb5689a3e3b19e447a59e034cba5d152ba9b53b5f6ab9\n", "expired\nok j.p.hansen\nforbidden\nexpired"),
                new("hedgehog-key\n500\nadmin\neve:admin:9999.e204818be1a46d718ef6fef67ebe5014040a4e9a9b259dd8cd740f78ef33ef46\ngarbage\nnot:a.token\n\nnora:admin:2000.80fd7470bc297fecc8ae63eb5a597a1663de18717b29980951c649749666dd9\nnora:admin:2000.80fd7470bc297fecc8ae63eb5a597a1663de18717b29980951c649749666dd93\n", "bad signature\nbad signature\nbad signature\nbad signature\nbad signature\nok nora", Hidden: true),
                new("hedgehog-key\n3000\nadmin\nbo:admin:2000.811f1cb4b7012b6997589f27bf10acd7b32dfc4648afef2a39fd86ad0ab82e54\nnora:admin:2000.80fd7470bc297fecc8ae63eb5a597a1663de18717b29980951c649749666dd93\nnora:admin:2000.80FD7470BC297FECC8AE63EB5A597A1663DE18717B29980951C649749666DD93\neve:admin:soon.0000\nada:admin:3001.76ade9e2b6bff64014660aca3a304aac2f1a99afdba5303e12d688d04e7dd606\n", "bad signature\nexpired\nbad signature\nbad signature\nok ada", Hidden: true),
            ]),
    ];
}
