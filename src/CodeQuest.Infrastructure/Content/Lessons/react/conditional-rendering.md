## if and the ternary

A component is a function, so a plain `if` can choose what to return. Inside JSX, use the ternary `condition ? a : b`.

```jsx
function Status({ online }) {
  return <p>{online ? "Online" : "Away"}</p>;
}

export default function App() {
  return <Status online={false} />;
}
```

This shows `Away`.

?> Why use a ternary rather than `if` inside braces?
- `if` is slower
+ Braces take an expression, and `if` is a statement
- `if` cannot compare strings
- `if` only works in class components
hint: Think about what may stand inside `{}`.
why: Only expressions, which produce a value, can go in braces.

## && and the zero trap

`condition && <p/>` shows the element when the condition is true, and nothing when it is `false`. But `0 && ...` gives `0`, and React **shows** zeros.

```jsx
export default function App() {
  const count = 0;
  return (
    <>
      <div id="a">{count && <b>new</b>}</div>
      <div id="b">{count > 0 && <b>new</b>}</div>
    </>
  );
}
```

The first `div` shows `0`, the second is empty. Put a real comparison on the left.

?> With `const n = 0;`, what does `<p>{n && "items"}</p>` show?
+ `0`
- `items`
- Nothing
hint: `&&` returns its left side when that side is falsy.
why: The expression is `0`, and numbers are rendered.

## Showing nothing

`null`, `undefined`, `true` and `false` render nothing. A component may return `null` to stay invisible. You can also store JSX in a variable.

```jsx
function Warning({ show }) {
  if (!show) return null;
  return <p>Careful!</p>;
}

export default function App() {
  let message = <p>Empty</p>;
  const items = ["a"];
  if (items.length > 0) {
    message = <p>{items.length} item</p>;
  }
  return <>{message}<Warning show={false} /></>;
}
```

The page shows only `1 item`.

?> What does a component that returns `null` show?
- The text `null`
- An empty `div`
+ Nothing at all
hint: `null` means there is nothing there.
why: React renders nothing for `null`.
