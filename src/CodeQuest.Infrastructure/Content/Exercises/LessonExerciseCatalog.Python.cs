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
            [Show("", "Hello, world!\nI am ready to code.")]),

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
            [Show("Ada\n36\n", "Ada is 36 years old.\nNext year: 37"), Hide("Linus\n9\n", "Linus is 9 years old.\nNext year: 10")]),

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
            [Show("  ada lovelace\n", "Welcome, Ada Lovelace!\nYour tag has 12 characters."), Hide("GRACE\n", "Welcome, Grace!\nYour tag has 5 characters.")]),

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
            [Show("85\n", "Healthy"), Show("12\n", "Critical"), Hide("30\n", "Hurt"), Hide("0\n", "Defeated"), Hide("-5\n", "Defeated")]),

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
            [Show("3\n", "3\n2\n1\nLiftoff!"), Hide("0\n", "Liftoff!"), Hide("5\n", "5\n4\n3\n2\n1\nLiftoff!")]),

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
            [Show("12 5\n", "7"), Show("3 10\n", "1"), Hide("6 5\n", "1"), Hide("40 0\n", "40")]),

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
            [Show("7 2 9 5 4\n", "Best: 9\nWorst: 2\nTop 3: 9, 7, 5"), Hide("10 9\n", "Best: 10\nWorst: 9\nTop 3: 10, 9")]),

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
    ];
}
