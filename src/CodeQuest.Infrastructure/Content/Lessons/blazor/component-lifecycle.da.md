## Metodernes rækkefølge

En komponent oprettes én gang og opdateres derefter mange gange. Første gang kører Blazor dette i rækkefølge:

1. Instansen oprettes, og de injicerede properties bliver sat.
2. `SetParametersAsync` modtager parametrene fra forælderen.
3. `OnInitialized` og derefter `OnInitializedAsync`.
4. `OnParametersSet` og derefter `OnParametersSetAsync`.
5. Komponenten renderer, og så kører `OnAfterRender` og `OnAfterRenderAsync`.

Senere opdateringer fra forælderen springer trin 1 og 3 over. Det betyder noget ved routing: går man fra `/hero/1` til `/hero/2`, genbruges den samme komponentinstans, så data, der kun hentes i `OnInitializedAsync`, bliver hængende på helt 1.

?> Brugeren går fra `/hero/1` til `/hero/2`, som håndteres af den samme sidekomponent. I hvilken metode er det rigtigt at hente helten?
- `OnInitializedAsync`
+ `OnParametersSetAsync`
- Komponentens constructor
- `OnAfterRenderAsync`
hint: Only one of these runs again when a parameter changes on an existing instance.
why: The instance is reused, so initialization doesn't run again. `OnParametersSetAsync` runs each time the parameters are set.

## Rendering, mens du venter

Når en livscyklusmetode returnerer en task, der ikke er færdig, renderer Blazor komponenten med det samme og renderer igen, når tasken bliver færdig. Den første af de renderinger sker, **før dine data findes**.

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

?> Hvad viser komponenten, mens `GetActiveAsync` stadig kører?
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
hint: Blazor doesn't wait for the task before the first render. What is `quests` then?
why: The component renders as soon as the incomplete task is returned. `quests` is still `null`, so the fallback `-1` is shown, and the count replaces it when the task completes.

## Parametrene kommer igen og igen

`OnParametersSet` kører, når forælderen renderer igen og sender parametre. Hvis en parameter er en kompleks type, for eksempel en liste eller en klasse, kan Blazor ikke se, om den er ændret, og regner den for ændret. Så hent ikke data ved hvert kald. Husk, hvad du har hentet:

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

Uden den vagt ville en forælder, der renderer igen med en timer, ramme databasen ved hvert tik.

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
hint: What must already be on the page before JavaScript can focus it?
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
