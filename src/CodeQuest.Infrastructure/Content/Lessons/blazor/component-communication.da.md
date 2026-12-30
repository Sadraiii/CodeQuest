## Ned med parametre, op med callbacks

En forælder sender data til et barn med `[Parameter]`-properties. Barnet melder tilbage ved at kalde en `EventCallback`, som forælderen har givet det:

```razor
<!-- QuestRow.razor -->
<button @onclick="() => OnDone.InvokeAsync(Quest)">@Quest.Title</button>

@code {
    [Parameter, EditorRequired]
    public Quest Quest { get; set; } = default!;

    [Parameter]
    public EventCallback<Quest> OnDone { get; set; }
}
```

```razor
<!-- i forælderen -->
<QuestRow Quest="quest" OnDone="Complete" />
```

Brug `EventCallback`, ikke `Action` eller `Func`. Når du kalder en `EventCallback`, renderer den komponent, der ejer handleren, også igen. Med en almindelig delegate ændrer forælderen sin tilstand, uden at skærmen følger med.

?> Et barn har `[Parameter] public Action OnDone { get; set; }`. Forælderens handler tæller en tæller op, men tallet på skærmen ændrer sig ikke. Hvad er den bedste rettelse?
- Kald `StateHasChanged` i barnet
+ Erklær parameteren som `EventCallback`
- Gør tælleren `static`
- Sæt `@key` på barnet
hint: Which component needs to render again, and which callback type knows who that is?
why: `EventCallback` dispatches to the component that owns the handler, which then re-renders. An `Action` is only a method call.

## Tovejsbinding på din egen komponent

`@bind-Value` virker på alle komponenter, der har en `Value`-parameter og en `ValueChanged`-callback med den tilsvarende type:

```razor
<!-- Stepper.razor -->
<button @onclick="() => ValueChanged.InvokeAsync(Value + 1)">+1 (@Value)</button>

@code {
    [Parameter]
    public int Value { get; set; }

    [Parameter]
    public EventCallback<int> ValueChanged { get; set; }
}
```

```razor
<Stepper @bind-Value="level" />
```

Barnet tildeler aldrig `Value`. En parameter tilhører forælderen: skriver barnet i den, har forælderen stadig det gamle tal, og de to kommer ud af trit, indtil Blazor sender parametrene igen og overskriver barnets kopi. Barnet spørger, forælderen bestemmer.

?> Hvad går galt, hvis `Stepper` gør `Value++` og aldrig kalder `ValueChanged`?
- Den kan ikke kompileres
+ Forælderen har stadig det gamle tal og kan overskrive barnets
- Forælderen bliver opdateret automatisk
- Knappen holder op med at reagere
hint: Where does the real number live?
why: Assigning a parameter only changes the child's copy. The parent doesn't hear about it, and the next time it sends `Value` down, the child's change is lost.

## Cascading values

Når mange komponenter langt nede i træet skal bruge det samme, for eksempel et tema, er det støj at sende det gennem hvert niveau. Pak i stedet undertræet ind:

```razor
<CascadingValue Value="theme" IsFixed="true">
    @Body
</CascadingValue>

@code {
    private Theme theme = new("ember");
}
```

```razor
@code {
    [CascadingParameter]
    public Theme? Theme { get; set; }
}
```

Der matches på typen, så giv værdien et `Name`, hvis to har samme type. `IsFixed="true"` fortæller Blazor, at værdien ikke bliver skiftet ud, så modtagerne slipper for at abonnere. Cascading values går ikke fra statisk SSR ind i en interaktiv komponent. Til dem registrerer du en værdi på rodniveau med `builder.Services.AddCascadingValue`.

Brug ikke en cascade til noget, kun ét barn skal bruge. En parameter kan ses der, hvor komponenten bruges, det kan en cascade ikke.

?> To `CascadingValue`-komponenter omkring det samme barn leverer begge en `string`. Hvordan vælger barnet den rigtige?
- Efter rækkefølgen på sine properties
+ Med et `Name` på både værdien og `[CascadingParameter]`
- Ved at sætte `IsFixed`
- Det får altid begge, som en liste
hint: Matching by type alone can't tell two strings apart.
why: Give each `CascadingValue` a `Name` and put the same name on the parameter: `[CascadingParameter(Name = "Title")]`.

## Indhold som parameter, og referencer

Med en `RenderFragment` kan forælderen levere markup. En `RenderFragment<T>` får desuden en værdi med hver gang:

```razor
<!-- Panel.razor -->
<section>
    <h2>@Title</h2>
    @ChildContent
</section>

@code {
    [Parameter] public string Title { get; set; } = "";
    [Parameter] public RenderFragment? ChildContent { get; set; }
}
```

Du kan også holde fast i et barn med `@ref` og kalde en metode på det, til ting, der er handlinger snarere end tilstand, som at sætte fokus eller nulstille. Referencen sættes først efter renderingen, så brug den i event handlers eller i `OnAfterRender`. Brug ikke `@ref` til at skubbe data ind i et barn: det går uden om parametrene, og barnet renderer måske ikke igen.

?> Hvornår er det først sikkert at bruge et felt, der udfyldes af `@ref="dialog"`?
- I `OnInitialized`
- I `OnParametersSet`
+ I `OnAfterRender` eller en senere event handler
- I constructoren
hint: The child has to exist before there is anything to refer to.
why: The child is created while the parent renders, so the reference is assigned only after that render.
