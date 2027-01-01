## One function for all updates

When many handlers change the same state, move the logic into a **reducer**: a function that takes the current state and an **action**, and returns the next state.

```javascript
function reducer(count, action) {
  switch (action.type) {
    case "add": return count + action.amount;
    case "reset": return 0;
    default: throw new Error("Unknown action: " + action.type);
  }
}

console.log(reducer(5, { type: "add", amount: 2 }));  // 7
console.log(reducer(5, { type: "reset" }));           // 0
```

?> What does a reducer return?
- Nothing; it changes the state in place
+ The next state
- The action
- A function that renders the component
hint: Its result becomes what you see next.
why: A reducer takes state and action and returns the new state.

## useReducer

`useReducer(reducer, initialState)` gives you the state and a `dispatch` function. Handlers just say **what happened**.

```jsx
import { useReducer } from "react";

function reducer(count, action) {
  if (action.type === "add") return count + 1;
  return count;
}

export default function App() {
  const [count, dispatch] = useReducer(reducer, 0);
  return <button onClick={() => dispatch({ type: "add" })}>{count}</button>;
}
```

?> What does `dispatch` take?
+ An action describing what happened
- The new state
- The reducer function
hint: The reducer decides what the new state is.
why: You dispatch an action; React passes it to the reducer with the current state.

## Keep it pure

A reducer must be **pure**: same input, same output, no requests, no timers, and no mutation. Return new objects and arrays.

```javascript
function reducer(todos, action) {
  switch (action.type) {
    case "added": return [...todos, action.text];
    case "removed": return todos.filter((t) => t !== action.text);
    default: return todos;
  }
}

const before = ["a"];
const after = reducer(before, { type: "added", text: "b" });
console.log(before, after);  // [ 'a' ] [ 'a', 'b' ]
```

?> Which is **not** allowed inside a reducer?
- Using `map` to build a new array
- A `switch` statement
+ Calling `todos.push(item)` on the current state
hint: The old state must stay as it was.
why: `push` mutates the state; React may then not notice the change.
