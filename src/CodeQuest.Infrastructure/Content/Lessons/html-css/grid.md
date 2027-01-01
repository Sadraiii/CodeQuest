## Rows and columns

`display: grid` lays out an element's direct children in rows and columns. `grid-template-columns` says how many columns there are and how wide each one is.

```css
.gallery {
  display: grid;
  grid-template-columns: 100px 200px;
  gap: 10px;
}
```

Two columns, 100px and 200px, with 10px between them. The children fill the cells from left to right, and new rows appear as needed.

?> A grid has two columns and five children. How many rows does it use?
+ 3
- 2
- 5
- 4
hint: Fill two at a time.
why: Two, two and one: three rows.

## The fr unit

`fr` is a **fraction** of the free space. `repeat()` saves typing.

```css
.gallery {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 10px;
}
```

In a 620px wide gallery, the two gaps take 20px, and each column gets 200px. `1fr 2fr` would make the second column twice as wide as the first.

?> A grid is 300px wide with `grid-template-columns: 1fr 2fr` and no gap. How wide is the first column, if the content fits?
+ 100px
- 150px
- 200px
hint: There are three shares in all.
why: 300px split in three shares is 100px each, and the first column has one.

## Spanning and fitting

An item can cover more than one column with `grid-column: span 2`.

```css
.wide { grid-column: span 2; }
```

To let the number of columns follow the width of the screen, combine `auto-fit` and `minmax()`:

```css
.gallery {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
}
```

Each column is at least 200px, and as many as fit are made.

?> What does `grid-column: span 2` do?
+ Makes the item cover two columns
- Puts the item in the second column
- Gives the grid two columns
hint: To span is to stretch across.
why: The item takes the width of two columns and the gap between them.
