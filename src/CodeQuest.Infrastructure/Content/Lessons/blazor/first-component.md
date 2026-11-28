## What a component is

A Blazor app is built from **Razor components**: `.razor` files that mix HTML markup with C#. Each file becomes a C# class, and the file name is the component's name, so it must start with an **uppercase letter**:

```razor
@* HeroCard.razor *@
<div class="card">
    <h2>Ada</h2>
    <p>Level 3 Code Mage</p>
</div>
```

You use a component like an HTML element, with its name as the tag: `<HeroCard />`. Components can contain other components, which is how a whole page gets built.

?> Which file name works for a component you'll use as `<QuestLog />`?
- `quest-log.razor`
- `questLog.razor`
+ `QuestLog.razor`
- `QuestLog.cshtml`
hint: The tag must match a C# class name, and Blazor needs to tell components apart from HTML elements.
why: The file name becomes the class name, and component names must start with an uppercase letter. `.cshtml` is for Razor Pages and MVC views, not components.

## Razor syntax

`@` switches from HTML to C#. Use it for expressions, and put members (fields, methods) in an `@code` block:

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
    private string[] quests = ["Warm-up", "Hydra hunt"];
}
```

Wrap anything more than a simple name in parentheses, like `@(xp + bonus)`. Values written with `@` are **HTML-encoded**, so text such as `<b>` shows up as text instead of becoming markup.

?> What does `<p>@(2 + 3) gold</p>` render?
+ `<p>5 gold</p>`
- `<p>2 + 3 gold</p>`
- `<p>@(2 + 3) gold</p>`
- `<p>23 gold</p>`
hint: An explicit Razor expression is evaluated as C#.
why: `@( ... )` evaluates the C# expression and writes the result, so `2 + 3` becomes `5`.

## Parameters

A component receives data from its parent through **parameters**: public properties marked with `[Parameter]`. The parent sets them as attributes:

```razor
@* HeroCard.razor *@
<div class="card">
    <h2>@Name</h2>
    <p>Level @Level</p>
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

Parameters flow **down**, from parent to child. When the parent re-renders with new values, the child gets them. Don't change a parameter's value inside the child: keep your own field instead.

?> A parent renders `<HeroCard Name="Ada" />`. What is `Level` in the child?
- `0`
+ `1`
- `null`
- It doesn't compile until `Level` is set
hint: Look at how the property is declared in the child.
why: Parameters the parent doesn't set keep their initial value, and `Level` starts at `1`.
