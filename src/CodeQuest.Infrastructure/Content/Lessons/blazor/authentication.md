## Who are you, and what may you do?

**Authentication** establishes who the user is. **Authorization** decides what that user may do. In Blazor both work on a `ClaimsPrincipal`, delivered by an `AuthenticationStateProvider`.

Register the cascading state once:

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

Don't write your own login and password storage for this. Use ASP.NET Core Identity or an external identity provider.

?> A signed-in player tries to open the admin page and is refused. Which part failed?
- Authentication
+ Authorization
- Data binding
- Prerendering
hint: The app already knows who the player is.
why: The user is authenticated. What they lack is permission, and that is authorization.

## Protecting pages and parts of pages

Put `[Authorize]` on a routable component to guard the whole page:

```razor
@page "/admin"
@attribute [Authorize(Roles = "Admin")]
```

Inside a page, `AuthorizeView` shows content depending on the user:

```razor
<AuthorizeView Roles="Admin">
    <Authorized>
        <button @onclick="DeleteQuest">Delete</button>
    </Authorized>
    <NotAuthorized>
        <p>Only admins can delete quests.</p>
    </NotAuthorized>
</AuthorizeView>
```

In the router, `AuthorizeRouteView` replaces `RouteView` so `[Authorize]` is checked while navigating. `[Authorize]` only counts for components reached through routing: on a child component placed inside a page it guards nothing.

?> You add `@attribute [Authorize]` to `DeleteButton.razor`, which is used inside a public page. Who can see the button?
- Only signed-in users
+ Everyone
- Only admins
- No one
hint: When does Blazor look at that attribute?
why: The attribute is checked as part of routing. A child component isn't routed to, so use `AuthorizeView` around it.

## Hiding a button is not security

`AuthorizeView` changes what is drawn. It doesn't protect the operation behind it. Check permission where the work happens, in the service or API, every time:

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

The `user` comes from the server's authentication state, never from a value the browser sent, such as a hidden field or a user id in the query string. A check inside WebAssembly code protects nothing, since the user controls that code.

?> In a WebAssembly app the delete button is inside `AuthorizeView`. What still has to be true?
- Nothing, the button is hidden
+ The server API must authorize the delete request
- The button needs `@key`
- The role must be stored in `localStorage`
hint: Can someone send the request without using your button?
why: Anyone can change client code or call the API directly. Only the server's check counts.

## Long-lived circuits

With Interactive Server, the user is established when the circuit starts and can stay for hours, even if the account changes meanwhile. The Identity templates check the security stamp every 30 minutes, which you can shorten, and sign the circuit out if the stamp no longer matches. The check doesn't reload roles, and removing a role doesn't change the stamp. Call `UpdateSecurityStampAsync` when a change should end existing sessions.

Two more traps:

- Don't read `HttpContext` or `IHttpContextAccessor` in interactive components. It isn't reliably there. Use the authentication state.
- With WebAssembly, the server can send the user's name and role claims to the browser with `AddAuthenticationStateSerialization`. That is for drawing the UI, not for proving anything.

?> An admin removes a player's role while that player has an Interactive Server page open. What is true?
- The page loses access at that instant
+ The circuit may keep using the old claims
- The browser is closed
- `AuthorizeView` asks the database on every click
hint: When is the circuit's user decided?
why: The principal is set when the circuit starts and isn't reloaded on each click. Check sensitive actions against current data.
