using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

/// <remarks>
/// The sandbox can't open ports, so these tasks work on the pieces of an API that are plain C#:
/// reading requests, choosing status codes, handlers over a store, DTOs, documents and tokens.
/// </remarks>
public static partial class LessonExerciseCatalog
{
    private const string Token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9";

    private static IReadOnlyList<Challenge> RestApis =>
    [
        Task("rest-apis", "how-http-works", "Read the request", Difficulty.Beginner,
            """
            Here is a raw HTTP request, as a server receives it: a request line, then headers, then
            a blank line.

            ```text
            GET /heroes?page=2 HTTP/1.1
            Host: api.codequest.dev
            Accept: application/json
            ```

            Print its parts:

            ```text
            Method: GET
            Path: /heroes
            Query: page=2
            Host: api.codequest.dev
            ```

            Print `Query: (none)` when there's no `?`. Header names are case-insensitive, so `host:`
            counts too.
            """,
            """
            string[] requestLine = Console.ReadLine()!.Split(' ');
            Console.WriteLine($"Method: {requestLine[0]}");
            Console.WriteLine($"Path: {requestLine[1]}");
            """,
            """
            string[] requestLine = Console.ReadLine()!.Split(' ');
            string target = requestLine[1];
            int q = target.IndexOf('?');
            string host = "";
            string? line;
            while (!string.IsNullOrEmpty(line = Console.ReadLine()))
            {
                int colon = line.IndexOf(':');
                if (line[..colon].Trim().Equals("Host", StringComparison.OrdinalIgnoreCase))
                {
                    host = line[(colon + 1)..].Trim();
                }
            }

            Console.WriteLine($"Method: {requestLine[0]}");
            Console.WriteLine($"Path: {(q < 0 ? target : target[..q])}");
            Console.WriteLine($"Query: {(q < 0 ? "(none)" : target[(q + 1)..])}");
            Console.WriteLine($"Host: {host}");
            """,
            [
                "The request line is `METHOD target VERSION`; the target may hold a `?query`.",
                "Read header lines until you reach an empty one. Each is `Name: value`.",
                "Compare names with `StringComparison.OrdinalIgnoreCase`.",
            ],
            [
                Show("GET /heroes?page=2 HTTP/1.1\nHost: api.codequest.dev\nAccept: application/json\n\n", "Method: GET\nPath: /heroes\nQuery: page=2\nHost: api.codequest.dev"),
                Hide("DELETE /heroes/7 HTTP/1.1\naccept: */*\nhost: localhost:5275\n\n", "Method: DELETE\nPath: /heroes/7\nQuery: (none)\nHost: localhost:5275"),
            ]) with
            {
                Pieces = new(
                    """
                    string[] requestLine = Console.ReadLine()!.Split(' ');
                    string target = «requestLine[1]»;
                    int q = target.IndexOf(«'?'»);
                    string host = "";
                    string? line;
                    while (!string.IsNullOrEmpty(line = Console.ReadLine()))
                    {
                        int colon = line.IndexOf(«':'»);
                        if (line[..colon].Trim().Equals(«"Host"», StringComparison.OrdinalIgnoreCase))
                        {
                            host = line[(colon + 1)..].Trim();
                        }
                    }

                    Console.WriteLine($"Method: {«requestLine[0]»}");
                    Console.WriteLine($"Path: {(q < 0 ? target : target[..q])}");
                    Console.WriteLine($"Query: {(q < 0 ? "(none)" : target[(q + 1)..])}");
                    Console.WriteLine($"Host: {host}");
                    """,
                    "requestLine[2]", "'/'"),
            },

        Task("rest-apis", "methods-and-status-codes", "Pick the status code", Difficulty.Beginner,
            """
            Each line is a method and what happened. Print the status code a good API would return:

            | Outcome | Status |
            |---|---|
            | `ok` with `POST` | `201 Created` |
            | `ok` with `DELETE` | `204 No Content` |
            | `ok` with anything else | `200 OK` |
            | `invalid` | `400 Bad Request` |
            | `missing` | `404 Not Found` |
            | `conflict` | `409 Conflict` |
            """,
            """
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                Console.WriteLine("200 OK");
            }
            """,
            """
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                Console.WriteLine((parts[0], parts[1]) switch
                {
                    ("POST", "ok") => "201 Created",
                    ("DELETE", "ok") => "204 No Content",
                    (_, "ok") => "200 OK",
                    (_, "invalid") => "400 Bad Request",
                    (_, "missing") => "404 Not Found",
                    (_, "conflict") => "409 Conflict",
                    _ => "500 Internal Server Error",
                });
            }
            """,
            [
                "Switch on both values at once with a tuple: `(method, outcome) switch { ... }`.",
                "Put the specific cases (`(\"POST\", \"ok\")`) before the general ones (`(_, \"ok\")`).",
            ],
            [
                Show("GET ok\nPOST ok\nGET missing\n", "200 OK\n201 Created\n404 Not Found"),
                Hide("DELETE ok\nPUT ok\nPOST invalid\nPUT conflict\nDELETE missing\n", "204 No Content\n200 OK\n400 Bad Request\n409 Conflict\n404 Not Found"),
            ]) with
            {
                Pieces = new(
                    """
                    string? line;
                    while ((line = Console.ReadLine()) is not null)
                    {
                        string[] parts = line.Split(' ');
                        Console.WriteLine((parts[0], parts[1]) switch
                        {
                            «("POST", "ok")» => "201 Created",
                            «("DELETE", "ok")» => "204 No Content",
                            «(_, "ok")» => "200 OK",
                            (_, "invalid") => "400 Bad Request",
                            (_, "missing") => «"404 Not Found"»,
                            (_, "conflict") => «"409 Conflict"»,
                            _ => "500 Internal Server Error",
                        });
                    }
                    """,
                    "(\"POST\", _)", "\"403 Forbidden\""),
            },

        Task("rest-apis", "first-minimal-api", "Hero endpoints", Difficulty.Beginner,
            """
            A minimal API maps each method and route to a handler. Write `Handle` for an in-memory
            hero store that starts with `1 Ada` and `2 Linus`:

            | Request | Response |
            |---|---|
            | `GET /heroes` | `200 Ada, Linus` (names in id order) |
            | `GET /heroes/{id}` | `200 <name>`, or `404` |
            | `POST /heroes <name>` | `201 /heroes/<new id>` (ids keep counting up) |
            | `DELETE /heroes/{id}` | `204`, or `404` |

            Each input line is one request; print each response.
            """,
            """
            var heroes = new SortedDictionary<int, string> { [1] = "Ada", [2] = "Linus" };
            int nextId = 3;
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                Console.WriteLine(Handle(parts[0], parts[1], parts.Length > 2 ? parts[2] : null));
            }

            string Handle(string method, string path, string? body) => "404";
            """,
            """
            var heroes = new SortedDictionary<int, string> { [1] = "Ada", [2] = "Linus" };
            int nextId = 3;
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                Console.WriteLine(Handle(parts[0], parts[1], parts.Length > 2 ? parts[2] : null));
            }

            string Handle(string method, string path, string? body)
            {
                string[] s = path.Trim('/').Split('/');
                int id = s.Length == 2 && int.TryParse(s[1], out var parsed) ? parsed : 0;
                switch (method, s.Length)
                {
                    case ("GET", 1):
                        return "200 " + string.Join(", ", heroes.Values);
                    case ("POST", 1):
                        heroes[nextId] = body!;
                        return $"201 /heroes/{nextId++}";
                    case ("GET", 2):
                        return heroes.TryGetValue(id, out var name) ? $"200 {name}" : "404";
                    case ("DELETE", 2):
                        return heroes.Remove(id) ? "204" : "404";
                    default:
                        return "404";
                }
            }
            """,
            [
                "In ASP.NET Core this would be `app.MapGet(\"/heroes/{id}\", ...)` and friends; here one method plays the router.",
                "`heroes.TryGetValue(id, out var name)` finds a hero safely; `heroes.Remove(id)` returns whether one was there.",
                "A `SortedDictionary` keeps its `Values` in id order.",
            ],
            [
                Show("GET /heroes\nPOST /heroes Grace\nGET /heroes/3\nGET /heroes/9\n", "200 Ada, Linus\n201 /heroes/3\n200 Grace\n404"),
                Hide("DELETE /heroes/1\nDELETE /heroes/1\nGET /heroes\nPOST /heroes Bob\n", "204\n404\n200 Linus\n201 /heroes/3"),
            ]) with
            {
                Pieces = new(
                    """
                    var heroes = new SortedDictionary<int, string> { [1] = "Ada", [2] = "Linus" };
                    int nextId = 3;
                    string? line;
                    while ((line = Console.ReadLine()) is not null)
                    {
                        string[] parts = line.Split(' ');
                        Console.WriteLine(Handle(parts[0], parts[1], parts.Length > 2 ? parts[2] : null));
                    }

                    string Handle(string method, string path, string? body)
                    {
                        string[] s = path.Trim('/').Split('/');
                        int id = s.Length == 2 && int.TryParse(s[1], out var parsed) ? parsed : 0;
                        switch (method, s.Length)
                        {
                            case «("GET", 1)»:
                                return "200 " + string.Join(", ", heroes.Values);
                            case «("POST", 1)»:
                                heroes[nextId] = body!;
                                return $"201 /heroes/{nextId++}";
                            case «("GET", 2)»:
                                return heroes.TryGetValue(id, out var name) ? $"200 {name}" : "404";
                            case «("DELETE", 2)»:
                                return heroes.Remove(id) ? "204" : "404";
                            default:
                                return "404";
                        }
                    }
                    """,
                    "(\"DELETE\", 1)", "(\"PUT\", 2)"),
            },

        Task("rest-apis", "dtos-and-validation", "Never leak the hash", Difficulty.Intermediate,
            """
            Each line is the JSON body of a `POST /heroes` request. Deserialize it into a
            `CreateHeroRequest`, validate it, store a `Hero` entity, and reply with a `HeroResponse`
            DTO. The entity has a `PasswordHash` that must **never** appear in a response.

            - Name missing or blank: `400 name is required`
            - Level outside 1 to 99: `400 level must be 1 to 99`
            - Otherwise: `201 {"id":1,"name":"Ada","level":3}` (ids count up from 1)

            Use web JSON defaults, so property names are camelCase.
            """,
            """
            using System.Text.Json;

            var json = new JsonSerializerOptions(JsonSerializerDefaults.Web);
            int nextId = 1;
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                var request = JsonSerializer.Deserialize<CreateHeroRequest>(line, json)!;
                var hero = new Hero(nextId++, request.Name ?? "", request.Level, "hash-of-secret");
                Console.WriteLine("201 " + JsonSerializer.Serialize(hero, json));
            }

            record CreateHeroRequest(string? Name, int Level);
            record Hero(int Id, string Name, int Level, string PasswordHash);
            record HeroResponse(int Id, string Name, int Level);
            """,
            """
            using System.Text.Json;

            var json = new JsonSerializerOptions(JsonSerializerDefaults.Web);
            int nextId = 1;
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                var request = JsonSerializer.Deserialize<CreateHeroRequest>(line, json)!;
                if (string.IsNullOrWhiteSpace(request.Name))
                {
                    Console.WriteLine("400 name is required");
                    continue;
                }

                if (request.Level is < 1 or > 99)
                {
                    Console.WriteLine("400 level must be 1 to 99");
                    continue;
                }

                var hero = new Hero(nextId++, request.Name.Trim(), request.Level, "hash-of-secret");
                var response = new HeroResponse(hero.Id, hero.Name, hero.Level);
                Console.WriteLine("201 " + JsonSerializer.Serialize(response, json));
            }

            record CreateHeroRequest(string? Name, int Level);
            record Hero(int Id, string Name, int Level, string PasswordHash);
            record HeroResponse(int Id, string Name, int Level);
            """,
            [
                "Validate first, and only give out an id when the request is valid.",
                "Map the entity to the DTO by hand: `new HeroResponse(hero.Id, hero.Name, hero.Level)`.",
                "`request.Level is < 1 or > 99` checks the range in one pattern.",
            ],
            [
                Show("{\"name\":\"Ada\",\"level\":3}\n{\"name\":\"  \",\"level\":3}\n", "201 {\"id\":1,\"name\":\"Ada\",\"level\":3}\n400 name is required"),
                Hide("{\"name\":\"Linus\",\"level\":0}\n{\"Name\":\"Grace\",\"Level\":99}\n{\"level\":5}\n", "400 level must be 1 to 99\n201 {\"id\":1,\"name\":\"Grace\",\"level\":99}\n400 name is required"),
            ]),

        Task("rest-apis", "openapi", "List the operations", Difficulty.Intermediate,
            """
            An OpenAPI document describes every endpoint under `paths`: each path holds its methods,
            and each method can have an `operationId`. Read one document (a single line of JSON) with
            `JsonDocument` and print the API's title and version, then one line per operation:

            ```text
            Heroes API 1.0
            GET /heroes listHeroes
            POST /heroes createHero
            DELETE /heroes/{id} (no operationId)
            ```

            Keep the order of the document, and write methods in capitals.
            """,
            """
            using System.Text.Json;

            using var doc = JsonDocument.Parse(Console.ReadLine()!);
            var info = doc.RootElement.GetProperty("info");
            Console.WriteLine(info.GetProperty("title").GetString());
            """,
            """
            using System.Text.Json;

            using var doc = JsonDocument.Parse(Console.ReadLine()!);
            var info = doc.RootElement.GetProperty("info");
            Console.WriteLine($"{info.GetProperty("title").GetString()} {info.GetProperty("version").GetString()}");
            foreach (var path in doc.RootElement.GetProperty("paths").EnumerateObject())
            {
                foreach (var operation in path.Value.EnumerateObject())
                {
                    string id = operation.Value.TryGetProperty("operationId", out var op) ? op.GetString()! : "(no operationId)";
                    Console.WriteLine($"{operation.Name.ToUpperInvariant()} {path.Name} {id}");
                }
            }
            """,
            [
                "`element.EnumerateObject()` walks the properties of a JSON object in order; each has a `Name` and a `Value`.",
                "`TryGetProperty(\"operationId\", out var op)` tells you whether it's there.",
            ],
            [
                Show(
                    "{\"openapi\":\"3.1.0\",\"info\":{\"title\":\"Heroes API\",\"version\":\"1.0\"},\"paths\":{\"/heroes\":{\"get\":{\"operationId\":\"listHeroes\"},\"post\":{\"operationId\":\"createHero\"}},\"/heroes/{id}\":{\"delete\":{}}}}\n",
                    "Heroes API 1.0\nGET /heroes listHeroes\nPOST /heroes createHero\nDELETE /heroes/{id} (no operationId)"),
                Hide(
                    "{\"openapi\":\"3.1.0\",\"info\":{\"title\":\"Loot\",\"version\":\"2.1\"},\"paths\":{\"/loot/{id}\":{\"get\":{\"operationId\":\"getLoot\"},\"put\":{}}}}\n",
                    "Loot 2.1\nGET /loot/{id} getLoot\nPUT /loot/{id} (no operationId)"),
            ]),

        Task("rest-apis", "jwt-auth", "Check the token", Difficulty.Advanced,
            """
            A JWT is three base64url parts: `header.payload.signature`. Real apps let the JwtBearer
            handler **verify the signature**; here we skip that and practise reading the claims.

            Read a token (first line) and the current time in Unix seconds (second line). Decode the
            payload, then decide access to an admin-only endpoint:

            - Not three parts: `401 malformed token`
            - `exp` at or before now: `401 token expired`
            - `role` isn't `admin`: `403 forbidden`
            - Otherwise: `200 welcome, <sub>`
            """,
            """
            string token = Console.ReadLine()!;
            Console.WriteLine("401 malformed token");
            """,
            """
            using System.Text;
            using System.Text.Json;

            string token = Console.ReadLine()!;
            long now = long.Parse(Console.ReadLine()!);
            string[] parts = token.Split('.');
            if (parts.Length != 3)
            {
                Console.WriteLine("401 malformed token");
                return;
            }

            string payload = parts[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
            using var claims = JsonDocument.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(payload)));
            var root = claims.RootElement;
            if (root.GetProperty("exp").GetInt64() <= now)
            {
                Console.WriteLine("401 token expired");
            }
            else if (root.GetProperty("role").GetString() != "admin")
            {
                Console.WriteLine("403 forbidden");
            }
            else
            {
                Console.WriteLine($"200 welcome, {root.GetProperty("sub").GetString()}");
            }
            """,
            [
                "base64url uses `-` and `_` instead of `+` and `/`, and drops the `=` padding. Put them back before `Convert.FromBase64String`.",
                "Padding makes the length a multiple of 4.",
                "401 means \"we don't know who you are\"; 403 means \"we know, and the answer is no\".",
            ],
            [
                Show($"{Token}.eyJzdWIiOiJhZGEiLCJyb2xlIjoiYWRtaW4iLCJleHAiOjIwMDAwMDAwMDB9.c2lnbmF0dXJl\n1800000000\n", "200 welcome, ada"),
                Show($"{Token}.eyJzdWIiOiJsaW51cyIsInJvbGUiOiJwbGF5ZXIiLCJleHAiOjIwMDAwMDAwMDB9.c2lnbmF0dXJl\n1800000000\n", "403 forbidden"),
                Hide($"{Token}.eyJzdWIiOiJncmFjZSIsInJvbGUiOiJhZG1pbiIsImV4cCI6MTcwMDAwMDAwMH0.c2lnbmF0dXJl\n1800000000\n", "401 token expired"),
                Hide($"{Token}.eyJzdWIiOiJib2IiLCJyb2xlIjoiYWRtaW4iLCJleHAiOjE5MDAwMDAwMDB9.c2lnbmF0dXJl\n1800000000\n", "200 welcome, bob"),
                Hide("not-a-token\n1800000000\n", "401 malformed token"),
            ]),

        Task("rest-apis", "pagination-and-versioning", "Page the heroes", Difficulty.Advanced,
            """
            `GET /v1/heroes` returns heroes a page at a time. Read `total page pageSize` and print the
            page details and links:

            ```text
            45 2 10
            ```

            ```text
            Page 2 of 5
            Items 11-20 of 45
            Prev: /v1/heroes?page=1&pageSize=10
            Next: /v1/heroes?page=3&pageSize=10
            ```

            Rules: `pageSize` is clamped to 1 to 50 and `page` is at least 1. There is always at least
            one page. When a page has no items print `Items: none`, and print `Prev: none` or
            `Next: none` when there's no such page.
            """,
            """
            var n = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
            Console.WriteLine($"Page {n[1]} of {n[0] / n[2]}");
            """,
            """
            var n = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
            int total = n[0];
            int page = Math.Max(1, n[1]);
            int size = Math.Clamp(n[2], 1, 50);
            int pages = Math.Max(1, (total + size - 1) / size);
            int first = (page - 1) * size + 1;
            int last = Math.Min(total, page * size);

            Console.WriteLine($"Page {page} of {pages}");
            Console.WriteLine(first <= last ? $"Items {first}-{last} of {total}" : "Items: none");
            Console.WriteLine(page > 1 ? $"Prev: /v1/heroes?page={page - 1}&pageSize={size}" : "Prev: none");
            Console.WriteLine(page < pages ? $"Next: /v1/heroes?page={page + 1}&pageSize={size}" : "Next: none");
            """,
            [
                "Round the page count up: `(total + size - 1) / size`.",
                "The first item on a page is `(page - 1) * size + 1`; the last is the smaller of `page * size` and `total`.",
                "`Math.Clamp(value, min, max)` keeps a number inside a range.",
            ],
            [
                Show("45 2 10\n", "Page 2 of 5\nItems 11-20 of 45\nPrev: /v1/heroes?page=1&pageSize=10\nNext: /v1/heroes?page=3&pageSize=10"),
                Hide("45 5 10\n", "Page 5 of 5\nItems 41-45 of 45\nPrev: /v1/heroes?page=4&pageSize=10\nNext: none"),
                Hide("100 0 500\n", "Page 1 of 2\nItems 1-50 of 100\nPrev: none\nNext: /v1/heroes?page=2&pageSize=50"),
                Hide("0 1 10\n", "Page 1 of 1\nItems: none\nPrev: none\nNext: none"),
            ]),

        Task("rest-apis", "controllers", "Bind the action", Difficulty.Intermediate,
            """
            An `[ApiController]` works out where each action parameter comes from. Do the same.

            The first line is the route template. The second lists the types registered in DI,
            separated by spaces (`-` for none). Every other line is a parameter: `type name`.

            Print `name: source` for each parameter, using the first rule that fits:

            1. The type is `CancellationToken`: `special`
            2. The type is registered in DI: `services`
            3. The name is in the route template: `route`
            4. The type is `IFormFile`: `form`
            5. The type is `int`, `bool`, `string` or `Guid`: `query`
            6. Anything else: `body`

            A route parameter may carry a constraint, as in `{id:int}`, and names are matched
            ignoring case. An action can only read one body: if two or more parameters are bound to
            `body`, print just `error: more than one body parameter`.

            ```text
            heroes/{id:int}
            HeroStore
            int id
            HeroChanges changes
            HeroStore store
            bool notify
            ```

            ```text
            id: route
            changes: body
            store: services
            notify: query
            ```
            """,
            """
            string route = Console.ReadLine()!;
            string[] services = Console.ReadLine()!.Split(' ');
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                Console.WriteLine($"{parts[1]}: query");
            }
            """,
            """
            string route = Console.ReadLine()!;
            string[] services = Console.ReadLine()!.Split(' ');
            var routeNames = route.Split('/')
                .Where(s => s.StartsWith('{'))
                .Select(s => s.Trim('{', '}').Split(':')[0])
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var results = new List<(string Name, string Source)>();
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                (string type, string name) = (parts[0], parts[1]);
                string source = type switch
                {
                    "CancellationToken" => "special",
                    _ when services.Contains(type) => "services",
                    _ when routeNames.Contains(name) => "route",
                    "IFormFile" => "form",
                    "int" or "bool" or "string" or "Guid" => "query",
                    _ => "body",
                };
                results.Add((name, source));
            }

            if (results.Count(r => r.Source == "body") > 1)
            {
                Console.WriteLine("error: more than one body parameter");
                return;
            }

            foreach (var (name, source) in results)
            {
                Console.WriteLine($"{name}: {source}");
            }
            """,
            [
                "Collect the route names first: take the segments that start with `{`, drop the braces and cut at `:`.",
                "A `switch` expression on the type, with `when` clauses for the two lookups, keeps the rules in order.",
                "Store all the results before printing, so the two-bodies check can replace the whole output.",
            ],
            [
                Show("heroes/{id:int}\nHeroStore\nint id\nHeroChanges changes\nHeroStore store\nbool notify\n", "id: route\nchanges: body\nstore: services\nnotify: query"),
                Hide("files/{HeroId}\n-\nGuid heroid\nIFormFile avatar\nCancellationToken token\nstring caption\n", "heroid: route\navatar: form\ntoken: special\ncaption: query"),
                Hide("quests\nClock\nNewQuest quest\nReward reward\nClock clock\n", "error: more than one body parameter"),
            ]),

        Task("rest-apis", "error-handling", "One shape for every error", Difficulty.Intermediate,
            """
            Build the single place that turns exceptions into problem details. Each input line is an
            exception type and its message. Print one line of JSON per exception:

            | Exception | `title` | `status` | `detail` |
            |---|---|---|---|
            | `KeyNotFoundException` | `Not Found` | 404 | the message |
            | `ArgumentException` and subclasses | `Bad Request` | 400 | the message |
            | `TimeoutException` | `Service Unavailable` | 503 | the message |
            | anything else | `Server Error` | 500 | left out |

            The input can name `ArgumentOutOfRangeException`, which is a subclass of
            `ArgumentException`. An unexpected error must not leak its message.

            ```text
            KeyNotFoundException No hero 7
            InvalidOperationException Password for db01 rejected
            ```

            ```text
            {"title":"Not Found","status":404,"detail":"No hero 7"}
            {"title":"Server Error","status":500}
            ```
            """,
            """
            using System.Text.Json;

            var json = new JsonSerializerOptions(JsonSerializerDefaults.Web);
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ', 2);
                var problem = new Problem("Server Error", 500, parts[1]);
                Console.WriteLine(JsonSerializer.Serialize(problem, json));
            }

            record Problem(string Title, int Status, string? Detail);
            """,
            """
            using System.Text.Json;
            using System.Text.Json.Serialization;

            var json = new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            };
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ', 2);
                Exception error = parts[0] switch
                {
                    "KeyNotFoundException" => new KeyNotFoundException(parts[1]),
                    "ArgumentException" => new ArgumentException(parts[1]),
                    "ArgumentOutOfRangeException" => new ArgumentOutOfRangeException(null, parts[1]),
                    "TimeoutException" => new TimeoutException(parts[1]),
                    _ => new InvalidOperationException(parts[1]),
                };
                Problem problem = error switch
                {
                    KeyNotFoundException => new("Not Found", 404, error.Message),
                    ArgumentException => new("Bad Request", 400, error.Message),
                    TimeoutException => new("Service Unavailable", 503, error.Message),
                    _ => new("Server Error", 500, null),
                };
                Console.WriteLine(JsonSerializer.Serialize(problem, json));
            }

            record Problem(string Title, int Status, string? Detail);
            """,
            [
                "A type pattern such as `ArgumentException => ...` also matches subclasses.",
                "`JsonIgnoreCondition.WhenWritingNull` leaves a `null` property out of the JSON.",
                "`line.Split(' ', 2)` splits only at the first space, so the message stays whole.",
            ],
            [
                Show("KeyNotFoundException No hero 7\nInvalidOperationException Password for db01 rejected\n", "{\"title\":\"Not Found\",\"status\":404,\"detail\":\"No hero 7\"}\n{\"title\":\"Server Error\",\"status\":500}"),
                Hide("ArgumentException Level must be positive\nArgumentOutOfRangeException Page is too high\n", "{\"title\":\"Bad Request\",\"status\":400,\"detail\":\"Level must be positive\"}\n{\"title\":\"Bad Request\",\"status\":400,\"detail\":\"Page is too high\"}"),
                Hide("TimeoutException The forge is busy\nNullReferenceException Object reference not set\n", "{\"title\":\"Service Unavailable\",\"status\":503,\"detail\":\"The forge is busy\"}\n{\"title\":\"Server Error\",\"status\":500}"),
            ]),

        Task("rest-apis", "caching-and-concurrency", "Guard the hero", Difficulty.Advanced,
            """
            One hero is stored, named `Ada`, at version 1. Its ETag is the version in quotes: `"1"`.
            Each line is a request:

            - `GET <if-none-match>`: if the header matches, print `304`. Otherwise print
              `200 "<version>" <name>`.
            - `PUT <if-match> <name>`: if the header is missing, print `428`. If it doesn't match,
              print `412`. Otherwise store the name, add 1 to the version and print
              `200 "<version>" <name>`.

            A `-` means the header wasn't sent. A header is `*` (matches anything) or one or more
            tags separated by commas, without spaces. `If-None-Match` compares weakly: `W/"1"`
            matches `"1"`. `If-Match` compares strongly: a weak tag never matches.

            ```text
            GET -
            PUT "1" Grace
            PUT "1" Linus
            ```

            ```text
            200 "1" Ada
            200 "2" Grace
            412
            ```
            """,
            """
            string name = "Ada";
            int version = 1;
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                if (parts[0] == "PUT")
                {
                    name = parts[2];
                    version++;
                }

                Console.WriteLine($"200 \"{version}\" {name}");
            }
            """,
            """
            string name = "Ada";
            int version = 1;
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                string header = parts[1];
                string current = $"\"{version}\"";
                string[] tags = header.Split(',');

                if (parts[0] == "GET")
                {
                    bool cached = header == "*" || tags.Any(t => (t.StartsWith("W/") ? t[2..] : t) == current);
                    Console.WriteLine(cached ? "304" : $"200 {current} {name}");
                }
                else if (header == "-")
                {
                    Console.WriteLine("428");
                }
                else if (header != "*" && !tags.Contains(current))
                {
                    Console.WriteLine("412");
                }
                else
                {
                    name = parts[2];
                    version++;
                    Console.WriteLine($"200 \"{version}\" {name}");
                }
            }
            """,
            [
                "The current tag includes the quotes: `$\"\\\"{version}\\\"\"`.",
                "For weak comparison, remove a leading `W/` before comparing.",
                "For strong comparison, the tag must equal the current one exactly, so a `W/` tag fails by itself.",
            ],
            [
                Show("GET -\nPUT \"1\" Grace\nPUT \"1\" Linus\n", "200 \"1\" Ada\n200 \"2\" Grace\n412"),
                Hide("GET \"1\"\nGET W/\"1\"\nPUT W/\"1\" Bob\nPUT - Bob\nGET \"0\"\n", "304\n304\n412\n428\n200 \"1\" Ada"),
                Hide("PUT * Kim\nPUT \"1\",\"2\" Lee\nGET \"1\",\"2\"\nGET \"3\",W/\"9\"\nGET *\n", "200 \"2\" Kim\n200 \"3\" Lee\n200 \"3\" Lee\n304\n304"),
            ]),

        Task("rest-apis", "rate-limiting", "Fill the bucket", Difficulty.Advanced,
            """
            Write a token bucket limiter with one bucket per client. The first line is
            `capacity period`: a bucket holds up to `capacity` tokens and gets one back every
            `period` seconds. Every other line is `time client`, with time in whole seconds, never
            going backwards.

            - A new client starts with a full bucket.
            - If the bucket has a token, take it and print `200`.
            - Otherwise print `429 retry-after <seconds>`: the time until the next token arrives.

            The refill clock of a bucket starts when a token is taken from a full bucket. Refills
            happen every `period` seconds from then, and a full bucket gains nothing.

            ```text
            2 10
            0 ada
            1 ada
            2 ada
            10 ada
            ```

            ```text
            200
            200
            429 retry-after 8
            200
            ```
            """,
            """
            int[] config = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
            int tokens = config[0];
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                Console.WriteLine(tokens-- > 0 ? "200" : "429 retry-after 1");
            }
            """,
            """
            int[] config = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
            (int capacity, int period) = (config[0], config[1]);
            var buckets = new Dictionary<string, (int Tokens, int Since)>();
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                int now = int.Parse(parts[0]);
                string client = parts[1];
                (int tokens, int since) = buckets.GetValueOrDefault(client, (capacity, now));

                int refills = (now - since) / period;
                tokens = Math.Min(capacity, tokens + refills);
                since += refills * period;
                if (tokens == capacity)
                {
                    since = now;
                }

                if (tokens > 0)
                {
                    tokens--;
                    Console.WriteLine("200");
                }
                else
                {
                    Console.WriteLine($"429 retry-after {since + period - now}");
                }

                buckets[client] = (tokens, since);
            }
            """,
            [
                "Keep, per client, the token count and the time the current refill period began.",
                "Refill only when a request arrives: `(now - since) / period` whole periods have passed.",
                "Move `since` forward by the periods you used, not to `now`, unless the bucket is full.",
            ],
            [
                Show("2 10\n0 ada\n1 ada\n2 ada\n10 ada\n", "200\n200\n429 retry-after 8\n200"),
                Hide("1 5\n0 ada\n0 linus\n3 ada\n5 ada\n7 linus\n", "200\n200\n429 retry-after 2\n200\n200"),
                Hide("2 10\n0 ada\n100 ada\n100 ada\n105 ada\n119 ada\n119 ada\n", "200\n200\n200\n429 retry-after 5\n200\n429 retry-after 1"),
            ]),

        Task("rest-apis", "testing-apis", "Control the clock", Difficulty.Advanced,
            """
            Invite codes expire one hour after they are made. To test that without waiting, the
            service takes a `TimeProvider`, and the test supplies a clock it can move.

            Finish `FakeClock` and `Invites`. The clock starts at `2030-01-01 12:00` UTC and only
            moves when told to. Each input line is a command:

            - `create`: make the next invite (ids count up from 1) and print
              `201 <id> expires <HH:mm>`.
            - `use <id>`: print `404` for an unknown id, `410` when an hour or more has passed, and
              `200` otherwise.
            - `advance <minutes>`: move the clock and print nothing.

            ```text
            create
            advance 59
            use 1
            advance 1
            use 1
            ```

            ```text
            201 1 expires 13:00
            200
            410
            ```
            """,
            """
            var clock = new FakeClock();
            var invites = new Invites(clock);
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                if (parts[0] == "create") Console.WriteLine(invites.Create());
                else if (parts[0] == "use") Console.WriteLine(invites.Use(int.Parse(parts[1])));
                else clock.Advance(TimeSpan.FromMinutes(int.Parse(parts[1])));
            }

            class FakeClock : TimeProvider
            {
                public void Advance(TimeSpan by) { }
            }

            class Invites(TimeProvider clock)
            {
                public string Create() => "201";

                public string Use(int id) => "200";
            }
            """,
            """
            using System.Globalization;

            var clock = new FakeClock();
            var invites = new Invites(clock);
            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                if (parts[0] == "create") Console.WriteLine(invites.Create());
                else if (parts[0] == "use") Console.WriteLine(invites.Use(int.Parse(parts[1])));
                else clock.Advance(TimeSpan.FromMinutes(int.Parse(parts[1])));
            }

            class FakeClock : TimeProvider
            {
                private DateTimeOffset now = new(2030, 1, 1, 12, 0, 0, TimeSpan.Zero);

                public override DateTimeOffset GetUtcNow() => now;

                public void Advance(TimeSpan by) => now += by;
            }

            class Invites(TimeProvider clock)
            {
                private readonly List<DateTimeOffset> expiries = [];

                public string Create()
                {
                    DateTimeOffset expires = clock.GetUtcNow().AddHours(1);
                    expiries.Add(expires);
                    return $"201 {expiries.Count} expires {expires.ToString("HH:mm", CultureInfo.InvariantCulture)}";
                }

                public string Use(int id)
                {
                    if (id < 1 || id > expiries.Count) return "404";
                    return clock.GetUtcNow() >= expiries[id - 1] ? "410" : "200";
                }
            }
            """,
            [
                "`TimeProvider.GetUtcNow()` is virtual: override it to return a field.",
                "`Advance` adds to that field. Nothing else changes the time.",
                "Store each invite's expiry; the invite's id is its position in the list, starting at 1.",
            ],
            [
                Show("create\nadvance 59\nuse 1\nadvance 1\nuse 1\n", "201 1 expires 13:00\n200\n410"),
                Hide("use 1\ncreate\nadvance 30\ncreate\nadvance 45\nuse 1\nuse 2\nuse 3\n", "404\n201 1 expires 13:00\n201 2 expires 13:30\n410\n200\n404"),
            ]),
    ];
}
