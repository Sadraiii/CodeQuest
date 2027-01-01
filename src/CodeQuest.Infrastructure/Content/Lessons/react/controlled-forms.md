## A controlled input

An input is **controlled** when React state decides its value. Give it `value` and update the state in `onChange`.

```jsx
import { useState } from "react";

export default function App() {
  const [name, setName] = useState("");
  return (
    <>
      <input value={name} onChange={(e) => setName(e.target.value)} />
      <p>Hello, {name}</p>
    </>
  );
}
```

Every keystroke updates the state, so the greeting follows along. With `value` but no `onChange`, the field cannot be typed in.

?> Where does a controlled input's text come from?
+ From React state
- From the HTML file
- From a global variable the browser keeps
- From the `name` attribute
hint: Look at the `value` prop.
why: The input always shows the `value` it is given, which comes from state.

## Other controls

A checkbox uses `checked` and `e.target.checked`. A `select` takes `value` on the `select` tag itself. A `textarea` uses `value` like an input.

```jsx
const [agree, setAgree] = useState(false);
const [size, setSize] = useState("m");

<input type="checkbox" checked={agree} onChange={(e) => setAgree(e.target.checked)} />
<select value={size} onChange={(e) => setSize(e.target.value)}>
  <option value="s">Small</option>
  <option value="m">Medium</option>
</select>
```

`e.target.value` is always a **string**, even for `type="number"`. Convert it with `Number(...)` when you calculate.

?> What is `e.target.value` for a number input showing 42?
- The number `42`
+ The string `"42"`
- `true`
hint: Form values are read as text.
why: The DOM gives the value as a string; convert it before doing maths.

## Submitting and deriving

Wrap fields in a `form` and handle `onSubmit`, so that Enter works too. Call `e.preventDefault()` to stop the page from reloading. Things you can **work out** from state, such as whether the button is disabled, need no state of their own.

```jsx
const [name, setName] = useState("");
const empty = name.trim() === "";

function handleSubmit(e) {
  e.preventDefault();
  console.log("Saved " + name.trim());
  setName("");
}

<form onSubmit={handleSubmit}>
  <input value={name} onChange={(e) => setName(e.target.value)} />
  <button disabled={empty}>Save</button>
</form>
```

?> How should you store whether the field is empty?
- In a second state variable you keep in step
- In the input's `title`
+ Nowhere: calculate it from `name` while rendering
hint: One source of truth.
why: A value that follows from state is computed during render, so it can never get out of step.
