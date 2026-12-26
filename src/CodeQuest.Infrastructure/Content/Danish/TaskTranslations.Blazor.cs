namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> Blazor = new()
    {
        ["blazor.first-component"] = new(
            "Vis tælleren",
            """
            En Blazor-komponent er en C#-klasse, der laver sin tilstand om til markup. Her er den klassiske
            `Counter` skrevet som en almindelig klasse. Gør den færdig: `IncrementCount()` lægger én til, og
            `Render()` returnerer de to linjer, som den rigtige komponent viser.

            Programmet læser, hvor mange gange der blev klikket på knappen, og udskriver `Render()`:

            ```text
            <h1>Counter</h1>
            <p role="status">Current count: 3</p>
            ```
            """,
            [
                "I en `.razor`-fil læser `@currentCount` feltet direkte i markuppen. Her gør strenginterpolation det samme.",
                "Brug `\\n` til linjeskiftet og `\\\"` til anførselstegnene omkring `status`.",
            ]),

        ["blazor.data-binding"] = new(
            "Bundet hilsen",
            """
            Med `@bind` sætter det, du skriver i et inputfelt, en property, og siden renderes igen ud fra den.
            Efterlign det her: hver linje i inputtet er det, brugeren har skrevet indtil nu. Sæt `Name` til
            linjen, og udskriv så `Greeting`.

            - `Name` skal gemme teksten **uden mellemrum i enderne**.
            - `Greeting` er `Hello, <Name>!`, eller `Hello, stranger!`, når `Name` er tom.
            """,
            [
                "Med en property med et backing field kan du ændre værdien, når den sættes: `set => name = value.Trim();`.",
                "`Greeting` beregnes ud fra `Name`, hver gang du læser den, ligesom når markup renderes igen.",
            ]),

        ["blazor.routing"] = new(
            "Find ruten",
            """
            Routeren sammenligner hver URL med skabelonerne i `@page`. Skriv `Match(path)` til disse sider:

            | Skabelon | Side |
            |---|---|
            | `/` | Home |
            | `/learn/{track}` | Track |
            | `/learn/{track}/{lesson}` | Lesson |
            | `/hero/{id:int}` | Hero |

            Udskriv siden og dens parametre, eller `404 Not Found`:

            ```text
            /learn/python/loops   ->  Lesson track=python lesson=loops
            /hero/7               ->  Hero id=7
            /hero/ada             ->  404 Not Found
            ```
            """,
            [
                "Del stien op i segmenter: `path.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries)`.",
                "List patterns er gode til at matche arrays: `[\"learn\", var track] => ...`.",
                "En route constraint som `{id:int}` betyder, at segmentet skal kunne læses som et tal: prøv `int.TryParse`.",
            ]),

        ["blazor.forms-and-validation"] = new(
            "Validér tilmeldingen",
            """
            `EditForm` med `DataAnnotationsValidator` tjekker attributter som `[Required]` og `[Range]`.
            De samme attributter virker alle steder med `Validator.TryValidateObject`.

            Sæt attributter på `SignUp`, så:

            - `Name` er påkrævet og på 2 til 20 tegn (besked: `Name must be 2 to 20 characters.`)
            - `Age` er mellem 13 og 120 (besked: `Age must be 13 to 120.`)

            Hver linje i inputtet er `name|age`. Udskriv `Valid`, eller hver fejlbesked på sin egen linje.
            """,
            [
                "`[StringLength(20, MinimumLength = 2)]` tjekker både den mindste og den største længde.",
                "`[Range(13, 120)]` tjekker et tal. Alle attributterne kan få en `ErrorMessage = \"...\"`.",
                "Et tomt navn fejler på `[Required]`, før længden bliver tjekket, så giv dem begge den samme besked.",
            ]),

        ["blazor.services-and-di"] = new(
            "Singleton eller transient",
            """
            Blazors DI-container deler services ud efter **levetid**: en *singleton* oprettes én gang og
            deles, mens en *transient* er ny, hver gang nogen beder om den.

            Gør den lille container herunder færdig. `Resolve(name)` skal returnere den samme `Service` hver
            gang for en singleton og en ny for en transient. Hver `Service` får det næste id (1, 2, 3...),
            når den oprettes.

            Den første linje registrerer services (`Clock:singleton Dice:transient`), og den anden beder om
            services i rækkefølge. Udskriv `name #id` for hver.
            """,
            [
                "Gem de singletons, du allerede har oprettet, i endnu en dictionary.",
                "`created.TryGetValue(name, out var service)` fortæller dig, om der findes en endnu.",
            ]),

        ["blazor.render-modes"] = new(
            "Hvor kører den?",
            """
            Skriv `Describe(mode)` til Blazors render modes med et `switch`-udtryk:

            | Mode | Udskriv |
            |---|---|
            | `Static` | `Static: renders on the server, not interactive` |
            | `InteractiveServer` | `InteractiveServer: runs on the server over a SignalR connection` |
            | `InteractiveWebAssembly` | `InteractiveWebAssembly: runs in the browser on WebAssembly` |
            | `InteractiveAuto` | `InteractiveAuto: starts on the server, then runs in the browser once downloaded` |
            | alt andet | `<mode>: unknown render mode` |
            """,
            [
                "Et switch-udtryk ser sådan ud: `mode switch { \"Static\" => \"...\", _ => \"...\" }`.",
                "`_` fanger alt det, de andre grene ikke tager.",
            ]),

        ["blazor.js-interop"] = new(
            "Hent det gemte tema",
            """
            Komponenter kalder JavaScript gennem `IJSRuntime.InvokeAsync<T>(identifier, args)`. Herunder er
            en falsk runtime, der lader, som om den er browserens `localStorage`.

            Gør `LoadThemeAsync(js)` færdig: kald `localStorage.getItem` med nøglen `"theme"`, og returnér
            den gemte værdi, eller `"dark"`, når der ikke er gemt noget.

            Inputlinjen er det, der er gemt (en tom linje betyder ingenting). Udskriv temaet.
            """,
            [
                "`await js.InvokeAsync<string?>(\"localStorage.getItem\", \"theme\")` beder om værdien.",
                "`??` giver en reserveværdi, når venstre side er null: `theme ?? \"dark\"`.",
            ]),
    };
}
