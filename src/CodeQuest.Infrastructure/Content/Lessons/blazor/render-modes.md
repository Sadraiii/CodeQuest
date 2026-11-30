## Static and interactive rendering

A Blazor Web App can render each component in one of four **render modes**:

| Mode | Where it renders | Interactive? |
|---|---|---|
| Static server-side rendering (static SSR) | on the server, sent as plain HTML | no |
| Interactive Server | on the server, UI updates sent over a SignalR connection | yes |
| Interactive WebAssembly | in the browser, on .NET running in WebAssembly | yes |
| Interactive Auto | Server at first, then WebAssembly once it's downloaded | yes |

With **static SSR**, the page is fast and simple, but `@onclick` handlers do nothing because nothing is listening in the browser. Forms still work through normal form posts. Choose an interactive mode where you need instant feedback, like a game screen or a live editor.

?> A component has a button with `@onclick`, but no render mode is set anywhere. What happens when you click it?
- The handler runs on the server
- The handler runs in the browser
+ Nothing: the component was rendered statically
- Blazor throws an exception
hint: Static rendering produces HTML only. Is anything listening for the click?
why: Without a render mode, the component uses static SSR. The page is plain HTML, so there's no connection or runtime to run the handler.

## Choosing a render mode

Set the mode with the `@rendermode` directive on a component, or where it's used:

```razor
@page "/forge"
@rendermode InteractiveServer

<button @onclick="Strike">Strike the anvil</button>
<p>Strikes: @strikes</p>

@code {
    private int strikes;
    private void Strike() => strikes++;
}
```

```razor
<!-- At the place where a component is used -->
<Counter @rendermode="InteractiveWebAssembly" />

<!-- Or for the whole app, in App.razor -->
<Routes @rendermode="InteractiveServer" />
```

The app must also enable the modes it uses in `Program.cs`, for example `AddInteractiveServerComponents()` on the services and `AddInteractiveServerRenderMode()` on `MapRazorComponents<App>()`. A component that uses WebAssembly must live in a project that is downloaded to the browser (the `.Client` project in the template).

?> CodeQuest sets `@rendermode="InteractiveServer"` on `<Routes>` in `App.razor`. What does that do?
- Only the home page is interactive
+ Every routed page is interactive, over a server connection
- Pages run in WebAssembly
- It disables prerendering
hint: `Routes` renders whichever page matches the URL.
why: Setting the mode on `Routes` makes it apply globally, so every page the router renders is Interactive Server.

## Prerendering

By default, interactive components are **prerendered**: the server first renders them to static HTML so the page appears quickly, then the interactive version takes over. That means initialization can run twice: once while prerendering and once when the component becomes interactive.

```razor
@rendermode @(new InteractiveServerRenderMode(prerender: false))
```

You can turn prerendering off as above. In .NET 10 you can instead keep it and carry data across with the `[PersistentState]` attribute on a public property, so the second initialization reuses what the first loaded:

```razor
@code {
    [PersistentState]
    public List<Quest>? Quests { get; set; }

    protected override async Task OnInitializedAsync() =>
        Quests ??= await QuestService.GetActiveAsync();
}
```

?> A prerendered interactive component logs a message in `OnInitializedAsync`. On a full page load, how many times might you see it?
- Never
- Exactly once
+ Twice: during prerendering and again when it becomes interactive
- Once per click
hint: Prerendering creates the component once to make HTML, then the interactive runtime creates it again.
why: With prerendering, the component is initialized on the server to produce the HTML, then initialized again when the interactive circuit or WebAssembly runtime starts.
