namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> WorldBlazor = new()
    {
        ["world.blazor.say-it-back"] = new(
            "Sig det igen",
            """
            Papegøjen Bind gentager alt, hvad du skriver. Bind din parent-komponent til et tekstfelt på samme måde, med en
            `Value`-parameter og en `ValueChanged`-callback.

            Den første inputlinje er parentens starttekst. Barnet starter med samme `Value`. Hver af de andre linjer er et
            event:

            - `child <text>`: brugeren skriver i barnet. Hvis `<text>` er anderledes end barnets `Value`, kalder barnet
              `ValueChanged`. Så udskriver parenten `ValueChanged <text>`, gemmer teksten og sender den ned til barnet.
              Er den ens, bliver der ikke kaldt noget.
            - `parent <text>`: parenten ændrer sin egen tekst og sender den ned til barnet. `ValueChanged` bliver ikke kaldt.

            Efter hvert event skal du udskrive `parent=<text> child=<text>`. Teksten er alt efter det første mellemrum og kan
            indeholde mellemrum. Den er aldrig tom, og store og små bogstaver tæller som forskellige.

            ```text
            hi
            child hi
            child hello
            parent bye now
            ```

            ```text
            parent=hi child=hi
            ValueChanged hello
            parent=hello child=hello
            parent=bye now child=bye now
            ```
            """,
            [
                "Når parenten får en ny tekst, hvem fortæller så barnet det?",
                "Sammenlign den skrevne tekst med `Value`, før du kalder `ValueChanged`.",
                "Begge steder, hvor `parent` ændres, skal også sætte `child.Value`, ligesom når en re-render sender parameteren ned.",
            ]),

        ["world.blazor.who-moved"] = new(
            "Hvem flyttede sig?",
            """
            Ét element flyttede sig, og hele listen blev tegnet igen, fordi den blev sammenlignet efter position. Sammenlign
            efter key i stedet, som `@key` lader Blazor gøre.

            Den første inputlinje indeholder den gamle listes keys, den anden linje den nye listes keys, adskilt af
            mellemrum. En key optræder højst én gang i hver liste, og en linje kan være tom (en tom liste). Udskriv tre linjer:

            - `kept:` de keys, der er i begge lister, i den nye listes rækkefølge
            - `added:` de keys, der kun er i den nye liste, i den nye listes rækkefølge
            - `removed:` de keys, der kun er i den gamle liste, i den gamle listes rækkefølge

            Sæt ét mellemrum mellem keys. Udskriv `-`, når en gruppe ingen keys har.

            ```text
            sword map rope
            rope sword lamp
            ```

            ```text
            kept: rope sword
            added: lamp
            removed: map
            ```
            """,
            [
                "Programmet spørger, hvad der står på samme position. Hvad skal det spørge om en key i stedet?",
                "En key er bevaret, når den anden liste indeholder den, uanset hvor den står.",
                "Filtrer `after` med `before.Contains`, filtrer `before` med `after.Contains`, og håndter den tomme gruppe inde i `Print`.",
            ]),

        ["world.blazor.say-it-once"] = new(
            "Sig det én gang",
            """
            Siden havde én knap pr. navn, og de sagde alle sammen det sidste navn. Nogen fiksede det crash, der kom først,
            ikke buggen.

            Den første inputlinje indeholder navnene, adskilt af mellemrum. Den anden linje indeholder klikkene: knapnumre,
            adskilt af mellemrum. Knap 1 hører til det første navn, og hvert nummer har en knap. For hvert klik skal du
            udskrive `<number>: <name>`.

            ```text
            Ada Bo Cy
            2 1 3
            ```

            ```text
            2: Bo
            1: Ada
            3: Cy
            ```
            """,
            [
                "Hvornår kører koden i en knap: mens loopet kører, eller bagefter? Hvad er `i` så?",
                "En lambda fanger selve variablen, ikke dens værdi. Et `for`-loop har ét `i` til alle sine gennemløb.",
                "Giv hvert gennemløb sin egen variabel, erklæret inde i loopets krop, og lad lambdaen bruge den.",
            ]),

        ["world.blazor.secret"] = new(
            "Den stille komponent",
            """
            Komponenten renderer hele dagen, uden at nogen har bedt den om det. Få `ShouldRender` til kun at sige ja, når
            skærmen faktisk ville ændre sig.

            Komponenten har to parametre, `title` og `score`, og to felter, den selv ejer: en kliktæller, der starter på 0,
            og et panel, der starter åbent. Hver inputlinje er ét event:

            - `params <title> <score>`: parenten sender parametre. Titlen er ét ord, og scoren er et heltal.
            - `click`: kliktælleren tæller 1 op, også mens panelet er lukket.
            - `toggle`: lukker panelet, hvis det er åbent, og åbner det, hvis det er lukket.
            - `tick`: en timer udløses. Den ændrer ingenting.

            Markuppen er `<title> | score <score> | clicks <clicks>`, når panelet er åbent, og kun `<title>`, når det er
            lukket. Den første linje er altid `params`, og den renderer altid. Efter hvert senere event skal der kun renderes,
            hvis markuppen er anderledes end markuppen ved sidste render.

            Udskriv `render: <markup>` for hver render, og `renders: <count>` efter det sidste event.

            ```text
            params Quests 3
            tick
            params Quests 3
            toggle
            click
            toggle
            ```

            ```text
            render: Quests | score 3 | clicks 0
            render: Quests
            render: Quests | score 3 | clicks 1
            renders: 3
            ```
            """,
            [
                "Hvilke events kan efterlade skærmen præcis som før? Er det nok at se på, hvilket event det var?",
                "Husk, hvad der blev renderet sidst. `Markup()` fortæller allerede, hvad skærmen ville vise nu.",
                "Gem den sidst renderede markup i et `string?`-felt. `ShouldRender` sammenligner den med `Markup()` og gemmer kun den nye, når de er forskellige.",
            ]),
    };
}
