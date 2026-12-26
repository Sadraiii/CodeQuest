## Statisk og interaktiv rendering

En Blazor Web App kan rendere hver komponent i en af fire **render modes**:

| Mode | Hvor den renderer | Interaktiv? |
|---|---|---|
| Statisk server-side rendering (statisk SSR) | på serveren, sendt som ren HTML | nej |
| Interactive Server | på serveren, og UI-opdateringer sendes over en SignalR-forbindelse | ja |
| Interactive WebAssembly | i browseren, på .NET, der kører i WebAssembly | ja |
| Interactive Auto | først Server, derefter WebAssembly, når det er hentet | ja |

Med **statisk SSR** er siden hurtig og enkel, men `@onclick`-handlere gør ingenting, fordi intet lytter i browseren. Formularer virker stadig med almindelige form posts. Vælg en interaktiv mode, hvor der er brug for øjeblikkelig respons, som på en spilskærm eller i en live-editor.

?> En komponent har en knap med `@onclick`, men der er ikke sat en render mode nogen steder. Hvad sker der, når du klikker på knappen?
- Handleren kører på serveren
- Handleren kører i browseren
+ Ingenting: komponenten blev renderet statisk
- Blazor kaster en exception
hint: Statisk rendering laver kun HTML. Er der noget, der lytter efter klikket?
why: Uden en render mode bruger komponenten statisk SSR. Siden er ren HTML, så der er hverken en forbindelse eller en runtime til at køre handleren.

## Vælg en render mode

Sæt render mode med `@rendermode`-direktivet i selve komponenten eller der, hvor den bruges:

```razor
@page "/forge"
@rendermode InteractiveServer

<button @onclick="Strike">Slå på ambolten</button>
<p>Slag: @strikes</p>

@code {
    private int strikes;
    private void Strike() => strikes++;
}
```

```razor
<!-- Der, hvor en komponent bruges -->
<Counter @rendermode="InteractiveWebAssembly" />

<!-- Eller for hele appen, i App.razor -->
<Routes @rendermode="InteractiveServer" />
```

Appen skal også slå de modes, den bruger, til i `Program.cs`, for eksempel med `AddInteractiveServerComponents()` på services og `AddInteractiveServerRenderMode()` på `MapRazorComponents<App>()`. En komponent, der bruger WebAssembly, skal ligge i et projekt, som bliver hentet ned i browseren (`.Client`-projektet i skabelonen).

?> CodeQuest sætter `@rendermode="InteractiveServer"` på `<Routes>` i `App.razor`. Hvad betyder det?
- Kun forsiden er interaktiv
+ Alle sider med en rute er interaktive over en forbindelse til serveren
- Siderne kører i WebAssembly
- Det slår prerendering fra
hint: `Routes` renderer den side, der passer til URL'en.
why: Når render mode sættes på `Routes`, gælder den for hele appen, så alle sider, routeren renderer, bruger Interactive Server.

## Prerendering

Som standard bliver interaktive komponenter **prerendered**: serveren renderer dem først til statisk HTML, så siden vises hurtigt, og derefter tager den interaktive version over. Det betyder, at initialiseringen kan køre to gange: én gang under prerendering og én gang, når komponenten bliver interaktiv.

```razor
@rendermode @(new InteractiveServerRenderMode(prerender: false))
```

Du kan slå prerendering fra som vist ovenfor. I .NET 10 kan du i stedet beholde den og tage data med videre ved at sætte attributten `[PersistentState]` på en public property. Så genbruger den anden initialisering det, den første hentede:

```razor
@code {
    [PersistentState]
    public List<Quest>? Quests { get; set; }

    protected override async Task OnInitializedAsync() =>
        Quests ??= await QuestService.GetActiveAsync();
}
```

?> En interaktiv komponent med prerendering logger en besked i `OnInitializedAsync`. Hvor mange gange kan du se beskeden, når hele siden indlæses?
- Aldrig
- Præcis én gang
+ To gange: under prerendering og igen, når komponenten bliver interaktiv
- Én gang pr. klik
hint: Prerendering opretter komponenten én gang for at lave HTML, og derefter opretter den interaktive runtime den igen.
why: Med prerendering bliver komponenten initialiseret på serveren for at lave HTML'en og så initialiseret igen, når det interaktive circuit eller WebAssembly-runtimen starter.
