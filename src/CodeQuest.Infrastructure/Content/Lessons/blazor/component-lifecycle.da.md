## Metodernes rækkefølge

En komponent oprettes én gang og opdateres derefter mange gange. Første gang kører Blazor dette i rækkefølge:

1. Instansen oprettes, og de injicerede properties bliver sat.
2. `SetParametersAsync` modtager parametrene fra forælderen.
3. `OnInitialized` og derefter `OnInitializedAsync`.
4. `OnParametersSet` og derefter `OnParametersSetAsync`.
5. Komponenten renderer, og så kører `OnAfterRender` og `OnAfterRenderAsync`.

Returnerer `OnInitializedAsync` en task, der ikke er færdig, renderer Blazor (og kører i en interaktiv komponent `OnAfterRender`) før `OnParametersSet`, som venter på tasken.

Senere opdateringer fra forælderen springer trin 1 og 3 over. Det betyder noget ved routing. Med en interaktiv router (global interaktivitet eller en selvstændig WebAssembly-app) genbruges komponentinstansen, når man går fra `/hero/1` til `/hero/2`, så data, der kun hentes i `OnInitializedAsync`, bliver hængende på helt 1. Med interaktivitet pr. side får du en ny instans, men hent dine data, så det virker i begge opsætninger.

?> Brugeren går fra `/hero/1` til `/hero/2`, som håndteres af den samme sidekomponent. I hvilken metode er det rigtigt at hente helten?
- `OnInitializedAsync`
+ `OnParametersSetAsync`
- Komponentens constructor
- `OnAfterRenderAsync`
hint: Only one of these runs again when a parameter changes on an existing instance.
why: A reused instance doesn't initialize again. `OnParametersSetAsync` runs for a new instance and each time new parameters arrive.

## Rendering, mens du venter

Når en livscyklusmetode returnerer en task, der ikke er færdig, renderer Blazor komponenten med det samme og renderer igen, når tasken bliver færdig. Den første af de renderinger sker, **før dine data findes**. Statisk rendering og prerendering sender HTML på en anden måde: medmindre siden bruger `[StreamRendering]`, venter serveren på tasken og sender det færdige resultat.

```razor
@if (quests is null)
{
    <p>Henter...</p>
}
else
{
    <p>@quests.Count quests</p>
}

@code {
    private List<Quest>? quests;

    protected override async Task OnInitializedAsync() =>
        quests = await QuestService.GetActiveAsync();
}
```

Den typiske fejl er at skrive `@quests.Count` uden at tjekke for `null`. Det kaster en `NullReferenceException` ved første rendering, og kun når kaldet er så langsomt, at det ikke er færdigt.

?> Denne komponent kører interaktivt uden prerendering. Hvad viser den, mens `GetActiveAsync` stadig kører?
```razor
<p>@(quests?.Count ?? -1)</p>

@code {
    private List<Quest>? quests;

    protected override async Task OnInitializedAsync() =>
        quests = await QuestService.GetActiveAsync();
}
```
- Ingenting, før kaldet er færdigt
+ `-1`
- `0`
- Den kaster en exception
look: 1
hint: Blazor doesn't wait for the task before the first render. What is `quests` then?
why: The component renders as soon as the incomplete task is returned. `quests` is still `null`, so the fallback `-1` is shown, and the count replaces it when the task completes.

## Parametrene kommer igen og igen

`OnParametersSet` kører igen, når forælderen renderer igen, og Blazor ikke kan udelukke en ændring. Uændrede simple værdier som en `int` eller en `string` springes over, men en liste, en klasse eller child content tæller altid som ændret. En ny cascading value får den også til at køre. Så hent ikke data ved hvert kald. Husk, hvad du har hentet:

```razor
@code {
    [Parameter]
    public int HeroId { get; set; }

    private int? loadedId;
    private Hero? hero;

    protected override async Task OnParametersSetAsync()
    {
        if (loadedId == HeroId)
        {
            return;
        }

        loadedId = HeroId;
        hero = null;
        hero = await Heroes.FindAsync(HeroId);
    }
}
```

Uden den vagt ville det være nok at tilføje én listeparameter, før en forælder, der renderer igen med en timer, ramte databasen ved hvert tik.

?> Hvorfor sammenligner koden `loadedId` med `HeroId`?
- Parametre kan kun læses én gang
+ `OnParametersSetAsync` kan køre igen, selvom id'et er det samme
- Det forhindrer komponenten i at rendere igen
- `OnParametersSetAsync` kører, før `HeroId` er sat
hint: Who decides when this method runs, the child or the parent's renders?
why: The method runs when parameters are set, not only when they differ. The guard limits the database call to real changes.

## Efter rendering

`OnAfterRender` er til arbejde, der kræver elementerne på siden, mest JavaScript interop. `firstRender` er kun `true` første gang for den instans. Metoden kører aldrig under prerendering eller statisk server-side rendering.

```razor
<input @ref="nameInput" />

@code {
    private ElementReference nameInput;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await nameInput.FocusAsync();
        }
    }
}
```

At ændre tilstand her får ikke komponenten til at rendere igen, heller ikke når den returnerede task er færdig. Hvis det er nødvendigt, så kald `StateHasChanged` bag en betingelse, der bliver falsk, ellers får du en endeløs renderingsløkke. Hent ikke sidens data her: brugeren ville først se en tom side, og prerendering ville ikke få noget med.

?> Hvorfor står `await nameInput.FocusAsync()` ikke i `OnInitializedAsync`?
- `FocusAsync` kan ikke awaites der
+ Input-elementet findes ikke i browseren endnu
- `OnInitializedAsync` kører kun i WebAssembly
- Det ville give feltet fokus to gange
hint: Compare when each of these methods runs with when the input is first drawn.
why: Element references are filled in once the component has rendered interactively, so they are first usable in `OnAfterRender`.

## Ryd op

Baggrundsarbejde stopper ikke, bare fordi brugeren forlader siden. Implementér `IDisposable` eller `IAsyncDisposable`, afmeld event handlers, stop timere og annullér igangværende kald:

```razor
@implements IDisposable

@code {
    private readonly CancellationTokenSource cts = new();
    private List<Quest>? quests;

    protected override async Task OnInitializedAsync() =>
        quests = await QuestService.SearchAsync(cts.Token);

    public void Dispose()
    {
        cts.Cancel();
        cts.Dispose();
    }
}
```

Token'et hjælper kun, hvis den metode, du kalder, faktisk reagerer på det.

?> En komponent starter en `PeriodicTimer`-loop og rydder aldrig op. Hvad sker der, når brugeren går væk fra siden?
- Blazor stopper loopet automatisk
+ Loopet kører videre og holder komponenten i hukommelsen
- Browserfanen genindlæses
- Timeren holder pause, til brugeren kommer tilbage
hint: Who would tell the loop to stop?
why: Blazor removes the component from the page, but it doesn't cancel work you started. Cancel it in `Dispose`.
