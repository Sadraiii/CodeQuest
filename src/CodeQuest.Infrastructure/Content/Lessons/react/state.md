## Memory for a component

A normal variable is forgotten at the next render, and changing it does not redraw anything. **State** is kept between renders, and changing it makes React render again.

```jsx
import { useState } from "react";

export default function App() {
  const [count, setCount] = useState(0);
  return <button onClick={() => setCount(count + 1)}>{count}</button>;
}
```

`useState(0)` returns the current value and a function that sets it. The `0` is only used the first time.

?> Finish the counter so that each click adds one.
```fill
const [count, «setCount»] = «useState»(0);
return <button «onClick»={() => setCount(count + 1)}>{count}</button>;
```
decoy: useRef
decoy: onChange
decoy: count++
hint: State is a value and the function that changes it.
why: `useState` gives the value and its setter, and `onClick` calls the setter, so React draws the button again.

## State is a snapshot

Within one render, the state variable never changes. Setting it affects the **next** render. When the new value depends on the old one, pass an **updater function**.

```jsx
import { useState } from "react";

export default function App() {
  const [count, setCount] = useState(0);
  function addThree() {
    setCount((c) => c + 1);
    setCount((c) => c + 1);
    setCount((c) => c + 1);
  }
  return <button onClick={addThree}>{count}</button>;
}
```

One click shows `3`. With `setCount(count + 1)` three times it would show `1`.

?> `n` is 5. What is it after `setN(n + 1); setN(n + 1);`?
+ 6
- 7
- 5
hint: Both lines see the same `n`.
why: Each call sets 5 + 1, because `n` is still 5 in this render.

## Rules for hooks

`useState` is a **hook**. Call hooks at the top of your component, never inside a condition, a loop or a handler: React tells them apart by the order they are called in.

Each instance of a component has its **own** state. Two counters on the page count separately.

?> Where may you call `useState`?
- Inside an `if`
- Inside a click handler
+ At the top level of a component
hint: The order of the calls must be the same every render.
why: Hooks are matched by call order, so they must run unconditionally at the top level.
