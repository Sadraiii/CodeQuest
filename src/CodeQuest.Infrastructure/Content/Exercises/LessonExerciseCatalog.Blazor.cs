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
            [Show("3\n", "<h1>Counter</h1>\n<p role=\"status\">Current count: 3</p>"), Hide("0\n", "<h1>Counter</h1>\n<p role=\"status\">Current count: 0</p>")]) with
            {
                Pieces = new(
                    """
                    var counter = new Counter();
                    int clicks = int.Parse(Console.ReadLine()!);
                    for (int i = 0; i < clicks; i++)
                    {
                        «counter.IncrementCount();»
                    }

                    Console.WriteLine(«counter.Render()»);

                    class Counter
                    {
                        private int currentCount;

                        public void IncrementCount() => «currentCount++»;

                        public string Render() =>
                            $"<h1>Counter</h1>\n<p role=\"status\">Current count: {«currentCount»}</p>";
                    }
                    """,
                    "counter.currentCount", "currentCount + 1"),
            },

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
            [Show("A\nAda \n\n", "Hello, A!\nHello, Ada!\nHello, stranger!"), Hide("  Grace\n   \n", "Hello, Grace!\nHello, stranger!")]) with
            {
                Pieces = new(
                    """
                    var form = new HeroForm();
                    string? typed;
                    while ((typed = Console.ReadLine()) is not null)
                    {
                        form.Name = «typed»;
                        Console.WriteLine(form.Greeting);
                    }

                    class HeroForm
                    {
                        private string name = "";

                        public string Name
                        {
                            get => name;
                            set => name = «value.Trim()»;
                        }

                        public string Greeting => «Name.Length == 0» ? «"Hello, stranger!"» : «$"Hello, {Name}!"»;
                    }
                    """,
                    "form.Greeting", "Name.Length > 0"),
            },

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
            ]) with
            {
                Pieces = new(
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
                            [] => «"Home"»,
                            «["learn", var track]» => $"Track track={track}",
                            «["learn", var track, var lesson]» => $"Lesson track={track} lesson={lesson}",
                            ["hero", var id] when «int.TryParse(id, out _)» => $"Hero id={id}",
                            _ => «"404 Not Found"»,
                        };
                    }
                    """,
                    "[\"learn\", lesson]", "int.Parse(id)"),
            },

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

        Task("blazor", "component-lifecycle", "Replay the lifecycle", Difficulty.Intermediate,
            """
            Model how Blazor drives one page component. Each input line is either a hero id, meaning the
            parent passed parameters, or `dispose`.

            For every id, `SetParameters` must:

            1. Print `init`, but only the first time.
            2. Print `load <id>`, but only when the id differs from the one already loaded.
            3. Render, which prints `rendered first=True` the first time and `rendered first=False` after that.

            `Dispose()` prints `disposed` once. After that the component ignores everything.

            ```text
            7      ->  init, load 7, rendered first=True
            7      ->  rendered first=False
            ```
            """,
            """
            var hero = new HeroPage();
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                if (line == "dispose")
                {
                    hero.Dispose();
                }
                else
                {
                    hero.SetParameters(int.Parse(line));
                }
            }

            class HeroPage
            {
                private bool initialized;

                public void SetParameters(int heroId)
                {
                    Console.WriteLine("init");
                    Console.WriteLine($"load {heroId}");
                    Render();
                }

                private void Render() => Console.WriteLine($"rendered first={!initialized}");

                public void Dispose() => Console.WriteLine("disposed");
            }
            """,
            """
            var hero = new HeroPage();
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                if (line == "dispose")
                {
                    hero.Dispose();
                }
                else
                {
                    hero.SetParameters(int.Parse(line));
                }
            }

            class HeroPage
            {
                private bool initialized;
                private bool rendered;
                private bool disposed;
                private int? loadedId;

                public void SetParameters(int heroId)
                {
                    if (disposed)
                    {
                        return;
                    }

                    if (!initialized)
                    {
                        initialized = true;
                        Console.WriteLine("init");
                    }

                    if (loadedId != heroId)
                    {
                        loadedId = heroId;
                        Console.WriteLine($"load {heroId}");
                    }

                    Render();
                }

                private void Render()
                {
                    Console.WriteLine($"rendered first={!rendered}");
                    rendered = true;
                }

                public void Dispose()
                {
                    if (!disposed)
                    {
                        disposed = true;
                        Console.WriteLine("disposed");
                    }
                }
            }
            """,
            [
                "Keep a flag for initialization, another for the first render, and the id you last loaded.",
                "`int? loadedId` starts as null, so the first id always differs from it.",
                "Set a `disposed` flag in `Dispose` and return early from both methods when it is set.",
            ],
            [
                Show("7\n7\n9\n", "init\nload 7\nrendered first=True\nrendered first=False\nload 9\nrendered first=False"),
                Show("3\ndispose\n4\n", "init\nload 3\nrendered first=True\ndisposed"),
                Hide("1\n2\n1\ndispose\ndispose\n", "init\nload 1\nrendered first=True\nload 2\nrendered first=False\nload 1\nrendered first=False\ndisposed"),
            ]),

        Task("blazor", "component-communication", "The child asks, the parent decides", Difficulty.Intermediate,
            """
            This is `@bind-Value` in slow motion. A `Stepper` child has a `Value` and a `ValueChanged`
            callback. The first input line is the highest level allowed, then each line is a click, `+` or `-`.

            - The child must **not** change its own `Value`. It invokes `ValueChanged` with the value it wants.
            - The parent keeps `Level` between 0 and the maximum, then passes it down to the child again.

            After every click the program prints `parent=<level> child=<value>`.
            """,
            """
            int max = int.Parse(Console.ReadLine()!);
            var parent = new Parent(max);
            string? click;
            while ((click = Console.ReadLine()) is not null)
            {
                parent.Child.Click(click);
                Console.WriteLine($"parent={parent.Level} child={parent.Child.Value}");
            }

            class Parent
            {
                private readonly int max;

                public Parent(int max)
                {
                    this.max = max;
                    Child = new Stepper();
                }

                public int Level { get; private set; }

                public Stepper Child { get; }
            }

            class Stepper
            {
                public int Value { get; set; }

                public Action<int>? ValueChanged { get; set; }

                public void Click(string button) => Value += button == "+" ? 1 : -1;
            }
            """,
            """
            int max = int.Parse(Console.ReadLine()!);
            var parent = new Parent(max);
            string? click;
            while ((click = Console.ReadLine()) is not null)
            {
                parent.Child.Click(click);
                Console.WriteLine($"parent={parent.Level} child={parent.Child.Value}");
            }

            class Parent
            {
                private readonly int max;

                public Parent(int max)
                {
                    this.max = max;
                    Child = new Stepper { ValueChanged = Change };
                }

                public int Level { get; private set; }

                public Stepper Child { get; }

                private void Change(int requested)
                {
                    Level = Math.Clamp(requested, 0, max);
                    Child.Value = Level;
                }
            }

            class Stepper
            {
                public int Value { get; set; }

                public Action<int>? ValueChanged { get; set; }

                public void Click(string button) => ValueChanged?.Invoke(Value + (button == "+" ? 1 : -1));
            }
            """,
            [
                "Give the child its callback when the parent creates it: `new Stepper { ValueChanged = Change }`.",
                "In the handler, `Math.Clamp(requested, 0, max)` keeps the number in range.",
                "Finish the handler by setting `Child.Value = Level`, which is the parent rendering the parameter down.",
            ],
            [
                Show("2\n+\n+\n+\n", "parent=1 child=1\nparent=2 child=2\nparent=2 child=2"),
                Show("5\n-\n+\n", "parent=0 child=0\nparent=1 child=1"),
                Hide("1\n+\n-\n-\n+\n", "parent=1 child=1\nparent=0 child=0\nparent=0 child=0\nparent=1 child=1"),
            ]),

        Task("blazor", "state-management", "Notify the badges", Difficulty.Advanced,
            """
            A scoped `CartState` is shared by several components. The program already subscribes and
            unsubscribes them. Make `Add` tell the subscribers when something changed.

            Input lines are `sub <name>`, `unsub <name>` or `add <item>`. A subscriber prints
            `<name> sees <count>` each time it is notified.

            The cart holds each item once. Adding an item that is already there changes nothing, so it must
            **not** notify anyone.
            """,
            """
            var cart = new CartState();
            var badges = new Dictionary<string, Action>();
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                switch (parts[0])
                {
                    case "sub":
                        string name = parts[1];
                        badges[name] = () => Console.WriteLine($"{name} sees {cart.Count}");
                        cart.Changed += badges[name];
                        break;
                    case "unsub":
                        cart.Changed -= badges[parts[1]];
                        break;
                    case "add":
                        cart.Add(parts[1]);
                        break;
                }
            }

            class CartState
            {
                private readonly HashSet<string> items = [];

                public event Action? Changed;

                public int Count => items.Count;

                public void Add(string item) => items.Add(item);
            }
            """,
            """
            var cart = new CartState();
            var badges = new Dictionary<string, Action>();
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                switch (parts[0])
                {
                    case "sub":
                        string name = parts[1];
                        badges[name] = () => Console.WriteLine($"{name} sees {cart.Count}");
                        cart.Changed += badges[name];
                        break;
                    case "unsub":
                        cart.Changed -= badges[parts[1]];
                        break;
                    case "add":
                        cart.Add(parts[1]);
                        break;
                }
            }

            class CartState
            {
                private readonly HashSet<string> items = [];

                public event Action? Changed;

                public int Count => items.Count;

                public void Add(string item)
                {
                    if (items.Add(item))
                    {
                        Changed?.Invoke();
                    }
                }
            }
            """,
            [
                "Raise the event with `Changed?.Invoke();`, which is safe when nobody is subscribed.",
                "`HashSet<T>.Add` returns `false` when the item was already there.",
            ],
            [
                Show("sub header\nadd sword\nadd shield\n", "header sees 1\nheader sees 2"),
                Show("sub header\nadd sword\nadd sword\n", "header sees 1"),
                Hide("add map\nsub a\nsub b\nadd rope\nunsub a\nadd key\n", "a sees 2\nb sees 2\nb sees 3"),
            ]),

        Task("blazor", "authentication", "Check before you delete", Difficulty.Advanced,
            """
            Hiding a button protects nothing, so the service that deletes a quest checks the user itself.
            Finish `DeleteQuest(user, owner)`.

            Each input line is `name|roles|owner`. Roles are comma separated and may be empty. An empty name
            means nobody is signed in. Print:

            - `challenge` when nobody is signed in (the app would ask them to sign in)
            - `deleted` when the user owns the quest or has the `Admin` role
            - `forbidden` otherwise

            Role names are case-sensitive here: `admin` is not `Admin`.

            ```text
            ada|Player|ada    ->  deleted
            bob|Player|ada    ->  forbidden
            |Admin|ada        ->  challenge
            ```
            """,
            """
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split('|');
                var user = new User(parts[0], parts[1].Split(',', StringSplitOptions.RemoveEmptyEntries));
                Console.WriteLine(DeleteQuest(user, parts[2]));
            }

            static string DeleteQuest(User user, string owner) => "deleted";

            record User(string Name, string[] Roles);
            """,
            """
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split('|');
                var user = new User(parts[0], parts[1].Split(',', StringSplitOptions.RemoveEmptyEntries));
                Console.WriteLine(DeleteQuest(user, parts[2]));
            }

            static string DeleteQuest(User user, string owner)
            {
                if (user.Name.Length == 0)
                {
                    return "challenge";
                }

                bool allowed = user.Name == owner || user.Roles.Contains("Admin");
                return allowed ? "deleted" : "forbidden";
            }

            record User(string Name, string[] Roles);
            """,
            [
                "Handle the anonymous user first, before looking at roles or ownership.",
                "`user.Roles.Contains(\"Admin\")` compares the exact text.",
            ],
            [
                Show("ada|Player|ada\nbob|Player|ada\n|Admin|ada\n", "deleted\nforbidden\nchallenge"),
                Show("eve|Player,Admin|ada\n", "deleted"),
                Hide("mal|admin|ada\nzed||zed\n||\nann||bob\n", "forbidden\ndeleted\nchallenge\nforbidden"),
            ]),

        Task("blazor", "performance-and-deployment", "Render only the window", Difficulty.Advanced,
            """
            `Virtualize` renders the rows you can see plus a few extra. Work out that window yourself
            (a simplified model of the idea, not Blazor's exact code).

            Each input line is `total itemSize height scrollTop overscan`, in pixels where it applies. Rows are
            numbered from 0.

            - The first visible row is the one at pixel `scrollTop`.
            - The last visible row is the one at pixel `scrollTop + height - 1`.
            - Add `overscan` rows on both sides, but stay within `0` and `total - 1`.

            Print `first..last (count of total)`:

            ```text
            1000 50 400 500 2   ->  8..19 (12 of 1000)
            ```
            """,
            """
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                int[] n = line.Split(' ').Select(int.Parse).ToArray();
                Console.WriteLine(Window(total: n[0], itemSize: n[1], height: n[2], scrollTop: n[3], overscan: n[4]));
            }

            static string Window(int total, int itemSize, int height, int scrollTop, int overscan) =>
                $"0..{total - 1} ({total} of {total})";
            """,
            """
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                int[] n = line.Split(' ').Select(int.Parse).ToArray();
                Console.WriteLine(Window(total: n[0], itemSize: n[1], height: n[2], scrollTop: n[3], overscan: n[4]));
            }

            static string Window(int total, int itemSize, int height, int scrollTop, int overscan)
            {
                int first = Math.Max(0, scrollTop / itemSize - overscan);
                int last = Math.Min(total - 1, (scrollTop + height - 1) / itemSize + overscan);
                return $"{first}..{last} ({last - first + 1} of {total})";
            }
            """,
            [
                "Integer division gives the row at a pixel: `scrollTop / itemSize`.",
                "`Math.Max(0, ...)` and `Math.Min(total - 1, ...)` keep the window inside the list.",
                "The count includes both ends: `last - first + 1`.",
            ],
            [
                Show("1000 50 400 500 2\n", "8..19 (12 of 1000)"),
                Show("100000 32 320 0 3\n", "0..12 (13 of 100000)"),
                Hide("20 50 400 600 3\n5 50 400 0 1\n1000 50 400 525 0\n", "9..19 (11 of 20)\n0..4 (5 of 5)\n10..18 (9 of 1000)"),
            ]),
    ];
}
