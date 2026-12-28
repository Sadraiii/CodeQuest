using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> SecurityWeb2 =>
    [
        Task("cybersecurity", "xss-and-csrf", "Encode the comments", Difficulty.Intermediate,
            """
            A page lists user comments. Each input line is `author|comment`. Print one list item per
            line:

            ```text
            <li data-author="Ada">Nice post</li>
            ```

            Both values come from users, so encode them for HTML: `<`, `>`, `&` and both kinds of
            quote must arrive on the page as text. Write them as `&lt;`, `&gt;`, `&amp;`, `&quot;` (double
            quote) and `&#x27;` (single quote). The comment may itself contain `|`.
            """,
            """
            import sys

            for line in sys.stdin.read().splitlines():
                author, comment = line.split("|", 1)
                # Unsafe: user text goes straight into the HTML
                print(f'<li data-author="{author}">{comment}</li>')
            """,
            """
            import html
            import sys

            for line in sys.stdin.read().splitlines():
                author, comment = line.split("|", 1)
                print(f'<li data-author="{html.escape(author)}">{html.escape(comment)}</li>')
            """,
            [
                "The standard library has a module named `html`.",
                "`html.escape` also encodes quotes by default, which matters inside an attribute.",
                "Encode both values where you print them, each one exactly once.",
            ],
            [
                Show("Ada|Nice post\nMallory|<img src=x onerror=alert(1)>\n", "<li data-author=\"Ada\">Nice post</li>\n<li data-author=\"Mallory\">&lt;img src=x onerror=alert(1)&gt;</li>"),
                Show("x\" onmouseover=\"alert(1)|hi\n", "<li data-author=\"x&quot; onmouseover=&quot;alert(1)\">hi</li>"),
                Hide("Bo|Tom & Jerry's | show\n", "<li data-author=\"Bo\">Tom &amp; Jerry&#x27;s | show</li>"),
                Hide("Eve|&lt;b&gt;\n", "<li data-author=\"Eve\">&amp;lt;b&amp;gt;</li>"),
            ]),

        Task("cybersecurity", "misconfiguration-and-review", "Audit the settings", Difficulty.Intermediate,
            """
            Each input line is a production setting written as `name=value`. Print a warning for every
            unsafe one, in the order they appear:

            | Unsafe when | Print |
            |---|---|
            | `debug` is `true` | `debug: turn it off` |
            | `admin_password` is empty, `admin`, `password` or `changeme` | `admin_password: change the default` |
            | `cookie_secure` is `false` | `cookie_secure: set it to true` |
            | `cors_origin` is `*` | `cors_origin: list the allowed origins` |

            Ignore upper and lower case, and spaces around the name and the value. If nothing is
            unsafe, print `OK`.
            """,
            """
            import sys

            for line in sys.stdin.read().splitlines():
                name, value = line.split("=", 1)
                # Add the checks here
            print("OK")
            """,
            """
            import sys

            found = []
            for line in sys.stdin.read().splitlines():
                name, value = line.split("=", 1)
                name, value = name.strip().lower(), value.strip().lower()
                if name == "debug" and value == "true":
                    found.append("debug: turn it off")
                elif name == "admin_password" and value in ("", "admin", "password", "changeme"):
                    found.append("admin_password: change the default")
                elif name == "cookie_secure" and value == "false":
                    found.append("cookie_secure: set it to true")
                elif name == "cors_origin" and value == "*":
                    found.append("cors_origin: list the allowed origins")

            print("\n".join(found) if found else "OK")
            """,
            [
                "Split each line at the first `=`, then use `strip()` and `lower()` on both parts.",
                "Collect the warnings in a list while you read.",
                "Print `OK` only when the list is still empty at the end.",
            ],
            [
                Show("debug=true\nport=443\nadmin_password=changeme\n", "debug: turn it off\nadmin_password: change the default"),
                Show("debug=false\ncookie_secure=true\n", "OK"),
                Hide("CORS_Origin = *\n Cookie_Secure = False \nDEBUG=True\n", "cors_origin: list the allowed origins\ncookie_secure: set it to true\ndebug: turn it off"),
                Hide("admin_password=\nbanner=a=b\n", "admin_password: change the default"),
                Hide("admin_password=Vq7!long-and-random\ncors_origin=https://app.example\n", "OK"),
            ]),

        Task("cybersecurity", "testing-method", "Stay in scope", Difficulty.Intermediate,
            """
            Before a tool touches an address, check it against what you were given permission to test.

            The first input line lists the allowed networks, separated by spaces. The second line
            lists excluded addresses, or `-` if there are none. Every line after that is a target.

            Print `ALLOW target` when the target is an IP address inside an allowed network and is not
            excluded. Otherwise print `REFUSE target`. Text that is not an IP address is refused.
            """,
            """
            allowed = input().split()
            excluded = input().split()

            while True:
                try:
                    target = input()
                except EOFError:
                    break
                # Unsafe: comparing text is not the same as checking a network
                if target.startswith(allowed[0][:7]):
                    print("ALLOW", target)
                else:
                    print("REFUSE", target)
            """,
            """
            import ipaddress
            import sys

            lines = sys.stdin.read().splitlines()
            allowed = [ipaddress.ip_network(n) for n in lines[0].split()]
            excluded = {ipaddress.ip_address(a) for a in lines[1].split() if a != "-"}

            for target in lines[2:]:
                try:
                    address = ipaddress.ip_address(target)
                except ValueError:
                    print("REFUSE", target)
                    continue
                inside = any(address in network for network in allowed)
                print("ALLOW" if inside and address not in excluded else "REFUSE", target)
            """,
            [
                "The `ipaddress` module understands networks such as `192.168.56.0/24`.",
                "`address in network` tells you whether an address belongs to a network.",
                "`ipaddress.ip_address` raises `ValueError` for text that is not an address. Refuse those.",
            ],
            [
                Show("192.168.56.0/24\n192.168.56.1\n192.168.56.101\n192.168.56.1\n192.168.1.10\n", "ALLOW 192.168.56.101\nREFUSE 192.168.56.1\nREFUSE 192.168.1.10"),
                Show("10.10.0.0/28\n-\n10.10.0.5\n10.10.0.20\nintranet.example\n", "ALLOW 10.10.0.5\nREFUSE 10.10.0.20\nREFUSE intranet.example"),
                Hide("10.0.0.0/30 172.16.5.0/24\n172.16.5.9 172.16.5.10\n172.16.5.8\n172.16.5.9\n172.16.5.10\n10.0.0.3\n10.0.0.4\n", "ALLOW 172.16.5.8\nREFUSE 172.16.5.9\nREFUSE 172.16.5.10\nALLOW 10.0.0.3\nREFUSE 10.0.0.4"),
                Hide("192.168.56.0/24\n-\n192.168.56.999\n192.168.57.1\n192.168.56.255\n", "REFUSE 192.168.56.999\nREFUSE 192.168.57.1\nALLOW 192.168.56.255"),
            ]),
    ];
}
