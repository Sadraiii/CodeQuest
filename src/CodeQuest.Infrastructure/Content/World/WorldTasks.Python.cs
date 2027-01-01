using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.World;

public static partial class WorldTasks
{
    private static IReadOnlyList<Challenge> Python() =>
    [
        Quest("one-egg", "One egg is not a tuple", CodeLanguage.Python, "python", Difficulty.Intermediate,
            """
            Del's menu program thinks the snake eats `e, g, g`. Somebody forgot a comma, and then did it twice more.

            **Input:** animal names, one per line. The menu is already in the program:
            badger eats worm, root and beetle, snake eats egg, owl eats mouse, bear eats honey and fish.

            **Output:** for each name, one line with the name, the number of foods in brackets, and the foods
            separated by `, `. An animal that isn't on the menu has one food: `nothing`.

            ```text
            badger
            snake
            yeti
            ```

            ```text
            badger (3): worm, root, beetle
            snake (1): egg
            yeti (1): nothing
            ```
            """,
            """
            import sys

            MENU = {
                "badger": ("worm", "root", "beetle"),
                "snake": ("egg"),
                "owl": ("mouse"),
                "bear": ("honey", "fish"),
            }

            for name in sys.stdin.read().split():
                foods = MENU.get(name, ("nothing"))
                print(f"{name} ({len(foods)}): {', '.join(foods)}")
            """,
            """
            import sys

            MENU = {
                "badger": ("worm", "root", "beetle"),
                "snake": ("egg",),
                "owl": ("mouse",),
                "bear": ("honey", "fish"),
            }

            for name in sys.stdin.read().split():
                foods = MENU.get(name, ("nothing",))
                print(f"{name} ({len(foods)}): {', '.join(foods)}")
            """,
            [
                "What type is `foods` for the snake? What does looping over it give you?",
                "Parentheses alone don't make a tuple. Check every place that is meant to hold just one food, not only the menu.",
                "A one-item tuple needs a trailing comma, like `(5,)`. There are three places to add it.",
            ],
            [
                new("badger\nsnake\nyeti\n", "badger (3): worm, root, beetle\nsnake (1): egg\nyeti (1): nothing"),
                new("bear\nowl\n", "bear (2): honey, fish\nowl (1): mouse"),
                new("snake\nsnake\n", "snake (1): egg\nsnake (1): egg", Hidden: true),
                new("dragon\nbadger\n", "dragon (1): nothing\nbadger (3): worm, root, beetle", Hidden: true),
                new("owl\nbear\ntroll\nsnake\n", "owl (1): mouse\nbear (2): honey, fish\ntroll (1): nothing\nsnake (1): egg", Hidden: true),
            ]),

        Quest("two-names", "Two names, one list", CodeLanguage.Python, "python", Difficulty.Intermediate,
            """
            Del draws up a plan for new shelves in the den, on a copy. The real shelves change too.

            **Input:** the first line is the shelves, separated by `|`, with the items on a shelf separated by
            spaces. Every other line is a change to the plan:

            - `add N item` puts the item at the end of shelf number `N` (the first shelf is 1).
            - `new item` adds a new shelf at the end, holding that item.

            **Output:** the real shelves after `before: `, then the plan after `after: `, both written like the
            first input line, with ` | ` between shelves. The changes must not touch the real shelves. With no
            changes, the two lines show the same shelves.

            ```text
            worm root | egg
            add 1 beetle
            new honey
            ```

            ```text
            before: worm root | egg
            after: worm root beetle | egg | honey
            ```
            """,
            """
            import sys

            def show(label, shelves):
                print(f"{label}: " + " | ".join(" ".join(shelf) for shelf in shelves))

            shelves = [part.split() for part in input().split("|")]
            plan = shelves

            for line in sys.stdin:
                words = line.split()
                if words[0] == "add":
                    plan[int(words[1]) - 1].append(words[2])
                else:
                    plan.append([words[1]])

            show("before", shelves)
            show("after", plan)
            """,
            """
            import sys

            def show(label, shelves):
                print(f"{label}: " + " | ".join(" ".join(shelf) for shelf in shelves))

            shelves = [part.split() for part in input().split("|")]
            plan = [shelf.copy() for shelf in shelves]

            for line in sys.stdin:
                words = line.split()
                if words[0] == "add":
                    plan[int(words[1]) - 1].append(words[2])
                else:
                    plan.append([words[1]])

            show("before", shelves)
            show("after", plan)
            """,
            [
                "Look at the line that makes `plan`. How many lists exist after it?",
                "`shelves.copy()` gives a new outer list, but each shelf in it is still the same list as before.",
                "Copy every shelf too: build the plan with a comprehension, or use `copy.deepcopy`.",
            ],
            [
                new("worm root | egg\nadd 1 beetle\nnew honey\n", "before: worm root | egg\nafter: worm root beetle | egg | honey"),
                new("map | rope\nnew lamp\n", "before: map | rope\nafter: map | rope | lamp"),
                new("egg\nadd 1 egg\n", "before: egg\nafter: egg egg", Hidden: true),
                new("a | b c | d\n", "before: a | b c | d\nafter: a | b c | d", Hidden: true),
                new("a | b\nnew c\nadd 3 d\nadd 2 e\n", "before: a | b\nafter: a | b e | c d", Hidden: true),
            ]),

        Quest("left-open", "Left open", CodeLanguage.Python, "python", Difficulty.Intermediate,
            """
            Del's program opens four files and closes them at the end. When it crashes, there is no end.

            The starter has a class `File` that prints what happens to it. Leave the class as it is.

            **Input:** the first line is four file names. Every other line is `N text`: write the text to file
            number `N` (1 to 4).

            **Output:** `File` prints the `open`, write and `close` lines. Your job is the closing:

            - Every file that was opened is closed, the last one opened first.
            - Writing the text `boom` crashes: close the files, then print `error: NAME broke`. Later lines are not written.
            - A file named `locked` can't be opened: close the ones already open, then print `error: locked is locked`.
            - If nothing goes wrong, print `done` after the files are closed.

            ```text
            log map loot list
            1 hi
            3 boom
            2 never
            ```

            ```text
            open log
            open map
            open loot
            open list
            log: hi
            close list
            close loot
            close map
            close log
            error: loot broke
            ```
            """,
            """
            import sys

            class File:
                def __init__(self, name):
                    if name == "locked":
                        raise OSError(f"{name} is locked")
                    self.name = name
                    print("open", name)

                def write(self, text):
                    if text == "boom":
                        raise ValueError(f"{self.name} broke")
                    print(f"{self.name}: {text}")

                def close(self):
                    print("close", self.name)

            names = input().split()
            try:
                # Make sure every opened file gets closed, whatever happens.
                files = [File(name) for name in names]
                for line in sys.stdin:
                    number, text = line.split()
                    files[int(number) - 1].write(text)
                for file in files:
                    file.close()
                print("done")
            except (OSError, ValueError) as error:
                print(f"error: {error}")
            """,
            """
            import sys
            from contextlib import contextmanager

            class File:
                def __init__(self, name):
                    if name == "locked":
                        raise OSError(f"{name} is locked")
                    self.name = name
                    print("open", name)

                def write(self, text):
                    if text == "boom":
                        raise ValueError(f"{self.name} broke")
                    print(f"{self.name}: {text}")

                def close(self):
                    print("close", self.name)

            @contextmanager
            def opened(names):
                files = []
                try:
                    for name in names:
                        files.append(File(name))
                    yield files
                finally:
                    for file in reversed(files):
                        file.close()

            names = input().split()
            try:
                with opened(names) as files:
                    for line in sys.stdin:
                        number, text = line.split()
                        files[int(number) - 1].write(text)
                print("done")
            except (OSError, ValueError) as error:
                print(f"error: {error}")
            """,
            [
                "Which lines never run when `write` raises an error?",
                "`finally` runs on the way out, error or not. A context manager made with `@contextmanager` can hold it. What if the third file fails to open?",
                "Start with an empty list, add each file to it inside `try`, and close that list in reverse order in `finally`.",
            ],
            [
                new("log map loot list\n1 hi\n3 boom\n2 never\n", "open log\nopen map\nopen loot\nopen list\nlog: hi\nclose list\nclose loot\nclose map\nclose log\nerror: loot broke"),
                new("a b c d\n4 end\n1 start\n", "open a\nopen b\nopen c\nopen d\nd: end\na: start\nclose d\nclose c\nclose b\nclose a\ndone"),
                new("a b locked d\n1 hi\n", "open a\nopen b\nclose b\nclose a\nerror: locked is locked", Hidden: true),
                new("locked b c d\n", "error: locked is locked", Hidden: true),
                new("a b c d\n1 boom\n", "open a\nopen b\nopen c\nopen d\nclose d\nclose c\nclose b\nclose a\nerror: a broke", Hidden: true),
            ]),

        Secret("The unfinished function", CodeLanguage.Python, "python",
            """
            Somebody wrote the tests for `memoize(maxsize)` and went home. The decorator still does nothing.

            `memoize(maxsize)` remembers results, so a function doesn't run again for the same argument. The tests want:

            - Each decorated function has its **own** memory of at most `maxsize` results (at least 1).
            - When a new result doesn't fit, forget the one that was **used** longest ago. Getting a remembered result counts as using it.
            - A result of `None` is remembered like any other.
            - A call that raises an error remembers nothing and pushes nothing out.
            - The decorated function keeps its name.

            **Input:** the first line is `maxsize`. Every other line is a function name and a whole number. The
            functions `square`, `half` (`None` for odd numbers) and `inverse` (`100 // n`) are in the program.

            **Output:** already written for you. A function prints `run ...` when it really runs, and every call
            prints its result, or `error`.

            ```text
            2
            square 3
            square 3
            half 3
            inverse 0
            ```

            ```text
            run square 3
            square(3) = 9
            square(3) = 9
            run half 3
            half(3) = None
            run inverse 0
            inverse(0) = error
            ```
            """,
            """
            import sys

            def memoize(maxsize):
                def decorate(func):
                    # Write the memory and the wrapper here.
                    return func
                return decorate

            size = int(input())

            @memoize(size)
            def square(n):
                print("run square", n)
                return n * n

            @memoize(size)
            def half(n):
                print("run half", n)
                return n // 2 if n % 2 == 0 else None

            @memoize(size)
            def inverse(n):
                print("run inverse", n)
                return 100 // n

            functions = {"square": square, "half": half, "inverse": inverse}
            for line in sys.stdin:
                name, number = line.split()
                func = functions[name]
                try:
                    result = func(int(number))
                except ZeroDivisionError:
                    result = "error"
                print(f"{func.__name__}({number}) = {result}")
            """,
            """
            import sys
            from functools import wraps

            def memoize(maxsize):
                def decorate(func):
                    memory = {}

                    @wraps(func)
                    def wrapper(n):
                        if n in memory:
                            result = memory.pop(n)
                        else:
                            result = func(n)
                            if len(memory) == maxsize:
                                del memory[next(iter(memory))]
                        memory[n] = result
                        return result

                    return wrapper
                return decorate

            size = int(input())

            @memoize(size)
            def square(n):
                print("run square", n)
                return n * n

            @memoize(size)
            def half(n):
                print("run half", n)
                return n // 2 if n % 2 == 0 else None

            @memoize(size)
            def inverse(n):
                print("run inverse", n)
                return 100 // n

            functions = {"square": square, "half": half, "inverse": inverse}
            for line in sys.stdin:
                name, number = line.split()
                func = functions[name]
                try:
                    result = func(int(number))
                except ZeroDivisionError:
                    result = "error"
                print(f"{func.__name__}({number}) = {result}")
            """,
            [
                "Where must the dictionary be created so that each function gets its own?",
                "A dict remembers the order keys were added. What happens to the order if you `pop` a key and put it back? And test with `in`, because a stored result can be `None`.",
                "The first key is the one used longest ago. Delete it only after `func` has returned and the memory is full.",
            ],
            [
                new("2\nsquare 3\nsquare 3\nhalf 3\ninverse 0\n", "run square 3\nsquare(3) = 9\nsquare(3) = 9\nrun half 3\nhalf(3) = None\nrun inverse 0\ninverse(0) = error"),
                new("2\nsquare 2\nsquare 3\nsquare 2\nsquare 4\nsquare 2\nsquare 3\n", "run square 2\nsquare(2) = 4\nrun square 3\nsquare(3) = 9\nsquare(2) = 4\nrun square 4\nsquare(4) = 16\nsquare(2) = 4\nrun square 3\nsquare(3) = 9"),
                new("1\nhalf 5\nhalf 5\nsquare 5\nhalf 5\n", "run half 5\nhalf(5) = None\nhalf(5) = None\nrun square 5\nsquare(5) = 25\nhalf(5) = None", Hidden: true),
                new("1\ninverse 5\ninverse 0\ninverse 0\ninverse 5\n", "run inverse 5\ninverse(5) = 20\nrun inverse 0\ninverse(0) = error\nrun inverse 0\ninverse(0) = error\ninverse(5) = 20", Hidden: true),
                new("1\nsquare 2\nsquare 4\nsquare 2\nhalf 4\nsquare 2\n", "run square 2\nsquare(2) = 4\nrun square 4\nsquare(4) = 16\nrun square 2\nsquare(2) = 4\nrun half 4\nhalf(4) = 2\nsquare(2) = 4", Hidden: true),
            ]),
    ];
}
