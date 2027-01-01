## The viewport

A **responsive** page works on a phone and on a wide screen. Start with this line in the head:

```html
<meta name="viewport" content="width=device-width, initial-scale=1">
```

Without it, phone browsers usually lay the page out as if the screen were much wider and then shrink it, so the text gets tiny.

?> What does `width=device-width` ask for?
+ Lay the page out at the width of the device's screen
- Make every image as wide as the screen
- Stop the visitor from zooming
- Load a smaller copy of the page
hint: It is about the width the layout is calculated for.
why: The layout width follows the device instead of a wide desktop default.

## Flexible sizes

Fixed widths break small screens. Use limits and relative units instead.

```css
img {
  max-width: 100%;
  height: auto;
}
main {
  max-width: 40rem;
  margin: 0 auto;
}
```

An image now shrinks with its container but never grows past its own size. The text column is at most 40rem wide and narrower when the screen is.

?> Which rule keeps a large image inside a narrow column?
+ `max-width: 100%`
- `width: 2000px`
- `min-width: 100%`
hint: You want an upper limit.
why: `max-width: 100%` caps the image at the width of its container.

## Media queries

A **media query** applies rules only when a condition holds. Write the small screen first, then add what wider screens need.

```css
.layout {
  display: grid;
  grid-template-columns: 1fr;
}

@media (min-width: 600px) {
  .layout {
    grid-template-columns: 200px 1fr;
  }
}
```

Below 600px there is one column. From 600px up there are two. The later rule wins, so keep the media query after the rule it changes.

?> With the CSS above, how many columns are there on a screen 600px wide?
+ Two
- One
- None
hint: `min-width` includes the number itself.
why: `(min-width: 600px)` is true at 600px and wider.
