## Down with parameters, up with callbacks

A parent passes data to a child with `[Parameter]` properties. The child reports back by invoking an `EventCallback` that the parent supplied:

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
<!-- in the parent -->
<QuestRow Quest="quest" OnDone="Complete" />
```

Use `EventCallback`, not `Action` or `Func`. Invoking an `EventCallback` also re-renders the component that owns the handler. With a plain delegate the parent changes its state and the screen doesn't follow.

?> A child takes `[Parameter] public Action OnDone { get; set; }`. The parent's handler updates a counter, but the number on screen doesn't change. What is the best fix?
- Call `StateHasChanged` in the child
+ Declare the parameter as `EventCallback`
- Make the counter `static`
- Add `@key` to the child
hint: Which component needs to render again, and which callback type knows who that is?
why: `EventCallback` dispatches to the component that owns the handler, which then re-renders. An `Action` is only a method call.

## Two-way binding on your own component

`@bind-Value` works on any component that has a `Value` parameter and a `ValueChanged` callback with the matching type:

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

The child never assigns `Value`. A parameter belongs to the parent: if the child writes to it, the parent still has the old number and the two drift apart, until Blazor sends the parameters again and overwrites the child's copy. The child asks, the parent decides.

?> What goes wrong if `Stepper` does `Value++` and never invokes `ValueChanged`?
- It doesn't compile
+ The parent still has the old number and can overwrite the child's
- The parent is updated automatically
- The button stops responding
hint: Where does the real number live?
why: Assigning a parameter only changes the child's copy. The parent doesn't hear about it, and the next time it sends `Value` down, the child's change is lost.

## Cascading values

When many components far down the tree need the same thing, such as a theme, passing it through every level is noise. Wrap the subtree instead:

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

Matching is by type, so give the value a `Name` if two share one. `IsFixed="true"` tells Blazor the value won't be replaced, which spares every recipient a subscription. Cascading values don't cross from static SSR into an interactive component. For those, register a root-level value with `builder.Services.AddCascadingValue`.

Don't use a cascade for something one child needs. A parameter is visible at the call site, a cascade is not.

?> Two `CascadingValue` components around the same child both supply a `string`. How does the child pick the one it wants?
- By the order of its properties
+ By a `Name` on both the value and the `[CascadingParameter]`
- By setting `IsFixed`
- It always gets both, as a list
hint: Matching by type alone can't tell two strings apart.
why: Give each `CascadingValue` a `Name` and put the same name on the parameter: `[CascadingParameter(Name = "Title")]`.

## Content as a parameter, and references

A `RenderFragment` lets the parent supply markup. A `RenderFragment<T>` also receives a value for each use:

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

You can also hold a child with `@ref` and call a method on it, for things that are actions rather than state, like focusing or resetting. The reference is only set after the render, so use it in event handlers or `OnAfterRender`. Don't use `@ref` to push data into a child: that bypasses parameters and the child may not re-render.

?> When is a field filled by `@ref="dialog"` first safe to use?
- In `OnInitialized`
- In `OnParametersSet`
+ In `OnAfterRender` or a later event handler
- In the constructor
hint: The child has to exist before there is anything to refer to.
why: The child is created while the parent renders, so the reference is assigned only after that render.
