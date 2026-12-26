namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> RestApis = new()
    {
        ["rest-apis.how-http-works"] = new(
            "Læs forespørgslen",
            """
            Her er en rå HTTP-forespørgsel, som en server modtager den: en request line, derefter headers og
            så en tom linje.

            ```text
            GET /heroes?page=2 HTTP/1.1
            Host: api.codequest.dev
            Accept: application/json
            ```

            Udskriv dens dele:

            ```text
            Method: GET
            Path: /heroes
            Query: page=2
            Host: api.codequest.dev
            ```

            Udskriv `Query: (none)`, når der ikke er noget `?`. Store og små bogstaver er ligegyldige i navne
            på headers, så `host:` tæller også.
            """,
            [
                "Request line er `METHOD target VERSION`, og target kan indeholde en `?query`.",
                "Læs headerlinjer, indtil du når en tom linje. Hver af dem er `Name: value`.",
                "Sammenlign navne med `StringComparison.OrdinalIgnoreCase`.",
            ]),

        ["rest-apis.methods-and-status-codes"] = new(
            "Vælg statuskoden",
            """
            Hver linje er en metode og det, der skete. Udskriv den statuskode, et godt API ville returnere:

            | Resultat | Status |
            |---|---|
            | `ok` med `POST` | `201 Created` |
            | `ok` med `DELETE` | `204 No Content` |
            | `ok` med alt andet | `200 OK` |
            | `invalid` | `400 Bad Request` |
            | `missing` | `404 Not Found` |
            | `conflict` | `409 Conflict` |
            """,
            [
                "Lav en switch på begge værdier på én gang med en tuple: `(method, outcome) switch { ... }`.",
                "Sæt de specifikke tilfælde (`(\"POST\", \"ok\")`) før de generelle (`(_, \"ok\")`).",
            ]),

        ["rest-apis.first-minimal-api"] = new(
            "Endpoints til helte",
            """
            Et minimal API knytter hver metode og rute til en handler. Skriv `Handle` til et lager af helte i
            hukommelsen, som starter med `1 Ada` og `2 Linus`:

            | Forespørgsel | Svar |
            |---|---|
            | `GET /heroes` | `200 Ada, Linus` (navne i rækkefølge efter id) |
            | `GET /heroes/{id}` | `200 <name>`, eller `404` |
            | `POST /heroes <name>` | `201 /heroes/<nyt id>` (id'er tæller hele tiden opad) |
            | `DELETE /heroes/{id}` | `204`, eller `404` |

            Hver linje i inputtet er én forespørgsel. Udskriv hvert svar.
            """,
            [
                "I ASP.NET Core ville det være `app.MapGet(\"/heroes/{id}\", ...)` og de andre Map-metoder. Her spiller én metode rollen som router.",
                "`heroes.TryGetValue(id, out var name)` finder en helt på en sikker måde, og `heroes.Remove(id)` returnerer, om der var en.",
                "En `SortedDictionary` holder sine `Values` i rækkefølge efter id.",
            ]),

        ["rest-apis.dtos-and-validation"] = new(
            "Afslør aldrig hashen",
            """
            Hver linje er JSON-indholdet i en `POST /heroes`. Deserialisér det til en `CreateHeroRequest`,
            validér den, gem en `Hero`-entitet, og svar med DTO'en `HeroResponse`. Entiteten har et
            `PasswordHash`, som **aldrig** må være med i et svar.

            - Name mangler eller er tomt: `400 name is required`
            - Level ligger uden for 1 til 99: `400 level must be 1 to 99`
            - Ellers: `201 {"id":1,"name":"Ada","level":3}` (id'er tæller op fra 1)

            Brug web-standarderne for JSON, så navnene på properties er i camelCase.
            """,
            [
                "Validér først, og giv kun et id ud, når forespørgslen er gyldig.",
                "Lav selv entiteten om til DTO'en: `new HeroResponse(hero.Id, hero.Name, hero.Level)`.",
                "`request.Level is < 1 or > 99` tjekker intervallet i ét pattern.",
            ]),

        ["rest-apis.openapi"] = new(
            "Vis operationerne",
            """
            Et OpenAPI-dokument beskriver alle endpoints under `paths`: hver sti har sine metoder, og hver
            metode kan have et `operationId`. Læs ét dokument (en enkelt linje JSON) med `JsonDocument`, og
            udskriv API'ets titel og version og derefter én linje pr. operation:

            ```text
            Heroes API 1.0
            GET /heroes listHeroes
            POST /heroes createHero
            DELETE /heroes/{id} (no operationId)
            ```

            Behold rækkefølgen fra dokumentet, og skriv metoderne med store bogstaver.
            """,
            [
                "`element.EnumerateObject()` gennemgår et JSON-objekts properties i rækkefølge. Hver har et `Name` og en `Value`.",
                "`TryGetProperty(\"operationId\", out var op)` fortæller dig, om den er der.",
            ]),

        ["rest-apis.jwt-auth"] = new(
            "Tjek tokenet",
            """
            Et JWT består af tre dele i base64url: `header.payload.signature`. Rigtige apps lader handleren
            JwtBearer **verificere signaturen**. Det springer vi over her og øver os i at læse claims.

            Læs et token (første linje) og det aktuelle tidspunkt i Unix-sekunder (anden linje). Afkod
            payload, og afgør så adgangen til et endpoint, der kun er for administratorer:

            - Ikke tre dele: `401 malformed token`
            - `exp` er nu eller tidligere: `401 token expired`
            - `role` er ikke `admin`: `403 forbidden`
            - Ellers: `200 welcome, <sub>`
            """,
            [
                "base64url bruger `-` og `_` i stedet for `+` og `/` og udelader fyldtegnet `=`. Sæt dem tilbage før `Convert.FromBase64String`.",
                "Fyldtegnene gør længden til et tal, der kan deles med 4.",
                "401 betyder \"vi ved ikke, hvem du er\", og 403 betyder \"det ved vi, og svaret er nej\".",
            ]),

        ["rest-apis.pagination-and-versioning"] = new(
            "Helte side for side",
            """
            `GET /v1/heroes` returnerer helte én side ad gangen. Læs `total page pageSize`, og udskriv
            oplysninger om siden og links:

            ```text
            45 2 10
            ```

            ```text
            Page 2 of 5
            Items 11-20 of 45
            Prev: /v1/heroes?page=1&pageSize=10
            Next: /v1/heroes?page=3&pageSize=10
            ```

            Regler: `pageSize` holdes mellem 1 og 50, og `page` er mindst 1. Der er altid mindst én side.
            Når en side ikke har noget indhold, udskriver du `Items: none`, og du udskriver `Prev: none` eller
            `Next: none`, når den side ikke findes.
            """,
            [
                "Rund antallet af sider op: `(total + size - 1) / size`.",
                "Det første element på en side er `(page - 1) * size + 1`, og det sidste er det mindste af `page * size` og `total`.",
                "`Math.Clamp(value, min, max)` holder et tal inden for et interval.",
            ]),
    };
}
