using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;
using CodeQuest.Infrastructure.Content.Exercises;

namespace CodeQuest.Infrastructure.Content.Challenges;

/// <summary>More bug hunts: a complete program with one fault, in the regions whose lessons have code tasks.</summary>
public static partial class ChallengeCatalog
{
    private static Challenge[] BugHunts() =>
    [
        new(
            "fix-shortest-path-visited", "Bug hunt: The long way round", CodeLanguage.Python, "algorithms", Difficulty.Intermediate, 30,
            """
            Read doors between rooms, one line of pairs such as `a-b b-c`, then a line with a start room and a goal.
            Print the fewest doors you must pass through, or `-1` if the goal can't be reached.

            The scout's program finds a way, but not always the shortest one.
            """,
            """
            from collections import deque

            graph = {}
            for pair in input().split():
                a, b = pair.split("-")
                graph.setdefault(a, []).append(b)
                graph.setdefault(b, []).append(a)
            start, goal = input().split()

            todo = deque([(start, 0)])
            seen = {start}
            answer = -1
            while todo:
                room, steps = todo.pop()
                if room == goal:
                    answer = steps
                    break
                for other in graph.get(room, []):
                    if other not in seen:
                        seen.add(other)
                        todo.append((other, steps + 1))
            print(answer)
            """,
            """
            from collections import deque

            graph = {}
            for pair in input().split():
                a, b = pair.split("-")
                graph.setdefault(a, []).append(b)
                graph.setdefault(b, []).append(a)
            start, goal = input().split()

            todo = deque([(start, 0)])
            seen = {start}
            answer = -1
            while todo:
                room, steps = todo.popleft()
                if room == goal:
                    answer = steps
                    break
                for other in graph.get(room, []):
                    if other not in seen:
                        seen.add(other)
                        todo.append((other, steps + 1))
            print(answer)
            """,
            [
                "Which room does `pop()` take from a deque: the oldest or the newest?",
                "A search that finds the fewest steps handles rooms in the order it found them.",
            ],
            [new("a-b b-c c-d a-d\na d\n", "1"), new("a-b a-c b-d c-e e-f f-d\na d\n", "2"), new("a-b c-d\na d\n", "-1", Hidden: true), new("a-e a-b b-c c-e\na e\n", "1", Hidden: true)]),

        new(
            "fix-binary-search-edge", "Bug hunt: The missing last shelf", CodeLanguage.Python, "algorithms", Difficulty.Beginner, 25,
            """
            Read a line of whole numbers sorted from low to high, then the number to look for. Print its position,
            counted from 0, or `-1` if it isn't there.

            The program says `-1` for some numbers that are clearly in the list.
            """,
            """
            numbers = [int(x) for x in input().split()]
            target = int(input())
            low, high = 0, len(numbers) - 1
            found = -1
            while low < high:
                middle = (low + high) // 2
                if numbers[middle] == target:
                    found = middle
                    break
                if numbers[middle] < target:
                    low = middle + 1
                else:
                    high = middle - 1
            print(found)
            """,
            """
            numbers = [int(x) for x in input().split()]
            target = int(input())
            low, high = 0, len(numbers) - 1
            found = -1
            while low <= high:
                middle = (low + high) // 2
                if numbers[middle] == target:
                    found = middle
                    break
                if numbers[middle] < target:
                    low = middle + 1
                else:
                    high = middle - 1
            print(found)
            """,
            [
                "Try a list with just one number. Does the loop run at all?",
                "When `low` and `high` meet, there is still one place left to look at.",
            ],
            [new("1 3 5 7 9\n9\n", "4"), new("2 4 6\n4\n", "1"), new("8\n8\n", "0", Hidden: true), new("1 3 5\n4\n", "-1", Hidden: true)]),

        new(
            "fix-shared-cart", "Bug hunt: The shared cart", CodeLanguage.Python, "architecture", Difficulty.Intermediate, 30,
            """
            Each input line is one customer's order: item names separated by spaces. Read lines until an empty one,
            and print how many items each customer ordered, one number per line.

            Every customer after the first is charged for other people's items too.
            """,
            """
            class Cart:
                items = []

                def add(self, item):
                    self.items.append(item)


            while True:
                line = input()
                if not line:
                    break
                cart = Cart()
                for item in line.split():
                    cart.add(item)
                print(len(cart.items))
            """,
            """
            class Cart:
                def __init__(self):
                    self.items = []

                def add(self, item):
                    self.items.append(item)


            while True:
                line = input()
                if not line:
                    break
                cart = Cart()
                for item in line.split():
                    cart.add(item)
                print(len(cart.items))
            """,
            [
                "Where is `items` created, and how many times?",
                "A list written in the class body belongs to the class, so every cart shares it.",
            ],
            [new("apple bread\npotion\n\n", "2\n1"), new("rope\nmap torch gem\nkey\n\n", "1\n3\n1"), new("a a a\nb b\n\n", "3\n2", Hidden: true)]),

        new(
            "fix-hidden-dependency", "Bug hunt: The clock that never moves", CodeLanguage.Python, "architecture", Difficulty.Intermediate, 30,
            """
            A gate is open from hour 8 up to, but not including, hour 18. Read whole hours, one per line, until an
            empty line, and print `open` or `closed` for each.

            The gate gives the same answer all day.
            """,
            """
            class Gate:
                def __init__(self, clock):
                    self.hour = clock()

                def state(self):
                    return "open" if 8 <= self.hour < 18 else "closed"


            def main():
                hours = []
                while line := input():
                    hours.append(int(line))
                now = iter(hours)
                current = [next(now)]
                gate = Gate(lambda: current[0])
                print(gate.state())
                for hour in now:
                    current[0] = hour
                    print(gate.state())


            main()
            """,
            """
            class Gate:
                def __init__(self, clock):
                    self.clock = clock

                def state(self):
                    return "open" if 8 <= self.clock() < 18 else "closed"


            def main():
                hours = []
                while line := input():
                    hours.append(int(line))
                now = iter(hours)
                current = [next(now)]
                gate = Gate(lambda: current[0])
                print(gate.state())
                for hour in now:
                    current[0] = hour
                    print(gate.state())


            main()
            """,
            [
                "When does the gate ask the clock what time it is?",
                "Keep the clock itself, and ask it every time `state` is called.",
            ],
            [new("9\n20\n12\n\n", "open\nclosed\nopen"), new("7\n8\n\n", "closed\nopen"), new("18\n17\n\n", "closed\nopen", Hidden: true)]),

        new(
            "fix-token-expiry", "Bug hunt: The expired pass", CodeLanguage.Python, "cybersecurity", Difficulty.Beginner, 25,
            """
            Each line is a session: a user name and the minute its token expires. The first line is the current
            minute. Print the names whose token is still valid, one per line. A token is no longer valid **at** the minute
            it expires.

            The guard lets expired tokens in.
            """,
            """
            now = int(input())
            while line := input():
                name, expires = line.split()
                if int(expires) >= now:
                    print(name)
            """,
            """
            now = int(input())
            while line := input():
                name, expires = line.split()
                if int(expires) > now:
                    print(name)
            """,
            [
                "What happens to a token that expires exactly now?",
                "A security check should refuse when in doubt.",
            ],
            [new("100\nada 101\nbo 100\ncy 99\n\n", "ada"), new("50\nkim 60\nlee 51\n\n", "kim\nlee"), new("7\nx 7\ny 8\n\n", "y", Hidden: true)]),

        new(
            "fix-allow-list", "Bug hunt: The friendly stranger", CodeLanguage.Python, "cybersecurity", Difficulty.Intermediate, 30,
            """
            Read a web address on each line until an empty one. Print `allow` when its host is exactly
            `guild.example` or a subdomain of it, and `block` otherwise.

            Some addresses that only look like the guild's get through.
            """,
            """
            from urllib.parse import urlparse

            while line := input():
                host = urlparse(line).hostname or ""
                if host.endswith("guild.example"):
                    print("allow")
                else:
                    print("block")
            """,
            """
            from urllib.parse import urlparse

            while line := input():
                host = urlparse(line).hostname or ""
                if host == "guild.example" or host.endswith(".guild.example"):
                    print("allow")
                else:
                    print("block")
            """,
            [
                "Does `evilguild.example` end with `guild.example`?",
                "A subdomain has a dot before the domain. The domain itself has nothing before it.",
            ],
            [new("https://guild.example/a\nhttps://evilguild.example/\n\n", "allow\nblock"), new("https://shop.guild.example/\n\n", "allow"), new("https://guild.example.bad.test/\nhttps://xguild.example/\n\n", "block\nblock", Hidden: true)]),

        new(
            "fix-train-test-leak", "Bug hunt: The peeking model", CodeLanguage.Python, "machine-learning", Difficulty.Intermediate, 30,
            """
            The first line holds the training numbers, the second the test numbers. Scale every test number to
            where it falls between the smallest (0) and largest (1) **training** number, and print each to two decimals,
            separated by spaces.

            The scores look too good, because the program learns from the test data.
            """,
            """
            train = [float(x) for x in input().split()]
            test = [float(x) for x in input().split()]
            everything = train + test
            low, high = min(everything), max(everything)
            print(" ".join(f"{(x - low) / (high - low):.2f}" for x in test))
            """,
            """
            train = [float(x) for x in input().split()]
            test = [float(x) for x in input().split()]
            low, high = min(train), max(train)
            print(" ".join(f"{(x - low) / (high - low):.2f}" for x in test))
            """,
            [
                "Which numbers decide `low` and `high`?",
                "Anything learned for scaling must come from the training numbers alone.",
            ],
            [new("0 10\n5 20\n", "0.50 2.00"), new("2 4 6\n4 6\n", "0.50 1.00"), new("10 20\n0 30\n", "-1.00 2.00", Hidden: true)]),

        new(
            "fix-accuracy-rounding", "Bug hunt: Zero percent right", CodeLanguage.Python, "machine-learning", Difficulty.Beginner, 25,
            """
            The first line holds the true labels, the second the predicted ones. Print the share that match as a
            whole percentage, such as `75%`.

            The program says `0%` unless every single prediction is right.
            """,
            """
            truth = input().split()
            guess = input().split()
            right = sum(1 for t, g in zip(truth, guess) if t == g)
            print(f"{right // len(truth) * 100}%")
            """,
            """
            truth = input().split()
            guess = input().split()
            right = sum(1 for t, g in zip(truth, guess) if t == g)
            print(f"{round(right / len(truth) * 100)}%")
            """,
            [
                "What is `3 // 4`?",
                "Divide first with `/`, then turn it into a percentage and round.",
            ],
            [new("a b a b\na b b b\n", "75%"), new("x y\nx y\n", "100%"), new("1 2 3\n1 0 0\n", "33%", Hidden: true)]),

        new(
            "fix-port-range", "Bug hunt: The port that never was", CodeLanguage.Python, "networking", Difficulty.Beginner, 25,
            """
            Read one value per line until an empty one. Print `ok` for a valid TCP port, a whole number from 1 to
            65535, and `bad` for anything else.

            A few impossible ports are accepted.
            """,
            """
            while line := input():
                if line.isdigit() and 0 <= int(line) <= 65536:
                    print("ok")
                else:
                    print("bad")
            """,
            """
            while line := input():
                if line.isdigit() and 1 <= int(line) <= 65535:
                    print("ok")
                else:
                    print("bad")
            """,
            [
                "Check both ends: is 0 a port? Is 65536?",
                "A port number is 16 bits, and 0 is reserved.",
            ],
            [new("80\n0\n443\n\n", "ok\nbad\nok"), new("65535\n65536\n\n", "ok\nbad"), new("1\nweb\n-5\n\n", "ok\nbad\nbad", Hidden: true)]),

        new(
            "fix-subnet-mask", "Bug hunt: The wrong neighbourhood", CodeLanguage.Python, "networking", Difficulty.Intermediate, 30,
            """
            Read a network such as `10.0.0.0/24`, then addresses one per line until an empty one. Print `local` for
            an address inside the network and `remote` for one outside it.

            The program only compares the beginning of the text.
            """,
            """
            import ipaddress

            network = input()
            prefix = network.split("/")[0].rsplit(".", 2)[0]
            while line := input():
                print("local" if line.startswith(prefix) else "remote")
            """,
            """
            import ipaddress

            network = input()
            network = ipaddress.ip_network(network)
            while line := input():
                print("local" if ipaddress.ip_address(line) in network else "remote")
            """,
            [
                "Is `10.0.5.9` inside `10.0.0.0/24`?",
                "The `ipaddress` module knows what the number after `/` means: try `ip_address(x) in ip_network(y)`.",
            ],
            [new("10.0.0.0/24\n10.0.0.7\n10.0.5.9\n\n", "local\nremote"), new("192.168.0.0/16\n192.168.44.1\n192.169.0.1\n\n", "local\nremote"), new("10.1.0.0/16\n10.10.0.1\n\n", "remote", Hidden: true)]),

        new(
            "fix-counter-component", "Bug hunt: The button that counts once", CodeLanguage.CSharp, "blazor", Difficulty.Beginner, 25,
            """
            This models a counter component. Read a number of clicks, and print `Count: n` after each one.

            The count never goes past 1.
            """,
            """
            var clicks = int.Parse(Console.ReadLine()!);
            for (var i = 0; i < clicks; i++)
            {
                new Counter().Click();
            }

            class Counter
            {
                private int count;

                public void Click()
                {
                    count++;
                    Console.WriteLine($"Count: {count}");
                }
            }
            """,
            """
            var clicks = int.Parse(Console.ReadLine()!);
            var counter = new Counter();
            for (var i = 0; i < clicks; i++)
            {
                counter.Click();
            }

            class Counter
            {
                private int count;

                public void Click()
                {
                    count++;
                    Console.WriteLine($"Count: {count}");
                }
            }
            """,
            [
                "Where does the count live, and how many of those places are there?",
                "State lasts only as long as the object that holds it.",
            ],
            [new("3\n", "Count: 1\nCount: 2\nCount: 3"), new("1\n", "Count: 1"), new("5\n", "Count: 1\nCount: 2\nCount: 3\nCount: 4\nCount: 5", Hidden: true)]),

        new(
            "fix-unsubscribed-event", "Bug hunt: The ghost listener", CodeLanguage.CSharp, "blazor", Difficulty.Intermediate, 30,
            """
            A page listens for news and stops when it closes. The input is a list of words: `open` opens the page,
            `close` closes it, and anything else is news. Print `page got <news>` for news while the page is open.

            A closed page still answers, and a reopened one answers twice.
            """,
            """
            Action<string>? news = null;
            void Show(string text) => Console.WriteLine($"page got {text}");

            foreach (var word in Console.ReadLine()!.Split(' '))
            {
                if (word == "open") { news += Show; }
                else if (word == "close") { }
                else { news?.Invoke(word); }
            }
            """,
            """
            Action<string>? news = null;
            void Show(string text) => Console.WriteLine($"page got {text}");

            foreach (var word in Console.ReadLine()!.Split(' '))
            {
                if (word == "open") { news += Show; }
                else if (word == "close") { news -= Show; }
                else { news?.Invoke(word); }
            }
            """,
            [
                "What should `close` undo?",
                "Every `+=` on an event needs a matching `-=`.",
            ],
            [new("open a close b\n", "page got a"), new("open close open c\n", "page got c"), new("x open close open y close z\n", "page got y", Hidden: true)]),

        new(
            "fix-status-code", "Bug hunt: Everything is fine", CodeLanguage.CSharp, "rest-apis", Difficulty.Beginner, 25,
            """
            An API holds the quest ids `1`, `2` and `3`. Read a request per line, such as `GET 2`, until an empty
            line. Print `200` when a `GET` finds the quest and `404` when it doesn't. For `DELETE` print `204` and remove
            the quest, or `404` if it isn't there.

            The API says a quest that doesn't exist was found.
            """,
            """
            var quests = new HashSet<string> { "1", "2", "3" };
            string? line;
            while (!string.IsNullOrEmpty(line = Console.ReadLine()))
            {
                var parts = line.Split(' ');
                if (parts[0] == "GET")
                {
                    Console.WriteLine(200);
                }
                else
                {
                    Console.WriteLine(quests.Remove(parts[1]) ? 204 : 404);
                }
            }
            """,
            """
            var quests = new HashSet<string> { "1", "2", "3" };
            string? line;
            while (!string.IsNullOrEmpty(line = Console.ReadLine()))
            {
                var parts = line.Split(' ');
                if (parts[0] == "GET")
                {
                    Console.WriteLine(quests.Contains(parts[1]) ? 200 : 404);
                }
                else
                {
                    Console.WriteLine(quests.Remove(parts[1]) ? 204 : 404);
                }
            }
            """,
            [
                "Does the `GET` branch ever look at the id?",
                "404 means there is nothing at that address.",
            ],
            [new("GET 2\nGET 9\n\n", "200\n404"), new("DELETE 1\nGET 1\n\n", "204\n404"), new("DELETE 4\nDELETE 3\nDELETE 3\n\n", "404\n204\n404", Hidden: true)]),

        new(
            "fix-paging", "Bug hunt: The repeated item", CodeLanguage.CSharp, "rest-apis", Difficulty.Intermediate, 30,
            """
            The first line lists items, the second holds a page number counted from 1 and a page size. Print that
            page's items separated by spaces, or `(empty)` when the page has none.

            Pages overlap, and page 1 skips the first items.
            """,
            """
            var items = Console.ReadLine()!.Split(' ');
            var parts = Console.ReadLine()!.Split(' ');
            var page = int.Parse(parts[0]);
            var size = int.Parse(parts[1]);

            var result = items.Skip(page * size).Take(size).ToList();
            Console.WriteLine(result.Count == 0 ? "(empty)" : string.Join(" ", result));
            """,
            """
            var items = Console.ReadLine()!.Split(' ');
            var parts = Console.ReadLine()!.Split(' ');
            var page = int.Parse(parts[0]);
            var size = int.Parse(parts[1]);

            var result = items.Skip((page - 1) * size).Take(size).ToList();
            Console.WriteLine(result.Count == 0 ? "(empty)" : string.Join(" ", result));
            """,
            [
                "How many items come before page 1?",
                "Pages are counted from 1, but `Skip` counts how many to leave out.",
            ],
            [new("a b c d e\n1 2\n", "a b"), new("a b c d e\n3 2\n", "e"), new("a b\n2 2\n", "(empty)", Hidden: true)]),
        new("fix-missing-heroes", "Bug hunt: The missing heroes", CodeLanguage.Python, "sql", Difficulty.Intermediate, 50,
            """
            The query should list every hero with their number of quests, in name order. Heroes without a quest are
            missing from the list.

            The tables are `heroes (name)` and `quests (hero, title)`.
            """,
            """
            SELECT h.name, COUNT(*)
            FROM heroes h
            JOIN quests q ON q.hero = h.name
            GROUP BY h.name
            ORDER BY h.name;
            """,
            """
            SELECT h.name, COUNT(q.title)
            FROM heroes h
            LEFT JOIN quests q ON q.hero = h.name
            GROUP BY h.name
            ORDER BY h.name;
            """,
            [
                "Which rows does `JOIN` keep when a hero has no matching quest?",
                "`LEFT JOIN` keeps every hero. Then count a column from `quests`, so an empty match counts as 0.",
            ],
            [
                new(
                    """
                    CREATE TABLE heroes (name TEXT);
                    CREATE TABLE quests (hero TEXT, title TEXT);
                    INSERT INTO heroes VALUES ('Ada'), ('Bo'), ('Cy');
                    INSERT INTO quests VALUES ('Ada', 'Rats'), ('Ada', 'Bridge'), ('Cy', 'Map');

                    """,
                    """
                    Ada | 2
                    Bo | 0
                    Cy | 1
                    """),
                new(
                    """
                    CREATE TABLE heroes (name TEXT);
                    CREATE TABLE quests (hero TEXT, title TEXT);
                    INSERT INTO heroes VALUES ('Ike'), ('Eli'), ('Fay'), ('Gus');
                    INSERT INTO quests VALUES ('Fay', 'Well');

                    """,
                    """
                    Eli | 0
                    Fay | 1
                    Gus | 0
                    Ike | 0
                    """, Hidden: true),
            ])
        {
            FileName = "query.sql",
            Files = [new("main.py", LessonExerciseCatalog.SqlRunner, Hidden: true)],
        },
        new("fix-no-guild", "Bug hunt: Nobody without a guild", CodeLanguage.Python, "sql", Difficulty.Beginner, 40,
            """
            The query should show the names of the heroes who have no guild, in name order. It shows nobody, although
            some heroes have none.

            The table is `heroes (name, guild)`.
            """,
            """
            SELECT name FROM heroes WHERE guild = NULL ORDER BY name;
            """,
            """
            SELECT name FROM heroes WHERE guild IS NULL ORDER BY name;
            """,
            [
                "What does SQL answer when you compare anything with `NULL` using `=`?",
                "A missing value is tested with `IS NULL`.",
            ],
            [
                new(
                    """
                    CREATE TABLE heroes (name TEXT, guild TEXT);
                    INSERT INTO heroes VALUES ('Ada', 'Owls'), ('Bo', NULL), ('Cy', NULL), ('Dee', 'Foxes');

                    """,
                    """
                    Bo
                    Cy
                    """),
                new(
                    """
                    CREATE TABLE heroes (name TEXT, guild TEXT);
                    INSERT INTO heroes VALUES ('Gus', NULL), ('Eli', 'Owls'), ('Fay', NULL), ('Ike', 'NULL');

                    """,
                    """
                    Fay
                    Gus
                    """, Hidden: true),
            ])
        {
            FileName = "query.sql",
            Files = [new("main.py", LessonExerciseCatalog.SqlRunner, Hidden: true)],
        },
    ];
}
