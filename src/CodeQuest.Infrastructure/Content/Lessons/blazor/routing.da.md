## Sider og @page

En komponent bliver til en **side med sin egen rute**, når den har et `@page`-direktiv. Routeren sammenligner URL'en med ruteskabelonen og renderer den komponent, der passer:

```razor
@page "/quests"

<h1>Opslagstavle med missioner</h1>
```

En komponent kan have mere end ét `@page`-direktiv, for eksempel `@page "/profile"` og `@page "/character"`. Komponenter uden `@page` er ikke sider: dem renderer du kun inde i andre komponenter.

?> En komponent har ikke noget `@page`-direktiv. Hvad sker der, når du går til dens navn i browseren, for eksempel `/herocard`?
- Routeren finder den ud fra klassenavnet
+ Ingen rute passer, så du får indholdet for "ikke fundet"
- Den renderes inde i layoutet alligevel
- Blazor laver automatisk en rute
hint: Hvordan finder routeren ud af, hvilke URL'er en komponent håndterer?
why: Kun komponenter med `@page` er med i routingen. Resten er bare byggeklodser.

## Ruteparametre

Skriv `{Name}` i skabelonen for at fange en del af URL'en i en parameter med samme navn:

```razor
@page "/heroes/{Name}"
@page "/heroes/{Name}/level/{Level:int}"

<h1>@Name</h1>

@code {
    [Parameter] public string Name { get; set; } = "";
    [Parameter] public int Level { get; set; }
}
```

`:int` er en **route constraint**: ruten passer kun, når det segment er et heltal. Andre muligheder er blandt andet `bool`, `guid`, `long` og `datetime`. `{Level?}` gør et segment valgfrit. Når kun parametrene ændrer sig, for eksempel fra `/heroes/Ada` til `/heroes/Grace`, **genbruger** Blazor den samme komponentinstans. Hent derfor data i `OnParametersSetAsync` og ikke kun i `OnInitializedAsync`.

?> Med `@page "/heroes/{Name}"`, hvad er `Name` så for URL'en `/heroes/Grace`?
+ `"Grace"`
- `"heroes/Grace"`
- `""`
- `null`, fordi den kræver `[SupplyParameterFromQuery]`
hint: Hvilket segment i URL'en står på samme plads som `{Name}`?
why: Routeren sammenligner segmenterne i rækkefølge. `{Name}` står på samme plads som `Grace`, så parameteren bliver sat til `"Grace"`. Værdier i query stringen (`?name=...`) er en anden mekanisme.

## Navigation

Brug almindelige `<a href>`-links eller komponenten `NavLink`. Den tilføjer CSS-klassen `active`, når dens URL passer til den aktuelle side, og det er praktisk i menuer:

```razor
<NavLink href="/quests">Missioner</NavLink>
<NavLink href="/" Match="NavLinkMatch.All">Hjem</NavLink>
```

Vil du navigere fra kode, så injicér `NavigationManager`:

```razor
@inject NavigationManager Navigation

<button @onclick="StartBattle">Kæmp!</button>

@code {
    private void StartBattle() => Navigation.NavigateTo("/bosses/hydra");
}
```

`NavLinkMatch.All` gør kun linket aktivt, når hele URL'en passer. Uden den ville `/` passe til alle sider, fordi `NavLink` som standard kun sammenligner starten af URL'en.

?> Hvorfor bruger et "Hjem"-`NavLink` med `href="/"` normalt `Match="NavLinkMatch.All"`?
- For at genindlæse hele siden
+ Fordi det som standard sammenligner starten af URL'en, og alle URL'er starter med `/`
- Fordi `/` ellers ikke er en gyldig rute
- For at åbne siden i en ny fane
hint: Hvad gør standardværdien `Prefix` med en URL som `/quests`?
why: Standardværdien `NavLinkMatch.Prefix` ville markere Hjem som aktiv på alle sider. `All` kræver, at hele URL'en passer.
