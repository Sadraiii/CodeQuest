## Render mindre

En komponent renderer igen efter sine events, efter `StateHasChanged`, og når forælderen sender parametre. Blazor springer det sidste over, når alle parametre er uændrede simple værdier som `int`, `string` eller `DateTime`. En liste- eller klasseparameter tæller altid som ændret.

Når en tung komponent ikke behøver at tegne sig igen, kan du overstyre `ShouldRender`:

```razor
@code {
    [Parameter] public int Score { get; set; }
    [Parameter] public List<string> Badges { get; set; } = [];

    private int shownScore = -1;
    private bool changed;

    protected override void OnParametersSet()
    {
        changed = Score != shownScore;
        shownScore = Score;
    }

    protected override bool ShouldRender() => changed;
}
```

Den første rendering sker altid. Mål, før du gør det her: en forkert betingelse efterlader forældede data på skærmen, og det er værre end en langsom rendering. Her bliver et nyt badge med den samme score aldrig vist.

?> Hvorfor kan en `List<string>`-parameter få et barn til at rendere, hver gang forælderen gør det?
- Lister kopieres ved hver rendering
+ Blazor kan ikke se, om en kompleks værdi er ændret, og går derfor ud fra, at den er
- `foreach` tvinger en rendering igennem
- Lister kan ikke være parametre
hint: The reference can be the same while the content differs.
why: Change detection only trusts known immutable types. For anything else it renders.

## Lange lister

At rendere ti tusind rækker koster tid og hukommelse, selvom brugeren ser tyve. `Virtualize` renderer kun rækkerne omkring det synlige område:

```razor
<div style="height:400px;overflow-y:auto">
    <Virtualize Items="quests" Context="quest" ItemSize="32">
        <div @key="quest.Id" style="height:32px">@quest.Title</div>
    </Virtualize>
</div>
```

Alle rækker bør have samme højde, og `ItemSize` (standard 50 pixels) bør svare til den. Har du data, du ikke vil have i hukommelsen, så brug `ItemsProvider` og hent ét vindue ad gangen.

`@key` fortæller Blazor, hvilket element der hører til hvilket emne, så en indsættelse øverst ikke flytter indtastet tekst til den forkerte række. Nøgler skal være unikke blandt søskende. Et listeindeks er en dårlig nøgle, fordi det ændrer sig, når listen gør.

?> En liste har et inputfelt i hver række. Når du indsætter et emne øverst, står den indtastede tekst ud for det forkerte emne. Hvad retter det?
- `ShouldRender`
+ `@key` med hvert emnes id
- `IsFixed`
- En større `ItemSize`
hint: Blazor needs a way to match old rows with new items.
why: With `@key`, Blazor moves the existing elements along with their items instead of reusing them by position.

## Billigere træer

Hver komponentinstans har sit eget overhead. Tusindvis af små løber op, så skriv et barn på én linje direkte ind i en stor loop, eller brug en `RenderFragment`. Sæt `IsFixed="true"` på en cascading value, der aldrig ændrer sig. Events, der fyrer hele tiden, som `mousemove`, bør begrænses (throttle) i JavaScript.

Brug ikke de greb overalt. Små komponenter er nemmere at læse, og de fleste sider mærker aldrig forskellen.

?> Hvilken ændring hjælper mest sandsynligt på en tabel med 5.000 rækker, hvor hver celle er sin egen komponent?
- At sætte `async` på handlerne
+ At rendere cellerne som almindelig markup og virtualisere rækkerne
- At gøre felterne `static`
- At kalde `StateHasChanged` oftere
hint: Count the component instances.
why: The cost is mostly the number of instances and nodes. Fewer components and fewer rendered rows cut both.

## Udgiv WebAssembly

Udgiv i Release:

```bash
dotnet publish -c Release
```

Browseren henter din app, så størrelsen betyder noget. Udgivelsen trimmer ubrugt kode væk og laver komprimerede filer. Tjek, at serveren leverer dem med `Content-Encoding: br` eller `gzip`. Trimming kan fjerne medlemmer, der kun nås med reflection, så test den udgivne version.

Ahead-of-time-kompilering skal slås til og kræver workloadet `wasm-tools`:

```xml
<PropertyGroup>
  <RunAOTCompilation>true</RunAOTCompilation>
</PropertyGroup>
```

Den gør CPU-tungt arbejde hurtigere, men downloadet bliver ofte cirka dobbelt så stort. Slå den ikke til for en app med formularer og tabeller.

?> Hvornår kan AOT-kompilering betale sig?
- For alle apps, den har kun fordele
+ Ved CPU-tungt arbejde, hvor et større download er i orden
- Når den første indlæsning skal være hurtigere
- Når hemmeligheder skal skjules i koden
hint: What do you pay for the speed?
why: AOT trades a larger download for faster execution. Code sent to the browser is never secret.

## Interactive Server i drift

Hver tilsluttet bruger optager et circuit i serverens hukommelse, cirka 250 KB for en minimal app og mere med din tilstand. Derfor er det som regel hukommelsen, der slipper op først.

- Lad **WebSockets** slippe gennem proxyer. Reserven, long polling, er langsommere.
- Med flere instanser skal du slå **session affinity** til, så en bruger kommer tilbage til den samme server.
- Del **Data Protection-nøglerne** mellem instanserne.
- Azure SignalR Service kan overtage forbindelserne, når du skalerer ud. Den er valgfri.

En genstart eller en ny udgivelse afslutter alle circuits, så gem alt værdifuldt i en database.

?> Du kører to instanser bag en load balancer uden session affinity, og brugerne mister hele tiden forbindelsen. Hvorfor?
- Blazor kører kun på én kerne
+ Requests kan ramme en server, der ikke har brugerens circuit
- WebAssembly mangler
- Trimmeren har fjernet SignalR
hint: Where does a circuit live?
why: A circuit exists in one server's memory. Session affinity keeps the user's requests going to that server.
