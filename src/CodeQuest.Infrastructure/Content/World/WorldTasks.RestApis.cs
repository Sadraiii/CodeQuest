using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.World;

public static partial class WorldTasks
{
    private static IReadOnlyList<Challenge> RestApis() =>
    [
        Quest("only-the-collar", "Only the collar", CodeLanguage.CSharp, "rest-apis", Difficulty.Intermediate,
            """
            Patch the post dog got a letter saying "new collar" and came back with a new collar and no
            name. A `PATCH` changes the fields it was sent, and the rest stay.

            The first line is the stored dog as JSON, with the fields `name`, `collar` and `note`. Each
            of the other lines is the JSON body of one `PATCH`. Apply them in order:

            - A field that is **missing** stays as it was.
            - A field with a text value gets that value.
            - `collar` or `note` sent as `null` is cleared.
            - `name` sent as `null` is not allowed: print `400 name is required` and change **nothing**
              from that patch.
            - Other fields are ignored.

            After each patch that is accepted, print `200 name=<name> collar=<collar> note=<note>`,
            writing `(none)` for a field that is `null`.

            ```text
            {"name":"Bella","collar":"red","note":"bites"}
            {"collar":"blue"}
            {"note":null}
            {"name":null,"collar":"green"}
            ```

            ```text
            200 name=Bella collar=blue note=bites
            200 name=Bella collar=blue note=(none)
            400 name is required
            ```
            """,
            """
            using System.Text.Json.Nodes;

            var dog = JsonNode.Parse(Console.ReadLine()!)!.AsObject();
            string? name = (string?)dog["name"];
            string? collar = (string?)dog["collar"];
            string? note = (string?)dog["note"];

            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                var patch = JsonNode.Parse(line)!.AsObject();
                name = (string?)patch["name"] ?? name;
                collar = (string?)patch["collar"] ?? collar;
                note = (string?)patch["note"] ?? note;
                Console.WriteLine($"200 name={name} collar={collar ?? "(none)"} note={note ?? "(none)"}");
            }
            """,
            """
            using System.Text.Json.Nodes;

            var dog = JsonNode.Parse(Console.ReadLine()!)!.AsObject();
            string? name = (string?)dog["name"];
            string? collar = (string?)dog["collar"];
            string? note = (string?)dog["note"];

            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                var patch = JsonNode.Parse(line)!.AsObject();
                if (patch.TryGetPropertyValue("name", out var newName) && newName is null)
                {
                    Console.WriteLine("400 name is required");
                    continue;
                }

                name = Patched("name", name);
                collar = Patched("collar", collar);
                note = Patched("note", note);
                Console.WriteLine($"200 name={name} collar={collar ?? "(none)"} note={note ?? "(none)"}");

                string? Patched(string field, string? current) =>
                    patch.TryGetPropertyValue(field, out var value) ? (string?)value : current;
            }
            """,
            [
                "What does `patch[\"note\"]` give you when the field is missing, and what when it was sent as `null`?",
                "`JsonObject.TryGetPropertyValue` returns `true` for a field that was sent, even when its value is `null`.",
                "Check for a `null` name before you change anything. Then take the new value only for fields that were sent.",
            ],
            [
                new("{\"name\":\"Bella\",\"collar\":\"red\",\"note\":\"bites\"}\n{\"collar\":\"blue\"}\n{\"note\":null}\n{\"name\":null,\"collar\":\"green\"}\n",
                    "200 name=Bella collar=blue note=bites\n200 name=Bella collar=blue note=(none)\n400 name is required"),
                new("{\"name\":\"Rex\",\"collar\":null,\"note\":null}\n{}\n{\"name\":\"King Rex\",\"note\":\"good boy\"}\n",
                    "200 name=Rex collar=(none) note=(none)\n200 name=King Rex collar=(none) note=good boy"),
                new("{\"name\":\"Fido\",\"collar\":\"brown\",\"note\":\"old\"}\n{\"collar\":null}\n{\"id\":9,\"tail\":\"long\"}\n{\"collar\":\"gold\"}\n",
                    "200 name=Fido collar=(none) note=old\n200 name=Fido collar=(none) note=old\n200 name=Fido collar=gold note=old", Hidden: true),
                new("{\"name\":\"Molly\",\"collar\":\"pink\",\"note\":\"shy\"}\n{\"note\":null,\"name\":null}\n{}\n",
                    "400 name is required\n200 name=Molly collar=pink note=shy", Hidden: true),
            ]),

        Quest("page-two", "Page 2 of many", CodeLanguage.CSharp, "rest-apis", Difficulty.Intermediate,
            """
            Patch can carry a few letters at a time, not the whole sack. Hand them out page by page and
            say where the next page is, using the id of the last letter as the cursor.

            The first line holds the ids of the stored letters, ascending and separated by spaces (`-`
            if there are none). Gaps between ids are normal. Each of the other lines is a request: `/letters`,
            optionally followed by `?` and the parameters `limit` and `after`, in any order, joined
            with `&`.

            - `limit` is how many letters a page may hold. It is `10` when left out, and a value above
              `50` counts as `50`. If it isn't a whole number of at least 1, print `400 bad limit`.
            - `after` means: only letters with an id **greater** than this. It is `0` when left out. It
              doesn't have to be the id of a letter. If it isn't a whole number of at least 0, print
              `400 bad after`.
            - If both are bad, print only `400 bad limit`.

            Otherwise print `200 <ids> next=<link>`. The ids are separated by commas, or `-` for an
            empty page. The link is `/letters?after=<last id on this page>&limit=<limit used>` when
            there are more letters after this page, and `none` when there aren't.

            ```text
            3 4 8 9 15
            /letters?limit=2
            /letters?after=4&limit=2
            /letters?after=9
            /letters?limit=0
            ```

            ```text
            200 3,4 next=/letters?after=4&limit=2
            200 8,9 next=/letters?after=9&limit=2
            200 15 next=none
            400 bad limit
            ```
            """,
            """
            string first = Console.ReadLine()!;
            int[] ids = first == "-" ? [] : first.Split(' ').Select(int.Parse).ToArray();

            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                var query = line.Split('?', '&').Skip(1)
                    .Select(pair => pair.Split('='))
                    .ToDictionary(pair => pair[0], pair => pair[1]);

                // Check limit and after, then print one page and the link to the next.
                Console.WriteLine($"200 {string.Join(",", ids.Take(10))} next=none");
            }
            """,
            """
            string first = Console.ReadLine()!;
            int[] ids = first == "-" ? [] : first.Split(' ').Select(int.Parse).ToArray();

            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                var query = line.Split('?', '&').Skip(1)
                    .Select(pair => pair.Split('='))
                    .ToDictionary(pair => pair[0], pair => pair[1]);

                if (!int.TryParse(query.GetValueOrDefault("limit", "10"), out int limit) || limit < 1)
                {
                    Console.WriteLine("400 bad limit");
                    continue;
                }

                if (!int.TryParse(query.GetValueOrDefault("after", "0"), out int after) || after < 0)
                {
                    Console.WriteLine("400 bad after");
                    continue;
                }

                limit = Math.Min(limit, 50);
                int[] rest = ids.Where(id => id > after).ToArray();
                int[] page = rest.Take(limit).ToArray();
                string items = page.Length == 0 ? "-" : string.Join(",", page);
                string next = rest.Length > limit ? $"/letters?after={page[^1]}&limit={limit}" : "none";
                Console.WriteLine($"200 {items} next={next}");
            }
            """,
            [
                "Which letters are left once you've dropped everything up to `after`?",
                "`int.TryParse` tells you whether the text is a whole number, and `query.GetValueOrDefault` handles a missing parameter.",
                "Filter the ids greater than `after`, take `limit` of them, and add a link only if the filtered list is longer than the page.",
            ],
            [
                new("3 4 8 9 15\n/letters?limit=2\n/letters?after=4&limit=2\n/letters?after=9\n/letters?limit=0\n",
                    "200 3,4 next=/letters?after=4&limit=2\n200 8,9 next=/letters?after=9&limit=2\n200 15 next=none\n400 bad limit"),
                new("1 2 3 4 5 6 7 8 9 10 11 12\n/letters\n/letters?after=10\n",
                    "200 1,2,3,4,5,6,7,8,9,10 next=/letters?after=10&limit=10\n200 11,12 next=none"),
                new("2 5 7 11\n/letters?limit=2&after=5\n/letters?after=6&limit=1\n/letters?after=11\n/letters?limit=ten\n/letters?after=-1\n/letters?after=x&limit=-3\n",
                    "200 7,11 next=none\n200 7 next=/letters?after=7&limit=1\n200 - next=none\n400 bad limit\n400 bad after\n400 bad limit", Hidden: true),
                new(string.Join(" ", Enumerable.Range(1, 60)) + "\n/letters?limit=1000\n/letters?after=50&limit=1000\n",
                    "200 " + string.Join(",", Enumerable.Range(1, 50)) + " next=/letters?after=50&limit=50\n200 " + string.Join(",", Enumerable.Range(51, 10)) + " next=none", Hidden: true),
                new("-\n/letters\n/letters?limit=2.5\n",
                    "200 - next=none\n400 bad limit", Hidden: true),
            ]),

        Quest("same-letter-twice", "The same letter twice", CodeLanguage.CSharp, "rest-apis", Difficulty.Intermediate,
            """
            The connection dropped, the client sent its order again, and now Grandma has two identical
            parcels. With an idempotency key, a second try gets the same answer instead of a second parcel.

            Each line is one `POST /parcels`: `<client> <key> <order>`. The client and the key have no
            spaces, and the order is the rest of the line. A key of `-` means no key was sent.

            - A new parcel gets the next number, starting at 1. Print `201 parcel <number>`.
            - The same client sends a key again with the same order: print the answer it got the first
              time, and send nothing new.
            - The same client sends a key again with a **different** order: print `422 key reused`. The
              key keeps its first order.
            - Keys belong to one client. Two clients may use the same key.
            - Without a key, every request is a new parcel.

            After the last line, print `parcels: <how many were sent>`.

            ```text
            ada k1 red ball
            ada k1 red ball
            ada k1 blue ball
            linus k1 red ball
            ```

            ```text
            201 parcel 1
            201 parcel 1
            422 key reused
            201 parcel 2
            parcels: 2
            ```
            """,
            """
            int parcels = 0;

            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ', 3);
                (string client, string key, string order) = (parts[0], parts[1], parts[2]);

                // Has this client used this key before?
                Console.WriteLine($"201 parcel {++parcels}");
            }

            Console.WriteLine($"parcels: {parcels}");
            """,
            """
            int parcels = 0;
            var seen = new Dictionary<(string Client, string Key), (string Order, int Parcel)>();

            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ', 3);
                (string client, string key, string order) = (parts[0], parts[1], parts[2]);

                if (key != "-" && seen.TryGetValue((client, key), out var first))
                {
                    Console.WriteLine(first.Order == order ? $"201 parcel {first.Parcel}" : "422 key reused");
                    continue;
                }

                parcels++;
                if (key != "-")
                {
                    seen[(client, key)] = (order, parcels);
                }

                Console.WriteLine($"201 parcel {parcels}");
            }

            Console.WriteLine($"parcels: {parcels}");
            """,
            [
                "What must you remember about a request to answer its twin the same way?",
                "A `Dictionary` can use a tuple as its key, such as `(client, key)`.",
                "Store the order and the parcel number under client and key. Look there before you make a parcel, and never store `-`.",
            ],
            [
                new("ada k1 red ball\nada k1 red ball\nada k1 blue ball\nlinus k1 red ball\n",
                    "201 parcel 1\n201 parcel 1\n422 key reused\n201 parcel 2\nparcels: 2"),
                new("ada - bone\nada - bone\nada a7 bone\nada a7 bone\n",
                    "201 parcel 1\n201 parcel 2\n201 parcel 3\n201 parcel 3\nparcels: 3"),
                new("kim x socks\nkim y socks\nkim x hat\nkim x socks\nkim y socks\n",
                    "201 parcel 1\n201 parcel 2\n422 key reused\n201 parcel 1\n201 parcel 2\nparcels: 2", Hidden: true),
                new("bo 1 big red box\nbo 1 big blue box\nlee 1 big blue box\nlee 1 big blue box\nbo 1 big red box\n",
                    "201 parcel 1\n422 key reused\n201 parcel 2\n201 parcel 2\n201 parcel 1\nparcels: 2", Hidden: true),
            ]),

        Secret("Wait a bit longer", CodeLanguage.CSharp, "rest-apis",
            """
            The post office was closed for a minute, and every dog in town knocked again at the same
            moment. A polite client waits longer after each failure and knows when to stop. (Real ones
            also add a bit of randomness, left out here.) Nothing really waits: you only add up seconds.

            The first line is `base cap tries`: the first wait in seconds, the longest wait the backoff
            may reach, and the most attempts one request may make, the first one included. Each of the
            other lines is one request: a method followed by the responses the server gives, one per
            attempt. A response is a status code, or `status:seconds` when it has a `Retry-After`
            header. A line always holds enough responses.

            After a response, try again only if **all** of these are true:

            - The status is `408`, `429`, `500`, `502`, `503` or `504`.
            - The method is safe to repeat: `GET`, `PUT`, `DELETE`, or a `POST` or `PATCH` written as
              `POST+key` or `PATCH+key` because it carries an idempotency key.
            - Fewer than `tries` attempts have been made.

            The wait before the first retry is `base`, and it doubles for each retry after that, but is
            never more than `cap`. When the response has a `Retry-After`, wait exactly that long
            instead, even if it is more than `cap`. The doubling still counts that retry.

            For each request print `<last status> tries=<attempts made> waits=<waits>`, with the waits
            separated by commas, or `none`.

            ```text
            1 5 5
            GET 503 503 503 503 200
            GET 429:30 503 200
            POST 503 200
            ```

            ```text
            200 tries=5 waits=1,2,4,5
            200 tries=3 waits=30,2
            503 tries=1 waits=none
            ```
            """,
            """
            int[] config = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
            (int first, int cap, int tries) = (config[0], config[1], config[2]);

            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                string method = parts[0];
                string[] responses = parts[1..];

                // Go through the responses until there is a reason to stop.
                Console.WriteLine($"{responses[0]} tries=1 waits=none");
            }
            """,
            """
            int[] config = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
            (int first, int cap, int tries) = (config[0], config[1], config[2]);
            string[] temporary = ["408", "429", "500", "502", "503", "504"];
            string[] repeatable = ["GET", "PUT", "DELETE", "POST+key", "PATCH+key"];

            string? line;
            while ((line = Console.ReadLine()) is not null)
            {
                string[] parts = line.Split(' ');
                string method = parts[0];
                var waits = new List<int>();
                int backoff = Math.Min(first, cap);

                for (int attempt = 1; ; attempt++)
                {
                    string[] response = parts[attempt].Split(':');
                    string status = response[0];
                    if (!temporary.Contains(status) || !repeatable.Contains(method) || attempt == tries)
                    {
                        string total = waits.Count == 0 ? "none" : string.Join(",", waits);
                        Console.WriteLine($"{status} tries={attempt} waits={total}");
                        break;
                    }

                    waits.Add(response.Length == 2 ? int.Parse(response[1]) : backoff);
                    backoff = Math.Min(backoff * 2, cap);
                }
            }
            """,
            [
                "Which reasons to stop can you check right after reading one response, before you think about waiting?",
                "Keep the backoff in its own variable: start at `base`, then double it and apply `Math.Min` with `cap` after every retry.",
                "Loop over the attempts. Stop on a final status, an unsafe method or the last try; otherwise add `Retry-After` or the backoff to a list, then double the backoff.",
            ],
            [
                new("1 5 5\nGET 503 503 503 503 200\nGET 429:30 503 200\nPOST 503 200\n",
                    "200 tries=5 waits=1,2,4,5\n200 tries=3 waits=30,2\n503 tries=1 waits=none"),
                new("2 60 3\nGET 500 502 504 200\nPOST+key 503 201\nGET 404 200\n",
                    "504 tries=3 waits=2,4\n201 tries=2 waits=2\n404 tries=1 waits=none"),
                new("1 8 6\nPATCH 500 200\nPATCH+key 408 200\nPUT 501 200\nDELETE 502 204\nPOST 429:3 201\nGET 400\n",
                    "500 tries=1 waits=none\n200 tries=2 waits=1\n501 tries=1 waits=none\n204 tries=2 waits=1\n429 tries=1 waits=none\n400 tries=1 waits=none", Hidden: true),
                new("10 25 6\nGET 503 429:0 503 503:100 500 503\nDELETE 401\n",
                    "503 tries=6 waits=10,0,25,100,25\n401 tries=1 waits=none", Hidden: true),
                new("3 10 1\nGET 503\nGET 429:9\nPUT 200\n",
                    "503 tries=1 waits=none\n429 tries=1 waits=none\n200 tries=1 waits=none", Hidden: true),
            ]),
    ];
}
