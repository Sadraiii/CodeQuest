namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> WorldJavaScript = new()
    {
        ["world.javascript.take-a-number"] = new(
            "Træk et nummer",
            """
            Hejren Await står i alle køer i basaren. Hold styr på denne her.

            Hver linje i inputtet er en af disse:

            - `come Ada`: Ada stiller sig bagerst i køen. Står hun der allerede, sker der ingenting.
            - `leave Ada`: Ada giver op og går hjem. Er hun ikke i køen, sker der ingenting.
            - `next`: Den forreste i køen bliver betjent. Udskriv navnet, eller `nobody` (ingen), hvis køen er tom.

            Når der ikke er flere linjer, udskriver du `waiting: ` (venter) og navnene på dem, der stadig står i køen, i rækkefølge og med `, ` imellem, eller `waiting: nobody`.

            `readLine()` giver `undefined`, når der ikke er flere linjer, og løkken er klar til dig.
            """,
            [
                "`queue.indexOf(name)` er pladsen i køen, eller -1, hvis navnet ikke er der. Det skal både `come` og `leave` vide.",
                "`queue.shift()` tager den forreste ud og giver dig den. `queue.splice(place, 1)` tager én ud af midten.",
            ]),

        ["world.javascript.torn-receipts"] = new(
            "Iturevne kvitteringer",
            """
            Hver linje i inputtet er en kvittering fra en bod, skrevet som JSON:

            ```text
            {"item":"lamp","price":40,"count":2}
            ```

            Det har blæst, og nogle af kvitteringerne er revet over. Dem kan JavaScript ikke læse, og én revet kvittering må ikke stoppe resten.

            Udskriv summen af alle de kvitteringer, der kan læses, hvor hver koster `price` gange `count`. Har en kvittering ikke noget `count`, er den på 1 styk. Udskriv derefter linjenumrene på de iturevne, talt fra 1, eller `none` (ingen):

            ```text
            total: 95
            torn: 2, 4
            ```
            """,
            [
                "`JSON.parse` kaster en fejl, når teksten ikke er JSON. Sæt `try` om én kvittering, ikke om hele løkken.",
                "`receipt.count ?? 1` er antallet, hvis der er et, og ellers 1. `|| 1` ville også lave et antal på 0 om til 1.",
            ]),

        ["world.javascript.ask-them-all"] = new(
            "Spørg alle på én gang",
            """
            Await spørger én bod om prisen, venter på svaret og går så videre til den næste. Det tager hele dagen. Ingen har fortalt Await, at man kan spørge dem alle sammen først og så vente.

            Hver linje i inputtet er `<bod> <ms> <pris>`: hvor længe boden tænker, og hvad den svarer. Er prisen `-`, er boden lukket.

            `ask(stall)` er klar. Den skriver, når den begynder, og når den er færdig, og den giver et promise. Det bliver afvist (rejected), hvis boden er lukket.

            Ret `main`, så alle boder bliver spurgt, før du venter på nogen af dem. Når alle er færdige, udskriver du én linje for hver i samme rækkefølge som i inputtet: `<bod>: <pris>` eller `<bod>: closed` (lukket).
            """,
            [
                "`Promise.all` venter på mange promises på én gang og giver svarene i den rækkefølge, du spurgte. Men bliver ét afvist, mister du dem alle sammen.",
                "Skriv en lille async-funktion, der spørger én bod med `try` og `catch` og returnerer `closed`, når det går galt. Så bliver den aldrig afvist, og du kan give `Promise.all` ét kald for hver bod.",
            ]),

        ["world.javascript.secret"] = new(
            "Find forskellen",
            """
            To ledninger hænger side om side herinde. De ligner hinanden, men et eller andet sted er de forskellige.

            Linjerne i inputtet kommer parvis. Hver linje er JSON, og et par er to udgaver af den samme ting. For hvert par udskriver du `same` (ens) eller stien til den første forskel.

            En sti er nøglerne på vejen ind med `.` imellem. I en liste er nøglen pladsen, talt fra 0. Stien til det første tag i `{"tags":["a"]}` er `tags.0`.

            - Gå den første udgaves nøgler igennem i den rækkefølge, de er skrevet, og gå helt ind i hver, før du tager den næste. Gå derefter de nøgler igennem, som kun den anden udgave har.
            - En nøgle, der kun er i den ene, er en forskel. Det samme er en liste over for et objekt.
            - Nøglernes rækkefølge betyder ikke noget.
            - Er hele tingen forskellig, udskriver du `everything` (det hele).
            """,
            [
                "`===` er rigtigt til tal, tekst, `true`, `false` og `null`. To objekter er aldrig `===` hinanden, heller ikke, når de ser ens ud. Hvad skal du så gøre med dem?",
                "Lad funktionen kalde sig selv for hver nøgle med `[...path, key]`, og returnér, så snart et af kaldene finder noget.",
                "`typeof null` er `\"object\"`, så tjek for `null` først. `Object.keys` virker også på lister, og en manglende nøgle giver `undefined`, som der aldrig er i JSON.",
            ]),
    };
}
