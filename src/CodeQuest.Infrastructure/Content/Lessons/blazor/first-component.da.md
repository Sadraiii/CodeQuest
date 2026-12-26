## Hvad er en komponent?

En Blazor-app er bygget af **Razor-komponenter**: `.razor`-filer, der blander HTML og C#. Hver fil bliver til en C#-klasse, og filnavnet er komponentens navn. Derfor skal det starte med et **stort bogstav**:

```razor
@* HeroCard.razor *@
<div class="card">
    <h2>Ada</h2>
    <p>Kodetroldmand på niveau 3</p>
</div>
```

Du bruger en komponent ligesom et HTML-element med komponentens navn som tag: `<HeroCard />`. Komponenter kan indeholde andre komponenter, og sådan bygger man en hel side op.

?> Hvilket filnavn virker til en komponent, du vil bruge som `<QuestLog />`?
- `quest-log.razor`
- `questLog.razor`
+ `QuestLog.razor`
- `QuestLog.cshtml`
hint: Tagget skal passe til navnet på en C#-klasse, og Blazor skal kunne kende forskel på komponenter og HTML-elementer.
why: Filnavnet bliver til klassenavnet, og komponentnavne skal starte med et stort bogstav. `.cshtml` er til Razor Pages og MVC-views, ikke til komponenter.

## Razor-syntaks

`@` skifter fra HTML til C#. Brug det til udtryk, og læg felter og metoder i en `@code`-blok:

```razor
<h2>@name</h2>
<p>XP: @(xp + bonus)</p>

@if (xp >= 1000)
{
    <span class="badge">Veteran</span>
}

<ul>
    @foreach (var quest in quests)
    {
        <li>@quest</li>
    }
</ul>

@code {
    private string name = "Ada";
    private int xp = 1200;
    private int bonus = 50;
    private string[] quests = ["Opvarmning", "Hydrajagt"];
}
```

Sæt parenteser om alt, der er mere end et simpelt navn, for eksempel `@(xp + bonus)`. Værdier, du skriver med `@`, bliver **HTML-encoded**. Tekst som `<b>` vises altså som tekst og bliver ikke til markup.

?> Hvad renderer `<p>@(2 + 3) guld</p>`?
+ `<p>5 guld</p>`
- `<p>2 + 3 guld</p>`
- `<p>@(2 + 3) guld</p>`
- `<p>23 guld</p>`
hint: Et Razor-udtryk i parentes bliver beregnet som C#.
why: `@( ... )` beregner C#-udtrykket og skriver resultatet, så `2 + 3` bliver til `5`.

## Parametre

En komponent får data fra sin parent gennem **parametre**: public properties markeret med `[Parameter]`. Parent-komponenten sætter dem som attributter:

```razor
@* HeroCard.razor *@
<div class="card">
    <h2>@Name</h2>
    <p>Niveau @Level</p>
</div>

@code {
    [Parameter] public string Name { get; set; } = "";
    [Parameter] public int Level { get; set; } = 1;
}
```

```razor
<HeroCard Name="Ada" Level="3" />
<HeroCard Name="@hero.Name" Level="hero.Level" />
```

Parametre går **nedad**, fra parent til child. Når parent-komponenten renderer igen med nye værdier, får child-komponenten dem også. Lad være med at ændre en parameters værdi inde i child-komponenten. Gem den i stedet i dit eget felt.

?> En parent renderer `<HeroCard Name="Ada" />`. Hvad er `Level` i child-komponenten?
- `0`
+ `1`
- `null`
- Koden kan ikke kompileres, før `Level` er sat
hint: Se på, hvordan propertyen er erklæret i child-komponenten.
why: Parametre, som parent-komponenten ikke sætter, beholder deres startværdi, og `Level` starter på `1`.
