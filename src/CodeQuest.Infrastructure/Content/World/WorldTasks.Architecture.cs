using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.World;

public static partial class WorldTasks
{
    private static IReadOnlyList<Challenge> Architecture() =>
    [
        Quest("leaning-rooms", "Two that lean on each other", CodeLanguage.Python, "architecture", Difficulty.Intermediate,
            """
            Seam the beaver wants to rebuild one room at a time. That doesn't work for two rooms that need each other.

            Each input line is a room, a colon and the rooms it uses, separated by spaces. It may use none. A room can be used without having a line of its own, and a room may use itself, which doesn't count.

            Print every pair of rooms that use each other, as `a <> b` with the two names in alphabetical order. Each pair is printed once, and the pairs are in alphabetical order, first by the first name and then by the second. If there is no such pair, print `nothing leans`.

            ```text
            shop: stock mail
            stock: shop
            mail: clock
            ```

            ```text
            shop <> stock
            ```
            """,
            """
            import sys

            uses = {}
            for line in sys.stdin:
                room, others = line.split(":")
                uses[room] = others.split()

            # Which rooms use each other?
            """,
            """
            import sys

            uses = {}
            for line in sys.stdin:
                room, others = line.split(":")
                uses[room] = others.split()

            pairs = set()
            for room, others in uses.items():
                for other in others:
                    if room < other and room in uses.get(other, []):
                        pairs.add((room, other))

            for a, b in sorted(pairs):
                print(f"{a} <> {b}")
            if not pairs:
                print("nothing leans")
            """,
            [
                "For each room, look at the rooms it uses. What must be true of one of those for the two to be a pair?",
                "Only keep a pair when the first name comes before the second. Then each pair is found once, and a room is never paired with itself. `uses.get(other, [])` helps with rooms that have no line.",
            ],
            [
                new("shop: stock mail\nstock: shop\nmail: clock\n", "shop <> stock"),
                new("hall: hall tower\ntower:\n", "nothing leans"),
                new("d: c\nc: d a\na: c b\nb: a\n", "a <> b\na <> c\nc <> d", Hidden: true),
                new("a: b\nb: c\nc: a\n", "nothing leans", Hidden: true),
                new("m: z m z\nz: m q\n", "m <> z", Hidden: true),
            ]),

        Quest("wrong-way-up", "The wrong way up", CodeLanguage.Python, "architecture", Difficulty.Intermediate,
            """
            Water runs down, and so should the arrows between layers. A layer may use itself and everything below it, but never anything above it. Find the files that break the rule.

            The first input line names the layers from top to bottom. Every other line is a file: its name, its layer and the files it uses, separated by spaces. It may use none. Every file that is used has its own line, sometimes further down.

            For each use that goes up, print `file -> used`. Go through the files in the order of the input, and through their uses in the order they are written. At the end print `N to move`, where N is the number of lines you printed.

            ```text
            web rules data
            page web prices
            prices rules table
            table data prices
            ```

            ```text
            table -> prices
            1 to move
            ```
            """,
            """
            import sys

            first, *lines = sys.stdin.read().splitlines()
            layers = first.split()

            wrong = 0
            for line in lines:
                file, layer, *uses = line.split()
                # Is anything in uses in a layer above this one?

            print(f"{wrong} to move")
            """,
            """
            import sys

            first, *lines = sys.stdin.read().splitlines()
            layers = first.split()

            height = {}
            for line in lines:
                file, layer, *uses = line.split()
                height[file] = layers.index(layer)

            wrong = 0
            for line in lines:
                file, layer, *uses = line.split()
                for used in uses:
                    if height[used] < height[file]:
                        print(f"{file} -> {used}")
                        wrong += 1

            print(f"{wrong} to move")
            """,
            [
                "A file may use one that only appears further down in the input. What do you have to know about every file before you can judge the first one?",
                "Go through the lines twice. The first time, save each file's layer as a number, `layers.index(layer)`. The second time, compare the numbers.",
            ],
            [
                new("web rules data\npage web prices\nprices rules table\ntable data prices\n", "table -> prices\n1 to move"),
                new("web rules data\npage web table menu\nmenu web page\ntable data\n", "0 to move"),
                new("top middle bottom\na bottom c b d\nb middle c\nc top\nd bottom a\n", "a -> c\na -> b\nb -> c\n3 to move", Hidden: true),
                new("only\nx only y\ny only x\n", "0 to move", Hidden: true),
                new("zeta alpha\np alpha q\nq zeta p\n", "p -> q\n1 to move", Hidden: true),
            ]),

        Quest("when-one-falls", "When one falls", CodeLanguage.Python, "architecture", Difficulty.Intermediate,
            """
            A service has gone down. The question isn't whether it can be fixed, but who it takes with it.

            The first input line is the service that went down. Every other line is a service followed by the services it needs, separated by spaces. It may need none. A need that ends in `?` has a plan B. Every service that is needed has its own line.

            - A service goes down when something it needs is down and has no plan B.
            - A service limps when it is still up, but something it needs is down and it is using plan B.

            Print two lines: `down: ` followed by every service that is down, the first one included, and `limping: ` followed by every service that limps. Both lists are in alphabetical order with spaces between, and an empty list is written `nobody`.

            ```text
            bank
            shop cart bank?
            cart bank
            bank
            blog
            home blog shop?
            ```

            ```text
            down: bank cart shop
            limping: home
            ```

            `shop` has a plan B for `bank`, but not for `cart`, so it goes down.
            """,
            """
            import sys

            fallen, *lines = sys.stdin.read().splitlines()
            needs = {}
            for line in lines:
                service, *others = line.split()
                needs[service] = others

            down = {fallen}
            limping = set()
            # Who goes down with it, and who limps?

            print("down:", " ".join(sorted(down)))
            print("limping:", " ".join(sorted(limping)) or "nobody")
            """,
            """
            import sys

            fallen, *lines = sys.stdin.read().splitlines()
            needs = {}
            for line in lines:
                service, *others = line.split()
                needs[service] = others

            down = {fallen}
            changed = True
            while changed:
                changed = False
                for service, others in needs.items():
                    if service not in down and any(other in down for other in others):
                        down.add(service)
                        changed = True

            limping = {
                service
                for service, others in needs.items()
                if service not in down and any(other.removesuffix("?") in down for other in others)
            }

            print("down:", " ".join(sorted(down)))
            print("limping:", " ".join(sorted(limping)) or "nobody")
            """,
            [
                "When one more service goes down, others may follow, also some you have already looked at. When can you be sure that nobody else falls?",
                "Go through all the services again and again until a whole round adds nobody to `down`. Find the ones that limp afterwards. `cart?` isn't the same text as `cart`, so a need with a plan B never matches by itself.",
            ],
            [
                new("bank\nshop cart bank?\ncart bank\nbank\nblog\nhome blog shop?\n", "down: bank cart shop\nlimping: home"),
                new("blog\nblog\nshop bank\nbank\n", "down: blog\nlimping: nobody"),
                new("e\na b\nb c\nc d\nd e\ne\n", "down: a b c d e\nlimping: nobody", Hidden: true),
                new("x\nx y\ny x\nz x? w\nw y? z?\n", "down: x y\nlimping: w z", Hidden: true),
                new("db\napi db? cache?\ncache db\ndb\nweb api\njob cache? db\n", "down: cache db job\nlimping: api", Hidden: true),
            ]),

        Secret("The undated plan", CodeLanguage.Python, "architecture",
            """
            On the wall hangs a plan for rebuilding the whole house. It says which room has to be finished before which, but not where to begin. Nobody has signed it.

            Each input line is a room, a colon and the rooms that must be finished first, separated by spaces. It may need none. A room without a line of its own needs nothing.

            Rebuild in rounds. In each round, work on every room that isn't finished and whose needed rooms were all finished in earlier rounds. Print one line per round, `round N: ` and the rooms in alphabetical order, with spaces between.

            Stop when no more rooms can be started. If some are left, print two more lines:

            - `circle: ` and the rooms that can never start because they wait for themselves, directly or through other rooms
            - `behind: ` and the rest of the rooms that are left. If there are none, write `nobody`.

            Both lists are in alphabetical order, with spaces between.

            ```text
            roof: walls
            walls: floor
            door: lock walls
            lock: key
            key: lock
            ```

            ```text
            round 1: floor
            round 2: walls
            round 3: roof
            circle: key lock
            behind: door
            ```
            """,
            """
            import sys

            needs = {}
            for line in sys.stdin:
                room, first = line.split(":")
                needs[room] = set(first.split())

            # Some rooms are only mentioned after the colon.
            # Rebuild in rounds until nothing more can be started.
            """,
            """
            import sys

            needs = {}
            for line in sys.stdin:
                room, first = line.split(":")
                needs[room] = set(first.split())
            for first in list(needs.values()):
                for room in first:
                    needs.setdefault(room, set())

            finished = set()
            number = 0
            while True:
                ready = sorted(room for room, first in needs.items() if room not in finished and first <= finished)
                if not ready:
                    break
                number += 1
                print(f"round {number}:", *ready)
                finished.update(ready)


            def waits_for_itself(start):
                seen = set()
                waiting = [start]
                while waiting:
                    for room in needs[waiting.pop()]:
                        if room == start:
                            return True
                        if room not in seen:
                            seen.add(room)
                            waiting.append(room)
                return False


            left = sorted(needs.keys() - finished)
            if left:
                circle = [room for room in left if waits_for_itself(room)]
                behind = [room for room in left if room not in circle]
                print("circle:", *circle)
                print("behind:", *(behind or ["nobody"]))
            """,
            [
                "Add the rooms that only appear after a colon before you start. Which rooms can go into the first round?",
                "Find all the rooms for a round before you mark any of them as finished. Otherwise a room can slip into the same round as the one it waits for.",
                "Among the rooms that are left, follow the needs from one room and see whether you come back to it. If you do, it is in a circle. If you don't, it is only behind one.",
            ],
            [
                new("roof: walls\nwalls: floor\ndoor: lock walls\nlock: key\nkey: lock\n", "round 1: floor\nround 2: walls\nround 3: roof\ncircle: key lock\nbehind: door"),
                new("b: a\na:\nc: a b\n", "round 1: a\nround 2: b\nround 3: c"),
                new("a: a\n", "circle: a\nbehind: nobody", Hidden: true),
                new("z: y x\ny: x\nx: z\nq: x p\np:\n", "round 1: p\ncircle: x y z\nbehind: q", Hidden: true),
                new("d: b c\nc: a\nb: a\na: e\nf: d\n", "round 1: e\nround 2: a\nround 3: b c\nround 4: d\nround 5: f", Hidden: true),
                new("a: b\nb: a\nc: d\nd: c a\ne: d\n", "circle: a b c d\nbehind: e", Hidden: true),
            ]),
    ];
}
