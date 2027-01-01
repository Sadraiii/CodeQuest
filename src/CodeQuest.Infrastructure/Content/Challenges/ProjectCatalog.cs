using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;
using CodeQuest.Infrastructure.Content.Exercises;

namespace CodeQuest.Infrastructure.Content.Challenges;

/// <summary>
/// The projects: one program per region that runs code, built in steps. Each step has its own tests, and
/// starts from the code the learner passed the step before with.
/// </summary>
public static class ProjectCatalog
{
    public static IReadOnlyList<CodeProject> All { get; } =
    [
        Project("guild-ledger", "python", CodeLanguage.Python,
            "The guild ledger",
            "Keep track of the guild's gold, one command at a time.",
            """
            gold = 0
            while line := input():
                word, amount = line.split()
                # Handle the command here.
            print(f"Gold: {gold}")
            """,
            [
                new("Count the gold",
                    "Each line is `earn N` or `spend N`. Read until an empty line, then print `Gold: <total>`.",
                    """
                    gold = 0
                    while line := input():
                        word, amount = line.split()
                        if word == "earn":
                            gold += int(amount)
                        else:
                            gold -= int(amount)
                    print(f"Gold: {gold}")
                    """,
                    [
                        "`int(amount)` turns the text into a number.",
                        "Add for `earn`, subtract for `spend`.",
                    ],
                    [new("earn 50\nspend 20\n\n", "Gold: 30"), new("earn 5\nearn 5\n\n", "Gold: 10"), new("\n", "Gold: 0", Hidden: true), new("earn 9\nspend 4\nearn 1\n\n", "Gold: 6", Hidden: true)]),
                new("No debts",
                    "The guild can't spend gold it doesn't have. When a `spend` is larger than the total, print `Refused: spend N` and change nothing.",
                    """
                    gold = 0
                    while line := input():
                        word, amount = line.split()
                        amount = int(amount)
                        if word == "earn":
                            gold += amount
                        elif amount > gold:
                            print(f"Refused: {line}")
                        else:
                            gold -= amount
                    print(f"Gold: {gold}")
                    """,
                    [
                        "Compare the amount with the gold before you subtract.",
                        "`elif` lets you check the refusal before the ordinary spend.",
                    ],
                    [new("earn 10\nspend 30\n\n", "Refused: spend 30\nGold: 10"), new("earn 10\nspend 10\n\n", "Gold: 0"), new("spend 1\nearn 2\nspend 2\n\n", "Refused: spend 1\nGold: 0", Hidden: true)]),
                new("The history",
                    "After the total, print every command that went through, oldest first, numbered from 1, like `1. earn 10`. Refused ones are left out.",
                    """
                    gold = 0
                    history = []
                    while line := input():
                        word, amount = line.split()
                        amount = int(amount)
                        if word == "earn":
                            gold += amount
                        elif amount > gold:
                            print(f"Refused: {line}")
                            continue
                        else:
                            gold -= amount
                        history.append(line)
                    print(f"Gold: {gold}")
                    for number, entry in enumerate(history, start=1):
                        print(f"{number}. {entry}")
                    """,
                    [
                        "Keep the commands in a list as they succeed.",
                        "`enumerate(history, start=1)` gives you the numbers.",
                    ],
                    [new("earn 10\nspend 3\n\n", "Gold: 7\n1. earn 10\n2. spend 3"), new("spend 3\nearn 1\n\n", "Refused: spend 3\nGold: 1\n1. earn 1"), new("\n", "Gold: 0", Hidden: true)]),
            ]),

        Project("quest-log", "csharp", CodeLanguage.CSharp,
            "The quest log",
            "Build a small to-do list for quests.",
            """
            var quests = new List<string>();
            string? line;
            while (!string.IsNullOrEmpty(line = Console.ReadLine()))
            {
                // Handle the command here.
            }
            """,
            [
                new("Add and list",
                    "Read until an empty line. `add <title>` remembers a quest. `list` prints each quest as `1. title`, or `(none)`.",
                    """
                    var quests = new List<string>();
                    string? line;
                    while (!string.IsNullOrEmpty(line = Console.ReadLine()))
                    {
                        if (line.StartsWith("add "))
                        {
                            quests.Add(line[4..]);
                        }
                        else if (line == "list")
                        {
                            if (quests.Count == 0) { Console.WriteLine("(none)"); }
                            for (var i = 0; i < quests.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {quests[i]}");
                            }
                        }
                    }
                    """,
                    [
                        "`line[4..]` is everything after `add `.",
                        "A `for` loop gives you the number as well as the quest.",
                    ],
                    [new("add Slay the bug\nlist\n\n", "1. Slay the bug"), new("list\nadd A\nadd B\nlist\n\n", "(none)\n1. A\n2. B"), new("add x y z\nlist\n\n", "1. x y z", Hidden: true)]),
                new("Finish quests",
                    "`done N` marks quest number N. A finished quest is listed as `1. [x] title`, an open one as `1. [ ] title`. Print `No quest N` when there is none.",
                    """
                    var quests = new List<Quest>();
                    string? line;
                    while (!string.IsNullOrEmpty(line = Console.ReadLine()))
                    {
                        if (line.StartsWith("add "))
                        {
                            quests.Add(new Quest(line[4..]));
                        }
                        else if (line.StartsWith("done "))
                        {
                            var number = int.Parse(line[5..]);
                            if (number < 1 || number > quests.Count) { Console.WriteLine($"No quest {number}"); }
                            else { quests[number - 1].Done = true; }
                        }
                        else if (line == "list")
                        {
                            if (quests.Count == 0) { Console.WriteLine("(none)"); }
                            for (var i = 0; i < quests.Count; i++)
                            {
                                var mark = quests[i].Done ? "x" : " ";
                                Console.WriteLine($"{i + 1}. [{mark}] {quests[i].Title}");
                            }
                        }
                    }

                    class Quest(string title)
                    {
                        public string Title { get; } = title;
                        public bool Done { get; set; }
                    }
                    """,
                    [
                        "A quest now has two things: a title and whether it is done. Make a small class for it.",
                        "Check the number against `quests.Count` before you use it.",
                    ],
                    [new("add A\nadd B\ndone 2\nlist\n\n", "1. [ ] A\n2. [x] B"), new("done 1\n\n", "No quest 1"), new("add A\ndone 0\ndone 1\nlist\n\n", "No quest 0\n1. [x] A", Hidden: true)]),
                new("A summary",
                    "`stats` prints `Done 1 of 3`, and `open` lists only the unfinished titles, separated by `, `, or `(none)`.",
                    """
                    var quests = new List<Quest>();
                    string? line;
                    while (!string.IsNullOrEmpty(line = Console.ReadLine()))
                    {
                        if (line.StartsWith("add "))
                        {
                            quests.Add(new Quest(line[4..]));
                        }
                        else if (line.StartsWith("done "))
                        {
                            var number = int.Parse(line[5..]);
                            if (number < 1 || number > quests.Count) { Console.WriteLine($"No quest {number}"); }
                            else { quests[number - 1].Done = true; }
                        }
                        else if (line == "list")
                        {
                            if (quests.Count == 0) { Console.WriteLine("(none)"); }
                            for (var i = 0; i < quests.Count; i++)
                            {
                                var mark = quests[i].Done ? "x" : " ";
                                Console.WriteLine($"{i + 1}. [{mark}] {quests[i].Title}");
                            }
                        }
                        else if (line == "stats")
                        {
                            Console.WriteLine($"Done {quests.Count(q => q.Done)} of {quests.Count}");
                        }
                        else if (line == "open")
                        {
                            var open = quests.Where(q => !q.Done).Select(q => q.Title).ToList();
                            Console.WriteLine(open.Count == 0 ? "(none)" : string.Join(", ", open));
                        }
                    }

                    class Quest(string title)
                    {
                        public string Title { get; } = title;
                        public bool Done { get; set; }
                    }
                    """,
                    [
                        "LINQ has `Count(q => q.Done)` and `Where(q => !q.Done)`.",
                        "`string.Join(\", \", titles)` puts the titles on one line.",
                    ],
                    [new("add A\nadd B\ndone 1\nstats\nopen\n\n", "Done 1 of 2\nB"), new("stats\nopen\n\n", "Done 0 of 0\n(none)"), new("add A\nadd B\nadd C\ndone 2\nopen\n\n", "A, C", Hidden: true)]),
            ]),

        Project("shop-cart", "blazor", CodeLanguage.CSharp,
            "The shop cart component",
            "Model the state of a shop cart component: events come in, and it renders.",
            """
            var items = new List<string>();
            string? line;
            while (!string.IsNullOrEmpty(line = Console.ReadLine()))
            {
                // Change the state, then render.
            }
            """,
            [
                new("Render after every event",
                    "Each line is `add <item>`. After each event, render the component as `Cart (2): apple, bread`.",
                    """
                    var items = new List<string>();
                    string? line;
                    while (!string.IsNullOrEmpty(line = Console.ReadLine()))
                    {
                        if (line.StartsWith("add ")) { items.Add(line[4..]); }
                        Render();
                    }

                    void Render() => Console.WriteLine($"Cart ({items.Count}): {string.Join(", ", items)}");
                    """,
                    [
                        "Blazor redraws a component after an event handler. Here, that is a method you call.",
                        "`string.Join(\", \", items)` lists the items.",
                    ],
                    [new("add apple\nadd bread\n\n", "Cart (1): apple\nCart (2): apple, bread"), new("add map\n\n", "Cart (1): map"), new("add a b\nadd c\n\n", "Cart (1): a b\nCart (2): a b, c", Hidden: true)]),
                new("Remove and empty",
                    "`remove <item>` takes one of it out. An empty cart renders as `Cart is empty`. A `remove` of something that isn't there changes nothing, so nothing is rendered.",
                    """
                    var items = new List<string>();
                    string? line;
                    while (!string.IsNullOrEmpty(line = Console.ReadLine()))
                    {
                        if (line.StartsWith("add "))
                        {
                            items.Add(line[4..]);
                            Render();
                        }
                        else if (line.StartsWith("remove ") && items.Remove(line[7..]))
                        {
                            Render();
                        }
                    }

                    void Render() => Console.WriteLine(items.Count == 0 ? "Cart is empty" : $"Cart ({items.Count}): {string.Join(", ", items)}");
                    """,
                    [
                        "`List.Remove` returns false when there was nothing to remove.",
                        "Only render when the state changed.",
                    ],
                    [new("add a\nremove a\n\n", "Cart (1): a\nCart is empty"), new("remove x\nadd y\n\n", "Cart (1): y"), new("add a\nadd a\nremove a\n\n", "Cart (1): a\nCart (2): a, a\nCart (1): a", Hidden: true)]),
                new("Tell the parent",
                    "A parent wants to know when the number of items changes, as with an `EventCallback`. After each change, before rendering, print `CountChanged: n`.",
                    """
                    var items = new List<string>();
                    Action<int> countChanged = count => Console.WriteLine($"CountChanged: {count}");
                    string? line;
                    while (!string.IsNullOrEmpty(line = Console.ReadLine()))
                    {
                        if (line.StartsWith("add "))
                        {
                            items.Add(line[4..]);
                            Changed();
                        }
                        else if (line.StartsWith("remove ") && items.Remove(line[7..]))
                        {
                            Changed();
                        }
                    }

                    void Changed()
                    {
                        countChanged(items.Count);
                        Render();
                    }

                    void Render() => Console.WriteLine(items.Count == 0 ? "Cart is empty" : $"Cart ({items.Count}): {string.Join(", ", items)}");
                    """,
                    [
                        "An `Action<int>` is a value you can call, much like a parameter a parent passes in.",
                        "Put both calls in one method, so no change can forget one.",
                    ],
                    [new("add a\n\n", "CountChanged: 1\nCart (1): a"), new("add a\nremove a\n\n", "CountChanged: 1\nCart (1): a\nCountChanged: 0\nCart is empty"), new("remove z\n\n", "", Hidden: true)]),
            ]),

        Project("quest-api", "rest-apis", CodeLanguage.CSharp,
            "The quest API",
            "Answer requests for quests the way a REST API would.",
            """
            var quests = new Dictionary<int, string>();
            var nextId = 1;
            string? line;
            while (!string.IsNullOrEmpty(line = Console.ReadLine()))
            {
                var parts = line.Split(' ', 3);
                // parts[0] is the method, parts[1] the path.
            }
            """,
            [
                new("Create and read",
                    "`POST /quests <title>` answers `201 /quests/<id>`. `GET /quests/<id>` answers `200 <title>` or `404`. Ids start at 1.",
                    """
                    var quests = new Dictionary<int, string>();
                    var nextId = 1;
                    string? line;
                    while (!string.IsNullOrEmpty(line = Console.ReadLine()))
                    {
                        var parts = line.Split(' ', 3);
                        if (parts[0] == "POST")
                        {
                            quests[nextId] = parts[2];
                            Console.WriteLine($"201 /quests/{nextId++}");
                        }
                        else
                        {
                            var id = int.Parse(parts[1].Split('/')[^1]);
                            Console.WriteLine(quests.TryGetValue(id, out var title) ? $"200 {title}" : "404");
                        }
                    }
                    """,
                    [
                        "The id is the last part of the path: `parts[1].Split('/')[^1]`.",
                        "201 means something was created, and says where.",
                    ],
                    [new("POST /quests Slay\nGET /quests/1\n\n", "201 /quests/1\n200 Slay"), new("GET /quests/5\n\n", "404"), new("POST /quests a b\nPOST /quests c\nGET /quests/2\n\n", "201 /quests/1\n201 /quests/2\n200 c", Hidden: true)]),
                new("Delete and validate",
                    "`DELETE /quests/<id>` answers `204` or `404`. A `POST` without a title answers `400` and creates nothing.",
                    """
                    var quests = new Dictionary<int, string>();
                    var nextId = 1;
                    string? line;
                    while (!string.IsNullOrEmpty(line = Console.ReadLine()))
                    {
                        var parts = line.Split(' ', 3);
                        if (parts[0] == "POST")
                        {
                            if (parts.Length < 3 || string.IsNullOrWhiteSpace(parts[2]))
                            {
                                Console.WriteLine("400");
                                continue;
                            }

                            quests[nextId] = parts[2];
                            Console.WriteLine($"201 /quests/{nextId++}");
                            continue;
                        }

                        var id = int.Parse(parts[1].Split('/')[^1]);
                        if (parts[0] == "DELETE")
                        {
                            Console.WriteLine(quests.Remove(id) ? "204" : "404");
                        }
                        else
                        {
                            Console.WriteLine(quests.TryGetValue(id, out var title) ? $"200 {title}" : "404");
                        }
                    }
                    """,
                    [
                        "Check `parts.Length` before reading `parts[2]`.",
                        "`Dictionary.Remove` returns whether there was something to remove.",
                    ],
                    [new("POST /quests A\nDELETE /quests/1\nGET /quests/1\n\n", "201 /quests/1\n204\n404"), new("POST /quests\nPOST /quests B\n\n", "400\n201 /quests/1"), new("DELETE /quests/9\n\n", "404", Hidden: true)]),
                new("List them",
                    "`GET /quests` answers `200` and then the titles in id order, separated by `, `. With no quests it answers just `200`.",
                    """
                    var quests = new SortedDictionary<int, string>();
                    var nextId = 1;
                    string? line;
                    while (!string.IsNullOrEmpty(line = Console.ReadLine()))
                    {
                        var parts = line.Split(' ', 3);
                        if (parts[0] == "POST")
                        {
                            if (parts.Length < 3 || string.IsNullOrWhiteSpace(parts[2]))
                            {
                                Console.WriteLine("400");
                                continue;
                            }

                            quests[nextId] = parts[2];
                            Console.WriteLine($"201 /quests/{nextId++}");
                            continue;
                        }

                        if (parts[0] == "GET" && parts[1] == "/quests")
                        {
                            Console.WriteLine(quests.Count == 0 ? "200" : $"200 {string.Join(", ", quests.Values)}");
                            continue;
                        }

                        var id = int.Parse(parts[1].Split('/')[^1]);
                        if (parts[0] == "DELETE")
                        {
                            Console.WriteLine(quests.Remove(id) ? "204" : "404");
                        }
                        else
                        {
                            Console.WriteLine(quests.TryGetValue(id, out var title) ? $"200 {title}" : "404");
                        }
                    }
                    """,
                    [
                        "Handle the path `/quests` before you try to read an id from it.",
                        "A `SortedDictionary` keeps the ids in order.",
                    ],
                    [new("POST /quests A\nPOST /quests B\nGET /quests\n\n", "201 /quests/1\n201 /quests/2\n200 A, B"), new("GET /quests\n\n", "200"), new("POST /quests A\nPOST /quests B\nDELETE /quests/1\nGET /quests\n\n", "201 /quests/1\n201 /quests/2\n204\n200 B", Hidden: true)]),
            ]),

        Project("login-guard", "cybersecurity", CodeLanguage.Python,
            "The login guard",
            "Build the part of a login system that keeps attackers out.",
            """
            import hashlib

            users = {}
            while line := input():
                word, name, password = line.split()
                # Handle register and login.
            """,
            [
                new("Never store the password",
                    "`register <name> <password>` prints `stored <name> <hash>`, where the hash is the first 12 characters of the SHA-256 of `name:password`. `login <name> <password>` prints `welcome` or `denied`.",
                    """
                    import hashlib

                    users = {}


                    def digest(name, password):
                        return hashlib.sha256(f"{name}:{password}".encode()).hexdigest()


                    while line := input():
                        word, name, password = line.split()
                        if word == "register":
                            users[name] = digest(name, password)
                            print(f"stored {name} {users[name][:12]}")
                        else:
                            print("welcome" if users.get(name) == digest(name, password) else "denied")
                    """,
                    [
                        "`hashlib.sha256(text.encode()).hexdigest()` gives the hash as text.",
                        "Compare the hash of what was typed with the stored hash. A real system would also use a slow, salted hash.",
                    ],
                    [new("register ada pw\nlogin ada pw\nlogin ada no\n\n", "stored ada 90860d43fd0a\nwelcome\ndenied"), new("login bo x\n\n", "denied"), new("register bo x\nlogin bo x\n\n", "stored bo 52791394fc93\nwelcome", Hidden: true)]),
                new("Lock after three",
                    "After three wrong passwords in a row, the account is locked: every later login prints `locked`. A right password resets the count.",
                    """
                    import hashlib

                    users = {}
                    failures = {}


                    def digest(name, password):
                        return hashlib.sha256(f"{name}:{password}".encode()).hexdigest()


                    while line := input():
                        word, name, password = line.split()
                        if word == "register":
                            users[name] = digest(name, password)
                            print(f"stored {name} {users[name][:12]}")
                        elif failures.get(name, 0) >= 3:
                            print("locked")
                        elif users.get(name) == digest(name, password):
                            failures[name] = 0
                            print("welcome")
                        else:
                            failures[name] = failures.get(name, 0) + 1
                            print("denied")
                    """,
                    [
                        "Count failures per name in a second dictionary.",
                        "Check for the lock before you check the password.",
                    ],
                    [new("register a p\nlogin a x\nlogin a x\nlogin a x\nlogin a p\n\n", "stored a 74525e0bbb37\ndenied\ndenied\ndenied\nlocked"), new("register a p\nlogin a x\nlogin a x\nlogin a p\nlogin a x\nlogin a p\n\n", "stored a 74525e0bbb37\ndenied\ndenied\nwelcome\ndenied\nwelcome"), new("login z z\nlogin z z\nlogin z z\nlogin z z\n\n", "denied\ndenied\ndenied\nlocked", Hidden: true)]),
                new("Refuse weak passwords",
                    "`register` prints `weak` and stores nothing when the password is shorter than 8 characters, contains the name, or has no digit.",
                    """
                    import hashlib

                    users = {}
                    failures = {}


                    def digest(name, password):
                        return hashlib.sha256(f"{name}:{password}".encode()).hexdigest()


                    def is_weak(name, password):
                        return len(password) < 8 or name in password or not any(c.isdigit() for c in password)


                    while line := input():
                        word, name, password = line.split()
                        if word == "register":
                            if is_weak(name, password):
                                print("weak")
                                continue
                            users[name] = digest(name, password)
                            print(f"stored {name} {users[name][:12]}")
                        elif failures.get(name, 0) >= 3:
                            print("locked")
                        elif users.get(name) == digest(name, password):
                            failures[name] = 0
                            print("welcome")
                        else:
                            failures[name] = failures.get(name, 0) + 1
                            print("denied")
                    """,
                    [
                        "Write one function that says whether a password is weak.",
                        "`any(c.isdigit() for c in password)` finds a digit.",
                    ],
                    [new("register ada short1\nregister ada ada123456\nregister ada nodigitshere\n\n", "weak\nweak\nweak"), new("register ada lantern42\nlogin ada lantern42\n\n", "stored ada 399ce9a82337\nwelcome"), new("register bo 12345678\n\n", "stored bo 9f2bae446c94", Hidden: true)]),
            ]),

        Project("nearest-neighbour", "machine-learning", CodeLanguage.Python,
            "The nearest neighbour",
            "Build a classifier that learns from examples, step by step.",
            """
            examples = []
            while line := input():
                x, y, label = line.split()
                examples.append((float(x), float(y), label))
            qx, qy = (float(v) for v in input().split())
            # Print the label of the closest example.
            """,
            [
                new("Find the closest",
                    "Read examples `x y label` until an empty line, then a point `x y`. Print the label of the closest example.",
                    """
                    examples = []
                    while line := input():
                        x, y, label = line.split()
                        examples.append((float(x), float(y), label))
                    qx, qy = (float(v) for v in input().split())


                    def distance(example):
                        return (example[0] - qx) ** 2 + (example[1] - qy) ** 2


                    print(min(examples, key=distance)[2])
                    """,
                    [
                        "The squared distance is enough to compare which is closest.",
                        "`min(examples, key=distance)` picks the closest one.",
                    ],
                    [new("0 0 bat\n10 10 orc\n\n1 2\n", "bat"), new("0 0 bat\n10 10 orc\n\n8 7\n", "orc"), new("5 5 a\n-5 -5 b\n\n-1 -1\n", "b", Hidden: true)]),
                new("Ask three",
                    "Let the three closest examples vote, and print the most common label. There are always at least three, and no ties.",
                    """
                    from collections import Counter

                    examples = []
                    while line := input():
                        x, y, label = line.split()
                        examples.append((float(x), float(y), label))
                    qx, qy = (float(v) for v in input().split())


                    def distance(example):
                        return (example[0] - qx) ** 2 + (example[1] - qy) ** 2


                    votes = Counter(label for _, _, label in sorted(examples, key=distance)[:3])
                    print(votes.most_common(1)[0][0])
                    """,
                    [
                        "Sort by distance and take the first three.",
                        "`Counter(...).most_common(1)` gives the winner.",
                    ],
                    [new("0 0 bat\n1 1 orc\n2 2 orc\n9 9 bat\n\n0 0\n", "orc"), new("0 0 a\n0 1 a\n5 5 b\n6 6 b\n7 7 b\n\n6 6\n", "b"), new("0 0 x\n1 0 y\n2 0 x\n\n5 0\n", "x", Hidden: true)]),
                new("How good is it?",
                    "After the examples and an empty line come test lines `x y label` until another empty line. Print `k=3 accuracy N%`, a whole percentage.",
                    """
                    from collections import Counter


                    def read():
                        rows = []
                        while line := input():
                            x, y, label = line.split()
                            rows.append((float(x), float(y), label))
                        return rows


                    def predict(examples, qx, qy):
                        nearest = sorted(examples, key=lambda e: (e[0] - qx) ** 2 + (e[1] - qy) ** 2)[:3]
                        return Counter(label for _, _, label in nearest).most_common(1)[0][0]


                    examples = read()
                    tests = read()
                    right = sum(predict(examples, x, y) == label for x, y, label in tests)
                    print(f"k=3 accuracy {round(right / len(tests) * 100)}%")
                    """,
                    [
                        "Turn the prediction into a function you can call for each test point.",
                        "Test data must never be among the examples.",
                    ],
                    [new("0 0 a\n0 1 a\n1 0 a\n9 9 b\n9 8 b\n8 9 b\n\n1 1 a\n8 8 b\n\n", "k=3 accuracy 100%"), new("0 0 a\n0 1 a\n1 0 a\n9 9 b\n9 8 b\n8 9 b\n\n1 1 b\n8 8 b\n\n", "k=3 accuracy 50%"), new("0 0 a\n0 1 a\n1 0 a\n\n5 5 a\n5 5 a\n5 5 b\n\n", "k=3 accuracy 67%", Hidden: true)]),
            ]),

        Project("dungeon-map", "algorithms", CodeLanguage.Python,
            "The dungeon mapper",
            "Read a map of a dungeon and find your way through it.",
            """
            grid = []
            while line := input():
                grid.append(line)
            # S is the start, E the exit, # a wall.
            """,
            [
                new("Count the open squares",
                    "Read the map until an empty line: `#` is a wall, everything else is open. Print `open N`.",
                    """
                    grid = []
                    while line := input():
                        grid.append(line)
                    print("open", sum(square != "#" for row in grid for square in row))
                    """,
                    [
                        "Go through every row, and every square in it.",
                        "`sum` of true and false counts the true ones.",
                    ],
                    [new("S.#\n..E\n\n", "open 5"), new("SE\n\n", "open 2"), new("###\n#S#\n#E#\n###\n\n", "open 2", Hidden: true)]),
                new("Can you get out?",
                    "You walk up, down, left and right. Print `yes` if `E` can be reached from `S`, otherwise `no`, after the `open` line.",
                    """
                    from collections import deque

                    grid = []
                    while line := input():
                        grid.append(line)
                    print("open", sum(square != "#" for row in grid for square in row))

                    start = next((r, c) for r, row in enumerate(grid) for c, square in enumerate(row) if square == "S")
                    seen = {start}
                    todo = deque([start])
                    found = False
                    while todo:
                        r, c = todo.popleft()
                        if grid[r][c] == "E":
                            found = True
                            break
                        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
                            if 0 <= nr < len(grid) and 0 <= nc < len(grid[nr]) and grid[nr][nc] != "#" and (nr, nc) not in seen:
                                seen.add((nr, nc))
                                todo.append((nr, nc))
                    print("yes" if found else "no")
                    """,
                    [
                        "Keep a queue of squares to visit and a set of squares already seen.",
                        "Check that a neighbour is on the map before you look at it.",
                    ],
                    [new("S.#\n..E\n\n", "open 5\nyes"), new("S#E\n\n", "open 2\nno"), new("S..\n##.\nE..\n\n", "open 7\nyes", Hidden: true)]),
                new("The shortest way",
                    "Instead of `yes`, print `steps N` for the fewest moves from `S` to `E`. Still print `no` when there is no way.",
                    """
                    from collections import deque

                    grid = []
                    while line := input():
                        grid.append(line)
                    print("open", sum(square != "#" for row in grid for square in row))

                    start = next((r, c) for r, row in enumerate(grid) for c, square in enumerate(row) if square == "S")
                    steps = {start: 0}
                    todo = deque([start])
                    answer = "no"
                    while todo:
                        r, c = todo.popleft()
                        if grid[r][c] == "E":
                            answer = f"steps {steps[r, c]}"
                            break
                        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
                            if 0 <= nr < len(grid) and 0 <= nc < len(grid[nr]) and grid[nr][nc] != "#" and (nr, nc) not in steps:
                                steps[nr, nc] = steps[r, c] + 1
                                todo.append((nr, nc))
                    print(answer)
                    """,
                    [
                        "Store how many steps it took to reach each square, instead of just that you saw it.",
                        "Breadth first reaches every square by the fewest steps.",
                    ],
                    [new("S.#\n..E\n\n", "open 5\nsteps 3"), new("S#E\n\n", "open 2\nno"), new("S..\n##.\nE..\n\n", "open 7\nsteps 6", Hidden: true)]),
            ]),

        Project("order-service", "architecture", CodeLanguage.Python,
            "The order service",
            "Grow an order service without letting it turn into a tangle.",
            """
            orders = []
            while line := input():
                item, price = line.split()
                # Keep the order.
            # Print the total.
            """,
            [
                new("Take orders",
                    "Read `item price` lines until an empty line. Keep them in a class `OrderRepository`, and print `total N`.",
                    """
                    class OrderRepository:
                        def __init__(self):
                            self.orders = []

                        def add(self, item, price):
                            self.orders.append((item, price))

                        def all(self):
                            return list(self.orders)


                    repository = OrderRepository()
                    while line := input():
                        item, price = line.split()
                        repository.add(item, int(price))
                    print("total", sum(price for _, price in repository.all()))
                    """,
                    [
                        "The repository only stores and returns orders. The adding up happens outside it.",
                        "`sum(price for _, price in orders)` adds the prices.",
                    ],
                    [new("apple 3\nbread 5\n\n", "total 8"), new("\n", "total 0"), new("a 1\nb 2\nc 3\n\n", "total 6", Hidden: true)]),
                new("Swap the discount",
                    "After the empty line comes a word: `none`, `tenth` (10% off, rounded down) or `bulk` (5 off when there are 3 orders or more). Print `total N` with that discount. Give each discount its own function or class, chosen from a dictionary.",
                    """
                    class OrderRepository:
                        def __init__(self):
                            self.orders = []

                        def add(self, item, price):
                            self.orders.append((item, price))

                        def all(self):
                            return list(self.orders)


                    DISCOUNTS = {
                        "none": lambda total, count: total,
                        "tenth": lambda total, count: total - total // 10,
                        "bulk": lambda total, count: total - 5 if count >= 3 else total,
                    }

                    repository = OrderRepository()
                    while line := input():
                        item, price = line.split()
                        repository.add(item, int(price))
                    discount = DISCOUNTS[input()]
                    orders = repository.all()
                    print("total", discount(sum(price for _, price in orders), len(orders)))
                    """,
                    [
                        "A dictionary from name to function replaces a chain of `if`.",
                        "A new discount should only mean a new entry.",
                    ],
                    [new("a 50\nb 50\n\ntenth\n", "total 90"), new("a 5\nb 5\nc 5\n\nbulk\n", "total 10"), new("a 19\n\nnone\n", "total 19", Hidden: true), new("a 25\n\ntenth\n", "total 23", Hidden: true)]),
                new("Tell who cares",
                    "Let the service announce each order to subscribers, without knowing who they are. Subscribe a printer that writes `added <item>` as orders arrive, and one that counts them and prints `count N` before the total.",
                    """
                    class OrderRepository:
                        def __init__(self):
                            self.orders = []

                        def add(self, item, price):
                            self.orders.append((item, price))

                        def all(self):
                            return list(self.orders)


                    class OrderService:
                        def __init__(self, repository):
                            self.repository = repository
                            self.subscribers = []

                        def place(self, item, price):
                            self.repository.add(item, price)
                            for notify in self.subscribers:
                                notify(item)


                    DISCOUNTS = {
                        "none": lambda total, count: total,
                        "tenth": lambda total, count: total - total // 10,
                        "bulk": lambda total, count: total - 5 if count >= 3 else total,
                    }

                    counted = []
                    service = OrderService(OrderRepository())
                    service.subscribers.append(lambda item: print("added", item))
                    service.subscribers.append(counted.append)
                    while line := input():
                        item, price = line.split()
                        service.place(item, int(price))
                    discount = DISCOUNTS[input()]
                    orders = service.repository.all()
                    print("count", len(counted))
                    print("total", discount(sum(price for _, price in orders), len(orders)))
                    """,
                    [
                        "The service gets a list of functions and calls each one.",
                        "The service never imports or names a printer.",
                    ],
                    [new("apple 3\n\nnone\n", "added apple\ncount 1\ntotal 3"), new("a 50\nb 50\n\ntenth\n", "added a\nadded b\ncount 2\ntotal 90"), new("\nbulk\n", "count 0\ntotal 0", Hidden: true)]),
            ]),

        Project("packet-router", "networking", CodeLanguage.Python,
            "The packet router",
            "Decide where each packet should go, as a router does.",
            """
            import ipaddress

            routes = []
            while line := input():
                network, port = line.split()
                routes.append((ipaddress.ip_network(network), port))
            while line := input():
                # line is a destination address.
                pass
            """,
            [
                new("Match a network",
                    "First read routes `network port` until an empty line, then destination addresses until an empty line. Print the port of the route that contains each address, or `drop`.",
                    """
                    import ipaddress

                    routes = []
                    while line := input():
                        network, port = line.split()
                        routes.append((ipaddress.ip_network(network), port))
                    while line := input():
                        address = ipaddress.ip_address(line)
                        print(next((port for network, port in routes if address in network), "drop"))
                    """,
                    [
                        "`address in network` says whether the address belongs to it.",
                        "`next(..., \"drop\")` gives a fallback when nothing matches.",
                    ],
                    [new("10.0.0.0/24 lan\n\n10.0.0.5\n8.8.8.8\n\n", "lan\ndrop"), new("10.1.0.0/16 a\n10.2.0.0/16 b\n\n10.2.3.4\n\n", "b"), new("192.168.1.0/24 x\n\n192.168.2.1\n\n", "drop", Hidden: true)]),
                new("The longest prefix wins",
                    "When several routes contain an address, take the most specific one: the longest prefix.",
                    """
                    import ipaddress

                    routes = []
                    while line := input():
                        network, port = line.split()
                        routes.append((ipaddress.ip_network(network), port))
                    while line := input():
                        address = ipaddress.ip_address(line)
                        matches = [(network.prefixlen, port) for network, port in routes if address in network]
                        print(max(matches)[1] if matches else "drop")
                    """,
                    [
                        "`network.prefixlen` is the number after the `/`.",
                        "Collect all the matches, then take the one with the largest prefix.",
                    ],
                    [new("0.0.0.0/0 wan\n10.0.0.0/8 lan\n\n10.1.1.1\n9.9.9.9\n\n", "lan\nwan"), new("10.0.0.0/8 big\n10.0.0.0/24 small\n\n10.0.0.9\n10.0.1.9\n\n", "small\nbig"), new("10.0.0.5/32 one\n10.0.0.0/8 all\n\n10.0.0.5\n\n", "one", Hidden: true)]),
                new("Packets that live too long",
                    "Each destination line is now `address ttl`. A packet whose TTL is 1 or less prints `expired`. The others print the port and the new TTL, one lower, as in `lan 63`.",
                    """
                    import ipaddress

                    routes = []
                    while line := input():
                        network, port = line.split()
                        routes.append((ipaddress.ip_network(network), port))
                    while line := input():
                        destination, ttl = line.split()
                        if int(ttl) <= 1:
                            print("expired")
                            continue
                        address = ipaddress.ip_address(destination)
                        matches = [(network.prefixlen, port) for network, port in routes if address in network]
                        print(f"{max(matches)[1]} {int(ttl) - 1}" if matches else "drop")
                    """,
                    [
                        "Check the TTL before you look for a route.",
                        "Every router lowers the TTL by one, so a lost packet can't circle forever.",
                    ],
                    [new("10.0.0.0/8 lan\n\n10.0.0.1 64\n10.0.0.1 1\n\n", "lan 63\nexpired"), new("10.0.0.0/8 lan\n\n8.8.8.8 5\n\n", "drop"), new("0.0.0.0/0 wan\n\n1.2.3.4 2\n5.6.7.8 0\n\n", "wan 1\nexpired", Hidden: true)]),
            ]),

        Project("hero-report", "sql", CodeLanguage.Python,
            "The treasury report",
            "Write one query that grows into a report on the guild's heroes.",
            """
            -- Tables: heroes (name, gold) and quests (hero, title, reward)
            SELECT name FROM heroes;
            """,
            [
                new("Richest first",
                    "Show each hero's `name` and `gold`, the most gold first. Heroes with the same gold come in name order.\n\nThe tables are `heroes (name, gold)` and `quests (hero, title, reward)`.",
                    """
                    SELECT name, gold
                    FROM heroes
                    ORDER BY gold DESC, name;
                    """,
                    [
                        "Two columns, and `ORDER BY` takes more than one.",
                        "`ORDER BY gold DESC, name` sorts by gold downwards, then by name.",
                    ],
                    [new("CREATE TABLE heroes (name TEXT, gold INTEGER);\nCREATE TABLE quests (hero TEXT, title TEXT, reward INTEGER);\nINSERT INTO heroes VALUES ('Ada', 50), ('Bo', 80), ('Cy', 20);\nINSERT INTO quests VALUES ('Ada', 'Rats', 10), ('Ada', 'Bridge', 60), ('Cy', 'Map', 5);\n", "Bo | 80\nAda | 50\nCy | 20"), new("CREATE TABLE heroes (name TEXT, gold INTEGER);\nCREATE TABLE quests (hero TEXT, title TEXT, reward INTEGER);\nINSERT INTO heroes VALUES ('Ike', 5), ('Fay', 30), ('Eli', 30);\nINSERT INTO quests VALUES ('Ike', 'Well', 100), ('Fay', 'Cave', 1);\n", "Eli | 30\nFay | 30\nIke | 5", Hidden: true)]),
                new("Count the quests",
                    "Add a third column: how many quests each hero has. A hero without any still shows, with `0`.",
                    """
                    SELECT h.name, h.gold, COUNT(q.title)
                    FROM heroes h
                    LEFT JOIN quests q ON q.hero = h.name
                    GROUP BY h.name, h.gold
                    ORDER BY h.gold DESC, h.name;
                    """,
                    [
                        "Which join keeps the heroes that match nothing?",
                        "Use `LEFT JOIN`, group by hero, and count a column from `quests`.",
                    ],
                    [new("CREATE TABLE heroes (name TEXT, gold INTEGER);\nCREATE TABLE quests (hero TEXT, title TEXT, reward INTEGER);\nINSERT INTO heroes VALUES ('Ada', 50), ('Bo', 80), ('Cy', 20);\nINSERT INTO quests VALUES ('Ada', 'Rats', 10), ('Ada', 'Bridge', 60), ('Cy', 'Map', 5);\n", "Bo | 80 | 0\nAda | 50 | 2\nCy | 20 | 1"), new("CREATE TABLE heroes (name TEXT, gold INTEGER);\nCREATE TABLE quests (hero TEXT, title TEXT, reward INTEGER);\nINSERT INTO heroes VALUES ('Ike', 5), ('Fay', 30), ('Eli', 30);\nINSERT INTO quests VALUES ('Ike', 'Well', 100), ('Fay', 'Cave', 1);\n", "Eli | 30 | 0\nFay | 30 | 1\nIke | 5 | 1", Hidden: true)]),
                new("Total wealth",
                    "Add a fourth column: the hero's gold plus the rewards of all their quests. Order by that total, the highest first, then by name.",
                    """
                    SELECT h.name, h.gold, COUNT(q.title), h.gold + COALESCE(SUM(q.reward), 0) AS total
                    FROM heroes h
                    LEFT JOIN quests q ON q.hero = h.name
                    GROUP BY h.name, h.gold
                    ORDER BY total DESC, h.name;
                    """,
                    [
                        "What is `SUM` of no rows at all?",
                        "`COALESCE(SUM(q.reward), 0)` turns a missing sum into 0.",
                    ],
                    [new("CREATE TABLE heroes (name TEXT, gold INTEGER);\nCREATE TABLE quests (hero TEXT, title TEXT, reward INTEGER);\nINSERT INTO heroes VALUES ('Ada', 50), ('Bo', 80), ('Cy', 20);\nINSERT INTO quests VALUES ('Ada', 'Rats', 10), ('Ada', 'Bridge', 60), ('Cy', 'Map', 5);\n", "Ada | 50 | 2 | 120\nBo | 80 | 0 | 80\nCy | 20 | 1 | 25"), new("CREATE TABLE heroes (name TEXT, gold INTEGER);\nCREATE TABLE quests (hero TEXT, title TEXT, reward INTEGER);\nINSERT INTO heroes VALUES ('Ike', 5), ('Fay', 30), ('Eli', 30);\nINSERT INTO quests VALUES ('Ike', 'Well', 100), ('Fay', 'Cave', 1);\n", "Ike | 5 | 1 | 105\nFay | 30 | 1 | 31\nEli | 30 | 0 | 30", Hidden: true)]),
            ]),
    ];

    public static CodeProject? Find(string slug) => All.FirstOrDefault(p => p.Slug == slug);

    private sealed record Step(string Title, string Description, string Solution, string[] Hints, ChallengeTest[] Tests);

    private static CodeProject Project(string slug, string track, CodeLanguage language, string title, string about, string starter, Step[] steps) =>
        new(slug, track, title, about,
        [
            .. steps.Select((step, i) => new Challenge(
                CodeProject.StepSlug(slug, i + 1), step.Title, language, track, i == 0 ? Difficulty.Beginner : Difficulty.Intermediate, 40 + (10 * i),
                step.Description, i == 0 ? starter : steps[i - 1].Solution, step.Solution, step.Hints, step.Tests))
                .Select(c => track == "sql" ? Sql(c) : c),
        ]);

    // A SQL step is the learner's query.sql beside the hidden program that runs it.
    private static Challenge Sql(Challenge step) =>
        step with { FileName = "query.sql", Files = [new("main.py", LessonExerciseCatalog.SqlRunner, Hidden: true)] };
}
