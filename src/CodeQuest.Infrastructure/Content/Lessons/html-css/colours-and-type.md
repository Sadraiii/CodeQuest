## Writing colours

`color` sets the text colour and `background-color` what is behind it. A colour can be a name, a **hex** code or `rgb()`.

```css
h1 { color: rebeccapurple; }
h2 { color: #663399; }
h3 { color: rgb(102, 51, 153); }
```

All three are the same colour. Hex is red, green and blue, two digits each, from `00` to `ff`. `hsl()` is a fourth way: hue, saturation and lightness.

?> Which colour is `#ff0000`?
+ Red
- Green
- Blue
- Black
hint: The digits are read as red, green, blue.
why: Red is at its highest, `ff`, and green and blue are zero.

## Fonts and sizes

`font-family` takes a list. The browser uses the first font it has, so end with a generic family such as `serif` or `sans-serif`.

```css
body {
  font-family: Georgia, serif;
  font-size: 1rem;
  line-height: 1.5;
}
h1 { font-size: 2rem; }
```

`rem` is relative to the root element's font size, usually 16px, so `2rem` is usually 32px. It follows the reader's own setting, which `px` does not.

?> The root font size is 16px. How large is `1.5rem`?
+ 24px
- 16px
- 15px
hint: Multiply.
why: 1.5 × 16px = 24px.

## Weight, style and contrast

`font-weight: bold` is the same as `700`. `font-style: italic` slants the text, and `text-align` places it.

```css
.lead {
  font-weight: bold;
  text-align: center;
  color: #222222;
  background-color: #ffffff;
}
```

Keep enough **contrast** between text and background. Pale grey on white is hard to read for many people.

?> Which pair is easiest to read?
+ `#222222` on `#ffffff`
- `#cccccc` on `#ffffff`
- `#333333` on `#222222`
hint: Look for the biggest difference between light and dark.
why: Very dark text on white has a high contrast.
