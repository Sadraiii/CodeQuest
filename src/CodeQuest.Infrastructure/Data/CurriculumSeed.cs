using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

/// <summary>
/// The starting curriculum outline. Lesson content (explanations, exercises) arrives in the
/// learning-engine and curriculum phases; for now each lesson has a title, summary and reward.
/// </summary>
internal static class CurriculumSeed
{
    public static IReadOnlyList<Track> CreateTracks() =>
    [
        Track(1, "python", "Python", "#facc15", "python",
            "From your first print() to idiomatic, tested Python.",
            "Learn Python by writing real code: values and control flow first, then functions, data structures, errors, classes and testing.",
            ("hello-python", "Hello, Python", "Run your first program and learn how Python reads your code.", Difficulty.Beginner),
            ("variables-and-types", "Variables & Types", "Store values in names and meet int, float, str and bool.", Difficulty.Beginner),
            ("strings-and-f-strings", "Strings & f-strings", "Slice, search and format text with f-strings.", Difficulty.Beginner),
            ("making-decisions", "Making Decisions", "Branch with if, elif and else, and combine conditions.", Difficulty.Beginner),
            ("loops", "Loops", "Repeat work with for and while, range() and break/continue.", Difficulty.Beginner),
            ("functions", "Functions", "Package logic with def, parameters, return values and defaults.", Difficulty.Beginner),
            ("lists-and-tuples", "Lists & Tuples", "Group values, index them and loop over them.", Difficulty.Beginner),
            ("dictionaries-and-sets", "Dictionaries & Sets", "Look things up by key and keep unique values.", Difficulty.Intermediate),
            ("comprehensions", "Comprehensions", "Build lists, dicts and sets in a single readable expression.", Difficulty.Intermediate),
            ("errors-and-exceptions", "Errors & Exceptions", "Read tracebacks, raise errors and handle them with try/except.", Difficulty.Intermediate),
            ("classes", "Classes & Objects", "Model things with classes, methods and dataclasses.", Difficulty.Intermediate),
            ("testing-with-pytest", "Testing with pytest", "Prove your code works with small, fast tests.", Difficulty.Advanced)),

        Track(2, "csharp", "C#", "#a78bfa", "csharp",
            "Modern C# on .NET, from types to async and LINQ.",
            "Write modern C#: types and control flow, classes and records, collections and LINQ, generics, async/await, dependency injection and testing.",
            ("hello-csharp", "Hello, C#", "Top-level statements, Console output and how a .NET program runs.", Difficulty.Beginner),
            ("types-and-variables", "Types & Variables", "Value vs reference types, var, and nullable reference types.", Difficulty.Beginner),
            ("control-flow", "Control Flow", "if, switch expressions and pattern matching.", Difficulty.Beginner),
            ("methods", "Methods", "Parameters, return values, overloads and expression-bodied members.", Difficulty.Beginner),
            ("classes-and-records", "Classes & Records", "Encapsulate state with classes; model data with records.", Difficulty.Beginner),
            ("collections", "Collections", "List<T>, Dictionary<TKey,TValue> and when to use each.", Difficulty.Intermediate),
            ("linq", "LINQ", "Query collections with Where, Select, GroupBy and friends.", Difficulty.Intermediate),
            ("generics", "Generics", "Write reusable, type-safe code with generic types and constraints.", Difficulty.Intermediate),
            ("async-await", "Async & Await", "Do I/O without blocking using Task, async and await.", Difficulty.Advanced),
            ("dependency-injection", "Dependency Injection", "Wire services together with Microsoft.Extensions.DependencyInjection.", Difficulty.Advanced)),

        Track(3, "blazor", "Blazor", "#f472b6", "blazor",
            "Build interactive web UI with C# and Razor components.",
            "Build web apps with Blazor: components, data binding, forms and validation, routing, dependency injection, state, render modes and JS interop.",
            ("first-component", "Your First Component", "Razor syntax, parameters and rendering a component.", Difficulty.Beginner),
            ("data-binding", "Data Binding & Events", "@bind, event handlers and re-rendering.", Difficulty.Beginner),
            ("routing", "Routing & Navigation", "@page routes, route parameters and NavigationManager.", Difficulty.Beginner),
            ("forms-and-validation", "Forms & Validation", "EditForm, input components and data annotations.", Difficulty.Intermediate),
            ("services-and-di", "Services & DI", "Inject services into components and choose lifetimes.", Difficulty.Intermediate),
            ("render-modes", "Render Modes", "Static SSR, Interactive Server, WebAssembly and Auto.", Difficulty.Advanced),
            ("js-interop", "JavaScript Interop", "Call JavaScript from .NET and .NET from JavaScript.", Difficulty.Advanced)),

        Track(4, "rest-apis", "REST APIs", "#34d399", "api",
            "Design, build and test HTTP APIs with ASP.NET Core.",
            "Understand HTTP and build REST APIs with ASP.NET Core: resources, methods and status codes, minimal APIs, DTOs and validation, auth with JWT, OpenAPI and testing.",
            ("how-http-works", "How HTTP Works", "Requests, responses, headers and the request/response cycle.", Difficulty.Beginner),
            ("methods-and-status-codes", "Methods & Status Codes", "GET, POST, PUT, PATCH, DELETE and what 2xx/4xx/5xx mean.", Difficulty.Beginner),
            ("first-minimal-api", "Your First Minimal API", "Map endpoints with MapGet and MapPost in ASP.NET Core.", Difficulty.Beginner),
            ("dtos-and-validation", "DTOs & Validation", "Shape requests and responses and reject bad input.", Difficulty.Intermediate),
            ("openapi", "Describing APIs with OpenAPI", "Generate an OpenAPI document and explore your API.", Difficulty.Intermediate),
            ("jwt-auth", "Authentication with JWT", "Protect endpoints with bearer tokens.", Difficulty.Advanced),
            ("pagination-and-versioning", "Pagination & Versioning", "Return large collections in pages and evolve an API safely.", Difficulty.Advanced)),
    ];

    public static IReadOnlyList<Quest> CreateQuests() =>
    [
        new() { Title = "Warm-up", Description = "Complete 1 lesson today.", Kind = QuestKind.Daily, Metric = QuestMetric.LessonsCompleted, Target = 1, XpReward = 20, Icon = "bolt" },
        new() { Title = "Double down", Description = "Complete 2 lessons today.", Kind = QuestKind.Daily, Metric = QuestMetric.LessonsCompleted, Target = 2, XpReward = 40, Icon = "layers" },
        new() { Title = "XP hunter", Description = "Earn 100 XP today.", Kind = QuestKind.Daily, Metric = QuestMetric.XpEarned, Target = 100, XpReward = 30, Icon = "star" },
        new() { Title = "Pythonista", Description = "Finish every lesson in the Python track.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 12, XpReward = 500, Icon = "trophy", TrackId = 1 },
        new() { Title = "Sharp mind", Description = "Finish every lesson in the C# track.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 10, XpReward = 500, Icon = "trophy", TrackId = 2 },
        new() { Title = "Week warrior", Description = "Practise 7 days in a row.", Kind = QuestKind.Side, Metric = QuestMetric.DaysActive, Target = 7, XpReward = 150, Icon = "flame" },
    ];

    private static Track Track(
        int id, string slug, string name, string color, string icon, string tagline, string description,
        params (string Slug, string Title, string Summary, Difficulty Difficulty)[] lessons)
    {
        var track = new Track
        {
            Id = id,
            Slug = slug,
            Name = name,
            AccentColor = color,
            Icon = icon,
            Tagline = tagline,
            Description = description,
            SortOrder = id,
        };

        for (var i = 0; i < lessons.Length; i++)
        {
            var (lessonSlug, title, summary, difficulty) = lessons[i];
            track.Lessons.Add(new Lesson
            {
                Slug = lessonSlug,
                Title = title,
                Summary = summary,
                Order = i + 1,
                Difficulty = difficulty,
                XpReward = difficulty switch
                {
                    Difficulty.Beginner => 50,
                    Difficulty.Intermediate => 75,
                    _ => 100,
                },
                EstimatedMinutes = difficulty switch
                {
                    Difficulty.Beginner => 8,
                    Difficulty.Intermediate => 12,
                    _ => 15,
                },
            });
        }

        return track;
    }
}
