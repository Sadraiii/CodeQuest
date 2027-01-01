using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> Architecture1 =>
    [
        Task("architecture", "what-is-architecture", "Choose by what matters", Difficulty.Beginner,
            """
            Your guild must pick a design. Each design has a score from 0 to 10 for **speed** and for **ease of change**,
            and the guild gives each quality a weight.

            Input: a line with the two weights (speed, change), then a number `n`, then `n` lines `name speed change`.

            Print the name of the design with the highest total `speed * weight_speed + change * weight_change`.
            If two tie, print the one listed first.

            ```text
            3 1
            2
            cache 9 3
            modules 5 9
            ```

            ```text
            cache
            ```
            """,
            """
            weight_speed, weight_change = map(int, input().split())
            n = int(input())

            best_name = ""
            best_score = -1
            for _ in range(n):
                name, speed, change = input().split()
                score = int(speed) + int(change)  # the weights are ignored
                if score > best_score:
                    best_name, best_score = name, score

            print(best_name)
            """,
            """
            weight_speed, weight_change = map(int, input().split())
            n = int(input())

            best_name = ""
            best_score = -1
            for _ in range(n):
                name, speed, change = input().split()
                score = int(speed) * weight_speed + int(change) * weight_change
                if score > best_score:
                    best_name, best_score = name, score

            print(best_name)
            """,
            [
                "Multiply each quality by its weight before adding.",
                "Only replace the best design when the new score is strictly higher.",
            ],
            [
                Show("3 1\n2\ncache 9 3\nmodules 5 9\n", "cache"),
                Hide("1 3\n2\ncache 9 3\nmodules 5 9\n", "modules"),
                Hide("1 1\n3\na 2 2\nb 3 1\nc 4 4\n", "c"),
                Hide("1 1\n2\na 3 4\nb 4 3\n", "a"),
                Hide("2 5\n3\nfast 10 1\neven 6 6\nflex 1 10\n", "flex"),
            ]) with
            {
                Pieces = new(
                    """
                    weight_speed, weight_change = map(int, input().split())
                    n = int(input())

                    best_name = ""
                    best_score = -1
                    for _ in range(n):
                        name, speed, change = input().split()
                        score = int(speed) * «weight_speed» + int(change) * «weight_change»
                        if score «>» best_score:
                            best_name, best_score = «name, score»

                    print(best_name)
                    """,
                    "<", "score, name"),
            },

        Task("architecture", "coupling-and-cohesion", "Ask, don't dig", Difficulty.Beginner,
            """
            The shop report reaches into how `Bag` stores items. Give `Bag` two methods, `count()` and `total()`,
            so the report never touches the items itself.

            Input: a number `n`, then `n` lines `name price`.

            Print the number of items and their total price, like this: `2 items, 15 gold`.

            ```text
            2
            rope 5
            lamp 10
            ```

            ```text
            2 items, 15 gold
            ```
            """,
            """
            class Bag:
                def __init__(self):
                    self._items = {}

                def add(self, name, price):
                    self._items[name] = price

                # add count() and total() here


            bag = Bag()
            for _ in range(int(input())):
                name, price = input().split()
                bag.add(name, int(price))

            print(f"{bag.count()} items, {bag.total()} gold")
            """,
            """
            class Bag:
                def __init__(self):
                    self._items = []

                def add(self, name, price):
                    self._items.append((name, price))

                def count(self):
                    return len(self._items)

                def total(self):
                    return sum(price for _, price in self._items)


            bag = Bag()
            for _ in range(int(input())):
                name, price = input().split()
                bag.add(name, int(price))

            print(f"{bag.count()} items, {bag.total()} gold")
            """,
            [
                "Write both methods inside the class, using `self._items`.",
                "Two items can have the same name. Storing them in a dictionary by name would lose one.",
            ],
            [
                Show("2\nrope 5\nlamp 10\n", "2 items, 15 gold"),
                Hide("3\napple 2\napple 2\nmap 7\n", "3 items, 11 gold"),
                Hide("0\n", "0 items, 0 gold"),
                Hide("1\ncrown 900\n", "1 items, 900 gold"),
            ]) with
            {
                Pieces = new(
                    """
                    class Bag:
                        def __init__(self):
                            self._items = []

                        def add(self, name, price):
                            self._items.append((name, price))

                        def count(self):
                            return «len(self._items)»

                        def total(self):
                            return «sum(price for _, price in self._items)»


                    bag = Bag()
                    for _ in range(int(input())):
                        name, price = input().split()
                        bag.«add»(name, int(price))

                    print(f"{bag.count()} items, {bag.«total»()} gold")
                    """,
                    "sum(self._items)", "append"),
            },

        Task("architecture", "information-hiding", "Guard the gold", Difficulty.Beginner,
            """
            A `Wallet` keeps its history to itself. Finish it so it offers `earn(amount)`, `spend(amount)` and `balance()`.
            `spend` must refuse, and return `False`, when there is not enough gold; otherwise it returns `True`.

            Input: a number `n`, then `n` lines `earn X` or `spend X`.

            Print `refused` for every refused spend, and at the end the balance.

            ```text
            3
            earn 10
            spend 4
            spend 9
            ```

            ```text
            refused
            6
            ```
            """,
            """
            class Wallet:
                def __init__(self):
                    self._history = []

                def earn(self, amount):
                    self._history.append(amount)

                def balance(self):
                    return sum(self._history)

                def spend(self, amount):
                    self._history.append(-amount)  # nothing stops the balance going below zero
                    return True


            wallet = Wallet()
            for _ in range(int(input())):
                action, amount = input().split()
                if action == "earn":
                    wallet.earn(int(amount))
                elif not wallet.spend(int(amount)):
                    print("refused")

            print(wallet.balance())
            """,
            """
            class Wallet:
                def __init__(self):
                    self._history = []

                def earn(self, amount):
                    self._history.append(amount)

                def balance(self):
                    return sum(self._history)

                def spend(self, amount):
                    if amount > self.balance():
                        return False
                    self._history.append(-amount)
                    return True


            wallet = Wallet()
            for _ in range(int(input())):
                action, amount = input().split()
                if action == "earn":
                    wallet.earn(int(amount))
                elif not wallet.spend(int(amount)):
                    print("refused")

            print(wallet.balance())
            """,
            [
                "Compare the amount with `self.balance()` before changing anything.",
                "Spending exactly all your gold is allowed.",
            ],
            [
                Show("3\nearn 10\nspend 4\nspend 9\n", "refused\n6"),
                Hide("2\nearn 5\nspend 5\n", "0"),
                Hide("3\nspend 1\nearn 2\nspend 3\n", "refused\nrefused\n2"),
                Hide("4\nearn 100\nspend 50\nspend 51\nspend 50\n", "refused\n0"),
            ]) with
            {
                Pieces = new(
                    """
                    class Wallet:
                        def __init__(self):
                            self._history = []

                        def earn(self, amount):
                            self._history.append(amount)

                        def balance(self):
                            return sum(self._history)

                        def spend(self, amount):
                            if amount «>» self.balance():
                                return «False»
                            self._history.append(«-amount»)
                            return True


                    wallet = Wallet()
                    for _ in range(int(input())):
                        action, amount = input().split()
                        if action == "earn":
                            wallet.earn(int(amount))
                        elif not wallet.spend(int(amount)):
                            print("refused")

                    print(wallet.balance())
                    """,
                    ">=", "amount"),
            },

        Task("architecture", "layers", "Three thin layers", Difficulty.Intermediate,
            """
            The program should have a **data** layer (`load`), a **domain** layer (`level_for`) and a **presentation** layer
            (the printing). The rules: a hero gets 10 XP per lesson, and the level is `XP // 100 + 1`.

            Input: a number `n`, then `n` lines `name lessons`.

            Print `name: level L (X XP)` for each hero, highest XP first. Equal XP is sorted by name.

            ```text
            2
            Ada 12
            Bo 3
            ```

            ```text
            Ada: level 2 (120 XP)
            Bo: level 1 (30 XP)
            ```
            """,
            """
            def load():                      # data
                rows = []
                for _ in range(int(input())):
                    name, lessons = input().split()
                    rows.append((name, int(lessons)))
                return rows


            def xp_for(lessons):             # domain
                return lessons * 10


            def level_for(xp):               # domain
                return xp // 100              # levels start at 1


            def ranking(rows):               # domain
                return rows                   # not ordered yet


            for name, lessons in ranking(load()):   # presentation
                xp = xp_for(lessons)
                print(f"{name}: level {level_for(xp)} ({xp} XP)")
            """,
            """
            def load():                      # data
                rows = []
                for _ in range(int(input())):
                    name, lessons = input().split()
                    rows.append((name, int(lessons)))
                return rows


            def xp_for(lessons):             # domain
                return lessons * 10


            def level_for(xp):               # domain
                return xp // 100 + 1


            def ranking(rows):               # domain
                return sorted(rows, key=lambda row: (-xp_for(row[1]), row[0]))


            for name, lessons in ranking(load()):   # presentation
                xp = xp_for(lessons)
                print(f"{name}: level {level_for(xp)} ({xp} XP)")
            """,
            [
                "The ordering is a rule too, so it belongs in `ranking`, not in the printing loop.",
                "`sorted` takes a `key`. A tuple of minus the XP and the name sorts both ways at once.",
            ],
            [
                Show("2\nAda 12\nBo 3\n", "Ada: level 2 (120 XP)\nBo: level 1 (30 XP)"),
                Hide("3\nCy 5\nAl 5\nBo 20\n", "Bo: level 3 (200 XP)\nAl: level 1 (50 XP)\nCy: level 1 (50 XP)"),
                Hide("1\nZed 0\n", "Zed: level 1 (0 XP)"),
                Hide("4\nd 100\nc 9\nb 10\na 9\n", "d: level 11 (1000 XP)\nb: level 2 (100 XP)\na: level 1 (90 XP)\nc: level 1 (90 XP)"),
            ]),

        Task("architecture", "dependency-inversion", "Hand in the sender", Difficulty.Intermediate,
            """
            `Reminder` must not create its own sender. Give it a sender from outside, so the same rules can print or
            collect messages.

            Input: a line with the mode (`print` or `count`), a number `n`, then `n` lines `name days` (days since the last visit).

            A reminder goes to everyone who has been away for at least 2 days, with the text `name, your streak is waiting`.
            With mode `print`, print each message. With mode `count`, send them to a `Counter` sender and print only how many were sent.

            ```text
            print
            3
            Ada 3
            Bo 1
            Cy 2
            ```

            ```text
            Ada, your streak is waiting
            Cy, your streak is waiting
            ```
            """,
            """
            class Printer:
                def send(self, text):
                    print(text)


            class Counter:
                def __init__(self):
                    self.sent = 0

                def send(self, text):
                    self.sent += 1


            class Reminder:
                def __init__(self, sender):
                    self.sender = sender

                def run(self, people):
                    pass  # send a reminder to everyone away for 2 days or more


            mode = input()
            people = [input().split() for _ in range(int(input()))]

            if mode == "print":
                Reminder(Printer()).run(people)
            else:
                counter = Counter()
                Reminder(counter).run(people)
                print(counter.sent)
            """,
            """
            class Printer:
                def send(self, text):
                    print(text)


            class Counter:
                def __init__(self):
                    self.sent = 0

                def send(self, text):
                    self.sent += 1


            class Reminder:
                def __init__(self, sender):
                    self.sender = sender

                def run(self, people):
                    for name, days in people:
                        if int(days) >= 2:
                            self.sender.send(f"{name}, your streak is waiting")


            mode = input()
            people = [input().split() for _ in range(int(input()))]

            if mode == "print":
                Reminder(Printer()).run(people)
            else:
                counter = Counter()
                Reminder(counter).run(people)
                print(counter.sent)
            """,
            [
                "Inside `run`, only call `self.sender.send(...)`. Don't `print` there.",
                "`days` arrives as text, so turn it into a number before comparing.",
            ],
            [
                Show("print\n3\nAda 3\nBo 1\nCy 2\n", "Ada, your streak is waiting\nCy, your streak is waiting"),
                Hide("count\n3\nAda 3\nBo 1\nCy 2\n", "2"),
                Hide("count\n4\na 0\nb 10\nc 2\nd 9\n", "3"),
                Hide("print\n2\nx 10\ny 0\n", "x, your streak is waiting"),
            ]),

        Task("architecture", "ports-and-adapters", "One port, two adapters", Difficulty.Intermediate,
            """
            The rules save scores through a port with `save(name, score)` and `all()`. `DictScores` keeps only each player's best.
            Finish it, and finish `top`, which works with any adapter.

            Input: a number `n`, then `n` lines `name score`.

            Print the three best players as `name score`, highest score first, equal scores by name. Negative scores are ignored.

            ```text
            4
            Ada 10
            Bo 7
            Ada 4
            Cy 9
            ```

            ```text
            Ada 10
            Cy 9
            Bo 7
            ```
            """,
            """
            class DictScores:                 # adapter
                def __init__(self):
                    self._best = {}

                def save(self, name, score):
                    self._best[name] = score   # keeps the latest, not the best

                def all(self):
                    return self._best.items()


            def record(scores, name, score):   # rule
                if score >= 0:
                    scores.save(name, score)


            def top(scores, count):            # rule
                return list(scores.all())[:count]


            scores = DictScores()
            for _ in range(int(input())):
                name, score = input().split()
                record(scores, name, int(score))

            for name, score in top(scores, 3):
                print(name, score)
            """,
            """
            class DictScores:                 # adapter
                def __init__(self):
                    self._best = {}

                def save(self, name, score):
                    self._best[name] = max(score, self._best.get(name, score))

                def all(self):
                    return self._best.items()


            def record(scores, name, score):   # rule
                if score >= 0:
                    scores.save(name, score)


            def top(scores, count):            # rule
                return sorted(scores.all(), key=lambda pair: (-pair[1], pair[0]))[:count]


            scores = DictScores()
            for _ in range(int(input())):
                name, score = input().split()
                record(scores, name, int(score))

            for name, score in top(scores, 3):
                print(name, score)
            """,
            [
                "`self._best.get(name, score)` gives the old best, or this score for a new player.",
                "`top` should only use `scores.all()`, never `scores._best`.",
            ],
            [
                Show("4\nAda 10\nBo 7\nAda 4\nCy 9\n", "Ada 10\nCy 9\nBo 7"),
                Hide("5\nd 1\nc 5\nb 5\na 2\nc 3\n", "b 5\nc 5\na 2"),
                Hide("2\nx -4\ny 0\n", "y 0"),
                Hide("3\nm 1\nm 8\nm 2\n", "m 8"),
            ]),
    ];
}
