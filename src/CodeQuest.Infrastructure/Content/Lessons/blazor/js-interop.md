## Calling JavaScript from .NET

Some things only JavaScript can do, like using a browser API or a JS library. Inject `IJSRuntime` and call a JavaScript function by name:

```js
// wwwroot/js/effects.js
export function shake(element) {
    element.animate([{ transform: "translateX(-6px)" }, { transform: "translateX(6px)" }], 200);
}
export function prompt(question) {
    return window.prompt(question);
}
```

```razor
@inject IJSRuntime JS

<div @ref="arena">The arena</div>
<button @onclick="Hit">Hit</button>

@code {
    private ElementReference arena;
    private IJSObjectReference? effects;

    private async Task Hit()
    {
        effects ??= await JS.InvokeAsync<IJSObjectReference>("import", "./js/effects.js");
        await effects.InvokeVoidAsync("shake", arena);
    }
}
```

`import` loads a JavaScript **module** and gives back a reference to it. `InvokeVoidAsync` calls a function and ignores its result; `InvokeAsync<T>` returns a value converted from JSON to `T`. `@ref` captures an element so you can pass it to JavaScript.

?> Which call reads a string answer back from the `prompt` function above?
- `effects.InvokeVoidAsync("prompt", "Name?")`
+ `effects.InvokeAsync<string>("prompt", "Name?")`
- `JS.Prompt("Name?")`
- `effects.prompt("Name?")`
hint: Which method returns a value, and how do you say what type it is?
why: `InvokeAsync<T>` returns the function's result, deserialized to `T`. `InvokeVoidAsync` discards the result.

## When JavaScript is available

JavaScript runs in the browser, so interop calls only work once the component is **interactive and rendered**. During prerendering on the server there's no browser to talk to. The safe place for setup is `OnAfterRenderAsync`:

```razor
@code {
    private ElementReference canvas;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await JS.InvokeVoidAsync("startParticles", canvas);
        }
    }
}
```

`firstRender` is `true` only the first time, so the setup runs once. Element references captured with `@ref` are also only filled in after rendering.

?> Why not call `JS.InvokeVoidAsync` in `OnInitializedAsync` of a prerendered component?
- `OnInitializedAsync` can't be async
+ During prerendering there's no browser connection yet, so the call fails
- JavaScript can only be called from button handlers
- It would run the JavaScript twice in the browser
hint: Where does prerendering happen?
why: Prerendering runs on the server before any browser connection exists, so interop throws. `OnAfterRenderAsync` only runs once the component is interactive in the browser.

## Calling .NET from JavaScript

JavaScript can call back into .NET. Mark the method `[JSInvokable]` and give JavaScript a reference to the object with `DotNetObjectReference`:

```razor
@implements IDisposable
@inject IJSRuntime JS

@code {
    private DotNetObjectReference<Arena>? self;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            self = DotNetObjectReference.Create(this);
            await JS.InvokeVoidAsync("watchKeys", self);
        }
    }

    [JSInvokable]
    public void OnKey(string key) { /* react to the key */ }

    public void Dispose() => self?.Dispose();
}
```

```js
window.watchKeys = (dotnet) =>
    document.addEventListener("keydown", e => dotnet.invokeMethodAsync("OnKey", e.key));
```

Dispose the `DotNetObjectReference` when the component goes away, or it stays alive. CodeQuest's code editor uses exactly this pattern to run your code when you press Ctrl + Enter.

?> What must a .NET method have so JavaScript can call it with `invokeMethodAsync`?
- It must be `static`
+ The `[JSInvokable]` attribute
- A name that starts with `Js`
- It must return `Task`
hint: Blazor only exposes methods you opt in.
why: Only methods marked `[JSInvokable]` can be called from JavaScript. They can be instance methods (through a `DotNetObjectReference`) or static ones.
