## Hvor skal tilstanden ligge?

Al tilstand har en ejer og en levetid. Vælg den mindste, der virker:

| Tilstand | Hvor |
|---|---|
| Kun én komponent bruger den | et felt |
| En forælder og dens børn | forælderen, sendt ned |
| Komponenter overalt på siden | en scoped service |
| Skal overleve et bogmærke eller et delt link | URL'en |
| Skal overleve en genindlæsning | browserens lager eller din database |

Den typiske fejl er et `static`-felt. På serveren er det én værdi for **alle brugere** af appen.

```razor
@page "/quests"

@code {
    [SupplyParameterFromQuery]
    public string? Filter { get; set; }
}
```

`/quests?Filter=open` sætter nu `Filter`, og tilbage-knappen virker helt gratis.

?> Hvor bør søgefilteret på en listeside ligge, så et delt link viser de samme resultater?
- I et `static`-felt
- I en scoped service
+ I query-strengen
- I et felt i komponenten
hint: What travels along when someone copies the address?
why: Only the URL is part of the link. The other places disappear or aren't shared with the person who opens it.

## En state container

Til tilstand, der deles på tværs af siden, lægger du den i en almindelig klasse med et event og registrerer den som scoped:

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

Hold listen private. Kan andre tilføje direkte til den, er der intet, der udløser `Changed`, og skærmen viser forældede data.

?> En komponent kalder en metode, der ændrer tilstanden i en delt service, men tælleren i headeren opdateres ikke. Hvad mangler?
- Servicen skal være transient
+ Headeren skal abonnere på servicens change-event og rendere igen
- Headeren mangler `@key`
- Listen skal være `static`
hint: Blazor doesn't watch your objects. Who tells the header?
why: A service is an ordinary object. Components that show its data must listen for a notification and call `StateHasChanged`.

## Lyt sikkert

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

`InvokeAsync` flytter renderingen over på komponentens egen synchronization context, hvilket er nødvendigt, når eventet udløses fra en timer eller en anden tråd. `Dispose` fjerner abonnementet, ellers holder servicen alle gamle komponenter i live.

?> Hvorfor pakker `Refresh` `StateHasChanged` ind i `InvokeAsync`?
- For at gøre renderingen langsommere
+ Eventet kan blive udløst uden for komponentens synchronization context
- `StateHasChanged` returnerer en task
- For at abonnere igen
hint: Think about an event raised by a background timer.
why: `StateHasChanged` throws if called from outside the renderer's context. `InvokeAsync` hands the call over to it.

## Overlev en genindlæsning

Hukommelsen er væk efter en fuld genindlæsning. I Blazor på serveren kan du gemme små værdier i browseren, krypteret med ASP.NET Core Data Protection:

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

`ProtectedSessionStorage` holder, så længe fanen er åben, `ProtectedLocalStorage`, til værdien fjernes. Ingen af dem virker under prerendering, og derfor venter læsningen til første rendering. Hold dig til nogle få kilobytes, og brug det aldrig som sandheden om penge, point eller rettigheder.

?> Hvorfor læses lageret ikke i `OnInitializedAsync` i en komponent med prerendering?
- Lageret kan kun læses én gang
+ Browserens lager kan ikke nås, mens serveren prerenderer
- `OnInitializedAsync` er synkron
- Dataene ville blive dekrypteret to gange
hint: During prerendering there is no interactive browser to talk to.
why: Storage goes through JavaScript interop, which isn't available during prerendering. After the first interactive render it is.

## PersistentState i .NET 10

.NET 10 tilføjer `[PersistentState]`. Sæt attributten på en public property, så tager Blazor værdien med fra prerendering til den interaktive komponent:

```razor
@code {
    [PersistentState]
    public List<Quest>? Quests { get; set; }

    protected override async Task OnInitializedAsync() =>
        Quests ??= await QuestService.GetActiveAsync();
}
```

Med Interactive Server bruges den også til at genskabe tilstand, når et circuit er gået tabt, for eksempel efter en lang afbrydelse. Det er ikke en database: en genindlæsning af siden mister den, dataene skal kunne serialiseres til JSON, og genskabelsen er ikke garanteret. Gem det, du ikke billigt kan hente igen.

?> En bruger genindlæser siden. Er det nok, at værdien er markeret med `[PersistentState]`, for at få den tilbage?
- Ja, den gemmes permanent
+ Nej, til det skal den gemmes i browserens lager eller en database
- Ja, men kun for strenge
- Kun hvis den property er `static`
hint: It bridges prerendering and lost connections, not new page loads.
why: A refresh starts a new page and a new circuit. Anything that must survive it needs real storage.
