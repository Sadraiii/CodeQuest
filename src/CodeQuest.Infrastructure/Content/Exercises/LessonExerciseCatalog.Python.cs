using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> Python =>
    [
        Task("python", "hello-python", "Your first lines", Difficulty.Beginner,
            """
            Print these two lines, exactly as shown:

            ```text
            Hello, world!
            I am ready to code.
            ```
            """,
            """
            print("Hello")
            """,
            """
            print("Hello, world!")
            print("I am ready to code.")
            """,
            [
                "Each `print()` call prints one line.",
                "Copy the text exactly: capital letters, commas and the full stop all count.",
            ],
            [Show("", "Hello, world!\nI am ready to code.")]) with
            {
                Pieces = new(
                    """
                    «print("Hello, world!")»
                    «print("I am ready to code.")»
                    """,
                    "Print(\"Hello, world!\")", "print(\"Hello world\")"),
            },

        Task("python", "variables-and-types", "Next year's age", Difficulty.Beginner,
            """
            Read a hero's **name** (first line) and **age** (second line). Print:

            ```text
            Ada is 36 years old.
            Next year: 37
            ```
            """,
            """
            name = input()
            age = input()
            print(name, "is", age, "years old.")
            print("Next year:", age)
            """,
            """
            name = input()
            age = int(input())
            print(name, "is", age, "years old.")
            print("Next year:", age + 1)
            """,
            [
                "`input()` always gives you a string, even when the user types digits.",
                "Turn the age into a number with `int(...)` before you add 1 to it.",
            ],
            [Show("Ada\n36\n", "Ada is 36 years old.\nNext year: 37"), Hide("Linus\n9\n", "Linus is 9 years old.\nNext year: 10")]) with
            {
                Pieces = new(
                    """
                    name = «input()»
                    age = «int(input())»
                    print(name, "is", age, "years old.")
                    print("Next year:", «age + 1»)
                    """,
                    "age", "\"age + 1\""),
            },

        Task("python", "strings-and-f-strings", "Tidy name tag", Difficulty.Beginner,
            """
            Guests type their names carelessly. Read one line, remove spaces at both ends, put it in
            title case, and print a name tag plus its length:

            ```text
              ada lovelace
            ```

            ```text
            Welcome, Ada Lovelace!
            Your tag has 12 characters.
            ```

            Use an f-string. The length counts the tidied name, spaces included.
            """,
            """
            name = input()
            print("Welcome, " + name + "!")
            """,
            """
            name = input().strip().title()
            print(f"Welcome, {name}!")
            print(f"Your tag has {len(name)} characters.")
            """,
            [
                "`.strip()` removes spaces from both ends; `.title()` capitalises each word.",
                "You can chain them: `input().strip().title()`.",
                "`len(text)` counts the characters in a string.",
            ],
            [Show("  ada lovelace\n", "Welcome, Ada Lovelace!\nYour tag has 12 characters."), Hide("GRACE\n", "Welcome, Grace!\nYour tag has 5 characters.")]) with
            {
                Pieces = new(
                    """
                    name = input()«.strip()»«.title()»
                    print(«f"Welcome, {name}!"»)
                    print(f"Your tag has {«len(name)»} characters.")
                    """,
                    ".upper()", "\"Welcome, {name}!\""),
            },

        Task("python", "making-decisions", "Health check", Difficulty.Beginner,
            """
            Read a hero's HP (a whole number) and print their condition:

            | HP | Print |
            |---|---|
            | 0 or less | `Defeated` |
            | 70 or more | `Healthy` |
            | 30 to 69 | `Hurt` |
            | 1 to 29 | `Critical` |
            """,
            """
            hp = int(input())
            if hp >= 70:
                print("Healthy")
            else:
                print("Hurt")
            """,
            """
            hp = int(input())
            if hp <= 0:
                print("Defeated")
            elif hp >= 70:
                print("Healthy")
            elif hp >= 30:
                print("Hurt")
            else:
                print("Critical")
            """,
            [
                "Use `if`, then `elif` for each extra case, then `else`.",
                "Python checks the conditions from top to bottom and runs the first one that's true, so order matters.",
            ],
            [Show("85\n", "Healthy"), Show("12\n", "Critical"), Hide("30\n", "Hurt"), Hide("69\n", "Hurt"), Hide("0\n", "Defeated"), Hide("-5\n", "Defeated")]) with
            {
                Pieces = new(
                    """
                    hp = int(input())
                    if «hp <= 0»:
                        print("Defeated")
                    elif «hp >= 70»:
                        print("Healthy")
                    elif «hp >= 30»:
                        print("Hurt")
                    else:
                        print("Critical")
                    """,
                    "hp > 30", "hp < 0"),
            },

        Task("python", "loops", "Countdown", Difficulty.Beginner,
            """
            Read a whole number `n`. Count down from `n` to 1, one number per line, then print
            `Liftoff!`. If `n` is 0, just print `Liftoff!`.

            ```text
            3
            2
            1
            Liftoff!
            ```
            """,
            """
            n = int(input())
            for i in range(n):
                print(i)
            print("Liftoff!")
            """,
            """
            n = int(input())
            for i in range(n, 0, -1):
                print(i)
            print("Liftoff!")
            """,
            [
                "`range(start, stop, step)` can count backwards when `step` is negative.",
                "The `stop` value is never included, so to reach 1 you stop at 0.",
            ],
            [Show("3\n", "3\n2\n1\nLiftoff!"), Hide("0\n", "Liftoff!"), Hide("5\n", "5\n4\n3\n2\n1\nLiftoff!")]) with
            {
                Pieces = new(
                    """
                    n = int(input())
                    for i in range(«n», «0», «-1»):
                        «print(i)»
                    «print("Liftoff!")»
                    """,
                    "1", "print(n)"),
            },

        Task("python", "functions", "Damage formula", Difficulty.Beginner,
            """
            Write a function `damage(attack, defense)` that returns `attack - defense`, but never
            less than **1**: every hit does at least a scratch.

            The program reads two numbers on one line and prints the result of your function.

            ```text
            12 5   ->   7
            3 10   ->   1
            ```
            """,
            """
            def damage(attack, defense):
                return attack - defense


            attack, defense = input().split()
            print(damage(int(attack), int(defense)))
            """,
            """
            def damage(attack, defense):
                return max(1, attack - defense)


            attack, defense = input().split()
            print(damage(int(attack), int(defense)))
            """,
            [
                "`return` sends a value back to whoever called the function.",
                "`max(a, b)` gives you the bigger of two values.",
            ],
            [Show("12 5\n", "7"), Show("3 10\n", "1"), Hide("6 5\n", "1"), Hide("40 0\n", "40")]) with
            {
                Pieces = new(
                    """
                    def damage(attack, defense):
                        «return» «max»(1, «attack - defense»)


                    attack, defense = input().split()
                    print(damage(int(attack), int(defense)))
                    """,
                    "print", "min"),
            },

        Task("python", "lists-and-tuples", "Scoreboard", Difficulty.Beginner,
            """
            Read scores separated by spaces. Print the best and worst score, then the top three
            from highest to lowest (or fewer, if there are fewer scores):

            ```text
            7 2 9 5 4
            ```

            ```text
            Best: 9
            Worst: 2
            Top 3: 9, 7, 5
            ```
            """,
            """
            scores = input().split()
            print("Best:", max(scores))
            print("Worst:", min(scores))
            """,
            """
            scores = [int(s) for s in input().split()]
            top = sorted(scores, reverse=True)[:3]
            print("Best:", max(scores))
            print("Worst:", min(scores))
            print("Top 3:", ", ".join(str(s) for s in top))
            """,
            [
                "Turn each piece of `input().split()` into a number, or `\"10\"` will sort before `\"9\"`.",
                "`sorted(scores, reverse=True)` gives a new list, highest first; a slice `[:3]` keeps the first three.",
                "`\", \".join(...)` needs strings, so convert the numbers with `str()`.",
            ],
            [Show("7 2 9 5 4\n", "Best: 9\nWorst: 2\nTop 3: 9, 7, 5"), Hide("10 9\n", "Best: 10\nWorst: 9\nTop 3: 10, 9")]) with
            {
                Pieces = new(
                    """
                    scores = [«int(s)» for s in input().split()]
                    top = sorted(scores, «reverse=True»)«[:3]»
                    print("Best:", «max»(scores))
                    print("Worst:", «min»(scores))
                    print("Top 3:", ", ".join(str(s) for s in top))
                    """,
                    "s", "[3]"),
            },

        Task("python", "dictionaries-and-sets", "Guild roll call", Difficulty.Intermediate,
            """
            The first line lists heroes who signed up (names can repeat). The second line names one
            hero to look for. Print how many **different** heroes signed up, all of them in
            alphabetical order, and whether the one you're looking for is there:

            ```text
            ada linus ada grace
            grace
            ```

            ```text
            Unique: 3
            ada grace linus
            grace is here
            ```

            If they aren't, print `grace is missing`.
            """,
            """
            names = input().split()
            wanted = input()
            print("Unique:", len(names))
            """,
            """
            names = set(input().split())
            wanted = input().strip()
            print("Unique:", len(names))
            print(" ".join(sorted(names)))
            print(wanted, "is here" if wanted in names else "is missing")
            """,
            [
                "A `set` keeps only one copy of each value.",
                "`sorted(...)` works on a set and gives you a list in order.",
                "`x in my_set` is a fast way to ask whether something is there.",
            ],
            [Show("ada linus ada grace\ngrace\n", "Unique: 3\nada grace linus\ngrace is here"), Hide("bob bob\nada\n", "Unique: 1\nbob\nada is missing")]),

        Task("python", "comprehensions", "Even squares", Difficulty.Intermediate,
            """
            Read whole numbers separated by spaces. Using a **list comprehension**, build a list of
            the squares of the even numbers, in the original order, and print the list:

            ```text
            1 2 3 4   ->   [4, 16]
            ```
            """,
            """
            numbers = [int(n) for n in input().split()]
            print(numbers)
            """,
            """
            numbers = [int(n) for n in input().split()]
            print([n * n for n in numbers if n % 2 == 0])
            """,
            [
                "The shape is `[expression for item in items if condition]`.",
                "A number is even when `n % 2 == 0`.",
            ],
            [Show("1 2 3 4\n", "[4, 16]"), Hide("5 7\n", "[]"), Hide("10 -2 3\n", "[100, 4]")]),

        Task("python", "errors-and-exceptions", "Safe division", Difficulty.Intermediate,
            """
            Read two lines and print the first divided by the second, using whole-number division
            (`//`). Don't crash on bad input:

            - If either line isn't a whole number, print `Please enter whole numbers.`
            - If the second number is 0, print `Cannot divide by zero.`
            """,
            """
            a = int(input())
            b = int(input())
            print(a // b)
            """,
            """
            try:
                a = int(input())
                b = int(input())
                print(a // b)
            except ValueError:
                print("Please enter whole numbers.")
            except ZeroDivisionError:
                print("Cannot divide by zero.")
            """,
            [
                "Put the risky lines inside `try:` and handle each problem in its own `except` block.",
                "`int(\"abc\")` raises `ValueError`; dividing by 0 raises `ZeroDivisionError`.",
            ],
            [Show("17\n5\n", "3"), Show("ten\n2\n", "Please enter whole numbers."), Hide("4\n0\n", "Cannot divide by zero."), Hide("9\nx\n", "Please enter whole numbers.")]),

        Task("python", "classes", "The Hero class", Difficulty.Intermediate,
            """
            Finish the `Hero` class. A hero starts with 100 HP. `take_damage(amount)` lowers their HP
            but never below 0, and `is_alive()` says whether they still have any HP.

            The program reads a name and then a line of hits, and prints either
            `Ada has 40 HP left.` or `Ada has fallen.`
            """,
            """
            class Hero:
                def __init__(self, name):
                    self.name = name

                def take_damage(self, amount):
                    pass

                def is_alive(self):
                    return True


            hero = Hero(input())
            for hit in input().split():
                hero.take_damage(int(hit))
            if hero.is_alive():
                print(f"{hero.name} has {hero.hp} HP left.")
            else:
                print(f"{hero.name} has fallen.")
            """,
            """
            class Hero:
                def __init__(self, name):
                    self.name = name
                    self.hp = 100

                def take_damage(self, amount):
                    self.hp = max(0, self.hp - amount)

                def is_alive(self):
                    return self.hp > 0


            hero = Hero(input())
            for hit in input().split():
                hero.take_damage(int(hit))
            if hero.is_alive():
                print(f"{hero.name} has {hero.hp} HP left.")
            else:
                print(f"{hero.name} has fallen.")
            """,
            [
                "Set `self.hp = 100` in `__init__`, so every new hero has it.",
                "In `take_damage`, change `self.hp`; `max(0, ...)` keeps it from going negative.",
            ],
            [Show("Ada\n30 30\n", "Ada has 40 HP left."), Show("Linus\n60 70\n", "Linus has fallen."), Hide("Grace\n100\n", "Grace has fallen.")]),

        Task("python", "testing-with-pytest", "Make the tests pass", Difficulty.Advanced,
            """
            Your team wrote these pytest tests for `is_valid_username(name)` before writing the code:

            ```python
            def test_accepts_letters_digits_and_underscores():
                assert is_valid_username("ada_99")

            def test_must_start_with_a_letter():
                assert not is_valid_username("9lives")

            def test_length_is_3_to_12():
                assert not is_valid_username("al")
                assert not is_valid_username("a" * 13)

            def test_no_spaces_or_symbols():
                assert not is_valid_username("ada lovelace")
                assert not is_valid_username("ada!")
            ```

            Write the function so they would pass. The program reads one name per line and prints
            `True` or `False` for each.
            """,
            """
            import sys


            def is_valid_username(name):
                return len(name) >= 3


            for line in sys.stdin:
                print(is_valid_username(line.rstrip("\n")))
            """,
            """
            import sys


            def is_valid_username(name):
                if not 3 <= len(name) <= 12:
                    return False
                if not name[0].isalpha():
                    return False
                return all(c.isalnum() or c == "_" for c in name)


            for line in sys.stdin:
                print(is_valid_username(line.rstrip("\n")))
            """,
            [
                "Read the tests as a list of rules, and check each rule in turn.",
                "`3 <= len(name) <= 12` checks both ends of the range at once.",
                "`c.isalnum()` is true for letters and digits; underscores need their own check.",
            ],
            [
                Show("ada_99\n9lives\nal\n", "True\nFalse\nFalse"),
                Hide("aaaaaaaaaaaaa\nada lovelace\nada!\nGrace\n", "False\nFalse\nFalse\nTrue"),
            ]),

        Task("python", "iterators-and-generators", "Loot in batches", Difficulty.Intermediate,
            """
            Loot is carried out of the cave a few items at a time. Finish the generator `batches(items, size)` so
            it yields lists of at most `size` items, including a smaller last one.

            The program reads the size, then a line of item names. For `3` and `a b c d` it prints:

            ```text
            Batch 1: a b c
            Batch 2: d
            ```

            `batches` must work with any iterable, so don't use `len()` or slicing on `items`.
            """,
            """
            def batches(items, size):
                batch = []
                for item in items:
                    batch.append(item)
                    if len(batch) == size:
                        yield batch
                        batch = []

            size = int(input())
            words = input().split()
            for number, batch in enumerate(batches(iter(words), size), start=1):
                print(f"Batch {number}: {' '.join(batch)}")
            """,
            """
            def batches(items, size):
                batch = []
                for item in items:
                    batch.append(item)
                    if len(batch) == size:
                        yield batch
                        batch = []
                if batch:
                    yield batch

            size = int(input())
            words = input().split()
            for number, batch in enumerate(batches(iter(words), size), start=1):
                print(f"Batch {number}: {' '.join(batch)}")
            """,
            [
                "What is still in `batch` when the loop over `items` ends?",
                "Code after the `for` loop runs once the input is used up. You can `yield` there too.",
                "Only yield the leftover if it isn't empty.",
            ],
            [Show("3\na b c d e f g\n", "Batch 1: a b c\nBatch 2: d e f\nBatch 3: g"), Hide("2\nx y\n", "Batch 1: x y"), Hide("5\nsolo\n", "Batch 1: solo")]),

        Task("python", "decorators", "Retry the lock", Difficulty.Advanced,
            """
            A rusty chest lock sometimes jams. Write the decorator `retry(times)`: call the function up to
            `times` times. After each `ConnectionError`, print `attempt N failed`. If the last attempt fails,
            let the error through.

            The program reads the number of attempts, then how many times the lock jams. For `3` and `2`:

            ```text
            running open_chest
            attempt 1 failed
            attempt 2 failed
            loot: gold
            ```

            The first line comes from the function's name, so keep it with `functools.wraps`.
            """,
            """
            def retry(times):
                def decorate(func):
                    def wrapper(*args, **kwargs):
                        return func(*args, **kwargs)
                    return wrapper
                return decorate

            attempts = int(input())
            jams = int(input())
            calls = 0

            @retry(attempts)
            def open_chest():
                global calls
                calls += 1
                if calls <= jams:
                    raise ConnectionError("lock jammed")
                return "gold"

            print(f"running {open_chest.__name__}")
            try:
                print(f"loot: {open_chest()}")
            except ConnectionError as error:
                print(f"gave up: {error}")
            """,
            """
            from functools import wraps

            def retry(times):
                def decorate(func):
                    @wraps(func)
                    def wrapper(*args, **kwargs):
                        for attempt in range(1, times + 1):
                            try:
                                return func(*args, **kwargs)
                            except ConnectionError:
                                print(f"attempt {attempt} failed")
                                if attempt == times:
                                    raise
                    return wrapper
                return decorate

            attempts = int(input())
            jams = int(input())
            calls = 0

            @retry(attempts)
            def open_chest():
                global calls
                calls += 1
                if calls <= jams:
                    raise ConnectionError("lock jammed")
                return "gold"

            print(f"running {open_chest.__name__}")
            try:
                print(f"loot: {open_chest()}")
            except ConnectionError as error:
                print(f"gave up: {error}")
            """,
            [
                "Loop over `range(1, times + 1)` inside `wrapper`, with `try`/`except ConnectionError` in the loop.",
                "`return` from inside the `try` when the call succeeds.",
                "On the last attempt, a bare `raise` sends the same error on.",
            ],
            [Show("3\n2\n", "running open_chest\nattempt 1 failed\nattempt 2 failed\nloot: gold"), Hide("2\n5\n", "running open_chest\nattempt 1 failed\nattempt 2 failed\ngave up: lock jammed"), Hide("1\n0\n", "running open_chest\nloot: gold")]),

        Task("python", "context-managers-and-files", "All or nothing", Difficulty.Intermediate,
            """
            A shop takes several purchases as one order. If the gold runs out partway, the whole order must be
            undone. Finish the `transaction` context manager so it restores `purse` when a `ValueError` is raised, and
            then lets the error continue.

            The first line is the starting gold. Every other line is an order: a list of prices. After each
            order, print `ok` or `rolled back` and the gold left. For `100`, `30 20` and `40 40`:

            ```text
            ok 50
            rolled back 50
            ```
            """,
            """
            import sys
            from contextlib import contextmanager

            @contextmanager
            def transaction(purse):
                yield purse

            def buy(purse, price):
                purse["gold"] -= price
                if purse["gold"] < 0:
                    raise ValueError("not enough gold")

            purse = {"gold": int(input())}
            for line in sys.stdin:
                try:
                    with transaction(purse):
                        for price in line.split():
                            buy(purse, int(price))
                    print("ok", purse["gold"])
                except ValueError:
                    print("rolled back", purse["gold"])
            """,
            """
            import sys
            from contextlib import contextmanager

            @contextmanager
            def transaction(purse):
                before = purse.copy()
                try:
                    yield purse
                except ValueError:
                    purse.update(before)
                    raise

            def buy(purse, price):
                purse["gold"] -= price
                if purse["gold"] < 0:
                    raise ValueError("not enough gold")

            purse = {"gold": int(input())}
            for line in sys.stdin:
                try:
                    with transaction(purse):
                        for price in line.split():
                            buy(purse, int(price))
                    print("ok", purse["gold"])
                except ValueError:
                    print("rolled back", purse["gold"])
            """,
            [
                "Save a copy of `purse` before the `yield`.",
                "An error in the `with` block is raised at the `yield`, so put `try`/`except ValueError` around it.",
                "Restore the copy, then `raise` again so the program can print `rolled back`.",
            ],
            [Show("100\n30 20\n40 40\n50\n", "ok 50\nrolled back 50\nok 0"), Hide("10\n11\n4 4\n3\n", "rolled back 10\nok 2\nrolled back 2")]),

        Task("python", "type-hints", "Zero is a score", Difficulty.Intermediate,
            """
            Each line holds a name and a score. `parse_score` promises `int | None`: the number for a whole
            number of 0 or more, otherwise `None`. Fix the program so a score of 0 counts.

            Print one line per player, then the best one (the first, if tied). For `ada 40`, `bob x` and `cy 0`:

            ```text
            ada: 40
            bob: invalid
            cy: 0
            best: ada 40
            ```

            With no valid score, the last line is `best: none`.
            """,
            """
            import sys

            def parse_score(text: str) -> int | None:
                return int(text) if text.isdecimal() else None

            best: tuple[str, int] | None = None
            for line in sys.stdin:
                name, text = line.split()
                score = parse_score(text)
                if score:
                    print(f"{name}: {score}")
                    if best is None or score > best[1]:
                        best = (name, score)
                else:
                    print(f"{name}: invalid")

            print(f"best: {best[0]} {best[1]}" if best else "best: none")
            """,
            """
            import sys

            def parse_score(text: str) -> int | None:
                return int(text) if text.isdecimal() else None

            best: tuple[str, int] | None = None
            for line in sys.stdin:
                name, text = line.split()
                score = parse_score(text)
                if score is None:
                    print(f"{name}: invalid")
                    continue
                print(f"{name}: {score}")
                if best is None or score > best[1]:
                    best = (name, score)

            print(f"best: {best[0]} {best[1]}" if best else "best: none")
            """,
            [
                "`parse_score` is already right. Look at how its result is tested.",
                "`0` is falsy. Which comparison is only true for a missing value?",
                "Use `if score is None:` for the invalid case.",
            ],
            [Show("ada 40\nbob x\ncy 0\n", "ada: 40\nbob: invalid\ncy: 0\nbest: ada 40"), Hide("zed 0\n", "zed: 0\nbest: zed 0"), Hide("al -3\n", "al: invalid\nbest: none")]),

        Task("python", "protocols-and-dunder-methods", "A coin that behaves", Difficulty.Advanced,
            """
            Finish the class `Gold` so that `+`, `==`, `<` and sets work with it. Two purses with the same amount
            are equal and count as one in a set.

            The program reads amounts on one line. For `10 30 20 10` it prints:

            ```text
            total: Gold(70)
            richest: Gold(30)
            distinct: 3
            ```
            """,
            """
            class Gold:
                def __init__(self, amount):
                    self.amount = amount

                def __repr__(self):
                    return f"Gold({self.amount})"

            purses = [Gold(int(n)) for n in input().split()]
            print("total:", sum(purses, Gold(0)))
            print("richest:", max(purses))
            print("distinct:", len(set(purses)))
            """,
            """
            class Gold:
                def __init__(self, amount):
                    self.amount = amount

                def __repr__(self):
                    return f"Gold({self.amount})"

                def __add__(self, other):
                    if not isinstance(other, Gold):
                        return NotImplemented
                    return Gold(self.amount + other.amount)

                def __eq__(self, other):
                    if not isinstance(other, Gold):
                        return NotImplemented
                    return self.amount == other.amount

                def __lt__(self, other):
                    if not isinstance(other, Gold):
                        return NotImplemented
                    return self.amount < other.amount

                def __hash__(self):
                    return hash(self.amount)

            purses = [Gold(int(n)) for n in input().split()]
            print("total:", sum(purses, Gold(0)))
            print("richest:", max(purses))
            print("distinct:", len(set(purses)))
            """,
            [
                "`sum()` needs `__add__`, and it should return a new `Gold`.",
                "`max()` can compare with `__lt__` alone.",
                "A set needs both `__eq__` and `__hash__`.",
            ],
            [Show("10 30 20 10\n", "total: Gold(70)\nrichest: Gold(30)\ndistinct: 3"), Hide("5\n", "total: Gold(5)\nrichest: Gold(5)\ndistinct: 1"), Hide("7 7 7\n", "total: Gold(21)\nrichest: Gold(7)\ndistinct: 1")]),

        Task("python", "asyncio", "Scouts in parallel", Difficulty.Advanced,
            """
            Scouts are sent out together and report back when they are done. The starter waits for one scout
            before sending the next. Run them concurrently with an `asyncio.TaskGroup`.

            Each input line holds a name and how long the trip takes. Every scout prints `back: name` on return,
            so the fastest comes first. After all are back, print the reports in **input** order. For `ada 3`,
            `bob 1` and `cy 2`:

            ```text
            back: bob
            back: cy
            back: ada
            reports: ADA BOB CY
            ```
            """,
            """
            import asyncio
            import sys

            async def scout(name, length):
                await asyncio.sleep(length * 0.02)
                print(f"back: {name}")
                return name.upper()

            async def main(trips):
                reports = []
                for name, length in trips:
                    reports.append(await scout(name, length))
                print("reports:", *reports)

            trips = [(name, int(length)) for name, length in map(str.split, sys.stdin)]
            asyncio.run(main(trips))
            """,
            """
            import asyncio
            import sys

            async def scout(name, length):
                await asyncio.sleep(length * 0.02)
                print(f"back: {name}")
                return name.upper()

            async def main(trips):
                async with asyncio.TaskGroup() as group:
                    tasks = [group.create_task(scout(name, length)) for name, length in trips]
                print("reports:", *[task.result() for task in tasks])

            trips = [(name, int(length)) for name, length in map(str.split, sys.stdin)]
            asyncio.run(main(trips))
            """,
            [
                "Open `async with asyncio.TaskGroup() as group:` and call `group.create_task(...)` for every trip.",
                "Keep the tasks in a list, in input order.",
                "After the `async with` block, every task is done: read `task.result()`.",
            ],
            [Show("ada 3\nbob 1\ncy 2\n", "back: bob\nback: cy\nback: ada\nreports: ADA BOB CY"), Hide("x 4\ny 1\n", "back: y\nback: x\nreports: X Y"), Hide("solo 1\n", "back: solo\nreports: SOLO")]),
    ];
}
