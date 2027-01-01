## EditForm og inputkomponenter

Formularer i Blazor starter med en `EditForm`, der er bundet til et **modelobjekt**. Inputkomponenter som `InputText`, `InputNumber`, `InputSelect` og `InputCheckbox` binder til modellens properties med `@bind-Value`:

```razor
<EditForm Model="hero" OnValidSubmit="Save" FormName="new-hero">
    <label>Navn <InputText @bind-Value="hero.Name" /></label>
    <label>Niveau <InputNumber @bind-Value="hero.Level" /></label>
    <button type="submit">Opret</button>
</EditForm>

@code {
    [SupplyParameterFromForm]
    private HeroForm hero { get; set; } = new();

    private void Save() => Console.WriteLine($"Gemte {hero.Name}");

    public class HeroForm
    {
        public string? Name { get; set; }
        public int Level { get; set; } = 1;
    }
}
```

Inputkomponenter kan mere end almindelige `<input>`-tags: de holder styr på, hvilke felter der er ændret, viser valideringsstatus med CSS-klasser og konverterer tekst til propertyens type. `FormName` og `[SupplyParameterFromForm]` får formularen til at virke, når siden renderes statisk på serveren. I en interaktiv komponent gør de ingen skade.

?> Gør formularen færdig, så den holder `hero` opdateret og kalder `Save`, når indtastningen er gyldig.
```fill
<EditForm «Model»="hero" «OnValidSubmit»="Save" FormName="new-hero">
    <InputText «@bind-Value»="hero.Name" />
    <button type="submit">Create</button>
</EditForm>
```
decoy: @onclick
decoy: value
decoy: Context
hint: Én attribut siger, hvilket objekt formularen redigerer, én hvad der skal ske, når den er gyldig, og én binder feltet.
why: `Model` er objektet, `OnValidSubmit` kører kun, når valideringen lykkes, og `@bind-Value` holder egenskaben og feltet i takt.

## Validering med data annotations

Tilføj regler til modellen med attributter fra `System.ComponentModel.DataAnnotations`, og sæt en `DataAnnotationsValidator` ind i formularen:

```razor
<EditForm Model="hero" OnValidSubmit="Save" FormName="new-hero">
    <DataAnnotationsValidator />
    <ValidationSummary />

    <InputText @bind-Value="hero.Name" />
    <ValidationMessage For="() => hero.Name" />

    <InputNumber @bind-Value="hero.Level" />
    <button type="submit">Opret</button>
</EditForm>

@code {
    public class HeroForm
    {
        [Required, StringLength(20, MinimumLength = 2)]
        public string? Name { get; set; }

        [Range(1, 100)]
        public int Level { get; set; } = 1;
    }
}
```

`ValidationSummary` viser alle fejl samlet, mens `ValidationMessage` viser fejlene for ét felt. Valideringen kører, når felter ændres, og når formularen bliver sendt.

?> En bruger sender formularen med et tomt navn. Hvad sker der?
- `Save` kører og får et tomt navn
+ `Save` kører ikke, og fejlbeskederne vises
- Siden genindlæses, og formularen bliver tømt
- Der bliver kastet en exception
hint: Hvilken callback bruger formularen: `OnSubmit` eller `OnValidSubmit`?
why: `OnValidSubmit` kører kun, hvis valideringen går igennem. Når `[Required]` fejler, viser Blazor beskederne og springer `Save` over.

## OnValidSubmit, OnInvalidSubmit og OnSubmit

`EditForm` har tre callbacks, når formularen bliver sendt:

| Callback | Kører når |
|---|---|
| `OnValidSubmit` | formularen bliver sendt, og alle regler er overholdt |
| `OnInvalidSubmit` | formularen bliver sendt, og mindst én regel er brudt |
| `OnSubmit` | altid; du starter selv valideringen med `EditContext` |

Brug `OnValidSubmit` (eventuelt sammen med `OnInvalidSubmit`) til de fleste formularer. Brug `OnSubmit` alene, når du har brug for fuld kontrol. Kombinér ikke `OnSubmit` med de to andre.

Validering på klienten er kun til for at give en god brugeroplevelse. Alt, der betyder noget, som en pris eller en rettighed, skal tjekkes igen på serveren, for alle kan lave en request i hånden.

?> Hvorfor validere igen på serveren, når Blazor-formularen allerede validerer?
- Blazors validering virker ikke i alle browsere
+ Serveren kan ikke stole på, at requesten kom gennem din formular
- Data annotations kører kun på serveren
- Så bliver formularen sendt hurtigere
hint: Hvem bestemmer, hvad en HTTP-request indeholder?
why: Alle kan sende en request direkte til dit API uden at bruge formularen. Serveren skal håndhæve sine egne regler, så validering i brugerfladen er en hjælp til brugeren, ikke en sikkerhedsforanstaltning.
