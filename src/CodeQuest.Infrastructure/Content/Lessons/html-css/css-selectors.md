## A CSS rule

**CSS** decides how a page looks. A rule has a **selector**, saying which elements it applies to, and **declarations** in braces, each a property and a value.

```css
p {
  color: navy;
  text-align: center;
}
```

Put rules in a file and link it in the head with `<link rel="stylesheet" href="style.css">`, or write them in a `<style>` element.

?> In `h1 { color: red; }`, what is `h1`?
+ The selector
- The property
- The value
- The declaration
hint: It picks what the rule is about.
why: The selector picks the elements. `color` is the property and `red` the value.

## Types, classes and ids

A **type** selector is the element name. A **class** selector starts with `.` and matches every element with that class. An **id** selector starts with `#` and matches the one element with that id.

```html
<h1 id="top">Tasks</h1>
<p class="done">Water the plants</p>
```

```css
h1 { color: teal; }
.done { color: gray; }
#top { text-align: center; }
```

An element can have several classes: `class="done urgent"`.

?> Which selector matches every element with `class="price"`?
+ `.price`
- `#price`
- `price`
hint: One character in front means "class".
why: `.price` is a class selector. `#price` looks for an id and `price` for an element named price.

## Combining and winning

`li.done` means an `<li>` that has the class `done`. `nav a`, with a space, means every `<a>` somewhere inside a `<nav>`.

When two rules set the same property, the more **specific** selector wins: an id beats a class, and a class beats a type. If they are equally specific, the later rule wins.

```css
p { color: blue; }
.note { color: green; }
p { color: black; }
```

A `<p class="note">` is green here.

?> Which colour does `<p class="note">` get?
```css
.note { color: red; }
p { color: blue; }
```
+ Red
- Blue
- Black
hint: Order only matters between equally specific selectors.
why: A class selector is more specific than a type selector, even when it comes first.
