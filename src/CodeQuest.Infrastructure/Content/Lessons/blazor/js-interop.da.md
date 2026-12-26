## Kald JavaScript fra .NET

Nogle ting kan kun JavaScript, for eksempel at bruge et browser-API eller et JS-bibliotek. Injicér `IJSRuntime`, og kald en JavaScript-funktion ved navn:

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

<div @ref="arena">Arenaen</div>
<button @onclick="Hit">Slå</button>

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

`import` indlæser et JavaScript-**modul** og giver dig en reference til det. `InvokeVoidAsync` kalder en funktion og ignorerer resultatet, mens `InvokeAsync<T>` returnerer en værdi, der er konverteret fra JSON til `T`. `@ref` giver dig en reference til et element, så du kan sende det videre til JavaScript.

?> Hvilket kald henter et svar som streng fra `prompt`-funktionen ovenfor?
- `effects.InvokeVoidAsync("prompt", "Navn?")`
+ `effects.InvokeAsync<string>("prompt", "Navn?")`
- `JS.Prompt("Navn?")`
- `effects.prompt("Navn?")`
hint: Hvilken metode returnerer en værdi, og hvordan angiver du dens type?
why: `InvokeAsync<T>` returnerer funktionens resultat, deserialiseret til `T`. `InvokeVoidAsync` smider resultatet væk.

## Hvornår er JavaScript klar?

JavaScript kører i browseren, så interop-kald virker først, når komponenten er **interaktiv og renderet**. Under prerendering på serveren er der ingen browser at tale med. Det sikre sted til opsætning er `OnAfterRenderAsync`:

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

`firstRender` er kun `true` første gang, så opsætningen kører én gang. Elementreferencer fra `@ref` bliver også først udfyldt efter rendering.

?> Hvorfor skal du ikke kalde `JS.InvokeVoidAsync` i `OnInitializedAsync` i en komponent med prerendering?
- `OnInitializedAsync` kan ikke være async
+ Under prerendering er der endnu ingen forbindelse til browseren, så kaldet fejler
- JavaScript kan kun kaldes fra handlere på knapper
- Det ville køre JavaScript-koden to gange i browseren
hint: Hvor foregår prerendering?
why: Prerendering kører på serveren, før der er nogen forbindelse til browseren, så interop kaster en exception. `OnAfterRenderAsync` kører først, når komponenten er interaktiv i browseren.

## Kald .NET fra JavaScript

JavaScript kan også kalde tilbage til .NET. Markér metoden med `[JSInvokable]`, og giv JavaScript en reference til objektet med `DotNetObjectReference`:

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
    public void OnKey(string key) { /* reagér på tasten */ }

    public void Dispose() => self?.Dispose();
}
```

```js
window.watchKeys = (dotnet) =>
    document.addEventListener("keydown", e => dotnet.invokeMethodAsync("OnKey", e.key));
```

Kald `Dispose` på din `DotNetObjectReference`, når komponenten forsvinder, ellers bliver den i hukommelsen. CodeQuests kodeeditor bruger netop dette mønster til at køre din kode, når du trykker Ctrl + Enter.

?> Hvad skal en .NET-metode have, for at JavaScript kan kalde den med `invokeMethodAsync`?
- Den skal være `static`
+ Attributten `[JSInvokable]`
- Et navn, der starter med `Js`
- Den skal returnere `Task`
hint: Blazor giver kun adgang til metoder, du selv har valgt til.
why: Kun metoder markeret med `[JSInvokable]` kan kaldes fra JavaScript. De kan være instansmetoder (gennem en `DotNetObjectReference`) eller statiske.
