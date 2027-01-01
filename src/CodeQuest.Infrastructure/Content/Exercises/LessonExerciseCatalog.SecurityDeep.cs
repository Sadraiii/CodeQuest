using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> SecurityDeep =>
    [
        Task("cybersecurity", "hashes-and-signatures", "Check the webhook", Difficulty.Intermediate,
            """
            The first input line is a shared secret. Every other line is a tag and a message, separated
            by one space. The tag should be the HMAC-SHA256 of the message, in hex.

            ```text
            s3cret
            c14b0a0a pay 100
            ```

            Print `OK message` if the tag is right and `BAD message` if not. Real tags have 64
            characters; the example above is cut short.
            """,
            """
            import hashlib
            import sys

            lines = sys.stdin.read().splitlines()
            secret = lines[0].encode()
            for line in lines[1:]:
                tag, message = line.split(" ", 1)
                # Anyone can make this: where does the secret come in?
                expected = hashlib.sha256(message.encode()).hexdigest()
                print("OK" if tag == expected else "BAD", message)
            """,
            """
            import hashlib
            import hmac
            import sys

            lines = sys.stdin.read().splitlines()
            secret = lines[0].encode()
            for line in lines[1:]:
                tag, message = line.split(" ", 1)
                expected = hmac.new(secret, message.encode(), hashlib.sha256).hexdigest()
                print("OK" if hmac.compare_digest(tag, expected) else "BAD", message)
            """,
            [
                "`hmac.new(secret, message.encode(), hashlib.sha256).hexdigest()` makes the tag.",
                "Both the secret and the message must be bytes.",
                "Compare with `hmac.compare_digest`, not `==`.",
            ],
            [
                Show("s3cret\n00ee27a7cebbb049a3bb5d56a1812eb859fc1a239e35dd583dde3485e0a7ac30 pay 100", "BAD pay 100"),
                Show("s3cret\n4e5ba88753768026458b9dd4897e7b79de9c5d9006cae820bf09a887abaf4a93 pay 100\n4e5ba88753768026458b9dd4897e7b79de9c5d9006cae820bf09a887abaf4a93 pay 900", "OK pay 100\nBAD pay 900"),
                Hide("k2\nd28ea4fa908b064c90b1048746abefe60d2f3ac58417f8b1c446a421035d98cc refund 5\n4dccafcfee23cac2abfdc7c5f1833517a4e9eeeea84b0576f5e39e8e97b965d5 order 7 shipped\ne330b638802fdf9cc1c49d17cf349f13c4c875a5c80154b47874fe27da117cfx a", "BAD refund 5\nOK order 7 shipped\nBAD a"),
            ]),

        Task("cybersecurity", "files-from-strangers", "Keep them in the folder", Difficulty.Intermediate,
            """
            Each input line is a file name sent by a client. Files live in `/srv/files`.

            Join the name to that folder and tidy the path. Print `SERVE path` if the result is inside
            the folder, otherwise `DENY name`. The folder itself does not count.

            ```text
            report.pdf
            ../files-old/x
            ```

            ```text
            SERVE /srv/files/report.pdf
            DENY ../files-old/x
            ```
            """,
            """
            import posixpath
            import sys

            BASE = "/srv/files"

            for name in sys.stdin.read().splitlines():
                path = posixpath.join(BASE, name)
                # The path is not tidied, and this lets a neighbour folder through.
                if path.startswith(BASE):
                    print("SERVE", path)
                else:
                    print("DENY", name)
            """,
            """
            import posixpath
            import sys

            BASE = "/srv/files"

            for name in sys.stdin.read().splitlines():
                path = posixpath.normpath(posixpath.join(BASE, name))
                if path.startswith(BASE + "/"):
                    print("SERVE", path)
                else:
                    print("DENY", name)
            """,
            [
                "`posixpath.normpath` removes `..` and `.` from a path.",
                "Tidy first, then check.",
                "Check for `BASE + \"/\"`, so `/srv/files-old` does not pass.",
            ],
            [
                Show("report.pdf\n../files-old/x", "SERVE /srv/files/report.pdf\nDENY ../files-old/x"),
                Show("../../etc/passwd\nimages/./cat.png", "DENY ../../etc/passwd\nSERVE /srv/files/images/cat.png"),
                Hide("/etc/shadow\na/../b.txt\n.\nx/../../files2/y", "DENY /etc/shadow\nSERVE /srv/files/b.txt\nDENY .\nDENY x/../../files2/y"),
            ]),

        Task("cybersecurity", "server-side-request-forgery", "May the server fetch it?", Difficulty.Advanced,
            """
            Each input line is a URL and the IP address its host resolved to, separated by a space.

            Print `FETCH url` only if all of these hold, otherwise `BLOCK url`:

            - the scheme is `https`
            - the host is exactly `api.example.com` or `img.example.com` (host names ignore letter case)
            - the address is public (`is_global`)
            """,
            """
            import sys

            ALLOWED = ("api.example.com", "img.example.com")

            for line in sys.stdin.read().splitlines():
                url, address = line.split()
                # Text matching is not enough, and the address is ignored.
                ok = url.startswith("https://") and any(host in url for host in ALLOWED)
                print("FETCH" if ok else "BLOCK", url)
            """,
            """
            import ipaddress
            import sys
            from urllib.parse import urlsplit

            ALLOWED = ("api.example.com", "img.example.com")

            for line in sys.stdin.read().splitlines():
                url, address = line.split()
                parts = urlsplit(url)
                ok = (parts.scheme == "https" and parts.hostname in ALLOWED
                      and ipaddress.ip_address(address).is_global)
                print("FETCH" if ok else "BLOCK", url)
            """,
            [
                "`urlsplit(url)` gives you `.scheme` and `.hostname`.",
                "`ipaddress.ip_address(address).is_global` is False for private and loopback addresses.",
                "All three rules must be true at once.",
            ],
            [
                Show("https://api.example.com/v1 93.184.216.34\nhttps://api.example.com.evil.test/ 93.184.216.34", "FETCH https://api.example.com/v1\nBLOCK https://api.example.com.evil.test/"),
                Show("https://img.example.com/a.png 10.0.0.5", "BLOCK https://img.example.com/a.png"),
                Hide("http://api.example.com/ 93.184.216.34\nhttps://api.example.com@evil.test/ 93.184.216.34\nhttps://IMG.example.com/b 1.1.1.1\nhttps://api.example.com/ 169.254.169.254", "BLOCK http://api.example.com/\nBLOCK https://api.example.com@evil.test/\nFETCH https://IMG.example.com/b\nBLOCK https://api.example.com/"),
            ]),

        Task("cybersecurity", "secrets-and-dependencies", "Find the secrets", Difficulty.Intermediate,
            """
            Each input line is a line of a settings file, `NAME = value`. A line is a leak if the name
            contains `KEY`, `TOKEN`, `SECRET` or `PASSWORD` (any letter case) and the value is not
            empty and does not start with `env:`.

            Print `LEAK NAME` for each leak, in order, then `Leaks: n`.

            ```text
            PASSWORD = hunter2
            API_KEY = env:API_KEY
            ```

            ```text
            LEAK PASSWORD
            Leaks: 1
            ```
            """,
            """
            import sys

            leaks = 0
            for line in sys.stdin.read().splitlines():
                name, _, value = line.partition("=")
                # Only one spelling is caught, and env: values are reported too.
                if "PASSWORD" in name and value.strip():
                    print("LEAK", name.strip())
                    leaks += 1
            print("Leaks:", leaks)
            """,
            """
            import sys

            WORDS = ("KEY", "TOKEN", "SECRET", "PASSWORD")

            leaks = 0
            for line in sys.stdin.read().splitlines():
                name, _, value = line.partition("=")
                name, value = name.strip(), value.strip()
                if any(word in name.upper() for word in WORDS) and value and not value.startswith("env:"):
                    print("LEAK", name)
                    leaks += 1
            print("Leaks:", leaks)
            """,
            [
                "`name.upper()` makes the check ignore letter case.",
                "`any(word in ... for word in WORDS)` tries each word.",
                "Strip the spaces around the value before you test it.",
            ],
            [
                Show("PASSWORD = hunter2\nAPI_KEY = env:API_KEY", "LEAK PASSWORD\nLeaks: 1"),
                Show("DEBUG = true\napi_token = abc123", "LEAK api_token\nLeaks: 1"),
                Hide("SECRET =\nDbPassword = x\nPORT = 80\nSIGNING_KEY = env:K", "LEAK DbPassword\nLeaks: 1"),
            ]),

        Task("cybersecurity", "incident-response", "Rebuild the timeline", Difficulty.Advanced,
            """
            Each input line is `time event account address`, with times such as `09:05` in UTC, and the
            lines come from several logs in any order. The events are `login_failed`, `login_ok` and
            `export`.

            Print the lines in time order. Then, for the first `login_ok` from an address that had an
            earlier `login_failed`, print `First intrusion: time account`. If there is none, print
            `First intrusion: none`.
            """,
            """
            import sys

            lines = sys.stdin.read().splitlines()
            # Neither sorted nor checked yet.
            for line in lines:
                print(line)
            print("First intrusion: none")
            """,
            """
            import sys

            lines = sorted(sys.stdin.read().splitlines())
            failed = set()
            found = None
            for line in lines:
                print(line)
                time, event, account, address = line.split()
                if event == "login_failed":
                    failed.add(address)
                elif event == "login_ok" and address in failed and found is None:
                    found = f"{time} {account}"
            print("First intrusion:", found or "none")
            """,
            [
                "Times written as `HH:MM` sort correctly as text.",
                "Remember every address that has failed so far in a set.",
                "Keep only the first match.",
            ],
            [
                Show("09:05 export anna 203.0.113.7\n09:02 login_failed anna 203.0.113.7\n09:03 login_ok anna 203.0.113.7", "09:02 login_failed anna 203.0.113.7\n09:03 login_ok anna 203.0.113.7\n09:05 export anna 203.0.113.7\nFirst intrusion: 09:03 anna"),
                Show("08:00 login_ok bo 10.0.0.1", "08:00 login_ok bo 10.0.0.1\nFirst intrusion: none"),
                Hide("10:10 login_ok cy 9.9.9.9\n10:00 login_ok cy 8.8.8.8\n10:05 login_failed dee 9.9.9.9\n10:20 login_ok dee 9.9.9.9", "10:00 login_ok cy 8.8.8.8\n10:05 login_failed dee 9.9.9.9\n10:10 login_ok cy 9.9.9.9\n10:20 login_ok dee 9.9.9.9\nFirst intrusion: 10:10 cy"),
            ]),
    ];
}
