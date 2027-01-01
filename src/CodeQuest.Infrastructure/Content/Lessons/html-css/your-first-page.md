## Tags and elements

A web page is a text file written in **HTML**. HTML marks up content with **tags**. Most **elements** have an opening tag, some content and a closing tag with a `/`.

```html
<p>I am a paragraph.</p>
<h1>I am a heading</h1>
```

The browser shows the content, not the tags. Elements can sit inside each other, and you close the inner one first.

?> Which line is a complete paragraph element?
+ `<p>Hello</p>`
- `<p>Hello<p>`
- `p Hello /p`
- `<p/>Hello`
hint: The closing tag has one extra character.
why: An opening tag `<p>`, the content and a closing tag `</p>` make the element.

## The skeleton of a page

Every page has the same frame. `<!DOCTYPE html>` asks the browser to follow the modern standard. `<head>` holds information about the page, and `<body>` holds what you see.

```html
<!DOCTYPE html>
<html lang="en">
  <head>
    <meta charset="utf-8">
    <title>My garden</title>
  </head>
  <body>
    <h1>The garden</h1>
    <p>Tomatoes are ready.</p>
  </body>
</html>
```

`lang="en"` says which language the page is in. `<meta charset="utf-8">` makes letters such as æ and é come out right.

?> Put the page in order.
```order
<!DOCTYPE html>
<html lang="en">
  <head>
    <title>My garden</title>
  </head>
  <body>
    <h1>The garden</h1>
    <p>Tomatoes are ready.</p>
  </body>
</html>
```
hint: The head is about the page, the body is the page, and a heading comes before its text.
why: The doctype comes first, then `html` holds the `head` and after it the `body` with what the visitor reads.

## The title

`<title>` goes in the head. It does not appear on the page itself. The browser shows it on the tab and uses it for bookmarks, and search engines often show it in their results.

```html
<title>My garden</title>
```

Attributes add details to an opening tag, written as `name="value"`, like `lang="en"` above.

?> Where do you see the text of `<title>`?
+ On the browser tab
- As a large heading on the page
- At the bottom of the page
hint: Look above the page, not in it.
why: The title names the document. A heading on the page is an `<h1>`.
