## Fields and labels

A `<form>` collects what a visitor types. Each `<input>` needs a `<label>`. Connect them by giving the input an `id` and the label a `for` with the same value.

```html
<label for="city">City</label>
<input id="city" name="city" type="text">
```

A screen reader now reads the label with the field, and clicking the label puts the cursor in it. A `placeholder` is not a label: it disappears as you type.

?> What connects a label to its input?
+ The label's `for` matches the input's `id`
- The label's `for` matches the input's `type`
- They only need to be on the same line
- The label and the input have the same `class`
hint: One attribute on each, with the same value.
why: `for="city"` points at the element with `id="city"`.

## Input types

`type` tells the browser what the field is for. It can check the value and show a suitable keyboard on a phone.

```html
<input type="email" name="email" required>
<input type="number" name="age" min="13">
<input type="password" name="secret" minlength="8">
<input type="checkbox" name="news">
```

`required`, `min` and `minlength` stop the form from being sent while the rule is broken. The server must still check everything, because anyone can get around checks in the browser.

?> Which attribute stops a form from being sent while a field is empty?
+ `required`
- `name`
- `placeholder`
hint: The field is not optional.
why: `required` makes the browser insist on a value.

## Sending the form

The `name` of each field is the key that gets sent. A field without a `name` is left out. `action` is the address that receives the data, and `method` is how: `get` puts it in the address, `post` in the body of the request.

```html
<form action="/signup" method="post">
  <label for="mail">Email</label>
  <input id="mail" name="mail" type="email">
  <button type="submit">Sign up</button>
</form>
```

?> A form has `<input id="nick" type="text">` and no `name`. What is sent for that field?
+ Nothing
- `nick=` and the typed text
- `text=` and the typed text
hint: Which attribute is the key?
why: Only fields with a `name` are sent. The `id` is for the label, CSS and scripts.
