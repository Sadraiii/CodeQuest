using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> Architecture2 =>
    [
        Task("architecture", "domain-modelling", "Keep the party valid", Difficulty.Intermediate,
            """
            A `Party` must obey two invariants: at most 4 heroes, and no hero twice. `Hero` is a value with a name and a class.

            Input: a number `n`, then `n` lines `join name class` or `leave name`.

            For each `join`, print `joined name` or `refused name`. Leaving someone who isn't in the party does nothing.
            At the end print the names in the order they joined, separated by spaces (or `empty`).

            ```text
            3
            join Ada mage
            join Ada knight
            join Bo archer
            ```

            ```text
            joined Ada
            refused Ada
            joined Bo
            Ada Bo
            ```
            """,
            """
            from dataclasses import dataclass


            @dataclass(frozen=True)
            class Hero:
                name: str
                role: str


            class Party:
                def __init__(self):
                    self._heroes = []

                def join(self, hero):
                    self._heroes.append(hero)   # no rules are checked
                    return True

                def leave(self, name):
                    self._heroes = [h for h in self._heroes if h.name != name]

                def names(self):
                    return [h.name for h in self._heroes]


            party = Party()
            for _ in range(int(input())):
                parts = input().split()
                if parts[0] == "join":
                    name, role = parts[1], parts[2]
                    print("joined" if party.join(Hero(name, role)) else "refused", name)
                else:
                    party.leave(parts[1])

            print(" ".join(party.names()) or "empty")
            """,
            """
            from dataclasses import dataclass


            @dataclass(frozen=True)
            class Hero:
                name: str
                role: str


            class Party:
                def __init__(self):
                    self._heroes = []

                def join(self, hero):
                    if len(self._heroes) == 4 or hero.name in self.names():
                        return False
                    self._heroes.append(hero)
                    return True

                def leave(self, name):
                    self._heroes = [h for h in self._heroes if h.name != name]

                def names(self):
                    return [h.name for h in self._heroes]


            party = Party()
            for _ in range(int(input())):
                parts = input().split()
                if parts[0] == "join":
                    name, role = parts[1], parts[2]
                    print("joined" if party.join(Hero(name, role)) else "refused", name)
                else:
                    party.leave(parts[1])

            print(" ".join(party.names()) or "empty")
            """,
            [
                "Check both rules before you append anything.",
                "The same name with another class is still the same hero here. Compare names.",
            ],
            [
                Show("3\njoin Ada mage\njoin Ada knight\njoin Bo archer\n", "joined Ada\nrefused Ada\njoined Bo\nAda Bo"),
                Hide("6\njoin a x\njoin b x\njoin c x\njoin d x\njoin e x\nleave a\n", "joined a\njoined b\njoined c\njoined d\nrefused e\nb c d"),
                Hide("2\nleave z\nleave q\n", "empty"),
                Hide("7\njoin a x\njoin b x\njoin c x\njoin d x\nleave b\njoin e y\njoin f y\n", "joined a\njoined b\njoined c\njoined d\njoined e\nrefused f\na c d e"),
            ]),

        Task("architecture", "events", "React to what happened", Difficulty.Intermediate,
            """
            Write an event bus so that adding a reaction never changes the code that publishes.

            Input: a number `n`, then `n` lines `name lessons_done`, each meaning a lesson was completed by that hero.

            For every event: the XP handler prints `name +10 XP`. Then the badge handler prints `name earned a badge`
            only when `lessons_done` is a multiple of 5. The handlers must run in the order they subscribed.

            ```text
            2
            Ada 5
            Bo 2
            ```

            ```text
            Ada +10 XP
            Ada earned a badge
            Bo +10 XP
            ```
            """,
            """
            handlers = []


            def subscribe(handler):
                handlers.append(handler)


            def publish(name, done):
                pass  # call every subscriber


            def give_xp(name, done):
                print(f"{name} +10 XP")


            def give_badge(name, done):
                print(f"{name} earned a badge")  # should only happen sometimes


            subscribe(give_xp)
            subscribe(give_badge)

            for _ in range(int(input())):
                name, done = input().split()
                publish(name, int(done))
            """,
            """
            handlers = []


            def subscribe(handler):
                handlers.append(handler)


            def publish(name, done):
                for handler in handlers:
                    handler(name, done)


            def give_xp(name, done):
                print(f"{name} +10 XP")


            def give_badge(name, done):
                if done % 5 == 0:
                    print(f"{name} earned a badge")


            subscribe(give_xp)
            subscribe(give_badge)

            for _ in range(int(input())):
                name, done = input().split()
                publish(name, int(done))
            """,
            [
                "`publish` loops over `handlers` and calls each one with the same arguments.",
                "`done % 5 == 0` is true for 5, 10, 15 and so on.",
            ],
            [
                Show("2\nAda 5\nBo 2\n", "Ada +10 XP\nAda earned a badge\nBo +10 XP"),
                Hide("3\nAda 10\nAda 11\nCy 15\n", "Ada +10 XP\nAda earned a badge\nAda +10 XP\nCy +10 XP\nCy earned a badge"),
                Hide("1\nDee 1\n", "Dee +10 XP"),
                Hide("2\nx 4\nx 5\n", "x +10 XP\nx +10 XP\nx earned a badge"),
            ]),

        Task("architecture", "commands-and-queries", "Ask without changing", Difficulty.Intermediate,
            """
            `next_ticket` both changes the queue and answers, so checking who is next removes them. Split it into a query,
            `peek()`, that only looks, and a command, `advance()`, that only removes.

            Input: a number `n`, then `n` lines: `add name`, `peek`, or `serve`.

            `peek` prints the next name, or `none`. `serve` prints the next name and removes them, or prints `none`.

            ```text
            4
            add Ada
            peek
            peek
            serve
            ```

            ```text
            Ada
            Ada
            Ada
            ```
            """,
            """
            queue = []


            def next_ticket():                # asks AND changes
                return queue.pop(0) if queue else "none"


            def peek():
                return next_ticket()


            def advance():
                next_ticket()


            for _ in range(int(input())):
                parts = input().split()
                if parts[0] == "add":
                    queue.append(parts[1])
                elif parts[0] == "peek":
                    print(peek())
                else:
                    print(peek())
                    advance()
            """,
            """
            queue = []


            def peek():
                return queue[0] if queue else "none"


            def advance():
                if queue:
                    queue.pop(0)


            for _ in range(int(input())):
                parts = input().split()
                if parts[0] == "add":
                    queue.append(parts[1])
                elif parts[0] == "peek":
                    print(peek())
                else:
                    print(peek())
                    advance()
            """,
            [
                "`peek` reads `queue[0]` and leaves the list alone.",
                "`advance` removes the first name, but must do nothing when the queue is empty.",
            ],
            [
                Show("4\nadd Ada\npeek\npeek\nserve\n", "Ada\nAda\nAda"),
                Hide("6\nadd a\nadd b\nserve\npeek\nserve\nserve\n", "a\nb\nb\nnone"),
                Hide("2\npeek\nserve\n", "none\nnone"),
                Hide("5\nadd x\nserve\nadd y\npeek\nserve\n", "x\ny\ny"),
            ]),

        Task("architecture", "monoliths-and-services", "Keep the border", Difficulty.Advanced,
            """
            In a modular monolith, `orders` must not read the stock module's data. It may only ask the `Stock` module.
            Give `Stock` the methods `available(item)` and `reserve(item, amount)`.

            Input: a number of items `k`, then `k` lines `item count`, then `n`, then `n` lines `item amount` (orders).

            An order is accepted when enough is available: reserve it and print `ok item amount`. Otherwise print
            `no <item> <left>`, where `<left>` is what is available. Unknown items have 0.

            ```text
            1
            rope 3
            3
            rope 2
            rope 2
            rope 1
            ```

            ```text
            ok rope 2
            no rope 1
            ok rope 1
            ```
            """,
            """
            class Stock:
                def __init__(self, counts):
                    self._counts = counts

                def available(self, item):
                    return self._counts[item]   # fails for items it has never heard of

                def reserve(self, item, amount):
                    pass                        # the stock never goes down


            def place_order(stock, item, amount):   # the orders module
                if stock.available(item) >= amount:
                    stock.reserve(item, amount)
                    return f"ok {item} {amount}"
                return f"no {item} {stock.available(item)}"


            counts = {}
            for _ in range(int(input())):
                item, count = input().split()
                counts[item] = int(count)

            stock = Stock(counts)
            for _ in range(int(input())):
                item, amount = input().split()
                print(place_order(stock, item, int(amount)))
            """,
            """
            class Stock:
                def __init__(self, counts):
                    self._counts = counts

                def available(self, item):
                    return self._counts.get(item, 0)

                def reserve(self, item, amount):
                    self._counts[item] -= amount


            def place_order(stock, item, amount):   # the orders module
                if stock.available(item) >= amount:
                    stock.reserve(item, amount)
                    return f"ok {item} {amount}"
                return f"no {item} {stock.available(item)}"


            counts = {}
            for _ in range(int(input())):
                item, count = input().split()
                counts[item] = int(count)

            stock = Stock(counts)
            for _ in range(int(input())):
                item, amount = input().split()
                print(place_order(stock, item, int(amount)))
            """,
            [
                "`dict.get(item, 0)` answers 0 for an unknown item.",
                "`place_order` should only touch the stock through the two methods of `Stock`.",
            ],
            [
                Show("1\nrope 3\n3\nrope 2\nrope 2\nrope 1\n", "ok rope 2\nno rope 1\nok rope 1"),
                Hide("2\na 1\nb 5\n3\nc 1\nb 5\nb 1\n", "no c 0\nok b 5\nno b 0"),
                Hide("0\n2\nx 1\ny 2\n", "no x 0\nno y 0"),
                Hide("1\nmap 10\n2\nmap 10\nmap 1\n", "ok map 10\nno map 0"),
            ]),

        Task("architecture", "designing-for-failure", "Break the circuit", Difficulty.Advanced,
            """
            Build a circuit breaker. After **3 failures in a row** it opens and **skips the next 2 calls**. After that it lets one
            call through: success closes it, failure opens it again for 2 more skipped calls.

            Input: a number `n`, then `n` lines `ok` or `fail`: what the service would answer if it were called.

            For each line print `called ok`, `called fail`, or `skipped`. A skipped call never reaches the service.

            ```text
            6
            fail
            fail
            fail
            ok
            ok
            ok
            ```

            ```text
            called fail
            called fail
            called fail
            skipped
            skipped
            called ok
            ```
            """,
            """
            class Breaker:
                def __init__(self):
                    self.failures = 0
                    self.to_skip = 0

                def call(self, answer):
                    # open after 3 failures in a row, skip 2 calls, then try once
                    return f"called {answer}"


            breaker = Breaker()
            for _ in range(int(input())):
                print(breaker.call(input()))
            """,
            """
            class Breaker:
                def __init__(self):
                    self.failures = 0
                    self.to_skip = 0

                def call(self, answer):
                    if self.to_skip > 0:
                        self.to_skip -= 1
                        return "skipped"
                    if answer == "ok":
                        self.failures = 0
                    else:
                        self.failures += 1
                        if self.failures >= 3:
                            self.to_skip = 2
                    return f"called {answer}"


            breaker = Breaker()
            for _ in range(int(input())):
                print(breaker.call(input()))
            """,
            [
                "Handle the skipping first: if `to_skip` is above 0, count it down and return `skipped`.",
                "Only a success resets the failure count, so the trial call after the pause opens it again if it fails.",
            ],
            [
                Show("6\nfail\nfail\nfail\nok\nok\nok\n", "called fail\ncalled fail\ncalled fail\nskipped\nskipped\ncalled ok"),
                Hide("7\nfail\nfail\nfail\nok\nok\nfail\nok\n", "called fail\ncalled fail\ncalled fail\nskipped\nskipped\ncalled fail\nskipped"),
                Hide("5\nfail\nfail\nok\nfail\nfail\n", "called fail\ncalled fail\ncalled ok\ncalled fail\ncalled fail"),
                Hide("12\nfail\nfail\nfail\nfail\nfail\nfail\nfail\nfail\nfail\nok\nok\nok\n", "called fail\ncalled fail\ncalled fail\nskipped\nskipped\ncalled fail\nskipped\nskipped\ncalled fail\nskipped\nskipped\ncalled ok"),
            ]),

        Task("architecture", "caching-and-scaling", "Keep the cache honest", Difficulty.Advanced,
            """
            A leaderboard reads scores through a cache. Writes must not leave old values behind.

            Input: a number `n`, then `n` lines: `set name score` or `get name`.

            `set` stores the score in the database and removes that name from the cache. `get` prints the score and where it came from: `12 db` on a miss
            (then keep it in the cache) or `12 cache` on a hit. A name never set prints `0 db` and is not cached.

            ```text
            5
            set ada 12
            get ada
            get ada
            set ada 20
            get ada
            ```

            ```text
            12 db
            12 cache
            20 db
            ```
            """,
            """
            database = {}
            cache = {}


            def set_score(name, score):
                database[name] = score     # the cache still holds the old value


            def get_score(name):
                if name in cache:
                    return cache[name], "cache"
                score = database.get(name, 0)
                cache[name] = score        # unknown names should not be cached
                return score, "db"


            for _ in range(int(input())):
                parts = input().split()
                if parts[0] == "set":
                    set_score(parts[1], int(parts[2]))
                else:
                    print(*get_score(parts[1]))
            """,
            """
            database = {}
            cache = {}


            def set_score(name, score):
                database[name] = score
                cache.pop(name, None)


            def get_score(name):
                if name in cache:
                    return cache[name], "cache"
                score = database.get(name, 0)
                if name in database:
                    cache[name] = score
                return score, "db"


            for _ in range(int(input())):
                parts = input().split()
                if parts[0] == "set":
                    set_score(parts[1], int(parts[2]))
                else:
                    print(*get_score(parts[1]))
            """,
            [
                "When you write, remove the name from the cache. `cache.pop(name, None)` is safe if it isn't there.",
                "Only cache a name that is in the database.",
            ],
            [
                Show("5\nset ada 12\nget ada\nget ada\nset ada 20\nget ada\n", "12 db\n12 cache\n20 db"),
                Hide("3\nget bo\nget bo\nset bo 1\n", "0 db\n0 db"),
                Hide("4\nget z\nset z 5\nget z\nget z\n", "0 db\n5 db\n5 cache"),
                Hide("6\nset a 1\nset b 2\nget a\nset b 3\nget a\nget b\n", "1 db\n1 cache\n3 db"),
            ]),

        Task("architecture", "decisions-and-change", "Strangle the old code", Difficulty.Advanced,
            """
            Move a price calculation to new code one product kind at a time, keeping the answers the same.
            `new_price` takes over `book`; `old_price` still handles the rest. The router decides which one runs.

            Input: a number `n`, then `n` lines `kind amount`.

            Books cost 10 each, with 1 free for every 5 bought. Everything else is handled by `old_price`.
            Print `price via new` or `price via old` for each line.

            ```text
            3
            book 5
            pen 3
            map 2
            ```

            ```text
            40 via new
            6 via old
            10 via old
            ```
            """,
            """
            def old_price(kind, amount):
                if kind == "book":
                    return 10 * (amount - amount // 5)
                if kind == "pen":
                    return 2 * amount
                return 5 * amount


            def new_price(kind, amount):
                return 10 * amount              # the free books are missing


            MIGRATED = set()                    # add the kinds that moved to new code


            def price(kind, amount):
                if kind in MIGRATED:
                    return new_price(kind, amount), "new"
                return old_price(kind, amount), "old"


            for _ in range(int(input())):
                kind, amount = input().split()
                value, source = price(kind, int(amount))
                print(value, "via", source)
            """,
            """
            def old_price(kind, amount):
                if kind == "book":
                    return 10 * (amount - amount // 5)
                if kind == "pen":
                    return 2 * amount
                return 5 * amount


            def new_price(kind, amount):
                return 10 * (amount - amount // 5)


            MIGRATED = {"book"}


            def price(kind, amount):
                if kind in MIGRATED:
                    return new_price(kind, amount), "new"
                return old_price(kind, amount), "old"


            for _ in range(int(input())):
                kind, amount = input().split()
                value, source = price(kind, int(amount))
                print(value, "via", source)
            """,
            [
                "The new code must give the same answers as the old book branch.",
                "`MIGRATED` should hold only the kinds that have moved: just `book`.",
            ],
            [
                Show("3\nbook 5\npen 3\nmap 2\n", "40 via new\n6 via old\n10 via old"),
                Hide("3\nbook 4\nbook 10\nbook 11\n", "40 via new\n80 via new\n90 via new"),
                Hide("2\npen 100\nink 1\n", "200 via old\n5 via old"),
                Hide("1\nbook 0\n", "0 via new"),
            ]),
    ];
}
