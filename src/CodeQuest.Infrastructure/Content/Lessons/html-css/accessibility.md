## Start with the right element

An **accessible** page can be used by everyone, including people who use a keyboard or a screen reader. The right HTML element gives you most of it for free.

```html
<button type="button">Save</button>
```

A `<button>` can be reached with Tab, pressed with Enter or Space, and is announced as a button. A `<div>` styled to look the same does none of that.

?> Why is a `<button>` better than a clickable `<div>`?
+ It works with the keyboard and is announced as a button
- It is always blue
- It loads faster
- It can be given more text
hint: Think of someone who doesn't use a mouse.
why: The browser builds keyboard support and the button role into `<button>`.

## Names for everything

Every control and meaningful picture needs a name in text: a `<label>` for a field, `alt` for an image, and clear text in links and buttons. When a button only shows a symbol, `aria-label` gives it a name.

```html
<button type="button" aria-label="Close">×</button>
<img src="chart.png" alt="Sales doubled from May to June">
```

Use ARIA when HTML has no element or attribute that does the job. Wrong ARIA is worse than none.

?> A button shows only a magnifying glass icon. What does it need?
+ An accessible name, such as `aria-label="Search"`
- A larger icon
- A `<div>` around it
hint: What would a screen reader say?
why: Without a name, a screen reader can only announce "button".

## Seeing and focusing

Text needs contrast: the WCAG guidelines ask for at least 4.5 to 1 for normal-size text at level AA. Colour must not be the only way to show something. Keyboard users need to see where they are, so never remove the focus outline without a replacement.

```css
body { color: #222222; background-color: #ffffff; }

a:focus-visible, button:focus-visible {
  outline: 3px solid #1a5fb4;
  outline-offset: 2px;
}
```

Write the page's language in `<html lang="en">`, so a screen reader pronounces it correctly.

?> A form marks wrong fields only with a red border. What is missing?
+ A message in text
- A darker red
- A second border
hint: Not everyone can tell colours apart.
why: Information must not depend on colour alone, so say in words what is wrong.
