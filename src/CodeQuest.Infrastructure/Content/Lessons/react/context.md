## The problem: prop drilling

Sometimes data must travel through many components that don't use it, only to reach one deep down. **Context** lets a parent offer a value to its whole subtree.

Create it once, outside any component:

```jsx
import { createContext } from "react";

const ThemeContext = createContext("light");
```

`"light"` is the default, used only when there is no provider above.

?> When is the value given to `createContext` used?
- Always, before the provider's value
+ When no provider for that context is above the component
- Never
- Only on the first render
hint: It is a fallback.
why: The default applies only when there is no matching provider higher up.

## Provide and read

Render the context with a `value` prop to provide it, and read it with `useContext`.

```jsx
import { createContext, useContext } from "react";

const ThemeContext = createContext("light");

function Label() {
  const theme = useContext(ThemeContext);
  return <p>{theme}</p>;
}

export default function App() {
  return (
    <ThemeContext value="dark">
      <Label />
    </ThemeContext>
  );
}
```

This shows `dark`. Writing `<ThemeContext value>` needs React 19; older code writes `<ThemeContext.Provider value>`.

?> With providers `"a"` outside and `"b"` inside, what does a component within both read?
- `"a"`
- Both
+ `"b"`
hint: The closest one counts.
why: `useContext` reads the value of the nearest provider above.

## Context with state

To make the value change, keep it in state in the provider's component. Every component that reads the context re-renders with the new value.

```jsx
const [theme, setTheme] = useState("light");

<ThemeContext value={theme}>
  <Toolbar />
  <button onClick={() => setTheme("dark")}>Dark</button>
</ThemeContext>
```

Try props or `children` first: context is for data that many distant components need, such as the theme or the signed-in user.

?> How do you change a context value over time?
+ Put it in state and pass that state as `value`
- Assign to the context object
- Call `useContext` with a new value
hint: Changes in React come from state.
why: When the state changes, the provider passes the new value and readers re-render.
