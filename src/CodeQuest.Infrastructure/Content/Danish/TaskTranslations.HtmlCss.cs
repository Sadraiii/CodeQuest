namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> HtmlCss = new()
    {
        ["html-css.your-first-page"] = new(
            "Din første side",
            """
            Gør siden færdig.

            - Titlen på browserens faneblad er `My first page`.
            - En hovedoverskrift (`h1`) siger `Hello, web`.
            - Under den står et afsnit med teksten `I made this page myself.`
            """,
            [
                "Titlen står inde i `<title>` i head. Overskriften og afsnittet står i body.",
                "Et element skal have et starttag og et sluttag, f.eks. `<h1>...</h1>`.",
            ]),

        ["html-css.headings-and-text"] = new(
            "Questloggen",
            """
            Giv questloggen dens struktur.

            - En `h1`: `Quest log`.
            - To `h2`-overskrifter: `Today` og `Tomorrow`.
            - Under `Today` et afsnit `Find three herbs.`, hvor `three` er markeret som vigtigt.
            - Under `Tomorrow` et afsnit `Walk slowly past the dragon.`, hvor `slowly` har eftertryk.
            """,
            [
                "Brug `<h1>` til sidens navn og `<h2>` til hver dag med en `<p>` efter hver.",
                "Vigtigt er `<strong>`, eftertryk er `<em>`.",
            ]),

        ["html-css.links-and-images"] = new(
            "Vejen til slottet",
            """
            Tilføj et billede og to links under overskriften.

            - Et billede med filen `castle.png` og den alternative tekst `A grey castle on a hill`.
            - Et link med teksten `Open the map` til siden `map.html`, som ligger i den samme mappe.
            - Et link med teksten `Read the MDN docs` til `https://developer.mozilla.org/`.

            Billedfilen følger ikke med, så forhåndsvisningen viser den alternative tekst.
            """,
            [
                "Et billede er `<img src=\"...\" alt=\"...\">`. Et link er `<a href=\"...\">tekst</a>`.",
                "`map.html` er en relativ adresse: kun filnavnet.",
            ]),

        ["html-css.lists-and-tables"] = new(
            "Opskriften på eliksiren",
            """
            Skriv opskriften under overskriften.

            - En nummereret liste med tre trin: `Boil water`, `Add mint`, `Stir slowly`.
            - Derefter en tabel med en overskriftsrække, `Herb` og `Amount`, og to datarækker: `Mint` med `2` og `Sage` med `1`.
            """,
            [
                "En nummereret liste er en `<ol>` med en `<li>` for hvert trin.",
                "Hver række er en `<tr>`. Overskriftsceller er `<th>`, de andre `<td>`.",
            ]),

        ["html-css.forms"] = new(
            "Tilmelding til lauget",
            """
            Laugets tilmeldingsformular virker ikke godt. Ret den.

            - Begge felter har en rigtig `label`, forbundet med `for` og `id`. Id'erne er `name` og `email`.
            - Begge felter bliver sendt med formularen under navnene `name` og `email`.
            - E-mailfeltet tjekker, at det indeholder en e-mailadresse.
            - Begge felter skal udfyldes.
            - Der står `Join` på knappen.
            """,
            [
                "En label er `<label for=\"email\">Email</label>`, og input skal have `id=\"email\"`.",
                "`name` bestemmer, hvad der sendes, `type=\"email\"` tjekker værdien, og `required` kræver en.",
            ]),

        ["html-css.semantic-html"] = new(
            "Ud af div-suppen",
            """
            Denne nyhedsside er udelukkende bygget af `div`-elementer. Erstat hver `div` med et element, der siger, hvad det er.

            - Toppen af siden med overskriften er header.
            - De to links er navigationen inde i header.
            - Nyheden er en artikel inde i sidens hovedindhold.
            - Den sidste del er footer.

            Behold teksten og linkene, som de er.
            """,
            [
                "Elementerne er `header`, `nav`, `main`, `article` og `footer`.",
                "`article` skal ligge inde i `main`. Husk også at ændre sluttaggene.",
            ]),

        ["html-css.css-selectors"] = new(
            "Markér opgaverne",
            """
            Skriv tre CSS-regler i `style`-elementet. Lad HTML'en i body være.

            - Elementet med id'et `title` er centreret.
            - Elementer med klassen `done` har grøn tekst (`green`).
            - Listepunktet med klassen `boss` er fed.
            """,
            [
                "Et id starter med `#` og en klasse med `.`.",
                "Egenskaberne er `text-align`, `color` og `font-weight`.",
            ]),

        ["html-css.colours-and-type"] = new(
            "Mal plakaten",
            """
            Style plakaten i `style`-elementet.

            - Siden: skrifttypen `Georgia` med `serif` som reserve og en hvid baggrund (`#ffffff`).
            - Overskriften: farven `#663399`, størrelsen `2rem`, centreret.
            - Afsnittet: farven `rgb(34, 34, 34)`, størrelsen `18px`, i kursiv.
            """,
            [
                "Skriv en regel til hver af `body`, `h1` og `p`.",
                "Kursiv er `font-style: italic`, og baggrunden er `background-color`.",
            ]),

        ["html-css.box-model"] = new(
            "Et kort, der passer",
            """
            Style `.card` i `style.css`.

            - Kortet er præcis 200px bredt, med padding og kant talt med.
            - Det har 16px padding på alle sider.
            - Det har en fuldt optrukket kant, 2px bred, i `#333333`.
            - Det har 24px margin over og under og er centreret vandret.
            """,
            [
                "`box-sizing: border-box` får `width` til at tælle padding og kant med.",
                "`margin: 24px auto` sætter top og bund til 24px og deler den ledige plads i siderne.",
            ]),

        ["html-css.flexbox"] = new(
            "Kroens menulinje",
            """
            Opstil kroens menulinje i `style.css`.

            - Elementerne i `.bar` står på én række.
            - De er centreret lodret.
            - Der er 12px mellemrum mellem dem og 8px padding inde i linjen.
            - Elementet med klassen `search` vokser og tager al den ledige plads.
            """,
            [
                "`display: flex` på `.bar` sætter dens børn på række.",
                "`align-items` og `gap` hører til på `.bar`, `flex: 1` på `.search`.",
            ]),

        ["html-css.grid"] = new(
            "Monstergalleriet",
            """
            Gør galleriet til et grid i `style.css`.

            - `.gallery` er et grid med tre lige brede kolonner.
            - Der er 10px mellemrum mellem rækker og mellem kolonner.
            - Elementet med klassen `wide` dækker to kolonner.
            """,
            [
                "`repeat(3, 1fr)` laver tre lige store kolonner.",
                "Man sætter spændet på elementet: `grid-column: span 2`.",
            ]),

        ["html-css.responsive-design"] = new(
            "Fra telefon til computer",
            """
            Havnebyens side passer kun til en bred skærm. Gør den responsiv, og start med den lille skærm.

            - Tilføj viewport-`meta`-tagget i `index.html` med indholdet `width=device-width, initial-scale=1`.
            - Billeder er aldrig bredere end deres container og beholder deres proportioner.
            - `.layout` har som standard én kolonne.
            - Fra en bredde på 600px har den to kolonner: 200px og resten.
            """,
            [
                "Skriv opstillingen med én kolonne først, og ændr den derefter inde i `@media (min-width: 600px)`.",
                "`max-width: 100%` sammen med `height: auto` holder et billede inden for sin kolonne. Resten af et grid er `1fr`.",
            ]),

        ["html-css.accessibility"] = new(
            "Tænd fyret for alle",
            """
            Denne side er svær at bruge med skærmlæser eller tastatur. Ret den.

            - Læg hele sidens indhold i `main`.
            - `Visit us` er niveauet lige under hovedoverskriften.
            - Billedet får den alternative tekst `A white lighthouse on a cliff`. Bølgerne er kun pynt.
            - Linkteksten er `opening hours`.
            - E-mailfeltet får en label med teksten `Email`.
            - `Subscribe` er en rigtig knap med klassen `send`.
            - Knappen `×` får navnet `Close` til skærmlæsere.
            - Bemærkningen er for bleg: giv den farven `#555555`.
            """,
            [
                "Pynt får en tom `alt=\"\"`. En knap med et symbol får `aria-label`.",
                "En label skal have `for=\"mail\"`. Overskriften under `h1` er `h2`.",
            ]),
    };
}
