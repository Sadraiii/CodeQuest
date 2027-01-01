## Reaching outside React

Rendering should only calculate what to show. An **effect** is for synchronising with something **outside** React: a timer, a subscription, a connection. `useEffect` runs it after React has updated the page.

```jsx
import { useEffect, useState } from "react";

export default function App() {
  const [status, setStatus] = useState("Waiting");
  useEffect(() => {
    const id = setTimeout(() => setStatus("Ready"), 100);
    return () => clearTimeout(id);
  }, []);
  return <p>{status}</p>;
}
```

The page first says `Waiting`, then `Ready`. If you can calculate something during rendering, or it happens because of a click, you don't need an effect.

?> Which job is a good fit for an effect?
- Adding two numbers to show the sum
- Saving when the user clicks Save
+ Keeping a timer running while the component is on screen
- Building a list from an array that is already there
hint: Something outside React that must stay in step with the component.
why: Calculations belong in render and user actions in handlers; a timer is an outside system.

## Dependencies

The second argument lists the values from the component that the effect uses.

- `[roomId]`: runs after the first render and again when `roomId` changes.
- `[]`: runs after the first render only.
- Left out: runs after **every** render.

```jsx
useEffect(() => {
  console.log("Room " + roomId);
}, [roomId]);
```

?> When does an effect with `[]` run in the finished app?
+ Once, after the component first appears
- After every render
- Before the first render
hint: An empty list never changes.
why: With no dependencies that can change, it is not run again. In development, Strict Mode runs it one extra time to test the cleanup.

## Cleaning up

Return a function to undo the effect. React calls it **before the effect runs again**, and when the component is removed.

```jsx
useEffect(() => {
  console.log("Join " + room);
  return () => console.log("Leave " + room);
}, [room]);
```

Switching `room` from `a` to `b` logs `Leave a`, then `Join b`. The cleanup still sees the old value.

?> Put the effect in order: join the room, and leave it when the room changes.
```order
useEffect(() => {
  console.log("Join " + room);
  return () => console.log("Leave " + room);
}, [room]);
```
hint: The cleanup is what the effect hands back, after it has done its work.
why: The effect joins, returns the function that leaves, and `[room]` makes React run both again when the room changes.
