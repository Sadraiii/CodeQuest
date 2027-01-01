## Two kinds of lists

`<ul>` is an **unordered** list, shown with bullets. `<ol>` is an **ordered** list, shown with numbers. In both, each entry is an `<li>`.

```html
<ol>
  <li>Boil water</li>
  <li>Add tea</li>
</ol>
```

Use `<ol>` when the order matters, as in a recipe.

?> You list the steps for installing a program. Which element fits best?
+ `<ol>`
- `<ul>`
- `<li>` on its own
- `<table>`
hint: Would it matter if the steps were shuffled?
why: The order matters, so it is an ordered list. `<li>` belongs inside a list.

## Tables

A table is for data with rows **and** columns. `<tr>` is a row, `<th>` a header cell and `<td>` a data cell.

```html
<table>
  <tr><th>Fruit</th><th>Price</th></tr>
  <tr><td>Apple</td><td>3</td></tr>
  <tr><td>Pear</td><td>4</td></tr>
</table>
```

This table has three rows and two columns. Don't use tables to place things on a page; CSS does that.

?> Which element is a single row?
+ `<tr>`
- `<td>`
- `<th>`
hint: The name stands for "table row".
why: `<tr>` is a row. `<th>` and `<td>` are the cells inside it.

## Headers and captions

`<caption>` gives the table a name. `scope` on a header says whether it heads a column or a row, which helps screen readers. `<thead>` and `<tbody>` group the rows.

```html
<table>
  <caption>Fruit prices</caption>
  <thead>
    <tr><th scope="col">Fruit</th><th scope="col">Price</th></tr>
  </thead>
  <tbody>
    <tr><th scope="row">Apple</th><td>3</td></tr>
  </tbody>
</table>
```

If you leave out `<tbody>`, the browser adds one around your rows.

?> What does `scope="col"` say about a `<th>`?
+ It is the header of its column
- It spans two columns
- It is hidden
hint: `col` is short for a word you know.
why: `scope` says which cells the header describes.
