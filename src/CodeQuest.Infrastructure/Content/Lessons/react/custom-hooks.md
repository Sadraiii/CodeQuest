## Your own hook

When two components need the same stateful logic, move it into a function whose name starts with `use`. That is a **custom hook**, and it may call other hooks.

```jsx
import { useState } from "react";

function useCounter(start) {
  const [count, setCount] = useState(start);
  const add = () => setCount((c) => c + 1);
  return [count, add];
}

export default function App() {
  const [likes, like] = useCounter(0);
  return <button onClick={like}>{likes}</button>;
}
```

?> Which is a correct name for a hook that tracks the window size?
- `windowSize`
- `getWindowSize`
+ `useWindowSize`
- `WindowSize`
hint: React's own hooks share a prefix.
why: The `use` prefix tells people and tools that the function follows the rules of hooks.

## Shared logic, separate state

A custom hook shares **logic**, not data. Every call gets its own state.

```jsx
const [apples, addApple] = useCounter(0);
const [pears, addPear] = useCounter(0);
```

Calling `addApple` leaves `pears` alone. To share the **same** state, lift it up or use context.

?> Two components call `useCounter(0)`. One counts to 3. What does the other show?
+ 0
- 3
- An error
hint: Each call makes a new `useState`.
why: State belongs to each call of the hook, not to the hook itself.

## Hooks with effects

Hooks are a good home for effects: the component says what it wants, and the hook handles the details and the cleanup.

```jsx
function useDelayed(value) {
  const [shown, setShown] = useState("");
  useEffect(() => {
    const id = setTimeout(() => setShown(value), 300);
    return () => clearTimeout(id);
  }, [value]);
  return shown;
}
```

Call it with `const query = useDelayed(text);`. The delayed copy only updates once `text` has been still for 300 milliseconds.

?> Where may a custom hook be called?
- Anywhere, even in a loop
+ At the top level of a component or another hook
- Only in `App`
hint: The same rules as for `useState`.
why: A custom hook calls hooks, so it follows the rules of hooks.
