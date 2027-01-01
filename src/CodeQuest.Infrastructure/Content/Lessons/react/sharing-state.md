## Lift it up

Two sibling components cannot see each other's state. When both need the same data, **move the state to their closest common parent** and pass it down as props. This is called lifting state up.

```jsx
import { useState } from "react";

function Display({ value }) {
  return <p>Value: {value}</p>;
}

export default function App() {
  const [value, setValue] = useState(0);
  return (
    <>
      <button onClick={() => setValue(value + 1)}>Add</button>
      <Display value={value} />
    </>
  );
}
```

?> Two components must show the same number. Where does the state go?
- In both of them
+ In their closest common parent
- In a global variable
- In a file of its own
hint: Data flows downwards.
why: The parent holds one copy and hands it to both, so they can't disagree.

## Callbacks go down

A child cannot change its props, so the parent also passes a **function** that the child calls.

```jsx
import { useState } from "react";

function Choice({ label, selected, onSelect }) {
  return <button aria-pressed={selected} onClick={onSelect}>{label}</button>;
}

export default function App() {
  const [pick, setPick] = useState("tea");
  return ["tea", "coffee"].map((d) => (
    <Choice key={d} label={d} selected={pick === d} onSelect={() => setPick(d)} />
  ));
}
```

Only one button is pressed at a time, because there is only one `pick`.

?> How does a child tell the parent that it was clicked?
+ By calling a function it got as a prop
- By assigning to its props
- By returning a value from the component
hint: The parent gives the child something to call.
why: The parent passes a callback; calling it lets the parent update its state.

## A single source of truth

For each piece of data, one component **owns** it. Don't copy a prop into state, and don't store what you can calculate.

```jsx
function Total({ prices }) {
  const total = prices.reduce((sum, p) => sum + p, 0);
  return <p>Total: {total}</p>;
}

export default function App() {
  return <Total prices={[5, 10]} />;
}
```

This shows `Total: 15`, and it stays right whenever `prices` changes.

?> You have a list in state and want to show its length. What do you do?
- Add a `length` state and update it too
- Copy the list into a second state
+ Read `list.length` while rendering
hint: Can it be worked out from what you already have?
why: Derived values are computed on each render and never go stale.
