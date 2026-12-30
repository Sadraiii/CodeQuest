## When data becomes script

Cross-site scripting (XSS) happens when text that came from a user ends up in a page as code. The browser can't tell which parts of the HTML you wrote and which parts someone typed into a form.

```python
# Vulnerable: the comment is pasted straight into the page
page = "<li>" + comment + "</li>"
```

If the comment is `<img src=x onerror="alert(1)">`, every visitor's browser runs that JavaScript. It runs as your site, so it can read what the page shows and send requests with the visitor's login.

There are three common shapes. **Stored** XSS is saved on the server and served to others. **Reflected** XSS is echoed back from the request, for example a search term taken from a link. **DOM-based** XSS happens entirely in your own JavaScript, when it moves data such as `location.hash` into the page unsafely.

?> A server builds a search page that shows "No results for ..." with the `q` value from the URL, without encoding it. An attacker sends a colleague a link with script in `q`. Which kind of XSS is this?
- Stored
+ Reflected
- DOM-based
- None, because nothing is saved
hint: Ask where the script was between the attacker sending it and the victim's browser running it.
why: The server takes the script from the request and reflects it into the response. Nothing needs to be saved for the victim to be hit.

## Encode on the way out

The main fix is **output encoding**: turn characters that mean something in HTML into harmless text, at the moment you write them into the page.

```python
import html

page = "<li>" + html.escape(comment) + "</li>"
# <script> becomes &lt;script&gt;, which is shown, not run
```

Template systems usually do this for you. Razor encodes `@comment`, and React encodes `{comment}`. Trouble starts when someone switches it off: `MarkupString` in Blazor, `Html.Raw` in Razor, `dangerouslySetInnerHTML` in React, `|safe` in Jinja. Search for those first when you review code.

In browser code, choose a method that only ever writes text:

```javascript
box.innerHTML = comment;    // parsed as HTML: unsafe
box.textContent = comment;  // shown as text: safe
```

The right encoding depends on the place. HTML text, a quoted attribute, a URL and a JavaScript string each need their own. Don't put user data directly inside `<script>` or `<style>` at all.

?> Which line is safe when `name` comes from a user?
```javascript
const a = () => title.innerHTML = "Hi " + name;
const b = () => title.textContent = "Hi " + name;
const c = () => title.outerHTML = "<h1>" + name + "</h1>";
const d = () => title.insertAdjacentHTML("beforeend", name);
```
- `a`
+ `b`
- `c`
- `d`
hint: Three of these hand the string to the HTML parser.
why: `textContent` never parses its value as HTML, so any tags in `name` appear as plain characters.

## Layers behind the encoding

Sometimes users are allowed to write formatted text. Encoding would show the tags, so you **sanitize** instead: a maintained library such as DOMPurify removes everything that could run. Don't write your own filter. Removing the word `<script>` misses `onerror`, `javascript:` links and much more.

Two settings limit the damage if something slips through:

- A **Content-Security-Policy** header tells the browser which scripts may run. `script-src 'self'` allows only script files from your own site and blocks inline handlers.
- The `HttpOnly` cookie flag stops JavaScript from reading the session cookie.

Neither one repairs the bug. A script that can't read the cookie can still send requests as the visitor.

To try XSS yourself, use a deliberately vulnerable app on your own computer (a phone can't run one), such as OWASP Juice Shop, published to your machine only:

```text
docker run --rm -p 127.0.0.1:3000:3000 bkimminich/juice-shop
```

?> Your session cookie is `HttpOnly`, but a page has stored XSS. What can the injected script still do?
- Nothing, since it can't read the cookie
+ Send requests to your site while the victim is logged in
- Read the cookie through `document.cookie`
- Change the server's source code
hint: Think about what the browser attaches to a request on its own.
why: The browser still adds the cookie to requests made from your page. The script never needs to see it.

## Forged requests: CSRF

Cross-site request forgery (CSRF) uses the same habit of the browser. Cookies are sent automatically, also when another website causes the request.

```html
<!-- on a page the attacker controls -->
<form action="https://bank.example/transfer" method="post">
  <input type="hidden" name="to" value="attacker">
  <input type="hidden" name="amount" value="500">
</form>
<script>document.forms[0].submit();</script>
```

If the victim is logged in to the bank and nothing else is checked, the bank sees a valid session and makes the transfer. The attacker doesn't read the answer and doesn't need to. The goal is the **change** on the server.

XSS runs inside your site. CSRF comes from outside and only borrows the visitor's login.

?> Which request is the most interesting CSRF target?
- `GET /help`
- `GET /products?page=2`
+ `POST /account/email` with a session cookie
- `POST /api/notes` authorised only by an `Authorization` header that your JavaScript adds
hint: Look for a request that changes something and is authorised by something the browser adds by itself.
why: It changes data and relies on a cookie. Another site can't make the browser add your app's own `Authorization` header.

## Stopping CSRF

Use what your framework offers first. The usual method is an **anti-forgery token**: the server puts an unpredictable value in the form and rejects any state-changing request that doesn't send it back. Another site can't read your page, so it can't learn the value. ASP.NET Core and Django have this built in.

Add these as well:

```text
Set-Cookie: session=...; Secure; HttpOnly; SameSite=Lax
```

`SameSite=Lax` keeps the cookie off cross-site POSTs, but it has gaps. Subdomains of the same site count as the same site, and a top-level GET still carries the cookie. So never change data on GET. The server can also reject requests where the `Sec-Fetch-Site` or `Origin` header shows another site.

Fix XSS too. A script running in your own page can read the token and send it.

?> An app uses `SameSite=Lax` and deletes a note with `GET /notes/7/delete`. What is wrong?
- Nothing, because `Lax` blocks all cross-site requests
+ Following a link from another site still sends the cookie, so the note is deleted
- `GET` requests never carry cookies
- The cookie needs `HttpOnly` to block CSRF
hint: Read again what `Lax` lets through.
why: A top-level navigation with GET carries a Lax cookie. Deleting should be a POST or DELETE with a token.
