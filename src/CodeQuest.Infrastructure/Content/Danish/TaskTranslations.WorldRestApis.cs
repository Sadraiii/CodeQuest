namespace CodeQuest.Infrastructure.Content;

public static partial class TaskTranslations
{
    private static readonly Dictionary<string, TaskText> WorldRestApis = new()
    {
        ["world.rest-apis.only-the-collar"] = new(
            "Kun halsbåndet",
            """
            Posthunden Patch fik et brev med teksten "nyt halsbånd" og kom hjem med et nyt halsbånd og
            uden navn. En `PATCH` ændrer de felter, den får med, og resten bliver, som de var.

            Den første linje er den gemte hund som JSON med felterne `name`, `collar` og `note`. Hver af
            de andre linjer er indholdet (JSON) i én `PATCH`. Udfør dem i rækkefølge:

            - Et felt, der **mangler**, bliver, som det var.
            - Et felt med en tekstværdi får den værdi.
            - `collar` eller `note` sendt som `null` bliver ryddet.
            - `name` sendt som `null` er ikke tilladt: udskriv `400 name is required`, og ændr **intet**
              fra den patch.
            - Andre felter ignoreres.

            Efter hver patch, der bliver accepteret, skal du udskrive
            `200 name=<name> collar=<collar> note=<note>`. Skriv `(none)` for et felt, der er `null`.

            ```text
            {"name":"Bella","collar":"red","note":"bites"}
            {"collar":"blue"}
            {"note":null}
            {"name":null,"collar":"green"}
            ```

            ```text
            200 name=Bella collar=blue note=bites
            200 name=Bella collar=blue note=(none)
            400 name is required
            ```
            """,
            [
                "Hvad giver `patch[\"note\"]`, når feltet mangler, og hvad giver det, når det er sendt som `null`?",
                "`JsonObject.TryGetPropertyValue` returnerer `true` for et felt, der er sendt med, også når værdien er `null`.",
                "Tjek for et `null`-navn, før du ændrer noget. Tag derefter kun den nye værdi for de felter, der er sendt med.",
            ]),

        ["world.rest-apis.page-two"] = new(
            "Side 2 af mange",
            """
            Patch kan bære nogle få breve ad gangen, ikke hele sækken. Del dem ud side for side, og fortæl,
            hvor den næste side er, med id'et på det sidste brev som cursor.

            Den første linje indeholder id'erne på de gemte breve i stigende rækkefølge, adskilt af
            mellemrum (`-`, hvis der ingen er). Huller mellem id'erne er helt normalt. Hver af de andre
            linjer er en request: `/letters`, eventuelt efterfulgt af `?` og parametrene `limit` og `after`
            i vilkårlig rækkefølge, adskilt af `&`.

            - `limit` er, hvor mange breve en side må indeholde. Den er `10`, når den udelades, og en værdi
              over `50` tæller som `50`. Hvis den ikke er et helt tal på mindst 1, så udskriv
              `400 bad limit`.
            - `after` betyder: kun breve med et id, der er **større** end dette. Den er `0`, når den
              udelades. Den behøver ikke at være id'et på et brev. Hvis den ikke er et helt tal på mindst
              0, så udskriv `400 bad after`.
            - Hvis begge er forkerte, så udskriv kun `400 bad limit`.

            Ellers skal du udskrive `200 <ids> next=<link>`. Id'erne adskilles af kommaer, eller der står
            `-` for en tom side. Linket er `/letters?after=<sidste id på siden>&limit=<den brugte limit>`,
            når der er flere breve efter siden, og `none`, når der ikke er.

            ```text
            3 4 8 9 15
            /letters?limit=2
            /letters?after=4&limit=2
            /letters?after=9
            /letters?limit=0
            ```

            ```text
            200 3,4 next=/letters?after=4&limit=2
            200 8,9 next=/letters?after=9&limit=2
            200 15 next=none
            400 bad limit
            ```
            """,
            [
                "Hvilke breve er tilbage, når du har fjernet alt til og med `after`?",
                "`int.TryParse` fortæller, om teksten er et helt tal, og `query.GetValueOrDefault` klarer en parameter, der mangler.",
                "Filtrér de id'er, der er større end `after`, tag `limit` af dem, og lav kun et link, hvis den filtrerede liste er længere end siden.",
            ]),

        ["world.rest-apis.same-letter-twice"] = new(
            "Samme brev to gange",
            """
            Forbindelsen røg, klienten sendte sin bestilling igen, og nu har bedstemor to ens pakker. Med
            en idempotency key får forsøg nummer to det samme svar i stedet for en pakke mere.

            Hver linje er én `POST /parcels`: `<client> <key> <order>`. Klienten og nøglen har ingen
            mellemrum, og bestillingen er resten af linjen. En nøgle på `-` betyder, at der ikke blev sendt
            nogen.

            - En ny pakke får det næste nummer, startende fra 1. Udskriv `201 parcel <number>`.
            - Den samme klient sender en nøgle igen med den samme bestilling: udskriv det svar, klienten
              fik første gang, og send ikke noget nyt.
            - Den samme klient sender en nøgle igen med en **anden** bestilling: udskriv `422 key reused`.
              Nøglen beholder sin første bestilling.
            - En nøgle hører til én klient. To klienter må gerne bruge den samme nøgle.
            - Uden en nøgle er hver request en ny pakke.

            Efter den sidste linje skal du udskrive `parcels: <antal sendte pakker>`.

            ```text
            ada k1 red ball
            ada k1 red ball
            ada k1 blue ball
            linus k1 red ball
            ```

            ```text
            201 parcel 1
            201 parcel 1
            422 key reused
            201 parcel 2
            parcels: 2
            ```
            """,
            [
                "Hvad skal du huske om en request for at kunne svare dens tvilling på samme måde?",
                "En `Dictionary` kan bruge en tuple som nøgle, for eksempel `(client, key)`.",
                "Gem bestillingen og pakkenummeret under klient og nøgle. Kig der, før du laver en pakke, og gem aldrig `-`.",
            ]),

        ["world.rest-apis.secret"] = new(
            "Vent lidt længere",
            """
            Posthuset havde lukket et minut, og alle byens hunde bankede på igen i samme øjeblik. En høflig
            klient venter længere efter hver fejl og ved, hvornår den skal stoppe. (Rigtige klienter lægger
            også lidt tilfældighed oveni, men det er udeladt her.) Der bliver ikke ventet rigtigt: du lægger
            kun sekunderne sammen.

            Den første linje er `base cap tries`: den første ventetid i sekunder, den længste ventetid, som
            backoff må nå, og det højeste antal forsøg for én request, det første medregnet. Hver af de
            andre linjer er én request: en metode efterfulgt af de svar, serveren giver, ét pr. forsøg. Et
            svar er en statuskode, eller `status:sekunder`, når det har en `Retry-After`-header. En linje
            indeholder altid svar nok.

            Efter et svar må du kun prøve igen, hvis **alt** dette gælder:

            - Status er `408`, `429`, `500`, `502`, `503` eller `504`.
            - Metoden kan trygt gentages: `GET`, `PUT`, `DELETE`, eller en `POST` eller `PATCH` skrevet som
              `POST+key` eller `PATCH+key`, fordi den har en idempotency key med.
            - Der er lavet færre end `tries` forsøg.

            Ventetiden før det første nye forsøg er `base`, og den fordobles for hvert forsøg derefter, men
            bliver aldrig større end `cap`. Når svaret har en `Retry-After`, skal du i stedet vente præcis så
            længe, også selv om det er mere end `cap`. Det forsøg tæller stadig med i fordoblingen.

            Udskriv for hver request `<sidste status> tries=<antal forsøg> waits=<ventetider>` med
            ventetiderne adskilt af kommaer, eller `none`.

            ```text
            1 5 5
            GET 503 503 503 503 200
            GET 429:30 503 200
            POST 503 200
            ```

            ```text
            200 tries=5 waits=1,2,4,5
            200 tries=3 waits=30,2
            503 tries=1 waits=none
            ```
            """,
            [
                "Hvilke grunde til at stoppe kan du tjekke, lige når du har læst et svar, før du tænker på at vente?",
                "Gem backoff i sin egen variabel: start med `base`, og fordobl den så efter hvert nyt forsøg, med `Math.Min` mod `cap`.",
                "Loop over forsøgene. Stop ved en endelig status, en usikker metode eller det sidste forsøg. Ellers lægger du `Retry-After` eller backoff i en liste og fordobler backoff.",
            ]),
    };
}
