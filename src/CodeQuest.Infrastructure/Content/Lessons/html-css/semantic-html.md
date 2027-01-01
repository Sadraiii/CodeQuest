## Elements that say what they are

A `<div>` is a box with no meaning. **Semantic** elements say what their content is. Screen readers can jump between them, and the code is easier to read.

```html
<header>Site name and logo</header>
<nav>Links to other pages</nav>
<main>The content of this page</main>
<footer>Contact and copyright</footer>
```

They look like a `<div>` until you style them. The difference is in the meaning.

?> Which element holds the main content of the page?
+ `<main>`
- `<div>`
- `<header>`
- `<footer>`
hint: The name says it.
why: `<main>` is the content that is special to this page. Use one visible `<main>` per page.

## Articles and sections

`<article>` is a piece that makes sense on its own, such as a blog post or a product card. `<section>` is a themed part of a page, usually with a heading. `<aside>` is for side notes.

```html
<main>
  <article>
    <h2>Autumn walk</h2>
    <p>The leaves have turned.</p>
  </article>
  <aside>
    <p>More walks soon.</p>
  </aside>
</main>
```

?> A page shows ten forum posts, each complete in itself. Which element fits each post?
+ `<article>`
- `<nav>`
- `<footer>`
hint: Could you read one post alone, somewhere else?
why: Self-contained content is an `<article>`.

## Navigation and buttons

Put the main sets of links in `<nav>`, usually as a list. Use `<a>` to **go** somewhere and `<button>` to **do** something. A clickable `<div>` can't be reached with the keyboard without extra work.

```html
<nav>
  <ul>
    <li><a href="index.html">Home</a></li>
    <li><a href="shop.html">Shop</a></li>
  </ul>
</nav>
<button type="button">Add to basket</button>
```

?> Which element should "Delete this note" be?
+ `<button>`
- `<a href="#">`
- `<div>`
hint: Is it going somewhere or doing something?
why: It performs an action, and a button works with the keyboard and screen readers without extra work.
