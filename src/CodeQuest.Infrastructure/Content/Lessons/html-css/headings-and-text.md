## Six levels of headings

HTML has headings from `<h1>` to `<h6>`. The number is the **level**, not the size: `<h1>` names the whole page, `<h2>` a section of it, `<h3>` a part of that section.

```html
<h1>Baking bread</h1>
<h2>Ingredients</h2>
<h2>Method</h2>
<h3>Kneading</h3>
```

Use one `<h1>` and don't skip levels. Screen reader users often jump from heading to heading. To change how big a heading looks, use CSS.

?> A section under an `<h2>` needs its own sub-heading. Which element fits?
+ `<h3>`
- `<h1>`
- `<h5>`
- `<h6>`
hint: Go one step down.
why: Levels show structure, so a part of an `<h2>` section gets an `<h3>`.

## Paragraphs and spaces

Text goes in `<p>` elements. The browser **collapses** spaces and line breaks in your file into a single space.

```html
<p>Flour,
      water     and salt.</p>
```

This shows as `Flour, water and salt.` on one line, if the window is wide enough. For a new paragraph, write a new `<p>`. `<br>` forces a line break where the break is part of the text, as in an address or a poem.

?> You press Enter three times inside a `<p>`. What does the visitor see between the words?
+ One space
- Three empty lines
- Nothing at all
hint: Your file's layout is not the page's layout.
why: Any run of spaces and line breaks is shown as one space.

## Giving words meaning

`<strong>` says a piece of text is **important**. Browsers show it bold. `<em>` marks **emphasis**, the word you would stress when reading aloud. Browsers show it in italics.

```html
<p><strong>Warning:</strong> the oven is hot.</p>
<p>I said <em>warm</em> water, not hot.</p>
```

Choose them for their meaning. If you only want a look, use CSS.

?> Which element says that a text is important?
+ `<strong>`
- `<br>`
- `<h6>`
hint: Think of a warning.
why: `<strong>` marks importance. `<br>` is a line break and `<h6>` is a heading.
