## Injicér en service

Komponenter får services fra den samme dependency injection-container som resten af ASP.NET Core. Registrér en service i `Program.cs`, og bed om den med `@inject`:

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

`@inject IQuestService Quests` erklærer en property med navnet `Quests`, som frameworket udfylder, før komponenten bliver initialiseret. I en code-behind-klasse skriver du i stedet `[Inject] private IQuestService Quests { get; set; } = default!;`.

?> Hvor bør en komponent hente sine startdata fra en injiceret service?
- I sin constructor
+ I `OnInitializedAsync`
- I `@inject`-linjen
- Direkte i markuppen
hint: Injicerede properties er ikke sat endnu, mens constructoren kører.
why: Injicerede services bliver sat, efter at objektet er oprettet, så komponentens constructor kan ikke bruge dem. `OnInitializedAsync` kører, når parametre og services er klar.

## Levetider i Blazor

Levetiderne (lifetimes) betyder noget bestemt i en Blazor-app:

| Levetid | Interactive Server | WebAssembly |
|---|---|---|
| Singleton | én instans for hele serveren, delt af **alle brugere** | én pr. browserfane |
| Scoped | én pr. **circuit** (en brugers forbindelse, cirka det samme som en browserfane) | én pr. browserfane (opfører sig som en singleton) |
| Transient | en ny instans, hver gang den bliver injiceret | det samme |

Med Interactive Server hører data om den enkelte bruger, for eksempel spillerens indkøbskurv, altså hjemme i en **scoped** service. En singleton deles af alle brugere på én gang, så gem aldrig en enkelt brugers data i den, og sørg for, at den er trådsikker.

?> Hvor er det sikkert at gemme den indloggede spillers indkøbskurv i en app med Interactive Server?
- I en singleton-service
+ I en scoped service
- I et statisk felt
- I en transient service, så den er ny hver gang
hint: Hvilken levetid giver én instans pr. brugerforbindelse?
why: En scoped service lever lige så længe som ét circuit, så hver bruger får sin egen kurv. En singleton eller et statisk felt ville blive delt af alle brugere, og en transient service ville miste kurven mellem hver injektion.

## Services, der lever længere end komponenten

Når en komponent abonnerer på et event fra en service eller starter noget, der skal stoppes igen, skal du implementere `IDisposable` og rydde op, når komponenten forsvinder:

```razor
@implements IDisposable
@inject PlayerState Player

<p>Guld: @Player.Gold</p>

@code {
    protected override void OnInitialized() => Player.Changed += Refresh;

    private void Refresh() => InvokeAsync(StateHasChanged);

    public void Dispose() => Player.Changed -= Refresh;
}
```

Events fra en service kan komme på en anden tråd, så `InvokeAsync(StateHasChanged)` sender renderingen tilbage til komponentens egen kontekst. Uden `Dispose` ville servicen beholde en reference til den gamle komponent og blive ved med at kalde den.

?> Hvad går galt, hvis komponenten aldrig afmelder sig `Player.Changed`?
- Ingenting: Blazor afmelder automatisk
+ Servicen holder den nedlagte komponent i live og bliver ved med at kalde den
- Appen kan ikke kompileres
- `StateHasChanged` holder op med at virke overalt
hint: Hvem har en reference til hvem efter `+=`?
why: Eventet har en reference til komponentens metode. Hvis du ikke fjerner den, kan garbage collectoren ikke rydde komponenten op, og dens handler bliver ved med at køre, efter at komponenten er væk fra siden.
