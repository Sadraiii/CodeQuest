## Injecting a service

Components get services from the same dependency injection container as the rest of ASP.NET Core. Register a service in `Program.cs`, then ask for it with `@inject`:

```csharp
// Program.cs
builder.Services.AddScoped<IQuestService, QuestService>();
```

```razor
@page "/quests"
@inject IQuestService Quests

<ul>
    @foreach (var quest in quests)
    {
        <li>@quest.Title</li>
    }
</ul>

@code {
    private IReadOnlyList<Quest> quests = [];

    protected override async Task OnInitializedAsync() =>
        quests = await Quests.GetActiveAsync();
}
```

`@inject IQuestService Quests` declares a property named `Quests` that the framework fills in before the component initializes. In a code-behind class you write `[Inject] private IQuestService Quests { get; set; } = default!;` instead.

?> Where should a component load its starting data from an injected service?
- In its constructor
+ In `OnInitializedAsync`
- In the `@inject` line
- Directly in the markup
hint: Injected properties aren't set yet while the constructor runs.
why: Injected services are assigned after construction, so the component's constructor can't use them. `OnInitializedAsync` runs once the parameters and services are ready.

## Lifetimes in Blazor

The lifetimes mean something specific in a Blazor app:

| Lifetime | Interactive Server | WebAssembly |
|---|---|---|
| Singleton | one instance for the whole server, shared by **every user** | one per browser tab |
| Scoped | one per **circuit** (a user's connection, roughly a browser tab) | one per browser tab (acts like a singleton) |
| Transient | a new instance each time it's injected | the same |

So with Interactive Server, a **scoped** service is the natural home for per-user state, like the current player's shopping cart. A singleton is shared by all users at once, so never keep one user's data in it, and make it thread-safe.

?> On an Interactive Server app, where is it safe to keep the signed-in player's cart?
- A singleton service
+ A scoped service
- A static field
- A transient service, so it's fresh each time
hint: Which lifetime gives one instance per user connection?
why: A scoped service lives for one circuit, so each user gets their own cart. A singleton or a static field would be shared by every user, and a transient would lose the cart between injections.

## Services that outlive a render

When a component subscribes to a service's event, or starts something that must be stopped, implement `IDisposable` and clean up when the component goes away:

```razor
@implements IDisposable
@inject PlayerState Player

<p>Gold: @Player.Gold</p>

@code {
    protected override void OnInitialized() => Player.Changed += Refresh;

    private void Refresh() => InvokeAsync(StateHasChanged);

    public void Dispose() => Player.Changed -= Refresh;
}
```

Events from a service can arrive on a different thread, so `InvokeAsync(StateHasChanged)` hands the re-render back to the component's own context. Without `Dispose`, the service would keep a reference to the old component and keep calling it.

?> What goes wrong if this component never unsubscribes from `Player.Changed`?
- Nothing: Blazor unsubscribes automatically
+ The service keeps the disposed component alive and keeps calling it
- The app doesn't compile
- `StateHasChanged` stops working everywhere
hint: Who holds a reference to whom after `+=`?
why: The event holds a reference to the component's method. Unless you remove it, the component can't be garbage-collected and its handler keeps running after it has left the page.
