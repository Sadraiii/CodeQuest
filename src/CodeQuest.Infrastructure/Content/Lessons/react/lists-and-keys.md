## From array to elements

To show a list, turn an array into an array of elements with `map`.

```jsx
export default function App() {
  const fruits = ["apple", "pear", "plum"];
  return (
    <ul>
      {fruits.map((fruit) => <li key={fruit}>{fruit}</li>)}
    </ul>
  );
}
```

The list has three items. With a new item in the array, there is a new item on the page.

?> Which array method builds one element per item?
- `forEach`
+ `map`
- `find`
- `reduceRight`
hint: You need a new array back.
why: `map` returns a new array with one result per item; `forEach` returns nothing.

## Keys

Each element in a list needs a `key` that is **unique among its siblings** and **stays the same** for the same item. React uses it to match items between renders, so an input or other state stays with the right row.

Use an id from your data. The array index is a poor key if items can be added, removed or reordered, and `Math.random()` makes a new key every time.

```jsx
const tasks = [{ id: 7, title: "Read" }, { id: 9, title: "Code" }];

export default function App() {
  return <ul>{tasks.map((t) => <li key={t.id}>{t.title}</li>)}</ul>;
}
```

?> Which is the best key for a list of users that can be sorted?
- The index in the array
- `Math.random()`
+ The user's id
hint: The key must follow the user when the order changes.
why: An id belongs to the item itself, so it is the same wherever the item ends up.

## Filter first

Use `filter` to choose which items to show, then `map` to draw them.

```jsx
const tasks = [
  { id: 1, title: "Read", done: true },
  { id: 2, title: "Code", done: false },
];

export default function App() {
  const open = tasks.filter((t) => !t.done);
  return (
    <>
      <p>{open.length} left</p>
      <ul>{open.map((t) => <li key={t.id}>{t.title}</li>)}</ul>
    </>
  );
}
```

This shows `1 left` and the single item `Code`.

?> What does `[1, 2, 3, 4].filter((n) => n > 2)` give?
+ `[3, 4]`
- `[false, false, true, true]`
- `[1, 2]`
hint: `filter` keeps the items where the function returns true.
why: Only 3 and 4 are greater than 2.
