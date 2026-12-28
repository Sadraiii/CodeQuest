## Render less

A component renders again after its events, after `StateHasChanged` and when the parent passes parameters. Blazor skips the last case when all parameters are unchanged simple values such as `int`, `string` or `DateTime`. A list or class parameter always counts as changed.

When a heavy component doesn't need to redraw, override `ShouldRender`:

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

The first render always happens. Measure before you do this: a wrong condition leaves stale data on screen, which is worse than a slow render. Here a new badge with the same score is never shown.

?> Why can a `List<string>` parameter make a child render every time the parent does?
- Lists are copied on each render
+ Blazor can't tell whether a complex value changed, so it assumes it did
- `foreach` forces a render
- Lists can't be parameters
hint: The reference can be the same while the content differs.
why: Change detection only trusts known immutable types. For anything else it renders.

## Long lists

Rendering ten thousand rows costs time and memory even though the user sees twenty. `Virtualize` renders only the rows around the visible area:

```razor
<div style="height:400px;overflow-y:auto">
    <Virtualize Items="quests" Context="quest" ItemSize="32">
        <div @key="quest.Id" style="height:32px">@quest.Title</div>
    </Virtualize>
</div>
```

Rows should all have the same height, and `ItemSize` (default 50 pixels) should match it. For data you don't want in memory, use `ItemsProvider` and fetch one window at a time.

`@key` tells Blazor which element belongs to which item, so inserting at the top doesn't move input text to the wrong row. Keys must be unique among siblings. A list index is a poor key, because it changes when the list does.

?> A list has an input in every row. After you insert an item at the top, the typed text sits next to the wrong item. What fixes it?
- `ShouldRender`
+ `@key` with each item's id
- `IsFixed`
- A larger `ItemSize`
hint: Blazor needs a way to match old rows with new items.
why: With `@key`, Blazor moves the existing elements along with their items instead of reusing them by position.

## Cheaper trees

Each component instance has its own overhead. Thousands of tiny ones add up, so inline a one-line child in a big loop, or use a `RenderFragment`. For a cascading value that never changes, set `IsFixed="true"`. Events that fire constantly, like `mousemove`, should be throttled in JavaScript.

Don't apply these everywhere. Small components are easier to read, and most pages never notice the difference.

?> Which change is most likely to help a table with 5,000 rows where each cell is its own component?
- Adding `async` to the handlers
+ Rendering the cells as plain markup and virtualizing the rows
- Making the fields `static`
- Calling `StateHasChanged` more often
hint: Count the component instances.
why: The cost is mostly the number of instances and nodes. Fewer components and fewer rendered rows cut both.

## Publishing WebAssembly

Publish in Release:

```bash
dotnet publish -c Release
```

The browser downloads your app, so size matters. The publish step trims unused code and writes compressed files. Check that the host serves them with `Content-Encoding: br` or `gzip`. Trimming can remove members that are only reached through reflection, so test the published build.

Ahead-of-time compilation is opt-in and needs the `wasm-tools` workload:

```xml
<PropertyGroup>
  <RunAOTCompilation>true</RunAOTCompilation>
</PropertyGroup>
```

It speeds up CPU-heavy work, but the download is often about twice as big. Don't turn it on for a form-and-table app.

?> When is AOT compilation worth it?
- For every app, it only has benefits
+ For CPU-heavy work where a larger download is acceptable
- To make the first load faster
- To hide secrets in the code
hint: What do you pay for the speed?
why: AOT trades a larger download for faster execution. Code sent to the browser is never secret.

## Running Interactive Server in production

Every connected user holds a circuit in server memory, roughly 250 KB for a minimal app and more with your state. So memory usually runs out first.

- Allow **WebSockets** through proxies. The fallback, long polling, is slower.
- With several instances, enable **session affinity** so a user returns to the same server.
- Share the **Data Protection keys** between instances.
- Azure SignalR Service can take over the connections when you scale out. It is optional.

A restart or deployment ends the circuits, so keep anything valuable in a database.

?> You run two instances behind a load balancer without session affinity, and users keep getting disconnected. Why?
- Blazor only runs on one core
+ Requests can reach a server that doesn't hold the user's circuit
- WebAssembly is missing
- The trimmer removed SignalR
hint: Where does a circuit live?
why: A circuit exists in one server's memory. Session affinity keeps the user's requests going to that server.
