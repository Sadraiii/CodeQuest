## Handling a click

Give an element an event handler prop such as `onClick`. You pass the **function itself**; React calls it when the event happens.

```jsx
export default function App() {
  function handleClick() {
    console.log("Clicked");
  }
  return <button onClick={handleClick}>Go</button>;
}
```

Writing `onClick={handleClick()}` would call the function while rendering, not on click.

?> Which line runs `save` when the button is clicked?
+ `<button onClick={save}>`
- `<button onClick={save()}>`
- `<button onclick="save">`
- `<button click={save}>`
hint: Hand the function over; don't call it.
why: `onClick={save}` passes the function. With `()` it runs during rendering.

## Passing arguments

To send a value along, wrap the call in an arrow function.

```jsx
export default function App() {
  const order = (drink) => console.log("One " + drink);
  return <button onClick={() => order("tea")}>Tea</button>;
}
```

A click logs `One tea`. Handlers can also be passed as props, so a child can report to its parent. By convention such props start with `on`.

?> What does `onClick={() => add(2)}` do?
- Calls `add(2)` at once
+ Calls `add(2)` each time the button is clicked
- Calls `add` with the event object
hint: The arrow function is what React stores.
why: React keeps the arrow function and runs it on click, and that calls `add(2)`.

## The event object and propagation

The handler receives an **event object**. Events bubble upwards: after the button's handler, the parent's `onClick` runs too. `e.stopPropagation()` stops that, and `e.preventDefault()` stops the browser's default action, such as a form reloading the page.

```jsx
export default function App() {
  return (
    <div onClick={() => console.log("box")}>
      <button onClick={() => console.log("button")}>A</button>
      <button onClick={(e) => { e.stopPropagation(); console.log("only me"); }}>B</button>
    </div>
  );
}
```

Clicking A logs `button` and then `box`. Clicking B logs just `only me`.

?> What does `e.preventDefault()` do?
- Stops the event from reaching parents
- Removes the handler
+ Stops the browser's built-in action for the event
hint: "Default" is what the browser would do by itself.
why: It cancels the default action; `stopPropagation()` is the one that stops bubbling.
