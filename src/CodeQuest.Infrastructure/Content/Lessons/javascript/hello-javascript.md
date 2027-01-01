## Your first line

**JavaScript** is the language of web pages, and it runs outside the browser too, for example in Node.js. `console.log()` prints a line:

```js
console.log("Hello, world!");   // Hello, world!
```

Text goes in quotes. The semicolon ends a statement.

?> What does `console.log("Hi")` print?
+ `Hi`
- `"Hi"`
- `console.log Hi`
- `undefined`
hint: The quotes mark where the text starts and ends.
why: The quotes are part of the code, not of the text, so only `Hi` is printed.

## Several values and sums

Give `console.log` several values, separated by commas, and it puts a space between them. It works out calculations first:

```js
console.log("Level", 3);        // Level 3
console.log("XP:", 40 + 2);     // XP: 42
console.log("40 + 2");          // 40 + 2
```

`//` starts a comment. JavaScript ignores the rest of that line.

?> What does this print?
```js
console.log("Gold:", 2 * 5);
```
+ `Gold: 10`
- `Gold: 2 * 5`
- `Gold:10`
hint: `2 * 5` is not in quotes.
why: `2 * 5` is calculated to 10, and the comma adds one space.

## Reading a line

In the code tasks here, `readLine()` gives you the next line of input as text. It is a helper of this app, not part of JavaScript itself. Keep the line in a `const`, a name for a value:

```js
const name = readLine();
console.log("Welcome,", name);
```

With the input `Ada`, this prints `Welcome, Ada`. When there are no more lines, `readLine()` gives `undefined`, which means "no value".

?> What does `readLine()` give when all the input has been read?
+ `undefined`
- `0`
- An error stops the program
hint: There is no value left to give.
why: In these tasks `readLine()` returns `undefined` after the last line.
