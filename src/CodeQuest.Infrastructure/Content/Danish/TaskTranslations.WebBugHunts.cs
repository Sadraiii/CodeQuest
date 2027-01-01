namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> WebBugHunts = new()
    {
        ["fix-bazaar-price-order"] = new(
            "Fejljagt: Pristavlen",
            """
            Læs en linje med priser, heltal adskilt af mellemrum. Udskriv dem fra billigst til dyrest, adskilt af mellemrum.

            Købmanden sværger på, at 100 mønter ikke er billigere end 9.
            """,
            [
                "Hvad sammenligner `sort`, når du ikke giver den en funktion?",
                "En sammenligningsfunktion som `(a, b) => a - b` ordner tal efter størrelse.",
            ]),

        ["fix-caravan-cargo"] = new(
            "Fejljagt: Den sidste kasse",
            """
            Læs en linje med kassers vægt, heltal adskilt af mellemrum. Udskriv den samlede vægt.

            Karavanen er altid lidt tungere, når den når frem, end programmet siger.
            """,
            [
                "Hvilke pladser besøger loopet i en liste med tre kasser?",
                "Den sidste plads er `length - 1`, så betingelsen skal stadig være sand dér.",
            ]),

        ["fix-garden-sections"] = new(
            "Fejljagt: Bedet inde i bedet",
            """
            Havesiden skal have to afsnit ved siden af hinanden inde i `main`: `Herbs` og `Flowers`.

            Blomsterne er på en eller anden måde havnet inde i urtebedet.
            """,
            [
                "Følg hvert starttag ned til det sted, hvor det bliver lukket.",
                "Hver `<section>` skal have sin egen `</section>`, før den næste begynder.",
            ]),

        ["fix-lantern-highlight"] = new(
            "Fejljagt: Lanternen der bliver ved med at være grå",
            """
            Menupunktet med klassen `today` skal være mørkerødt, `#8b0000`. De andre forbliver grå.

            Klassen er der, og reglen er der, men intet bliver rødt.
            """,
            [
                "To regler sætter farven på det samme punkt. Hvilken selektor er mest specifik?",
                "En selektor med et id slår en, der kun har en klasse.",
            ]),

        ["fix-spring-basket"] = new(
            "Fejljagt: Kurven der aldrig bliver fyldt",
            """
            Hvert klik på `Add pebble` skal føje et `li` til listen.

            Der klikkes på knappen, stenen kommer i, og dammen viser ingenting.
            """,
            [
                "Hvordan afgør React, om state har ændret sig?",
                "Giv setteren et nyt array i stedet for at ændre det gamle.",
            ]),

        ["fix-double-ripple"] = new(
            "Fejljagt: Kun én ring i vandet",
            """
            `p` viser antallet af ringe i vandet. Et klik på `Two stones` skal lægge 2 til.

            Der kastes to sten, og der kommer én ring.
            """,
            [
                "Hvad er værdien af `ripples` under det andet kald til `drop`?",
                "Giv setteren en funktion, når den nye værdi afhænger af den forrige.",
            ]),
    };
}
