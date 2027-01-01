namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> WorldHtmlCss = new()
    {
        ["world.html-css.made-of-spaces"] = new(
            "En tabel af mellemrum",
            """
            Silkeormen Div har skrevet en liste over frø, og den så fin ud i editoren. I browseren er alle mellemrummene væk.

            Lav det om til det, det prøver at være.

            - De tre slags frø bliver en tabel. Den første række har de tre kolonneoverskrifter `Seed`, `Row` og `Days` som rigtige overskriftsceller. Hver slags frø har en række med tre almindelige celler.
            - De tre trin bliver en nummereret liste. Browseren skriver tallene, så dem skal du udelade af teksten.
            - Der er ingen afsnit tilbage på siden.
            """,
            [
                "En tabel bygges række for række: `<tr>` er en række, `<th>` en overskriftscelle og `<td>` en almindelig.",
                "Den nummererede liste er `<ol>` med et `<li>` for hvert trin.",
            ]),

        ["world.html-css.three-beds"] = new(
            "Tre bede og en låge",
            """
            Bedene ligger oven på hinanden, og lågen er lige så bred som haven. Ret det med CSS og flexbox. Lad HTML'en være, som den er.

            - Bedene og lågen står på én række med et `gap` på 10px.
            - Haven har 20px padding på alle sider og er præcis lige så bred som siden, når padding er regnet med.
            - Lågen er altid 80px bred. De tre bede deler resten ligeligt, uanset hvor bred siden er.
            - Bedene er lige høje. Lågen er kun så høj som sin tekst og står nederst. Brug `align-self` til det.
            """,
            [
                "Rækken, afstanden og padding hører til på `.garden`. Hvordan den frie plads bliver delt, hører til på `.bed`.",
                "Elementerne i en flex-række er lige så høje som det højeste, medmindre du siger andet. Med `align-self: flex-end` kan ét element sige andet.",
            ]),

        ["world.html-css.read-it-aloud"] = new(
            "Læs det højt",
            """
            Spring mellem knapperne med en skærmlæser, og du hører: ”plus, knap”, ”plus, knap”. Ingen af dem siger, hvilket bed den vander. Ret det.

            - De to bede er punkter i en liste, der ikke er nummereret (hvert `<li>` har klassen `bed`), og hvert beds navn er en overskrift ét niveau under hovedoverskriften.
            - Kun prikkens farve fortæller, hvordan bedet har det. Skriv det også i prikken: `Dry` i den røde og `Watered` i den grønne. Behold klasserne.
            - Knapperne viser kun et `+`. Giv dem navnene `Water the roses` og `Water the ferns` til skærmlæsere med `aria-label`, og behold `+` på skærmen.
            - Teksten i prikkerne skal kunne læses: Giv `.dot` farven `#ffffff`.
            """,
            [
                "Hvad ville du høre, hvis du ikke kunne se siden? Navnet på en knap, der kun viser et symbol, skrives i en attribut.",
                "Opbygningen er `<ul>` med et `<li>` for hvert bed og et `<h2>` i hvert. Knappernes navne skrives i `aria-label`.",
            ]),

        ["world.html-css.secret"] = new(
            "Én have, tre planer",
            """
            På væggen hænger tre planer over den samme have: én til en telefon, én til en tablet og én til en computer. Tegn dem alle tre med ét stykke CSS. Lad HTML'en være, som den er.

            - Alle rækker er 100px høje, og der er 15px mellem felterne.
            - På en smal side er der én kolonne.
            - Fra 600px er der tre lige brede kolonner, og dammen er to kolonner bred.
            - Fra 900px er der fire lige brede kolonner, og dammen er to kolonner bred og to rækker høj.
            - Haven er aldrig bredere end 945px. Er der mere plads, bliver den i midten.
            """,
            [
                "Skriv den smalle side først. Tilføj så én `@media (min-width: …)` for hver af de to andre.",
                "Dammen må kun fylde to kolonner, hvor der er to. På den smalle side ville `span 2` selv lave en ekstra kolonne.",
                "`grid-auto-rows` er rækkernes højde, og `grid-row: span 2` virker ligesom `grid-column: span 2`. `max-width` og `margin: 0 auto` holder haven i midten.",
            ]),
    };
}
