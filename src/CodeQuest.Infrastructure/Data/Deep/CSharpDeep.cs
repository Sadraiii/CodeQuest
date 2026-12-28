using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data.Deep;

/// <summary>The High Keep: the deeper csharp lessons and their trial questions.</summary>
internal static class CSharpDeep
{
    public static IReadOnlyList<DeepLesson> Lessons =>
    [
        new(
            "interfaces-and-polymorphism",
            "Interfaces & Polymorphism",
            "Dispatch through contracts, and know when override, hiding or no interface at all is right.",
            Difficulty.Intermediate,
            QuestionBank.Q(
                "What does this program print?",
                """
                Shape s = new Circle();
                Console.Write(s.Name() + " ");
                Console.Write(s.Kind());

                class Shape
                {
                    public virtual string Name() => "shape";
                    public string Kind() => "flat";
                }

                class Circle : Shape
                {
                    public override string Name() => "circle";
                    public new string Kind() => "round";
                }
                """,
                ["circle flat", "circle round", "shape flat", "shape round"],
                0,
                "One member is overridden, the other only hidden. The variable is a Shape.",
                "Name is virtual and overridden, so the Circle version runs. Kind is hidden with new, so the variable's type, Shape, picks the version.")),
        new(
            "delegates-and-events",
            "Delegates & Events",
            "Pass methods around, capture variables safely and publish events that don't leak.",
            Difficulty.Intermediate,
            QuestionBank.Q(
                "What does this print?",
                """
                var steps = new List<Action>();
                for (int i = 1; i <= 2; i++)
                {
                    steps.Add(() => Console.Write(i));
                }

                foreach (var step in steps) { step(); }
                """,
                ["12", "33", "22", "01"],
                1,
                "How many variables named i does the for loop have, and what is its value afterwards?",
                "Both lambdas capture the same i. The loop has ended with i equal to 3, so each call writes 3.")),
        new(
            "exceptions-and-disposal",
            "Exceptions & Disposal",
            "Throw and catch with intent, keep stack traces and release resources on every path.",
            Difficulty.Intermediate,
            QuestionBank.Q(
                "What does this print?",
                """
                try
                {
                    using var door = new Door();
                    Console.Write("in ");
                    throw new InvalidOperationException();
                }
                catch (InvalidOperationException)
                {
                    Console.Write("caught ");
                }

                class Door : IDisposable
                {
                    public void Dispose() => Console.Write("closed ");
                }
                """,
                ["in caught closed", "in closed caught", "in caught", "closed in caught"],
                1,
                "Where does the using variable's scope end, compared with the catch block?",
                "The exception leaves the try block, which disposes door on the way out, and only then does the catch body run.")),
        new(
            "testing-with-xunit",
            "Testing with xUnit",
            "Write facts and theories that fail for one clear reason, and control time and dependencies.",
            Difficulty.Advanced,
            QuestionBank.Q(
                "An async method is expected to throw. Which line tests that correctly?",
                null,
                ["Assert.Throws<IOException>(() => LoadAsync());", "await Assert.ThrowsAsync<IOException>(() => LoadAsync());", "Assert.ThrowsAsync<IOException>(() => LoadAsync());", "Assert.True(LoadAsync() is IOException);"],
                1,
                "The exception arrives with the task, later. Something has to wait for it.",
                "ThrowsAsync returns a task that must be awaited. Without await the test can finish before the assertion has checked anything.")),
        new(
            "ef-core",
            "Entity Framework Core",
            "Query and save with EF Core without N+1 queries, stale entities or shared contexts.",
            Difficulty.Advanced,
            QuestionBank.Q(
                "A list page only displays data from EF Core. Which query loads each guild's name and member count in one round trip, tracking nothing?",
                null,
                ["db.Guilds.ToList().Select(g => new { g.Name, g.Heroes.Count })", "db.Guilds.Select(g => new { g.Name, Count = g.Heroes.Count }).ToListAsync()", "db.Guilds.Include(g => g.Heroes).ToListAsync()", "db.Guilds.AsNoTracking().ToListAsync()"],
                1,
                "Look for a query that asks the database for exactly those two values.",
                "A projection to values that aren't entities runs as one query and leaves the change tracker empty. ToList first loads the guilds without their heroes, so the counts are wrong, and Include tracks every entity.")),
        new(
            "solid-and-patterns",
            "SOLID & Patterns",
            "Use SOLID and a few patterns to make change cheap, and spot when they only add indirection.",
            Difficulty.Advanced,
            QuestionBank.Q(
                "ReadOnlyBag inherits Bag and throws NotSupportedException from Add. Which principle does that break?",
                null,
                ["Single responsibility", "Liskov substitution", "Interface naming", "Open/closed only"],
                1,
                "Think of code that holds a Bag and calls Add on it.",
                "Liskov substitution says a subtype must work wherever the base type does. Code that calls Add on a Bag breaks when handed a ReadOnlyBag.")),
    ];
}
