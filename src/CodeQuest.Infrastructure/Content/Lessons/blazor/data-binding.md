## Handling events

Respond to DOM events with `@on{event}` attributes, such as `@onclick` and `@onchange`, pointing at a method or a lambda:

```razor
<p>Potions: @potions</p>
<button @onclick="Drink">Drink</button>
<button @onclick="() => potions += 5">Buy 5</button>

@code {
    private int potions = 3;

    private void Drink()
    {
        if (potions > 0) { potions--; }
    }
}
```

After an event handler finishes, Blazor **re-renders** the component automatically and updates only the parts of the page that changed. Handlers can also be `async Task` methods, which is how you'd call a service.

?> You click **Drink** twice in the example above. What does the page show?
- `Potions: 3`, because the page doesn't refresh
+ `Potions: 1`
- `Potions: 2`
- `Potions: 5`
hint: Each click runs the handler, and then Blazor renders again.
why: Each click decrements `potions` and Blazor re-renders after the handler, so 3 becomes 2, then 1.

## Two-way binding with @bind

`@bind` connects an input to a field in **both directions**: the input shows the field's value, and changes in the input update the field.

```razor
<input @bind="heroName" />
<p>Hello, @heroName!</p>

@code {
    private string heroName = "Ada";
}
```

By default `@bind` on an `<input>` updates on the **change** event, which fires when the input loses focus (or you press Enter). To update on every keystroke, choose the event:

```razor
<input @bind="heroName" @bind:event="oninput" />
```

?> Why might `Hello, @heroName!` not change while you type, with the plain `@bind`?
- `@bind` is one-way
+ The field updates on `change`, which fires when the input loses focus
- The page needs a manual refresh
- Strings can't be bound
hint: Which DOM event does plain `@bind` listen to on an input?
why: Plain `@bind` uses `onchange`. Add `@bind:event="oninput"` to update the field as you type.

## Running code after a bind

To do something after the bound value changes, such as saving or filtering, use `@bind:after` rather than a handler that sets the field yourself:

```razor
<input @bind="search" @bind:event="oninput" @bind:after="FilterAsync" />

@code {
    private string search = "";

    private async Task FilterAsync()
    {
        // search already holds the new value here
        await Task.Delay(10);
    }
}
```

You can also bind checkboxes (`bool`), numbers (`int`, `decimal`, and so on) and `<select>`. Blazor converts between the input's text and the field's type. When a value can't be converted, such as `"abc"` into an `int`, the field keeps its old value.

?> When does a `@bind:after` method run?
- Before the field is updated
+ After the field has been updated with the new value
- Only when the form is submitted
- Only for checkboxes
hint: The name tells you the order.
why: `@bind:after` runs once Blazor has assigned the new value to the bound field, so the method can use it straight away.
