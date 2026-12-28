namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> RestApis = new()
    {
        ["rest-apis.how-http-works"] = new(
            "Læs requesten",
            """
            Her er en rå HTTP-request, som en server modtager den: en request line, derefter headere og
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
            på headere, så `host:` tæller også.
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

            | Request | Svar |
            |---|---|
            | `GET /heroes` | `200 Ada, Linus` (navne i rækkefølge efter id) |
            | `GET /heroes/{id}` | `200 <name>`, eller `404` |
            | `POST /heroes <name>` | `201 /heroes/<nyt id>` (id'er tæller hele tiden opad) |
            | `DELETE /heroes/{id}` | `204`, eller `404` |

            Hver linje i inputtet er én request. Udskriv hvert svar.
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
                "Validér først, og giv kun et id ud, når requesten er gyldig.",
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

        ["rest-apis.controllers"] = new(
            "Bind actionen",
            """
            En `[ApiController]` finder selv ud af, hvor hver parameter i en action kommer fra. Gør det
            samme.

            Den første linje er rutens skabelon. Den anden viser de typer, der er registreret i DI,
            adskilt af mellemrum (`-` for ingen). Hver af de øvrige linjer er en parameter: `type name`.

            Udskriv `name: source` for hver parameter ud fra den første regel, der passer:

            1. Typen er `CancellationToken`: `special`
            2. Typen er registreret i DI: `services`
            3. Navnet står i rutens skabelon: `route`
            4. Typen er `IFormFile`: `form`
            5. Typen er `int`, `bool`, `string` eller `Guid`: `query`
            6. Alt andet: `body`

            En parameter i ruten kan have en constraint, som i `{id:int}`, og navne sammenlignes uden
            forskel på store og små bogstaver. En action kan kun læse én body: hvis to eller flere
            parametre bindes til `body`, udskriver du kun `error: more than one body parameter`.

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
            [
                "Saml navnene fra ruten først: tag de segmenter, der starter med `{`, fjern klammerne, og klip ved `:`.",
                "Et `switch`-udtryk på typen med `when` til de to opslag holder reglerne i rækkefølge.",
                "Gem alle resultater, før du udskriver, så tjekket for to bodies kan erstatte hele dit output.",
            ]),

        ["rest-apis.error-handling"] = new(
            "Én form for alle fejl",
            """
            Byg det ene sted, der laver exceptions om til problem details. Hver linje i inputtet er en
            exception-type og dens besked. Udskriv én linje JSON pr. exception:

            | Exception | `title` | `status` | `detail` |
            |---|---|---|---|
            | `KeyNotFoundException` | `Not Found` | 404 | beskeden |
            | `ArgumentException` og underklasser | `Bad Request` | 400 | beskeden |
            | `TimeoutException` | `Service Unavailable` | 503 | beskeden |
            | alt andet | `Server Error` | 500 | udeladt |

            Inputtet kan nævne `ArgumentOutOfRangeException`, som er en underklasse af
            `ArgumentException`. En uventet fejl må ikke lække sin besked.

            ```text
            KeyNotFoundException No hero 7
            InvalidOperationException Password for db01 rejected
            ```

            ```text
            {"title":"Not Found","status":404,"detail":"No hero 7"}
            {"title":"Server Error","status":500}
            ```
            """,
            [
                "Et type pattern som `ArgumentException => ...` matcher også underklasser.",
                "`JsonIgnoreCondition.WhenWritingNull` udelader en property med `null` fra JSON.",
                "`line.Split(' ', 2)` deler kun ved det første mellemrum, så beskeden forbliver hel.",
            ]),

        ["rest-apis.caching-and-concurrency"] = new(
            "Pas på helten",
            """
            Der er gemt én helt, som hedder `Ada`, i version 1. Heltens ETag er versionen i
            anførselstegn: `"1"`. Hver linje er en request:

            - `GET <if-none-match>`: hvis headeren passer, udskriver du `304`. Ellers udskriver du
              `200 "<version>" <name>`.
            - `PUT <if-match> <name>`: hvis headeren mangler, udskriver du `428`. Hvis den ikke passer,
              udskriver du `412`. Ellers gemmer du navnet, lægger 1 til versionen og udskriver
              `200 "<version>" <name>`.

            Et `-` betyder, at headeren ikke blev sendt. En header er `*` (passer på alt) eller en eller
            flere tags adskilt af kommaer, uden mellemrum. `If-None-Match` sammenligner svagt: `W/"1"`
            passer på `"1"`. `If-Match` sammenligner stærkt: en svag tag passer aldrig.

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
            [
                "Den aktuelle tag har anførselstegnene med: `$\"\\\"{version}\\\"\"`.",
                "Ved svag sammenligning fjerner du et indledende `W/`, før du sammenligner.",
                "Ved stærk sammenligning skal tagget være præcis lig det aktuelle, så en `W/`-tag fejler af sig selv.",
            ]),

        ["rest-apis.rate-limiting"] = new(
            "Fyld spanden",
            """
            Skriv en token bucket-limiter med én spand for hver klient. Den første linje er
            `capacity period`: en spand kan rumme op til `capacity` tokens og får ét tilbage for hver
            `period` sekunder. Hver af de øvrige linjer er `time client` med tiden i hele sekunder, og
            tiden går aldrig baglæns.

            - En ny klient starter med en fuld spand.
            - Hvis spanden har et token, så tag det, og udskriv `200`.
            - Ellers udskriver du `429 retry-after <seconds>`: tiden, indtil det næste token kommer.

            En spands ur for påfyldning starter, når der tages et token fra en fuld spand. Derefter
            fyldes der på for hver `period` sekunder, og en fuld spand får ikke noget.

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
            [
                "Gem for hver klient antallet af tokens og tidspunktet, hvor den aktuelle periode begyndte.",
                "Fyld først på, når der kommer en request: der er gået `(now - since) / period` hele perioder.",
                "Flyt `since` frem med de perioder, du har brugt, og ikke til `now`, medmindre spanden er fuld.",
            ]),

        ["rest-apis.testing-apis"] = new(
            "Styr uret",
            """
            Invitationskoder udløber en time efter, at de er lavet. For at kunne teste det uden at
            vente tager din service en `TimeProvider`, og testen leverer et ur, den selv kan flytte.

            Gør `FakeClock` og `Invites` færdige. Uret starter `2030-01-01 12:00` UTC og flytter sig kun,
            når det får besked. Hver linje i inputtet er en kommando:

            - `create`: lav den næste invitation (id'er tæller op fra 1), og udskriv
              `201 <id> expires <HH:mm>`.
            - `use <id>`: udskriv `404` for et ukendt id, `410`, når der er gået en time eller mere, og
              ellers `200`.
            - `advance <minutes>`: flyt uret, og udskriv ingenting.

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
            [
                "`TimeProvider.GetUtcNow()` er virtual: lav en override, der returnerer et felt.",
                "`Advance` lægger til det felt. Intet andet ændrer tiden.",
                "Gem udløbstiden for hver invitation. Invitationens id er dens plads i listen, talt fra 1.",
            ]),
    };
}
