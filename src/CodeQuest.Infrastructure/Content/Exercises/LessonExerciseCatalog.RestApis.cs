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
            ]),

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
            ]),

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
            ]),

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
    ];
}
