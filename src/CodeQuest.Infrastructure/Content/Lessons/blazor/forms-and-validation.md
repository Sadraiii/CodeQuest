## EditForm and input components

Blazor forms start with an `EditForm` bound to a **model** object. Input components such as `InputText`, `InputNumber`, `InputSelect` and `InputCheckbox` bind to its properties with `@bind-Value`:

```razor
<EditForm Model="hero" OnValidSubmit="Save" FormName="new-hero">
    <label>Name <InputText @bind-Value="hero.Name" /></label>
    <label>Level <InputNumber @bind-Value="hero.Level" /></label>
    <button type="submit">Create</button>
</EditForm>

@code {
    [SupplyParameterFromForm]
    private HeroForm hero { get; set; } = new();

    private void Save() => Console.WriteLine($"Saved {hero.Name}");

    public class HeroForm
    {
        public string? Name { get; set; }
        public int Level { get; set; } = 1;
    }
}
```

Input components do more than plain `<input>` tags: they track which fields changed, show validation state with CSS classes, and convert text to the property's type. `FormName` and `[SupplyParameterFromForm]` are what make the form work when the page is statically rendered on the server; in an interactive component they're harmless.

?> Finish the form so it keeps `hero` up to date and calls `Save` when the input is valid.
```fill
<EditForm «Model»="hero" «OnValidSubmit»="Save" FormName="new-hero">
    <InputText «@bind-Value»="hero.Name" />
    <button type="submit">Create</button>
</EditForm>
```
decoy: @onclick
decoy: value
decoy: Context
hint: One attribute says which object the form edits, one what to do when it is valid, and one binds the field.
why: `Model` is the object, `OnValidSubmit` runs only when validation passes, and `@bind-Value` keeps the property and the field in step.

## Validation with data annotations

Add rules to the model with attributes from `System.ComponentModel.DataAnnotations`, then put a `DataAnnotationsValidator` inside the form:

```razor
<EditForm Model="hero" OnValidSubmit="Save" FormName="new-hero">
    <DataAnnotationsValidator />
    <ValidationSummary />

    <InputText @bind-Value="hero.Name" />
    <ValidationMessage For="() => hero.Name" />

    <InputNumber @bind-Value="hero.Level" />
    <button type="submit">Create</button>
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

`ValidationSummary` lists every error; `ValidationMessage` shows the errors for one field. Validation runs when fields change and when the form is submitted.

?> A user submits the form with an empty name. What happens?
- `Save` runs and receives an empty name
+ `Save` doesn't run, and the error messages appear
- The page reloads and clears the form
- An exception is thrown
hint: Which callback did the form register: `OnSubmit` or `OnValidSubmit`?
why: `OnValidSubmit` runs only if validation passes. With `[Required]` failing, Blazor shows the messages and skips `Save`.

## OnValidSubmit, OnInvalidSubmit and OnSubmit

`EditForm` offers three submit callbacks:

| Callback | Runs when |
|---|---|
| `OnValidSubmit` | the form is submitted and every rule passes |
| `OnInvalidSubmit` | the form is submitted and some rule fails |
| `OnSubmit` | always; you trigger validation yourself with the `EditContext` |

Use `OnValidSubmit` (optionally with `OnInvalidSubmit`) for most forms. Use `OnSubmit` alone when you need full control. Don't combine `OnSubmit` with the other two.

Client-side validation is for a good user experience only. Anything that matters, like a price or a permission, must be checked again on the server, because requests can be crafted by hand.

?> Why validate again on the server if the Blazor form already validates?
- Blazor's validation doesn't work in all browsers
+ The server can't trust that the request came through your form
- Data annotations only run on the server
- It makes the form submit faster
hint: Who controls what an HTTP request contains?
why: Anyone can send a request directly to your API without using the form. The server must enforce its own rules, so validation in the UI is a convenience, not a security measure.
