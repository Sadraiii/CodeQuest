namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> React = new()
    {
        ["react.components-and-jsx"] = new(
            "To spillerkort",
            """
            Lav en component `Card`, der returnerer en `div` med klassen `card`. Inde i den viser en `h2` variablen `name`, og en `p` viser `Level` efterfulgt af variablen `level`.

            `App` viser en `h1` med teksten `Team` og derefter **to** kort. Teksterne på siden er:

            ```text
            Team
            Ada
            Level 3
            ```
            """,
            [
                "JSX bruger `className`, og tuborgklammer viser værdien af en variabel: `{name}`.",
                "Brug din component som et tag, én gang pr. kort: `<Card />`.",
            ]),

        ["react.props"] = new(
            "Rækker til en pointtavle",
            """
            Gør componenten `Player` færdig. Den får dine props `name` og `xp` og returnerer en `li` med teksten `name: xp XP`. Udelades `xp`, er den `0`.

            `App` viser Ada med 120, Bo med 45 og Cy uden prop'en `xp`:

            ```text
            Ada: 120 XP
            Bo: 45 XP
            Cy: 0 XP
            ```
            """,
            [
                "Pak dine props ud i parameterlisten med en standardværdi: `{ name, xp = 0 }`.",
                "Et tal sendes i tuborgklammer: `xp={120}`.",
            ]),

        ["react.lists-and-keys"] = new(
            "Kun de åbne opgaver",
            """
            `App` har et array af opgaver. Vis en `p` med antallet af opgaver, der **ikke** er færdige, efterfulgt af `open`, og en `ul` med én `li` pr. åben opgave, der viser dens titel. Brug opgavens `id` som key.

            Med arrayet i din startkode er teksterne:

            ```text
            2 open
            Read docs
            Write code
            ```
            """,
            [
                "`filter` udvælger de åbne opgaver, og `map` laver hver af dem om til en `li`.",
                "`open.length` er det tal, du skal vise, og `key={task.id}` skal stå på din `li`.",
            ]),

        ["react.events"] = new(
            "Tag imod bestillingen",
            """
            Giv de to knapper klik-handlers. Et klik på `#tea` skal udskrive `One tea, please`, og et klik på `#coffee` skal udskrive `One coffee, please`. Brug én funktion `order(drink)` til begge.

            Ved klikkene tea, coffee, tea er outputtet:

            ```text
            One tea, please
            One coffee, please
            One tea, please
            ```
            """,
            [
                "Din prop hedder `onClick` med stort C.",
                "Vil du sende et argument med, så pak kaldet ind: `onClick={() => order(\"tea\")}`.",
            ]),

        ["react.state"] = new(
            "En tæller, der kan tredoble",
            """
            Få tælleren til at virke. `p`-elementet viser tallet, som starter på `0`.

            - `#one` lægger 1 til.
            - `#three` lægger 1 til **tre gange** med en updater-funktion.
            - `#reset` sætter det tilbage til 0.

            Efter ét klik på `#one` og ét på `#three` viser `p` tallet `4`.
            """,
            [
                "Erstat den almindelige variabel med `useState(0)`.",
                "En updater får den nyeste værdi: `setCount((c) => c + 1)`.",
            ]),

        ["react.conditional-rendering"] = new(
            "Mærket på indbakken",
            """
            `App` holder styr på antallet af ulæste beskeder.

            - Er der ingen, så vis `<p>No new messages</p>` og **intet** mærke.
            - Ellers vis `<b class="badge">` med tallet og ingen `p`.
            - `#receive` lægger én besked til.
            - `#read` markerer alle som læst. Den findes kun, mens der er ulæste beskeder.
            """,
            [
                "Med `? :` kan du vælge mellem `p` og mærket.",
                "Brug `unread > 0 && ...` og ikke `unread && ...`, ellers dukker der et `0` op.",
            ]),

        ["react.controlled-forms"] = new(
            "Gæstelisten",
            """
            Byg en formular til gæster.

            - Inputfeltet `#name` styres af din state.
            - Så længe feltet indeholder andet end mellemrum, viser `p` teksten `Hello, <name>!` uden mellemrum i enderne. Ellers viser den `Who is there?`.
            - Knappen `#add` er `disabled`, mens navnet er tomt eller kun består af mellemrum.
            - Et klik på den tilføjer det trimmede navn som en `li` og tømmer feltet.

            Brug knappens `onClick`: Testværktøjet klikker på knapper, men indsender ikke formularer.
            """,
            [
                "Giv feltet `value={name}`, og sæt din state ud fra `e.target.value`.",
                "Regn `name.trim()` ud under renderingen. Den afgør både hilsenen og `disabled`.",
            ]),

        ["react.updating-objects-and-arrays"] = new(
            "Rygsækken",
            """
            `App` har en liste over ting, hver som `{ id, name, qty }`. Hver `li` viser `name x qty` og har to knapper.

            - `.more` øger antallet af den ting med 1.
            - `.drop` fjerner tingen.
            - Knappen `#add` tilføjer en ting med teksten fra `#item` som navn og antallet 1 og tømmer derefter feltet.

            Ændr aldrig det gamle array eller dets objects: React skal have nye.
            """,
            [
                "Tilføj med `[...items, newItem]`, og fjern med `filter`.",
                "Vil du ændre én ting, så kør `map` over listen, og brug spread: `{ ...item, qty: item.qty + 1 }`.",
            ]),

        ["react.sharing-state"] = new(
            "Kun ét panel åbent",
            """
            Hver `Panel` har lige nu sin egen state, så begge svar kan være åbne på én gang. Løft din state op i `App`, så **højst ét** panel er åbent.

            - Fra start er intet panel åbent.
            - Et klik på et panels knap åbner det og lukker det andet.
            - Et lukket panel har ingen `p.answer`.
            - `p#open` i `App` viser titlen på det åbne panel eller `none`.
            """,
            [
                "Hold én state i `App`: hvilket panel der er åbent.",
                "Giv hver `Panel` en boolean `open` og en funktion `onShow`.",
            ]),

        ["react.effects"] = new(
            "Gå ind og ud af rum",
            """
            Chatten har et valgt `room`. Tilføj en effect, der:

            - udskriver `Joined <room>`, når din component dukker op, og hver gang rummet skifter,
            - udskriver `Left <room>` for det gamle rum, **før** der gås ind i det nye.

            Klikker du på det rum, du allerede er i, udskrives der ingenting. `h2` viser allerede rummet.

            Ved klik på `#games` og derefter `#help`:

            ```text
            Joined lobby
            Left lobby
            Joined games
            Left games
            Joined help
            ```
            """,
            [
                "Flyt udskriften ind i `useEffect` med `[room]` som afhængigheder.",
                "Returnér en oprydningsfunktion fra din effect. Den udskriver det rum, netop den effect gik ind i.",
            ]),

        ["react.reducers"] = new(
            "En reducer til kurven",
            """
            Skriv `reducer` til en indkøbskurv. Din state er et array af `{ name, qty }`, og der er disse actions:

            - `{ type: "add", name }`: tilføjer varen med `qty` 1 eller øger dens `qty` med 1, hvis den allerede er der.
            - `{ type: "remove", name }`: trækker 1 fra `qty` og fjerner varen ved 0.
            - `{ type: "clear" }`: tømmer kurven.

            Lad være med at ændre den gamle state. Resten af `App` er klar.
            """,
            [
                "Lav en `switch` på `action.type`, og returnér et nyt array i hver gren.",
                "Ved `remove` sænker du antallet med `map` og bruger derefter `filter` til at fjerne varer med 0.",
            ]),

        ["react.context"] = new(
            "Et tema til hele træet",
            """
            `Card` ligger dybt nede i træet og skal bruge temaet, men `Layout` skal ikke være nødt til at sende det videre.

            - Opret en context, og tilbyd det aktuelle tema fra `App`.
            - `Card` læser det: Dens `div` får temaet som `className`, og dens `p` viser `Theme: <theme>`.
            - Temaet starter som `light`, og `#toggle` skifter mellem `light` og `dark`.

            Lad `Layout` være uden props.
            """,
            [
                "`createContext` skal stå uden for dine components og `useContext` inde i `Card`.",
                "Pak træet ind i `<ThemeContext value={theme}>`.",
            ]),

        ["react.custom-hooks"] = new(
            "Skriv useToggle",
            """
            Skriv din egen hook `useToggle(initial)`. Den returnerer `[on, toggle]`, hvor `on` er en boolean, der starter som `initial`, og `toggle()` vender den.

            `App` bruger den allerede to gange: Lampen starter slukket, og døren starter åben. Hver har sin egen state.
            """,
            [
                "Din egen hook kan kalde `useState` ligesom en component.",
                "Vend værdien med en updater: `setOn((value) => !value)`.",
            ]),
    };
}
