## Where should the state live?

Every piece of state has an owner and a lifetime. Pick the smallest one that works:

| State | Where |
|---|---|
| Only one component uses it | a field |
| A parent and its children | the parent, passed down |
| Components all over the page | a scoped service |
| Should survive a bookmark or a shared link | the URL |
| Should survive a reload | browser storage or your database |

The common mistake is a `static` field. On the server it is one value for **every user** of the app.

```razor
@page "/quests"

@code {
    [SupplyParameterFromQuery]
    public string? Filter { get; set; }
}
```

`/quests?Filter=open` now sets `Filter`, and the back button works for free.

?> Which is the best home for the search filter on a list page, so that a shared link shows the same results?
- A `static` field
- A scoped service
+ The query string
- A field in the component
hint: What travels along when someone copies the address?
why: Only the URL is part of the link. The other places disappear or aren't shared with the person who opens it.

## A state container

For state shared across the page, put it in a plain class with an event, and register it as scoped:

```csharp
public sealed class CartState
{
    private readonly List<string> items = [];

    public IReadOnlyList<string> Items => items;

    public event Action? Changed;

    public void Add(string item)
    {
        items.Add(item);
        Changed?.Invoke();
    }
}
```

```csharp
builder.Services.AddScoped<CartState>();
```

Keep the list private. If callers can add to it directly, nothing raises `Changed` and the screen goes stale.

?> A component calls a method that changes state in a shared service, but the badge in the header doesn't update. What is missing?
- The service should be transient
+ The header must subscribe to the service's change event and re-render
- The header needs `@key`
- The list must be `static`
hint: Blazor doesn't watch your objects. Who tells the header?
why: A service is an ordinary object. Components that show its data must listen for a notification and call `StateHasChanged`.

## Listening safely

```razor
@implements IDisposable
@inject CartState Cart

<span>@Cart.Items.Count</span>

@code {
    protected override void OnInitialized() => Cart.Changed += Refresh;

    private void Refresh() => InvokeAsync(StateHasChanged);

    public void Dispose() => Cart.Changed -= Refresh;
}
```

`InvokeAsync` moves the render onto the component's own synchronization context, which you need when the event is raised from a timer or another thread. `Dispose` removes the subscription, otherwise the service keeps every old component alive.

?> Why does `Refresh` wrap `StateHasChanged` in `InvokeAsync`?
- To make the render slower
+ The event may be raised outside the component's synchronization context
- `StateHasChanged` returns a task
- To subscribe again
hint: Think about an event raised by a background timer.
why: `StateHasChanged` throws if called from outside the renderer's context. `InvokeAsync` hands the call over to it.

## Surviving a reload

Memory is gone after a full reload. On server-side Blazor you can keep small values in the browser, encrypted with ASP.NET Core Data Protection:

```razor
@using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage
@inject ProtectedSessionStorage Storage

@code {
    private int? count;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            var saved = await Storage.GetAsync<int>("count");
            count = saved.Success ? saved.Value : 0;
            StateHasChanged();
        }
    }
}
```

`ProtectedSessionStorage` lasts for the tab, `ProtectedLocalStorage` until removed. Neither exists during prerendering, which is why the read waits for the first render. Keep it to a few kilobytes, and never treat it as the truth for money, scores or permissions.

?> Why is the storage read not done in `OnInitializedAsync` in a prerendered component?
- Storage can only be read once
+ Browser storage can't be reached while the server is prerendering
- `OnInitializedAsync` is synchronous
- The data would be decrypted twice
hint: During prerendering there is no interactive browser to talk to.
why: Storage goes through JavaScript interop, which isn't available during prerendering. After the first interactive render it is.

## PersistentState in .NET 10

.NET 10 adds `[PersistentState]`. Mark a public property and Blazor carries its value from prerendering to the interactive component:

```razor
@code {
    [PersistentState]
    public List<Quest>? Quests { get; set; }

    protected override async Task OnInitializedAsync() =>
        Quests ??= await QuestService.GetActiveAsync();
}
```

With Interactive Server it is also used to restore state after a circuit is lost, for instance after a long disconnect. It is not a database: a page refresh loses it, the data must serialize to JSON, and restoring isn't guaranteed. Persist what you can't cheaply load again.

?> A user presses refresh. Is a value marked `[PersistentState]` enough to bring it back?
- Yes, it is saved permanently
+ No, store it in browser storage or a database for that
- Yes, but only for strings
- Only if the property is `static`
hint: It bridges prerendering and lost connections, not new page loads.
why: A refresh starts a new page and a new circuit. Anything that must survive it needs real storage.
