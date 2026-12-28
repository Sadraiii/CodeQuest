## Håndtering af events

Du reagerer på DOM-events med `@on{event}`-attributter som `@onclick` og `@onchange`, der peger på en metode eller en lambda:

```razor
<p>Eliksirer: @potions</p>
<button @onclick="Drink">Drik</button>
<button @onclick="() => potions += 5">Køb 5</button>

@code {
    private int potions = 3;

    private void Drink()
    {
        if (potions > 0) { potions--; }
    }
}
```

Når en event handler er færdig, **renderer** Blazor automatisk komponenten igen og opdaterer kun de dele af siden, der har ændret sig. En handler kan også være en `async Task`-metode, og det er sådan, du ville kalde en service.

?> Du klikker to gange på **Drik** i eksemplet ovenfor. Hvad viser siden?
- `Eliksirer: 3`, fordi siden ikke bliver opdateret
+ `Eliksirer: 1`
- `Eliksirer: 2`
- `Eliksirer: 5`
hint: Hvert klik kører handleren, og derefter renderer Blazor igen.
why: Hvert klik trækker 1 fra `potions`, og Blazor renderer igen efter handleren, så 3 bliver til 2 og derefter til 1.

## Tovejsbinding med @bind

`@bind` forbinder et inputfelt med et felt i koden i **begge retninger**: inputtet viser feltets værdi, og ændringer i inputtet opdaterer feltet.

```razor
<input @bind="heroName" />
<p>Hej, @heroName!</p>

@code {
    private string heroName = "Ada";
}
```

Som standard opdaterer `@bind` på et `<input>` ved **change**-eventet, som udløses, når inputtet mister fokus (eller du trykker Enter). Vil du opdatere ved hvert tastetryk, skal du vælge eventet selv:

```razor
<input @bind="heroName" @bind:event="oninput" />
```

?> Hvorfor ændrer `Hej, @heroName!` sig måske ikke, mens du skriver, når du bruger `@bind` alene?
- `@bind` går kun én vej
+ Feltet opdateres ved `change`, som udløses, når inputtet mister fokus
- Siden skal genindlæses manuelt
- Strenge kan ikke bindes
hint: Hvilket DOM-event lytter `@bind` alene efter på et input?
why: `@bind` alene bruger `onchange`. Tilføj `@bind:event="oninput"` for at opdatere feltet, mens du skriver.

## Kør kode efter en binding

Skal der ske noget, efter at den bundne værdi har ændret sig, for eksempel at gemme eller filtrere, så brug `@bind:after` i stedet for en handler, der selv sætter feltet:

```razor
<input @bind="search" @bind:event="oninput" @bind:after="FilterAsync" />

@code {
    private string search = "";

    private async Task FilterAsync()
    {
        // search har allerede den nye værdi her
        await Task.Delay(10);
    }
}
```

Du kan også binde checkbokse (`bool`), tal (`int`, `decimal` og så videre) og `<select>`. Blazor konverterer mellem teksten i inputtet og feltets type. Hvis en værdi ikke kan konverteres, for eksempel `"abc"` til en `int`, beholder feltet sin gamle værdi.

?> Hvornår kører en `@bind:after`-metode?
- Før feltet bliver opdateret
+ Efter at feltet er blevet opdateret med den nye værdi
- Kun når formularen bliver sendt
- Kun for checkbokse
hint: Navnet afslører rækkefølgen.
why: `@bind:after` kører, når Blazor har lagt den nye værdi i det bundne felt, så metoden kan bruge den med det samme.
