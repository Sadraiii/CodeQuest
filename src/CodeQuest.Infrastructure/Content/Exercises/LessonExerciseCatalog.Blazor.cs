using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

/// <remarks>
/// The sandbox runs console programs, so these tasks rebuild one Blazor idea at a time in plain C#:
/// what a component renders, how binding updates state, how routes match, and so on.
/// </remarks>
public static partial class LessonExerciseCatalog
{
    private static IReadOnlyList<Challenge> Blazor =>
    [
        Task("blazor", "first-component", "Render the counter", Difficulty.Beginner,
            """
            A Blazor component is a C# class that turns its state into markup. Here is the classic
            `Counter` written as a plain class. Finish it: `IncrementCount()` adds one, and `Render()`
            returns the two lines the real component shows.

            The program reads how many times the button was clicked and prints `Render()`:

            ```text
            <h1>Counter</h1>
            <p role="status">Current count: 3</p>
            ```
            """,
            """
            var counter = new Counter();
            int clicks = int.Parse(Console.ReadLine()!);
            for (int i = 0; i < clicks; i++)
            {
                counter.IncrementCount();
            }

            Console.WriteLine(counter.Render());

            class Counter
            {
                private int currentCount;

                public void IncrementCount() { }

                public string Render() => "<h1>Counter</h1>";
            }
            """,
            """
            var counter = new Counter();
            int clicks = int.Parse(Console.ReadLine()!);
            for (int i = 0; i < clicks; i++)
            {
                counter.IncrementCount();
            }

            Console.WriteLine(counter.Render());

            class Counter
            {
                private int currentCount;

                public void IncrementCount() => currentCount++;

                public string Render() =>
                    $"<h1>Counter</h1>\n<p role=\"status\">Current count: {currentCount}</p>";
            }
            """,
            [
                "In a `.razor` file, `@currentCount` in the markup reads the field. Here, string interpolation does the same job.",
                "Use `\\n` for the line break, and `\\\"` for the quotes around `status`.",
            ],
            [Show("3\n", "<h1>Counter</h1>\n<p role=\"status\">Current count: 3</p>"), Hide("0\n", "<h1>Counter</h1>\n<p role=\"status\">Current count: 0</p>")]),

        Task("blazor", "data-binding", "Bound greeting", Difficulty.Beginner,
            """
            With `@bind`, typing in an input sets a property, and the page re-renders from it.
            Model that here: each input line is what the user has typed so far. Set `Name` from it,
            then print `Greeting`.

            - `Name` should store the text **trimmed**.
            - `Greeting` is `Hello, <Name>!`, or `Hello, stranger!` when `Name` is empty.
            """,
            """
            var form = new HeroForm();
            string? typed;
            while ((typed = Console.ReadLine()) is not null)
            {
                form.Name = typed;
                Console.WriteLine(form.Greeting);
            }

            class HeroForm
            {
                public string Name { get; set; } = "";

                public string Greeting => "Hello!";
            }
            """,
            """
            var form = new HeroForm();
            string? typed;
            while ((typed = Console.ReadLine()) is not null)
            {
                form.Name = typed;
                Console.WriteLine(form.Greeting);
            }

            class HeroForm
            {
                private string name = "";

                public string Name
                {
                    get => name;
                    set => name = value.Trim();
                }

                public string Greeting => Name.Length == 0 ? "Hello, stranger!" : $"Hello, {Name}!";
            }
            """,
            [
                "A property with a backing field lets you change the value as it's set: `set => name = value.Trim();`.",
                "`Greeting` is computed from `Name` every time you read it, just like markup re-rendering.",
            ],
            [Show("A\nAda \n\n", "Hello, A!\nHello, Ada!\nHello, stranger!"), Hide("  Grace\n   \n", "Hello, Grace!\nHello, stranger!")]),

        Task("blazor", "routing", "Match the route", Difficulty.Beginner,
            """
            The router compares each URL with the `@page` templates. Write `Match(path)` for these pages:

            | Template | Page |
            |---|---|
            | `/` | Home |
            | `/learn/{track}` | Track |
            | `/learn/{track}/{lesson}` | Lesson |
            | `/hero/{id:int}` | Hero |

            Print the page and its parameters, or `404 Not Found`:

            ```text
            /learn/python/loops   ->  Lesson track=python lesson=loops
            /hero/7               ->  Hero id=7
            /hero/ada             ->  404 Not Found
            ```
            """,
            """
            string? path;
            while ((path = Console.ReadLine()) is not null)
            {
                Console.WriteLine(Match(path));
            }

            static string Match(string path) => path == "/" ? "Home" : "404 Not Found";
            """,
            """
            string? path;
            while ((path = Console.ReadLine()) is not null)
            {
                Console.WriteLine(Match(path));
            }

            static string Match(string path)
            {
                string[] s = path.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries);
                return s switch
                {
                    [] => "Home",
                    ["learn", var track] => $"Track track={track}",
                    ["learn", var track, var lesson] => $"Lesson track={track} lesson={lesson}",
                    ["hero", var id] when int.TryParse(id, out _) => $"Hero id={id}",
                    _ => "404 Not Found",
                };
            }
            """,
            [
                "Split the path into segments: `path.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries)`.",
                "List patterns match arrays neatly: `[\"learn\", var track] => ...`.",
                "A route constraint like `{id:int}` means the segment must parse as a number: try `int.TryParse`.",
            ],
            [
                Show("/\n/learn/python/loops\n/hero/7\n/hero/ada\n", "Home\nLesson track=python lesson=loops\nHero id=7\n404 Not Found"),
                Hide("/learn/csharp\n/learn\n/shop\n", "Track track=csharp\n404 Not Found\n404 Not Found"),
            ]),

        Task("blazor", "forms-and-validation", "Validate the sign-up", Difficulty.Intermediate,
            """
            `EditForm` with `DataAnnotationsValidator` checks attributes like `[Required]` and `[Range]`.
            The same attributes work anywhere through `Validator.TryValidateObject`.

            Add attributes to `SignUp` so that:

            - `Name` is required and 2 to 20 characters (message: `Name must be 2 to 20 characters.`)
            - `Age` is between 13 and 120 (message: `Age must be 13 to 120.`)

            Each input line is `name|age`. Print `Valid`, or each error message on its own line.
            """,
            """
            using System.ComponentModel.DataAnnotations;

            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split('|');
                var model = new SignUp { Name = parts[0], Age = int.Parse(parts[1]) };
                var errors = new List<ValidationResult>();
                bool ok = Validator.TryValidateObject(model, new ValidationContext(model), errors, validateAllProperties: true);
                Console.WriteLine(ok ? "Valid" : string.Join("\n", errors.Select(e => e.ErrorMessage)));
            }

            class SignUp
            {
                public string Name { get; set; } = "";

                public int Age { get; set; }
            }
            """,
            """
            using System.ComponentModel.DataAnnotations;

            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split('|');
                var model = new SignUp { Name = parts[0], Age = int.Parse(parts[1]) };
                var errors = new List<ValidationResult>();
                bool ok = Validator.TryValidateObject(model, new ValidationContext(model), errors, validateAllProperties: true);
                Console.WriteLine(ok ? "Valid" : string.Join("\n", errors.Select(e => e.ErrorMessage)));
            }

            class SignUp
            {
                [Required(ErrorMessage = "Name must be 2 to 20 characters.")]
                [StringLength(20, MinimumLength = 2, ErrorMessage = "Name must be 2 to 20 characters.")]
                public string Name { get; set; } = "";

                [Range(13, 120, ErrorMessage = "Age must be 13 to 120.")]
                public int Age { get; set; }
            }
            """,
            [
                "`[StringLength(20, MinimumLength = 2)]` checks both ends of the length.",
                "`[Range(13, 120)]` checks a number. Each attribute takes an `ErrorMessage = \"...\"`.",
                "An empty name fails `[Required]` before the length is checked, so give both the same message.",
            ],
            [
                Show("Ada|36\nA|10\n", "Valid\nName must be 2 to 20 characters.\nAge must be 13 to 120."),
                Hide("|20\nGrace|121\nLinus|13\n", "Name must be 2 to 20 characters.\nAge must be 13 to 120.\nValid"),
            ]),

        Task("blazor", "services-and-di", "Singleton or transient", Difficulty.Intermediate,
            """
            Blazor's DI container hands out services by **lifetime**: a *singleton* is created once
            and shared, a *transient* is new every time it's asked for.

            Finish the tiny container below. `Resolve(name)` must return the same `Service` every time
            for a singleton, and a new one for a transient. Each `Service` gets the next id (1, 2, 3...)
            when it's created.

            The first line registers services (`Clock:singleton Dice:transient`); the second line asks
            for services in order. Print `name #id` for each.
            """,
            """
            var container = new Container();
            foreach (string reg in Console.ReadLine()!.Split(' '))
            {
                string[] parts = reg.Split(':');
                container.Register(parts[0], parts[1] == "singleton");
            }

            foreach (string name in Console.ReadLine()!.Split(' '))
            {
                Console.WriteLine($"{name} #{container.Resolve(name).Id}");
            }

            class Service(int id)
            {
                public int Id { get; } = id;
            }

            class Container
            {
                private readonly Dictionary<string, bool> singletons = [];
                private int nextId = 1;

                public void Register(string name, bool singleton) => singletons[name] = singleton;

                public Service Resolve(string name) => new(nextId++);
            }
            """,
            """
            var container = new Container();
            foreach (string reg in Console.ReadLine()!.Split(' '))
            {
                string[] parts = reg.Split(':');
                container.Register(parts[0], parts[1] == "singleton");
            }

            foreach (string name in Console.ReadLine()!.Split(' '))
            {
                Console.WriteLine($"{name} #{container.Resolve(name).Id}");
            }

            class Service(int id)
            {
                public int Id { get; } = id;
            }

            class Container
            {
                private readonly Dictionary<string, bool> singletons = [];
                private readonly Dictionary<string, Service> created = [];
                private int nextId = 1;

                public void Register(string name, bool singleton) => singletons[name] = singleton;

                public Service Resolve(string name)
                {
                    if (!singletons[name])
                    {
                        return new Service(nextId++);
                    }

                    if (!created.TryGetValue(name, out var service))
                    {
                        service = new Service(nextId++);
                        created[name] = service;
                    }

                    return service;
                }
            }
            """,
            [
                "Keep the singletons you've already built in a second dictionary.",
                "`created.TryGetValue(name, out var service)` tells you whether one exists yet.",
            ],
            [
                Show("Clock:singleton Dice:transient\nClock Dice Clock Dice\n", "Clock #1\nDice #2\nClock #1\nDice #3"),
                Hide("Log:singleton\nLog Log Log\n", "Log #1\nLog #1\nLog #1"),
            ]),

        Task("blazor", "render-modes", "Where does it run?", Difficulty.Advanced,
            """
            Write `Describe(mode)` for Blazor's render modes, using a `switch` expression:

            | Mode | Print |
            |---|---|
            | `Static` | `Static: renders on the server, not interactive` |
            | `InteractiveServer` | `InteractiveServer: runs on the server over a SignalR connection` |
            | `InteractiveWebAssembly` | `InteractiveWebAssembly: runs in the browser on WebAssembly` |
            | `InteractiveAuto` | `InteractiveAuto: starts on the server, then runs in the browser once downloaded` |
            | anything else | `<mode>: unknown render mode` |
            """,
            """
            string? mode;
            while ((mode = Console.ReadLine()) is not null)
            {
                Console.WriteLine(Describe(mode));
            }

            static string Describe(string mode) => $"{mode}: unknown render mode";
            """,
            """
            string? mode;
            while ((mode = Console.ReadLine()) is not null)
            {
                Console.WriteLine(Describe(mode));
            }

            static string Describe(string mode) => mode + ": " + mode switch
            {
                "Static" => "renders on the server, not interactive",
                "InteractiveServer" => "runs on the server over a SignalR connection",
                "InteractiveWebAssembly" => "runs in the browser on WebAssembly",
                "InteractiveAuto" => "starts on the server, then runs in the browser once downloaded",
                _ => "unknown render mode",
            };
            """,
            [
                "A switch expression looks like `mode switch { \"Static\" => \"...\", _ => \"...\" }`.",
                "`_` is the catch-all case.",
            ],
            [
                Show("InteractiveServer\nStatic\n", "InteractiveServer: runs on the server over a SignalR connection\nStatic: renders on the server, not interactive"),
                Hide("InteractiveAuto\nInteractiveWebAssembly\nHybrid\n", "InteractiveAuto: starts on the server, then runs in the browser once downloaded\nInteractiveWebAssembly: runs in the browser on WebAssembly\nHybrid: unknown render mode"),
            ]),

        Task("blazor", "js-interop", "Load the saved theme", Difficulty.Advanced,
            """
            Components call JavaScript through `IJSRuntime.InvokeAsync<T>(identifier, args)`. Below is
            a fake runtime that pretends to be the browser's `localStorage`.

            Finish `LoadThemeAsync(js)`: call `localStorage.getItem` with the key `"theme"` and return
            the stored value, or `"dark"` when nothing is stored.

            The input line is what's stored (an empty line means nothing). Print the theme.
            """,
            """
            string stored = Console.ReadLine() ?? "";
            var js = new FakeJs(stored.Length == 0 ? null : stored);
            Console.WriteLine(await LoadThemeAsync(js));

            static async Task<string> LoadThemeAsync(IJsRuntime js)
            {
                await Task.Yield();
                return "dark";
            }

            interface IJsRuntime
            {
                ValueTask<T> InvokeAsync<T>(string identifier, params object?[] args);
            }

            class FakeJs(string? theme) : IJsRuntime
            {
                public ValueTask<T> InvokeAsync<T>(string identifier, params object?[] args) =>
                    identifier == "localStorage.getItem" && args is ["theme"]
                        ? ValueTask.FromResult((T)(object?)theme!)
                        : throw new InvalidOperationException($"Unknown call: {identifier}");
            }
            """,
            """
            string stored = Console.ReadLine() ?? "";
            var js = new FakeJs(stored.Length == 0 ? null : stored);
            Console.WriteLine(await LoadThemeAsync(js));

            static async Task<string> LoadThemeAsync(IJsRuntime js)
            {
                string? theme = await js.InvokeAsync<string?>("localStorage.getItem", "theme");
                return theme ?? "dark";
            }

            interface IJsRuntime
            {
                ValueTask<T> InvokeAsync<T>(string identifier, params object?[] args);
            }

            class FakeJs(string? theme) : IJsRuntime
            {
                public ValueTask<T> InvokeAsync<T>(string identifier, params object?[] args) =>
                    identifier == "localStorage.getItem" && args is ["theme"]
                        ? ValueTask.FromResult((T)(object?)theme!)
                        : throw new InvalidOperationException($"Unknown call: {identifier}");
            }
            """,
            [
                "`await js.InvokeAsync<string?>(\"localStorage.getItem\", \"theme\")` asks for the value.",
                "`??` gives a fallback when the left side is null: `theme ?? \"dark\"`.",
            ],
            [Show("light\n", "light"), Show("\n", "dark"), Hide("sepia\n", "sepia")]),
    ];
}
