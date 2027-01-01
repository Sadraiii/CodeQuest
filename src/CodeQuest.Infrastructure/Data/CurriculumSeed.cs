using CodeQuest.Core.Entities;
using CodeQuest.Infrastructure.Data.Deep;

namespace CodeQuest.Infrastructure.Data;

/// <summary>
/// The curriculum outline: tracks and lessons with their summary and reward. Each lesson's notes live
/// in <c>Content/Lessons/&lt;track&gt;/&lt;lesson&gt;.md</c> and its trial question in <see cref="QuestionBank"/>.
/// </summary>
internal static class CurriculumSeed
{
    public static IReadOnlyList<Track> CreateTracks() =>
    [
        Track(1, "python", "Python", "var(--python)", "python", "Serpent Woods", "A forest where every path is indented four spaces.",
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

        Track(2, "csharp", "C#", "var(--csharp)", "csharp", "Sharp Citadel", "A citadel where the compiler checks everyone at the door.",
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

        Track(3, "blazor", "Blazor", "var(--blazor)", "blazor", "Ember Forge", "A forge where pages are made one component at a time.",
            "Build interactive web UI with C# and Razor components.",
            "Build web apps with Blazor: components, data binding, forms and validation, routing, dependency injection, state, render modes and JS interop.",
            ("first-component", "Your First Component", "Razor syntax, parameters and rendering a component.", Difficulty.Beginner),
            ("data-binding", "Data Binding & Events", "@bind, event handlers and re-rendering.", Difficulty.Beginner),
            ("routing", "Routing & Navigation", "@page routes, route parameters and NavigationManager.", Difficulty.Beginner),
            ("forms-and-validation", "Forms & Validation", "EditForm, input components and data annotations.", Difficulty.Intermediate),
            ("services-and-di", "Services & DI", "Inject services into components and choose lifetimes.", Difficulty.Intermediate),
            ("render-modes", "Render Modes", "Static SSR, Interactive Server, WebAssembly and Auto.", Difficulty.Advanced),
            ("js-interop", "JavaScript Interop", "Call JavaScript from .NET and .NET from JavaScript.", Difficulty.Advanced)),

        Track(4, "rest-apis", "REST APIs", "var(--rest-apis)", "api", "Gateway Plains", "Open roads where every request hopes for a 200.",
            "Design, build and test HTTP APIs with ASP.NET Core.",
            "Understand HTTP and build REST APIs with ASP.NET Core: resources, methods and status codes, minimal APIs, DTOs and validation, auth with JWT, OpenAPI and testing.",
            ("how-http-works", "How HTTP Works", "Requests, responses, headers and the request/response cycle.", Difficulty.Beginner),
            ("methods-and-status-codes", "Methods & Status Codes", "GET, POST, PUT, PATCH, DELETE and what 2xx/4xx/5xx mean.", Difficulty.Beginner),
            ("first-minimal-api", "Your First Minimal API", "Map endpoints with MapGet and MapPost in ASP.NET Core.", Difficulty.Beginner),
            ("dtos-and-validation", "DTOs & Validation", "Shape requests and responses and reject bad input.", Difficulty.Intermediate),
            ("openapi", "Describing APIs with OpenAPI", "Generate an OpenAPI document and explore your API.", Difficulty.Intermediate),
            ("jwt-auth", "Authentication with JWT", "Protect endpoints with bearer tokens.", Difficulty.Advanced),
            ("pagination-and-versioning", "Pagination & Versioning", "Return large collections in pages and evolve an API safely.", Difficulty.Advanced)),

        Track(5, "cybersecurity", "Cybersecurity", "var(--cybersecurity)", "shield", "Lantern Keep", "Nothing a client sends gets in here unchecked.",
            "Find, prove, fix and report security flaws, with permission.",
            "Go from web requests and networking to web security, a testing method, infrastructure and a written, authorized assessment. All attack practice stays on your own machines.",
            ("never-trust-the-client", "Never Trust the Client", "A server can't control what a client sends, so it has to check.", Difficulty.Beginner),
            ("how-machines-talk", "How Machines Talk", "DNS, TCP/IP, ports, TLS and firewalls.", Difficulty.Beginner),
            ("linux-and-windows", "Linux & Windows Basics", "Users, permissions, processes and services on both systems.", Difficulty.Beginner),
            ("threat-modelling", "Threat Modelling & Your Lab", "Ask what can go wrong, and build a safe place to try it.", Difficulty.Beginner),
            ("access-control", "Broken Access Control", "Check who may do what, on the server, for every object.", Difficulty.Intermediate),
            ("authentication", "Authentication & Sessions", "Passwords, sessions and tokens done properly.", Difficulty.Intermediate),
            ("sql-injection", "SQL Injection & Safe Data", "Keep data out of your commands and design the database to limit damage.", Difficulty.Intermediate),
            ("xss-and-csrf", "XSS & CSRF", "Stop pages running an attacker's script or sending forged requests.", Difficulty.Intermediate),
            ("misconfiguration-and-review", "Misconfiguration & Code Review", "Unsafe settings, risky dependencies, silent logs and how to spot them.", Difficulty.Intermediate),
            ("testing-method", "A Testing Method", "Reconnaissance, scanning and manual checks on a target you may test.", Difficulty.Intermediate),
            ("hardening-and-privilege", "Hardening & Privilege", "Shrink what an attacker can reach and what they can become.", Difficulty.Advanced),
            ("identity-and-networks", "Identity & Network Defence", "Active Directory, segmentation, cloud basics and logs.", Difficulty.Advanced),
            ("authorized-assessment", "The Authorized Assessment", "Permission, scope, risk rating, reporting and retesting.", Difficulty.Advanced)),
        Track(6, "machine-learning", "Machine Learning", "var(--machine-learning)", "sparkles", "Oracle Observatory", "Fit a line to the stars you've seen, then guess the next one.",
            "Teach programs to learn from data, from first principles in Python.",
            "Understand how machines learn: data and splits, nearest neighbours, regression, gradient descent, classification, evaluation, trees, clustering and neural networks, written from scratch in Python and compared with scikit-learn.",
            ("what-is-machine-learning", "What Is Machine Learning?", "Features, labels, and learning a rule from examples.", Difficulty.Beginner),
            ("data-and-splits", "Data & Train/Test Splits", "Hold data back to measure a model honestly, and avoid leakage.", Difficulty.Beginner),
            ("nearest-neighbours", "Nearest Neighbours", "Classify by distance to the closest known examples.", Difficulty.Beginner),
            ("linear-regression", "Linear Regression", "Fit a line and measure how wrong it is.", Difficulty.Intermediate),
            ("gradient-descent", "Gradient Descent", "Improve a model one small step downhill at a time.", Difficulty.Intermediate),
            ("logistic-regression", "Logistic Regression", "Turn a score into a probability and a decision.", Difficulty.Intermediate),
            ("measuring-models", "Measuring Models", "Accuracy, precision, recall and the confusion matrix.", Difficulty.Intermediate),
            ("overfitting", "Overfitting & Regularisation", "Tell memorising from learning, and rein a model in.", Difficulty.Intermediate),
            ("decision-trees", "Decision Trees", "Split data with questions that make groups purer.", Difficulty.Advanced),
            ("k-means-clustering", "k-means Clustering", "Find groups in data that has no labels.", Difficulty.Advanced),
            ("neural-networks", "Neural Networks", "Neurons, layers, activations and a forward pass.", Difficulty.Advanced),
            ("machine-learning-in-practice", "ML in Practice", "Pipelines, bias, drift and using models responsibly.", Difficulty.Advanced)),
        Track(7, "algorithms", "Algorithms", "var(--algorithms)", "layers", "Clockwork Labyrinth", "Many paths lead out. Only some get there in time.",
            "Learn the data structures and algorithms that make programs fast.",
            "Count how running time grows, then master arrays, searching, sorting, hashing, stacks, queues, linked lists, recursion, trees, heaps, graphs, shortest paths and dynamic programming, in Python and C#.",
            ("counting-steps", "Counting Steps", "See how running time grows, and name it with Big O.", Difficulty.Beginner),
            ("arrays-and-lists", "Arrays & Lists", "Know what is cheap and what is expensive in a list.", Difficulty.Beginner),
            ("searching", "Searching", "Linear and binary search.", Difficulty.Beginner),
            ("sorting", "Sorting", "Simple sorts, merge sort and quicksort.", Difficulty.Intermediate),
            ("hashing", "Hashing", "Look things up at once with dictionaries and sets.", Difficulty.Intermediate),
            ("stacks-and-queues", "Stacks & Queues", "Last in, first out, or first in, first out.", Difficulty.Intermediate),
            ("linked-lists", "Linked Lists", "Chains of nodes that are cheap to splice.", Difficulty.Intermediate),
            ("recursion", "Recursion", "Solve a problem with smaller copies of itself.", Difficulty.Intermediate),
            ("trees", "Trees", "Binary search trees and how to walk them.", Difficulty.Intermediate),
            ("heaps", "Heaps", "Always get the smallest next.", Difficulty.Intermediate),
            ("graph-search", "Graph Search", "Breadth-first and depth-first search.", Difficulty.Advanced),
            ("shortest-paths", "Shortest Paths", "Dijkstra's algorithm on weighted graphs.", Difficulty.Advanced),
            ("greedy-and-dynamic-programming", "Greedy & Dynamic Programming", "Take the best now, or remember answers.", Difficulty.Advanced)),
        Track(8, "architecture", "Architecture", "var(--architecture)", "layers", "Keystone Halls", "Good walls are the ones you can move.",
            "Learn to shape software so it can keep changing.",
            "Start with coupling and cohesion, then layers, dependency inversion, ports and adapters, domain models, events, services, failure, caching and decision records, with refactoring tasks in Python.",
            ("what-is-architecture", "What Is Architecture?", "Decisions that are costly to change, and their trade-offs.", Difficulty.Beginner),
            ("coupling-and-cohesion", "Coupling & Cohesion", "Keep what changes together in one place.", Difficulty.Beginner),
            ("information-hiding", "Information Hiding", "Small interfaces around changeable decisions.", Difficulty.Beginner),
            ("layers", "Layers", "Presentation, domain and data, with rules in the middle.", Difficulty.Intermediate),
            ("dependency-inversion", "Dependency Inversion", "Depend on contracts, and hand collaborators in.", Difficulty.Intermediate),
            ("ports-and-adapters", "Ports & Adapters", "Rules in the middle, technology at the edge.", Difficulty.Intermediate),
            ("domain-modelling", "Domain Modelling", "Names, values, entities and invariants.", Difficulty.Intermediate),
            ("events", "Events", "Say what happened and let others react.", Difficulty.Intermediate),
            ("commands-and-queries", "Commands & Queries", "Ask or change, not both, and CQRS.", Difficulty.Intermediate),
            ("monoliths-and-services", "Monoliths & Services", "One program or many, and where to draw borders.", Difficulty.Advanced),
            ("designing-for-failure", "Designing for Failure", "Timeouts, retries, idempotency and circuit breakers.", Difficulty.Advanced),
            ("caching-and-scaling", "Caching & Scaling", "Stateless servers and keeping copies honest.", Difficulty.Advanced),
            ("decisions-and-change", "Decisions & Change", "Decision records, small steps and safety nets.", Difficulty.Advanced)),
        Track(9, "networking", "Networking", "var(--networking)", "layers", "Signal Isles", "Every message arrives, if you know the way.",
            "Learn how data finds its way from one computer to another.",
            "Unwrap layers, work with addresses and subnets, follow frames and routes, and understand UDP, TCP, DNS, DHCP and NAT, all on a simulated network in Python.",
            ("layers-and-encapsulation", "Layers & Encapsulation", "See how a message is wrapped in headers on its way out, and unwrapped on its way in.", Difficulty.Beginner),
            ("bits-and-addresses", "Bits & Addresses", "Read an IPv4 address as the 32 bits it really is.", Difficulty.Beginner),
            ("subnets-and-cidr", "Subnets & CIDR", "Split an address into its network part and its host part.", Difficulty.Intermediate),
            ("subnetting-a-network", "Subnetting a Network", "Cut one address block into smaller ones that fit each team.", Difficulty.Intermediate),
            ("ethernet-and-arp", "Ethernet, Switches & ARP", "Follow a frame across the local network, from MAC address to switch port.", Difficulty.Intermediate),
            ("routing", "Routing", "Pick the next hop with the longest matching prefix.", Difficulty.Intermediate),
            ("ipv6", "IPv6", "Read and shorten the much longer addresses of IPv6.", Difficulty.Intermediate),
            ("udp-and-ports", "UDP & Ports", "See how ports hand each message to the right program, and what UDP leaves out.", Difficulty.Intermediate),
            ("tcp-connections", "TCP Connections", "Open and close a connection, one flag at a time.", Difficulty.Intermediate),
            ("reliable-delivery", "Reliable Delivery", "Number the bytes, acknowledge them and put the pieces back in order.", Difficulty.Advanced),
            ("dns", "DNS", "Turn a name into an address, one record at a time.", Difficulty.Intermediate),
            ("dhcp-and-nat", "DHCP & NAT", "Get an address automatically, and share one public address between many devices.", Difficulty.Advanced),
            ("troubleshooting", "Troubleshooting", "Find where a connection breaks, one layer at a time.", Difficulty.Advanced)),
        Track(11, "git-docker-cloud", "Git, Docker & Cloud", "var(--git-docker-cloud)", "layers", "Cloud Harbour", "Every crate is labelled, so any ship can carry it.",
            "Keep history, pack programs and run them somewhere else.",
            "The theory of version control with Git, containers with Docker and running software in the cloud: lessons, questions and a boss. The lessons have no code tasks.",
            ("what-git-remembers", "What Git Remembers", "Commits, the repository and the history.", Difficulty.Beginner),
            ("staging-and-committing", "Staging & Committing", "Choose what goes into a commit, and what stays out.", Difficulty.Beginner),
            ("branches", "Branches", "Try things without disturbing what works.", Difficulty.Beginner),
            ("merging-and-conflicts", "Merging & Conflicts", "Bring work together and settle disagreements.", Difficulty.Intermediate),
            ("remotes-and-pull-requests", "Remotes & Pull Requests", "Share commits and have them reviewed.", Difficulty.Intermediate),
            ("undoing-changes", "Undoing Changes", "Restore, revert and amend without losing others' work.", Difficulty.Intermediate),
            ("containers-and-images", "Containers & Images", "Pack a program with what it needs.", Difficulty.Beginner),
            ("dockerfiles", "Dockerfiles", "Write the recipe for an image.", Difficulty.Intermediate),
            ("ports-and-volumes", "Ports, Volumes & Settings", "Reach a container, keep its data and configure it.", Difficulty.Intermediate),
            ("docker-compose", "Docker Compose", "Run an app made of several containers.", Difficulty.Intermediate),
            ("cloud-service-models", "The Cloud", "Service models, shared responsibility, regions and zones.", Difficulty.Beginner),
            ("continuous-delivery", "Continuous Delivery", "Test and release changes automatically.", Difficulty.Advanced),
            ("running-in-production", "Running in Production", "Scaling, monitoring, access and cost.", Difficulty.Advanced)),
    ];

    private static Track Track(
        int id, string slug, string name, string color, string icon, string region, string regionLore, string tagline, string description,
        params (string Slug, string Title, string Summary, Difficulty Difficulty)[] lessons)
    {
        var track = new Track
        {
            Id = id,
            Slug = slug,
            Name = name,
            AccentColor = color,
            Icon = icon,
            Region = region,
            RegionLore = regionLore,
            Tagline = tagline,
            Description = description,
            SortOrder = id,
        };

        var all = lessons.Concat(DeepLesson.For(slug).Select(d => (d.Slug, d.Title, d.Summary, d.Difficulty))).ToList();
        for (var i = 0; i < all.Count; i++)
        {
            var (lessonSlug, title, summary, difficulty) = all[i];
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
