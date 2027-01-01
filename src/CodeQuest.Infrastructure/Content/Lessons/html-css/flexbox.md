## A flex container

`display: flex` on an element turns its **direct children** into flex items. By default they line up in a row.

```html
<div class="bar">
  <span>Home</span>
  <span>Shop</span>
  <span>Help</span>
</div>
```

```css
.bar {
  display: flex;
  gap: 16px;
}
```

`gap` puts 16px between the items. `flex-direction: column` stacks them instead.

?> Which elements become flex items?
+ The direct children of the flex container
- Every element inside it, at any depth
- Only the container itself
- Only the first child
hint: Grandchildren are not affected.
why: Flexbox lays out one level: the container's own children.

## Two axes

The **main axis** runs in the direction of `flex-direction`, and the **cross axis** runs across it. `justify-content` works on the main axis, `align-items` on the cross axis.

```css
.bar {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
```

In a row, this pushes the first and last item to the ends, shares the space between the items and centres them vertically.

?> Finish the bar: items spread out across it and centred from top to bottom.
```fill
.bar {
  display: «flex»;
  «justify-content»: space-between;
  «align-items»: center;
}
```
decoy: block
decoy: text-align
decoy: float
hint: One property works along the row, the other across it.
why: `justify-content` spaces items along the main axis and `align-items` places them on the cross axis.

## Growing and wrapping

`flex: 1` on an item lets it take a share of the free space. Items with the same value get equal shares. `flex-wrap: wrap` lets items move to a new line when they don't fit.

```css
.bar { display: flex; flex-wrap: wrap; }
.search { flex: 1; }
```

Here the element with class `search` takes all the space the others leave.

?> Two items both have `flex: 1` in a row with free space. How wide are they, if their content fits?
+ Equally wide
- As wide as their text
- The first one takes everything
hint: Same number, same share.
why: `flex: 1` starts both from zero and shares the space equally.
