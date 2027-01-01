using CodeQuest.Core.Entities;
using CodeQuest.Core.Learning;

namespace CodeQuest.Infrastructure.Data;

/// <summary>
/// One knowledge check per lesson, keyed by "track-slug/lesson-slug". Each question has a hint
/// (shown after a wrong answer) and an explanation (shown once answered). Facts follow the official
/// docs: docs.python.org, learn.microsoft.com and MDN.
/// </summary>
internal static partial class QuestionBank
{
    public static IReadOnlyDictionary<string, Question> Create()
    {
        var bank = Write().Concat(SecurityFoundations()).Concat(SecurityWeb()).Concat(SecurityWeb2()).Concat(SecurityPro())
            .Concat(MachineLearning1()).Concat(MachineLearning2()).Concat(MachineLearning3()).Concat(MachineLearning4()).Concat(Algorithms()).Concat(Architecture()).Concat(Sql()).Concat(Networking()).Concat(JavaScript()).Concat(HtmlCss()).Concat(React()).Concat(GitDockerCloud())
            .ToDictionary();
        foreach (var track in new[] { "python", "csharp", "blazor", "rest-apis", "cybersecurity", "machine-learning" })
        {
            foreach (var lesson in Deep.DeepLesson.For(track))
            {
                bank.Add($"{track}/{lesson.Slug}", lesson.Question);
            }
        }

        foreach (var (key, question) in bank)
        {
            (question.Options, question.CorrectIndex) = AnswerOrder.Arrange(key, question.Options, question.CorrectIndex);
        }

        return bank;
    }

    /// <summary>The questions as written, before the right answers are spread over A to D.</summary>
    private static Dictionary<string, Question> Write() => new()
    {
        // ---------- Python ----------
        ["python/hello-python"] = Q(
            "What does this program print?",
            """print("Hello", "Python")""",
            ["Hello Python", "HelloPython", "Hello, Python", "An error: print takes one argument"], 0,
            "print() accepts many arguments. What does it put between them?",
            "print() joins its arguments with sep, which defaults to a single space, then adds a newline."),
        ["python/variables-and-types"] = Q(
            "What is the type of the result?",
            "result = 3 / 2",
            ["int", "float", "str", "It raises a TypeError"], 1,
            "In Python 3, the / operator is 'true division'.",
            "/ always returns a float (1.5 here). Use // for floor division, which gives the int 1."),
        ["python/strings-and-f-strings"] = Q(
            "What does this print?",
            "name = \"Ada\"\nprint(f\"{name[::-1]}!\")",
            ["Ada!", "adA!", "A!", "{name[::-1]}!"], 1,
            "A slice is [start:stop:step]. What does a step of -1 do?",
            "The f-string evaluates the expression inside {}. name[::-1] slices with step -1, which reverses the string."),
        ["python/making-decisions"] = Q(
            "What does this print?",
            "count = 0\nif count:\n    print(\"items\")\nelse:\n    print(\"empty\")",
            ["items", "empty", "Nothing", "A SyntaxError"], 1,
            "if doesn't need a comparison. Think about which values count as 'falsy'.",
            "0 is falsy, as are None, empty strings and empty collections, so the else branch runs."),
        ["python/loops"] = Q(
            "What list does this produce?",
            "list(range(1, 10, 3))",
            ["[1, 4, 7]", "[1, 4, 7, 10]", "[3, 6, 9]", "[1, 3, 6, 9]"], 0,
            "range(start, stop, step): is stop included?",
            "range starts at 1 and steps by 3, stopping before 10, so it yields 1, 4, 7."),
        ["python/functions"] = Q(
            "What does this print?",
            "def greet(name=\"world\"):\n    return f\"Hello, {name}!\"\n\nprint(greet())",
            ["Hello, world!", "Hello, name!", "None", "A TypeError: missing argument"], 0,
            "The parameter has a default value.",
            "Calling greet() without an argument uses the default \"world\", and the function returns the formatted string."),
        ["python/lists-and-tuples"] = Q(
            "Which line raises an error?",
            "point = (3, 4)",
            ["point[0]", "len(point)", "point[0] = 5", "point + (5,)"], 2,
            "Can a tuple be changed after it is created?",
            "Tuples are immutable, so item assignment raises a TypeError. Concatenation works because it creates a new tuple."),
        ["python/dictionaries-and-sets"] = Q(
            "What does this print?",
            "print(len({1, 2, 2, 3, 3, 3}))",
            ["6", "3", "1", "It raises a TypeError"], 1,
            "Curly braces without key: value pairs make a set.",
            "A set keeps only unique values, so {1, 2, 2, 3, 3, 3} is {1, 2, 3}, which has 3 items."),
        ["python/comprehensions"] = Q(
            "What does this list comprehension produce?",
            "[n * n for n in range(5) if n % 2 == 0]",
            ["[0, 4, 16]", "[0, 1, 4, 9, 16]", "[4, 16]", "[1, 9]"], 0,
            "The if clause filters n before it is squared. Which n in 0..4 are even?",
            "range(5) gives 0 to 4. The even ones are 0, 2 and 4, and their squares are 0, 4 and 16."),
        ["python/errors-and-exceptions"] = Q(
            "Which exception does this raise?",
            "int(\"abc\")",
            ["TypeError", "ValueError", "SyntaxError", "KeyError"], 1,
            "The argument has the right type (a str), but the wrong content.",
            "int() raises ValueError when given a string that isn't a valid integer literal. TypeError is for the wrong type, such as int([1])."),
        ["python/classes"] = Q(
            "Which decorator generates __init__ and __repr__ for a class from its annotated fields?",
            "class Point:\n    x: int\n    y: int",
            ["@property", "@staticmethod", "@dataclass", "@classmethod"], 2,
            "It comes from a standard-library module that shares its name.",
            "@dataclass (from the dataclasses module) generates __init__, __repr__ and __eq__ from the class's type-annotated fields."),
        ["python/testing-with-pytest"] = Q(
            "By default, which functions does pytest collect as tests?",
            null,
            ["Any function that contains assert", "Functions named test_* in files named test_*.py or *_test.py",
             "Only functions decorated with @pytest.test", "Every function in the project"], 1,
            "pytest relies on naming conventions.",
            "pytest discovers test_*.py and *_test.py files and collects test-prefixed functions (and test methods in Test-prefixed classes)."),

        // ---------- C# ----------
        ["csharp/hello-csharp"] = Q(
            "What does this top-level program print?",
            "Console.WriteLine($\"2 + 2 = {2 + 2}\");",
            ["2 + 2 = 4", "2 + 2 = {2 + 2}", "4", "It doesn't compile without a Main method"], 0,
            "The $ makes this an interpolated string.",
            "Expressions inside {} in an interpolated string are evaluated. Top-level statements mean no explicit Main is needed."),
        ["csharp/types-and-variables"] = Q(
            "Which of these is a value type?",
            null,
            ["string", "int[]", "List<int>", "int"], 3,
            "Value types are structs and enums. Arrays and classes are reference types.",
            "int is an alias for System.Int32, a struct. string, arrays and List<T> are all reference types."),
        ["csharp/control-flow"] = Q(
            "What is the value of size?",
            "var size = 7 switch\n{\n    < 5 => \"small\",\n    < 10 => \"medium\",\n    _ => \"large\",\n};",
            ["\"small\"", "\"medium\"", "\"large\"", "It doesn't compile"], 1,
            "Switch expression arms are checked top to bottom, and the first match wins.",
            "7 isn't < 5, but it is < 10, so the relational pattern < 10 matches and the result is \"medium\"."),
        ["csharp/methods"] = Q(
            "What does Add(5) return?",
            "static int Add(int a, int b = 10) => a + b;",
            ["5", "10", "15", "It doesn't compile: b is required"], 2,
            "b is an optional parameter with a default value.",
            "When b is omitted, its default of 10 is used, so the result is 5 + 10 = 15."),
        ["csharp/classes-and-records"] = Q(
            "What does this print?",
            "record Point(int X, int Y);\n\nConsole.WriteLine(new Point(1, 2) == new Point(1, 2));",
            ["True", "False", "It doesn't compile", "It throws at runtime"], 0,
            "Records compare differently from ordinary classes.",
            "Records have value-based equality: two records are equal when their members are equal. Two class instances would only be equal if they were the same object."),
        ["csharp/collections"] = Q(
            "You need to look up products by their id, fast. Which collection fits best?",
            null,
            ["List<Product>", "Dictionary<int, Product>", "Queue<Product>", "Product[]"], 1,
            "Which collection is built for key-based lookup?",
            "Dictionary<TKey, TValue> looks values up by key in roughly constant time. A list or array has to be searched item by item."),
        ["csharp/linq"] = Q(
            "Which values does this query produce?",
            "int[] numbers = [1, 2, 3, 4, 5, 6];\nvar result = numbers.Where(n => n % 2 == 0).Select(n => n * 10);",
            ["10, 30, 50", "20, 40, 60", "2, 4, 6", "10, 20, 30, 40, 50, 60"], 1,
            "Where filters first, then Select transforms what's left.",
            "Where keeps 2, 4 and 6, and Select multiplies each by 10, giving 20, 40 and 60."),
        ["csharp/generics"] = Q(
            "What does the constraint let you do inside Max?",
            "static T Max<T>(T a, T b) where T : IComparable<T>\n    => /* ... */;",
            ["Call a.CompareTo(b)", "Use the > operator on a and b", "Create a new T()", "Pass null for a or b"], 0,
            "A constraint promises the compiler that T implements something.",
            "where T : IComparable<T> guarantees T has CompareTo, so Max can compare its arguments. Operators like > need a different constraint, and new() needs a new() constraint."),
        ["csharp/async-await"] = Q(
            "What does await do inside an async method?",
            "var text = await File.ReadAllTextAsync(\"notes.txt\");",
            ["Blocks the thread until the file is read", "Starts a new thread to read the file",
             "Suspends the method without blocking the thread, then resumes when the task completes", "Ignores the task and continues immediately"], 2,
            "The point of async I/O is to free the thread while waiting.",
            "await yields control to the caller while the task is incomplete and resumes the method when it finishes, without blocking a thread."),
        ["csharp/dependency-injection"] = Q(
            "In ASP.NET Core, which lifetime gives one instance per HTTP request?",
            "builder.Services.Add???<IOrderService, OrderService>();",
            ["AddSingleton", "AddScoped", "AddTransient", "AddStatic"], 1,
            "A request creates a scope.",
            "Scoped services are created once per scope, and ASP.NET Core creates a scope per request. Singleton is one for the app; transient is new every time it's resolved."),

        // ---------- Blazor ----------
        ["blazor/first-component"] = Q(
            "How do you declare a component parameter called Title?",
            null,
            ["@param string Title", "[Parameter] public string Title { get; set; }", "public string Title;", "[Inject] public string Title { get; set; }"], 1,
            "Parameters are public properties marked with an attribute.",
            "Component parameters are public properties with the [Parameter] attribute. [Inject] is for services, not parameters."),
        ["blazor/data-binding"] = Q(
            "By default, when does @bind on an <input> update the bound field?",
            "<input @bind=\"name\" />",
            ["On every keystroke", "When the input's change event fires (usually when it loses focus)", "Only when the form is submitted", "Never: it's one-way"], 1,
            "Which DOM event does @bind listen to unless you say otherwise?",
            "@bind uses the onchange event by default. Add @bind:event=\"oninput\" to update on every keystroke."),
        ["blazor/routing"] = Q(
            "What does :int do in this route?",
            "@page \"/heroes/{Id:int}\"",
            ["Converts any text to a number", "Only matches when the segment is an integer", "Makes the parameter optional", "Sets a default value"], 1,
            "It's a route constraint.",
            "Route constraints restrict matching: /heroes/42 matches, /heroes/ada doesn't (and falls through to other routes or Not Found)."),
        ["blazor/forms-and-validation"] = Q(
            "Inside an EditForm, which component turns on data annotations validation?",
            null,
            ["<ValidationSummary />", "<DataAnnotationsValidator />", "<InputText />", "<FormValidator />"], 1,
            "One component shows messages; another one actually validates.",
            "<DataAnnotationsValidator /> validates the model using attributes like [Required]. <ValidationSummary /> only displays the messages."),
        ["blazor/services-and-di"] = Q(
            "How do you get a registered service inside a .razor component?",
            null,
            ["@inject WeatherService Weather", "@using WeatherService", "@service Weather", "var weather = new WeatherService();"], 0,
            "Razor has a directive for dependency injection.",
            "The @inject directive asks the DI container for the service and exposes it as a property. Creating it with new bypasses DI."),
        ["blazor/render-modes"] = Q(
            "Which render mode runs a component's interactivity in the browser on WebAssembly?",
            null,
            ["InteractiveServer", "InteractiveWebAssembly", "Static server-side rendering", "Streaming rendering"], 1,
            "One mode keeps a SignalR connection to the server; another downloads the .NET runtime to the browser.",
            "InteractiveWebAssembly runs the component in the browser. InteractiveServer handles UI events on the server over a SignalR circuit."),
        ["blazor/js-interop"] = Q(
            "How does .NET code call a JavaScript function in Blazor?",
            null,
            ["IJSRuntime.InvokeAsync<T>(\"functionName\", args)", "[JSInvokable] on the C# method", "window.dotnet(\"functionName\")", "@js functionName()"], 0,
            "You inject a runtime service for this.",
            "Inject IJSRuntime and call InvokeAsync or InvokeVoidAsync. [JSInvokable] is the other direction: it lets JavaScript call .NET."),

        // ---------- REST APIs ----------
        ["rest-apis/how-http-works"] = Q(
            "Which part of an HTTP request carries metadata such as Content-Type and Authorization?",
            null,
            ["The method", "The headers", "The status line", "The URL path"], 1,
            "They are name: value pairs sent before the body.",
            "Headers carry metadata about the request or response. The method says what to do, and the path says which resource."),
        ["rest-apis/methods-and-status-codes"] = Q(
            "A POST request successfully created a new resource. Which status code fits best?",
            null,
            ["200 OK", "201 Created", "204 No Content", "302 Found"], 1,
            "There's a 2xx code that specifically means 'something new exists now'.",
            "201 Created means a new resource was created, usually with a Location header pointing to it."),
        ["rest-apis/first-minimal-api"] = Q(
            "What does GET /hello/Ada return?",
            "app.MapGet(\"/hello/{name}\", (string name) => $\"Hello {name}\");",
            ["200 with \"Hello Ada\"", "200 with \"Hello {name}\"", "404 Not Found", "405 Method Not Allowed"], 0,
            "Route parameters bind to handler parameters with the same name.",
            "{name} in the route binds to the name parameter, and returning a string sends it as text/plain with 200 OK."),
        ["rest-apis/dtos-and-validation"] = Q(
            "A client sends a request body that fails validation. What status code should the API return?",
            null,
            ["400 Bad Request", "401 Unauthorized", "404 Not Found", "500 Internal Server Error"], 0,
            "The problem is in the client's request, not the server.",
            "400 Bad Request tells the client its input was invalid. ASP.NET Core returns it with a validation problem-details body listing the errors."),
        ["rest-apis/openapi"] = Q(
            "What is an OpenAPI document?",
            null,
            ["A license that makes an API free to use", "A machine-readable description of an API's endpoints, parameters and responses",
             "A database of public APIs", "A testing framework for HTTP"], 1,
            "Tools read it to generate docs, clients and tests.",
            "An OpenAPI document describes an HTTP API in a standard JSON or YAML format, so tools can generate documentation, clients and tests from it."),
        ["rest-apis/jwt-auth"] = Q(
            "How does a client usually send a JWT access token to an API?",
            null,
            ["In the query string: ?token=...", "In the Authorization header: Bearer <token>", "In the request body", "In the User-Agent header"], 1,
            "It's a standard header with a scheme name in front of the token.",
            "Access tokens go in the Authorization header using the Bearer scheme. Query strings end up in logs, so they're a poor place for secrets."),
        ["rest-apis/pagination-and-versioning"] = Q(
            "You must make a breaking change to an endpoint that existing clients use. What's the safest approach?",
            null,
            ["Change it in place and tell clients to update", "Ship the change as a new version (for example /v2) and keep v1 working for now",
             "Return 500 to old clients", "Remove the endpoint"], 1,
            "Existing clients shouldn't break overnight.",
            "Versioning lets new clients adopt the change while old clients keep working until v1 is deprecated and retired."),
    };

    internal static Question Q(string prompt, string? code, string[] options, int correct, string hint, string explanation) => new()
    {
        Prompt = prompt,
        Code = code,
        Options = [.. options],
        CorrectIndex = correct,
        Hint = hint,
        Explanation = explanation,
    };
}
