## Links

The `<a>` element makes a link. Its `href` attribute says where it goes, and its content is what people click.

```html
<a href="https://developer.mozilla.org/">Read the MDN docs</a>
```

Write link text that makes sense on its own. "Read the MDN docs" says more than "click here".

?> Which attribute holds the address a link goes to?
+ `href`
- `src`
- `link`
- `url`
hint: It is short for "hypertext reference".
why: `href` holds the destination. `src` is used by elements that load a file into the page, such as `<img>`.

## Relative addresses

An address with `https://` is **absolute**: it works from anywhere. A **relative** address starts from where the current page is.

```html
<a href="about.html">About us</a>
<a href="blog/first.html">First post</a>
<a href="../index.html">Up one folder</a>
```

`about.html` is next to the page, `blog/first.html` is inside the folder `blog`, and `..` means the folder above.

?> The page `site/index.html` links to `img/cat.png`. Which file is meant?
+ `site/img/cat.png`
- `img/cat.png` at the top of the computer
- `site/index.html/img/cat.png`
hint: Start in the folder of the current page.
why: A relative address is read from the folder that holds the page.

## Images

`<img>` shows a picture. It has no content and no closing tag. `src` is the file, and `alt` is the text used when the picture can't be seen: by screen readers, or when loading fails.

```html
<img src="fox.jpg" alt="A fox asleep in the snow" width="400" height="300">
```

Describe what matters about the picture. If it is pure decoration, write `alt=""` so screen readers skip it. `width` and `height` let the browser keep room for the picture while it loads.

?> What should the `alt` of a purely decorative line be?
+ Empty: `alt=""`
- `alt="image"`
- Leave the attribute out
hint: You want a screen reader to stay quiet, on purpose.
why: An empty `alt` says "skip me". Without the attribute, some screen readers read out the file name.
