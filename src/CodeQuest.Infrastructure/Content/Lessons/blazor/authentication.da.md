## Hvem er du, og hvad må du?

**Authentication** fastslår, hvem brugeren er. **Authorization** afgør, hvad den bruger må. I Blazor arbejder begge på en `ClaimsPrincipal`, som leveres af en `AuthenticationStateProvider`.

Registrér den cascadede tilstand én gang:

```csharp
builder.Services.AddCascadingAuthenticationState();
```

```razor
@code {
    [CascadingParameter]
    private Task<AuthenticationState>? AuthState { get; set; }

    private string? name;

    protected override async Task OnInitializedAsync()
    {
        if (AuthState is not null)
        {
            var state = await AuthState;
            name = state.User.Identity?.Name;
        }
    }
}
```

Skriv ikke selv login og opbevaring af adgangskoder. Brug ASP.NET Core Identity eller en ekstern identitetsudbyder.

?> En indlogget spiller prøver at åbne admin-siden og bliver afvist. Hvilken del sagde nej?
- Authentication
+ Authorization
- Databinding
- Prerendering
hint: The app already knows who the player is.
why: The user is authenticated. What they lack is permission, and that is authorization.

## Beskyt sider og dele af sider

Sæt `[Authorize]` på en komponent med en rute for at beskytte hele siden:

```razor
@page "/admin"
@attribute [Authorize(Roles = "Admin")]
```

Inde på en side viser `AuthorizeView` indhold alt efter brugeren:

```razor
<AuthorizeView Roles="Admin">
    <Authorized>
        <button @onclick="DeleteQuest">Slet</button>
    </Authorized>
    <NotAuthorized>
        <p>Kun administratorer kan slette quests.</p>
    </NotAuthorized>
</AuthorizeView>
```

I routeren erstatter `AuthorizeRouteView` `RouteView`, så `[Authorize]` bliver tjekket, når man navigerer. `[Authorize]` tæller kun for komponenter, man når gennem routing: på en underkomponent inde på en side beskytter den ingenting.

?> Du sætter `@attribute [Authorize]` på `DeleteButton.razor`, som bruges på en offentlig side. Hvem kan se knappen?
- Kun indloggede brugere
+ Alle
- Kun administratorer
- Ingen
hint: When does Blazor look at that attribute?
why: The attribute is checked as part of routing. A child component isn't routed to, so use `AuthorizeView` around it.

## En skjult knap er ikke sikkerhed

`AuthorizeView` ændrer, hvad der bliver tegnet. Den beskytter ikke handlingen bagved. Tjek rettigheden der, hvor arbejdet sker, i servicen eller API'et, hver gang:

```csharp
public sealed class QuestAdmin(IAuthorizationService authorization, QuestStore store)
{
    public async Task DeleteAsync(ClaimsPrincipal user, Quest quest)
    {
        var result = await authorization.AuthorizeAsync(user, quest, "CanDelete");
        if (!result.Succeeded)
        {
            throw new UnauthorizedAccessException();
        }

        await store.RemoveAsync(quest.Id);
    }
}
```

`user` kommer fra serverens authentication state, aldrig fra en værdi, browseren har sendt, som et skjult felt eller et bruger-id i query-strengen. Et tjek inde i WebAssembly-kode beskytter ingenting, for brugeren styrer den kode.

?> I en WebAssembly-app ligger slet-knappen inde i `AuthorizeView`. Hvad skal stadig være opfyldt?
- Ingenting, knappen er skjult
+ Serverens API skal autorisere slet-requesten
- Knappen skal have `@key`
- Rollen skal gemmes i `localStorage`
hint: Can someone send the request without using your button?
why: Anyone can change client code or call the API directly. Only the server's check counts.

## Circuits, der lever længe

Med Interactive Server fastslås brugeren, når circuit'et starter, og det kan leve i timevis, også selvom kontoen bliver ændret i mellemtiden. Identity-skabelonerne tjekker security stamp hvert 30. minut (du kan gøre intervallet kortere) og logger circuit'et ud, hvis stemplet ikke længere passer. Tjekket henter ikke roller igen, og det ændrer ikke stemplet at fjerne en rolle. Kald `UpdateSecurityStampAsync`, når en ændring skal afslutte eksisterende sessioner.

To fælder mere:

- Læs ikke `HttpContext` eller `IHttpContextAccessor` i interaktive komponenter. Man kan ikke regne med, at den er der. Brug authentication state.
- Med WebAssembly kan serveren sende brugerens navn og rolle-claims til browseren med `AddAuthenticationStateSerialization`. Det er til at tegne brugerfladen, ikke til at bevise noget.

?> En administrator fjerner en spillers rolle, mens spilleren har en Interactive Server-side åben. Hvad gælder?
- Siden mister adgangen i samme øjeblik
+ Circuit'et kan blive ved med at bruge de gamle claims
- Browseren bliver lukket
- `AuthorizeView` spørger databasen ved hvert klik
hint: When is the circuit's user decided?
why: The principal is set when the circuit starts and isn't reloaded on each click. Check sensitive actions against current data.
