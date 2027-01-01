namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> WorldReact = new()
    {
        ["world.react.high-water"] = new(
            "Højvande",
            """
            Elefanten Memo kan huske, hvor højt vandet har stået. Kilden selv ved kun, hvor højt det står nu.

            - `Rise` gør vandet 1 højere, og `Fall` gør det 1 lavere. Det kan ikke komme under 0.
            - `p#now` viser `Water: ` og vandstanden.
            - `p#highest` viser `Highest: ` og den højeste vandstand, der har været. Den går aldrig ned.

            Begge starter på 0.
            """,
            [
                "Den højeste vandstand kan ikke regnes ud fra vandstanden nu, så den skal huskes. Hvordan får du en komponent til at huske én ting mere?",
                "`level` ændrer sig først, når komponenten bliver tegnet igen. Sammenlign den højeste vandstand med den nye, `level + 1`, og husk den største af de to.",
            ]),

        ["world.react.ten-litres"] = new(
            "Ti liter, to bassiner",
            """
            Der er ti liter i de to bassiner, og der kommer ikke mere. Hælder du noget ud af det ene, skal det havne i det andet. Men hvert bassin holder sit eget regnskab, så vandet forsvinder på vejen.

            Flyt state op i `App`, så der kun er én sandhed om vandet.

            - Hvert bassin starter med 5 liter. Dets `p` viser for eksempel `Left: 5 litres`.
            - Når man hælder, flytter man 1 liter over i det andet bassin.
            - Knappen på et tomt bassin er slået fra (`disabled`).
            - `p#total` viser, hvor meget der er i alt. Regn det ud fra de to bassiner.
            """,
            [
                "Et bassin kan ikke ændre på sin nabo. Hvem kender dem begge to?",
                "Gem begge mængder i `App`. Giv hver `Pool` en prop `litres` og en funktion, for eksempel `onPour`, som knappen kalder.",
            ]),

        ["world.react.take-it-back"] = new(
            "Fortryd",
            """
            Memo skriver sedler, fortryder dem og fortryder, at de blev fortrudt. Skriv den `reducer`, der kan fortryde og gendanne.

            State har tre dele: `now` er listen af sedler på skærmen, `past` er de tidligere lister, og `future` er de lister, der er fortrudt.

            - `{ type: "write", text }`: Sedlen kommer sidst på listen. Når der er skrevet noget nyt, er der ikke mere at gendanne.
            - `{ type: "undo" }`: tilbage til listen før.
            - `{ type: "redo" }`: frem igen til den liste, der sidst blev fortrudt.
            - Undo og redo ændrer ingenting, når der ikke er noget sted at gå hen.

            Du må ikke ændre den gamle state. Resten af `App` er klar.
            """,
            [
                "Hver handling flytter én liste fra ét sted til et andet. Hvor skal `now` hen, når du skriver, og hvor skal den hen, når du fortryder?",
                "Undo: Den sidste liste i `past` bliver til `now`, og den gamle `now` kommer forrest i `future`. Redo er det samme den anden vej. `past.slice(0, -1)` er alt undtagen den sidste.",
            ]),

        ["world.react.secret"] = new(
            "Under overfladen",
            """
            Seks sten ligger i bassinet med et billede under hver. Der er to af hvert billede. Lav spillet, hvor man finder parrene.

            - En sten er en `button.stone`. Den viser `?`, indtil den bliver vendt. Så viser den sit billede, som er ordet fra `pictures`.
            - Man vender to sten ad gangen. Er de ens, bliver de liggende vendt. Hvis ikke, kan man se dem begge, til man klikker på den næste sten. Så bliver de vendt tilbage, og den nye bliver vendt.
            - Der sker ingenting, når man klikker på en sten, der viser sit billede.
            - `p#tries` viser `Tries: ` og hvor mange gange der er vendt to sten.
            - Når alle par er fundet, er der en `p#done` med teksten `All found`. Indtil da er den der ikke.
            """,
            [
                "Du skal huske tre ting: hvilke sten der er vendt lige nu, hvilke billeder der er fundet, og hvor mange forsøg der har været. Om spillet er slut, kan regnes ud fra dem.",
                "Et klik betyder én af to ting. Er én sten vendt, er det her den anden, og så sammenligner du dem. Er ingen eller to vendt, er det den første i et nyt forsøg, og de to andre bliver vendt tilbage, fordi de ikke længere er på listen.",
            ]),
    };
}
