## A component is a function

A React app is built from **components**: JavaScript functions that return what should be on screen. A component's name starts with a capital letter, and you use it like a tag.

```jsx
function Greeting() {
  return <h1>Hello!</h1>;
}

export default function App() {
  return (
    <main>
      <Greeting />
      <Greeting />
    </main>
  );
}
```

The page shows `Hello!` twice. Write once, use as often as you like.

?> Why is it `<Greeting />` and not `<greeting />`?
- Lowercase tags are a syntax error
+ React treats a lowercase tag as an HTML element, not as your component
- It is only a style rule with no effect
- Small letters are reserved for variables
hint: Think about how React tells `<div>` apart from your own tags.
why: Lowercase names are taken to be HTML tags; capitalised names refer to components.

## The rules of JSX

The HTML-like code is **JSX**. It is stricter than HTML:

- A component returns **one** outer element. Wrap siblings in a parent, or in a fragment `<>...</>`.
- Every tag is closed: `<br />`, `<img />`.
- `class` is written `className`, and `for` is written `htmlFor`.

```jsx
export default function App() {
  return (
    <>
      <h2 className="title">Menu</h2>
      <br />
    </>
  );
}
```

?> Which return is valid JSX?
- `return <h1>A</h1><p>B</p>;`
+ `return <><h1>A</h1><p>B</p></>;`
- `return <img src="a.png">;`
hint: One outer element, and every tag closed.
why: The fragment gives the two siblings one parent without adding an element to the page.

## JavaScript in braces

Curly braces drop you back into JavaScript. Put any **expression** inside: a variable, a calculation, a function call. Attributes take braces too.

```jsx
export default function App() {
  const name = "Ada";
  const level = 2;
  return <p title={name}>{name} is on level {level + 1}</p>;
}
```

This shows `Ada is on level 3`.

?> What does `<p>{2 * 5} points</p>` show?
+ `10 points`
- `2 * 5 points`
- `{10} points`
hint: The braces are evaluated before anything is shown.
why: The expression is worked out and its value is put into the text.
