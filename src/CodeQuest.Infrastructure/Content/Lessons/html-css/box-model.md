## Four layers

Every element is a box. From the inside out: **content**, **padding** (space inside the border), **border** and **margin** (space outside it).

```css
.card {
  padding: 16px;
  border: 2px solid black;
  margin: 24px;
}
```

The background colour covers the content and the padding, not the margin.

?> Which property adds space between the text and the border?
+ `padding`
- `margin`
- `width`
- `border`
hint: It is the space inside the box.
why: `padding` is inside the border, `margin` outside.

## What width means

By default, `width` is only the content. Padding and border are added on top.

```css
.card {
  width: 200px;
  padding: 16px;
  border: 2px solid black;
}
```

This box is 236px wide on screen: 200 + 16 + 16 + 2 + 2. With `box-sizing: border-box`, `width` includes padding and border, so the box is 200px.

```css
*, *::before, *::after { box-sizing: border-box; }
```

Many sites start with that rule.

?> With the default `box-sizing`, how wide is a box with `width: 100px; padding: 10px;` and no border?
+ 120px
- 100px
- 110px
hint: There is padding on both sides.
why: 100 + 10 on the left + 10 on the right.

## Margins

Several values go clockwise: top, right, bottom, left. With two, the first is top and bottom, the second left and right.

```css
.card {
  width: 300px;
  margin: 0 auto;
}
```

`auto` on the left and right shares the free space equally, which centres a block that has a width. Vertical margins of blocks that meet can **collapse**: 20px and 30px become a gap of 30px, not 50px.

?> What does `margin: 0 auto;` do to a block with `width: 300px`?
+ Centres it horizontally
- Centres its text
- Removes its width
hint: The free space on the two sides is shared.
why: Equal automatic margins on both sides put the block in the middle. Text is centred with `text-align`.
