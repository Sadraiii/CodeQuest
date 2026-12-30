using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data.Deep;

/// <summary>The Deep Woods: the deeper python lessons and their trial questions.</summary>
internal static class PythonDeep
{
    public static IReadOnlyList<DeepLesson> Lessons =>
    [
        new("iterators-and-generators", "Iterators & Generators", "Produce values one at a time and build pipelines that barely use memory.", Difficulty.Intermediate,
            QuestionBank.Q(
                "What does this print?",
                "def numbers():\n    yield 1\n    yield 2\n\ng = numbers()\nprint(sum(g), sum(g))",
                ["3 3", "3 0", "0 3", "A TypeError"], 1,
                "Can a generator start over once it has been used up?",
                "The first sum() consumes the generator. The second finds nothing left, and the sum of nothing is 0.")),

        new("decorators", "Decorators", "Wrap functions to add logging, retries and caching without touching their code.", Difficulty.Advanced,
            QuestionBank.Q(
                "What is @log written above def f(): shorthand for?",
                "@log\ndef f():\n    pass",
                ["log(f)()", "f = log(f)", "f = f(log)", "log = f(log)"], 1,
                "What goes into a decorator, and where does its result end up?",
                "Python defines f, passes it to log and binds the name f to whatever log returns.")),

        new("context-managers-and-files", "Context Managers & Files", "Read and write files safely, and write your own with blocks.", Difficulty.Intermediate,
            QuestionBank.Q(
                "What happens on the last line?",
                "with open(\"a.txt\", \"w\", encoding=\"utf-8\") as f:\n    f.write(\"hi\")\nf.write(\"!\")",
                ["It adds ! to the file", "It raises a ValueError", "It opens the file again", "It is silently ignored"], 1,
                "What did with do when its block ended?",
                "The file was closed at the end of the block, and writing to a closed file raises a ValueError.")),

        new("type-hints", "Type Hints", "Describe your code so tools can catch mistakes before it runs.", Difficulty.Intermediate,
            QuestionBank.Q(
                "What does this print?",
                "def add(a: int, b: int) -> int:\n    return a + b\n\nprint(add(\"2\", \"3\"))",
                ["5", "23", "A TypeError", "A SyntaxError"], 1,
                "Who checks the hints while the program runs?",
                "Nobody does. Python ignores the hints when calling, so + joins the two strings.")),

        new("protocols-and-dunder-methods", "Protocols & Dunder Methods", "Make your objects work with len(), ==, loops and operators.", Difficulty.Advanced,
            QuestionBank.Q(
                "What does this print?",
                "class Money:\n    def __init__(self, amount):\n        self.amount = amount\n\n    def __eq__(self, other):\n        if not isinstance(other, Money):\n            return NotImplemented\n        return self.amount == other.amount\n\nprint(Money(5) == 5)",
                ["True", "False", "NotImplemented", "A TypeError"], 1,
                "NotImplemented asks Python to try the other side. What can an int say about a Money?",
                "Neither side knows how to compare them, so == falls back to identity, which is False here.")),

        new("asyncio", "asyncio", "Wait for many things at once with async, await and task groups.", Difficulty.Advanced,
            QuestionBank.Q(
                "Which names get printed?",
                "import asyncio\n\nasync def job(name):\n    print(name)\n\nasync def main():\n    job(\"a\")\n    await job(\"b\")\n\nasyncio.run(main())",
                ["a b", "b", "a", "b a"], 1,
                "What does calling a coroutine function do on its own?",
                "job(\"a\") only creates a coroutine object that nobody runs, and Python warns about it. Only job(\"b\") is awaited.")),
    ];
}
