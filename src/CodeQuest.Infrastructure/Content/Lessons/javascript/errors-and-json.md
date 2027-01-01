## try and catch

When something goes wrong, JavaScript **throws** an error. Unless you catch it, the program stops:

```js
try {
  const hero = null;
  console.log(hero.name);
} catch (error) {
  console.log(error.name);   // TypeError
}
console.log("Still running");   // Still running
```

The rest of the `try` block is skipped, and `catch` runs instead. A `finally` block runs in both cases.

?> What does this print?
```js
try {
  console.log("A");
  null.x;
  console.log("B");
} catch {
  console.log("C");
}
```
+ `A` then `C`
- `A`, `B`, then `C`
- Only `C`
- Nothing
look: 3
hint: The error happens between `A` and `B`.
why: `A` is printed, the next line throws, so `B` is skipped and `catch` prints `C`.

## Throwing your own

Use `throw` with an `Error` when your code can't go on:

```js
function withdraw(gold, amount) {
  if (amount > gold) {
    throw new Error("Not enough gold");
  }
  return gold - amount;
}
try {
  withdraw(5, 10);
} catch (error) {
  console.log(error.message);   // Not enough gold
}
```

?> Which property holds the text you gave `new Error("Oops")`?
+ `message`
- `text`
- `value`
hint: It is the error's message.
why: `error.message` is `"Oops"`, and `error.name` is `"Error"`.

## JSON

**JSON** is a text format for data. `JSON.stringify` turns a value into text, and `JSON.parse` turns text back into a value:

```js
const text = JSON.stringify({ name: "Ada", hp: 90 });
console.log(text);                    // {"name":"Ada","hp":90}
console.log(JSON.parse(text).hp + 1); // 91
try {
  JSON.parse("{name: 'Ada'}");
} catch (error) {
  console.log(error.name);            // SyntaxError
}
```

JSON needs double quotes around names and strings.

?> Which is valid JSON?
+ `{"a": 1}`
- `{a: 1}`
- `{'a': 1}`
hint: Names need a particular kind of quote.
why: In JSON, property names must be strings in double quotes.
