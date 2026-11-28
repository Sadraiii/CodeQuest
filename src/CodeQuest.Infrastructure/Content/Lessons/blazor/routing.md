## Pages and @page

A component becomes a **routable page** when it has an `@page` directive. The router matches the URL to the template and renders that component:

```razor
@page "/quests"

<h1>Quest board</h1>
```

A component can have more than one `@page` directive, for example `@page "/profile"` and `@page "/character"`. Components without `@page` aren't pages: you only render them inside other components.

?> A component has no `@page` directive. What happens when you browse to its name, such as `/herocard`?
- The router finds it by its class name
+ No route matches, so you get the not-found content
- It renders inside the layout anyway
- Blazor builds a route automatically
hint: How does the router find out which URLs a component handles?
why: Only components with `@page` take part in routing. Others are just building blocks.

## Route parameters

Put `{Name}` in the template to capture part of the URL into a parameter with the same name:

```razor
@page "/heroes/{Name}"
@page "/heroes/{Name}/level/{Level:int}"

<h1>@Name</h1>

@code {
    [Parameter] public string Name { get; set; } = "";
    [Parameter] public int Level { get; set; }
}
```

`:int` is a **route constraint**: the route only matches when that segment is an integer. Others include `bool`, `guid`, `long` and `datetime`. `{Level?}` makes a segment optional. When only the parameters change, for example going from `/heroes/Ada` to `/heroes/Grace`, Blazor **reuses** the same component instance, so load data in `OnParametersSetAsync` rather than only in `OnInitializedAsync`.

?> With `@page "/heroes/{Name}"`, what is `Name` for the URL `/heroes/Grace`?
+ `"Grace"`
- `"heroes/Grace"`
- `""`
- `null`, because it needs `[SupplyParameterFromQuery]`
hint: Which segment of the URL lines up with `{Name}`?
why: The router matches the segments in order. `{Name}` lines up with `Grace`, so the parameter is set to `"Grace"`. Query-string values (`?name=...`) are a different mechanism.

## Navigating

Use ordinary `<a href>` links, or the `NavLink` component, which adds an `active` CSS class when its URL matches the current page, which is handy for menus:

```razor
<NavLink href="/quests">Quests</NavLink>
<NavLink href="/" Match="NavLinkMatch.All">Home</NavLink>
```

To navigate from code, inject `NavigationManager`:

```razor
@inject NavigationManager Navigation

<button @onclick="StartBattle">Fight!</button>

@code {
    private void StartBattle() => Navigation.NavigateTo("/bosses/hydra");
}
```

`NavLinkMatch.All` makes the link active only for an exact match. Without it, `/` would match every page, because the default is a prefix match.

?> Why does a "Home" `NavLink` with `href="/"` usually use `Match="NavLinkMatch.All"`?
- So it reloads the whole page
+ Because by default it matches by prefix, and every URL starts with `/`
- Because `/` isn't a valid route otherwise
- To make it open in a new tab
hint: What does the default `Prefix` match do with a URL like `/quests`?
why: The default `NavLinkMatch.Prefix` would mark Home as active on every page. `All` requires the whole URL to match.
