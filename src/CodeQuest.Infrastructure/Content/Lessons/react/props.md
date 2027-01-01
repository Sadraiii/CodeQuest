## Passing data down

**Props** are how a parent gives a component its data. You write them like attributes, and the component receives them as one object.

```jsx
function Player(props) {
  return <p>{props.name}: {props.xp} XP</p>;
}

export default function App() {
  return <Player name="Ada" xp={120} />;
}
```

This shows `Ada: 120 XP`. Text can be written in quotes; everything else goes in braces.

?> How do you pass the **number** 5 as a prop called `count`?
- `count="5"`
+ `count={5}`
- `count=5`
- `count='number 5'`
hint: Quotes always make a string.
why: Braces hold a JavaScript value, so `{5}` is a number while `"5"` is a string.

## Destructuring and defaults

Most components unpack the props right in the parameter list. A default value is used when the prop is left out.

```jsx
function Player({ name, xp = 0 }) {
  return <p>{name}: {xp} XP</p>;
}

export default function App() {
  return <Player name="Bo" />;
}
```

This shows `Bo: 0 XP`.

Props are **read-only**. A component never changes its own props; the parent passes new ones instead.

?> What should a component do with its props?
+ Read them, never change them
- Update them when the user clicks
- Copy them into global variables
hint: The parent owns the data.
why: A component must not mutate props. Data that changes belongs in state.

## children

Whatever you put **between** the tags arrives as the prop `children`. That makes wrappers such as cards and panels easy.

```jsx
function Card({ title, children }) {
  return (
    <section>
      <h2>{title}</h2>
      {children}
    </section>
  );
}

export default function App() {
  return (
    <Card title="News">
      <p>Level up!</p>
    </Card>
  );
}
```

?> In `<Box><em>hi</em></Box>`, how does `Box` get the `<em>`?
- As a prop called `content`
- It cannot get it
+ As the prop `children`
hint: The name says it is what sits inside.
why: Nested JSX is passed as `children`, and the component decides where to place it.
