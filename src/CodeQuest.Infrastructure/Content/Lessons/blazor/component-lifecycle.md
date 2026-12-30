## The order of the methods

A component is created once and then updated many times. The first time, Blazor runs these in order:

1. The instance is created and injected properties are filled in.
2. `SetParametersAsync` receives the parameters from the parent.
3. `OnInitialized`, then `OnInitializedAsync`.
4. `OnParametersSet`, then `OnParametersSetAsync`.
5. The component renders, then `OnAfterRender` and `OnAfterRenderAsync` run.

If `OnInitializedAsync` returns an unfinished task, Blazor renders (and in an interactive component runs `OnAfterRender`) before `OnParametersSet`, which waits for the task.

Later updates from the parent skip step 1 and 3. That matters with routing. With an interactive router (global interactivity or a standalone WebAssembly app), going from `/hero/1` to `/hero/2` reuses the component instance, so data loaded only in `OnInitializedAsync` stays stuck on hero 1. With per-page interactivity you get a new instance, but load in a way that works in both setups.

?> The user navigates from `/hero/1` to `/hero/2`, both handled by the same page component. Which method is the right place to load the hero?
- `OnInitializedAsync`
+ `OnParametersSetAsync`
- The component's constructor
- `OnAfterRenderAsync`
hint: Only one of these runs again when a parameter changes on an existing instance.
why: A reused instance doesn't initialize again. `OnParametersSetAsync` runs for a new instance and each time new parameters arrive.

## Rendering while you wait

When a lifecycle method returns a task that isn't finished, Blazor renders the component right away and renders again when the task completes. The first of those renders happens **before your data exists**. Static rendering and prerendering send HTML differently: unless the page uses `[StreamRendering]`, the server waits for the task and sends the finished result.

```razor
@if (quests is null)
{
    <p>Loading...</p>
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

The common mistake is writing `@quests.Count` without the `null` check. It throws a `NullReferenceException` on the first render, and only when the call is slow enough to be incomplete.

?> This component runs interactively, without prerendering. What does it show while `GetActiveAsync` is still running?
```razor
<p>@(quests?.Count ?? -1)</p>

@code {
    private List<Quest>? quests;

    protected override async Task OnInitializedAsync() =>
        quests = await QuestService.GetActiveAsync();
}
```
- Nothing until the call finishes
+ `-1`
- `0`
- It throws an exception
look: 1
hint: Blazor doesn't wait for the task before the first render. What is `quests` then?
why: The component renders as soon as the incomplete task is returned. `quests` is still `null`, so the fallback `-1` is shown, and the count replaces it when the task completes.

## Parameters arrive again and again

`OnParametersSet` runs again when the parent re-renders and Blazor can't rule out a change. Unchanged simple values such as an `int` or a `string` are skipped, but a list, a class or child content always counts as changed. A new cascading value runs it too. So don't load data on every call. Remember what you loaded:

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

Without the guard, adding one list parameter would be enough for a parent that re-renders on a timer to hit the database every tick.

?> Why does the code compare `loadedId` with `HeroId`?
- Parameters can only be read once
+ `OnParametersSetAsync` can run again even though the id is the same
- It stops the component from re-rendering
- `OnParametersSetAsync` runs before `HeroId` is set
hint: Who decides when this method runs, the child or the parent's renders?
why: The method runs when parameters are set, not only when they differ. The guard limits the database call to real changes.

## After the render

`OnAfterRender` is for work that needs the elements on the page, mostly JavaScript interop. `firstRender` is `true` only the first time for that instance. It never runs during prerendering or static server-side rendering.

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

Changing state here doesn't re-render by itself, not even after the returned task completes. If you must, call `StateHasChanged` behind a condition that becomes false, or you get an endless render loop. Don't load page data here: the user would see an empty render first and prerendering would get nothing.

?> Why is `await nameInput.FocusAsync()` not placed in `OnInitializedAsync`?
- `FocusAsync` can't be awaited there
+ The input element doesn't exist in the browser yet
- `OnInitializedAsync` runs only in WebAssembly
- It would focus the input twice
hint: Compare when each of these methods runs with when the input is first drawn.
why: Element references are filled in once the component has rendered interactively, so they are first usable in `OnAfterRender`.

## Cleaning up

Background work doesn't stop just because the user left the page. Implement `IDisposable` or `IAsyncDisposable`, unhook event handlers, stop timers and cancel pending calls:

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

The token only helps if the method you call actually observes it.

?> A component starts a `PeriodicTimer` loop and never disposes anything. What happens when the user navigates away?
- Blazor stops the loop automatically
+ The loop keeps running and keeps the component in memory
- The browser tab reloads
- The timer pauses until the user returns
hint: Who would tell the loop to stop?
why: Blazor removes the component from the page, but it doesn't cancel work you started. Cancel it in `Dispose`.
