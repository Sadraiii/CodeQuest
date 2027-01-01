## Template literals

Text between backticks is a **template literal**. Anything inside `${ }` is worked out and put into the text:

```js
const hero = "Ada";
const level = 4;
console.log(`${hero} is level ${level}`);   // Ada is level 4
console.log(`Next: ${level + 1}`);          // Next: 5
```

?> What does this print?
```js
const gold = 7;
console.log(`Gold: ${gold * 2}`);
```
+ `Gold: 14`
- `Gold: ${gold * 2}`
- `Gold: 7 * 2`
- `Gold: 72`
hint: The text is in backticks, not ordinary quotes.
why: Inside backticks, `${gold * 2}` is calculated and inserted.

## Length, characters and parts

`length` counts the characters. Positions start at 0:

```js
const word = "dragon";
console.log(word.length);       // 6
console.log(word[0]);           // d
console.log(word.slice(0, 3));  // dra
console.log(word.slice(3));     // gon
```

`slice(start, end)` takes the characters from `start` up to, but not including, `end`.

?> What does `"castle".slice(1, 4)` give?
+ `"ast"`
- `"cas"`
- `"astl"`
hint: Position 0 is `c`, and position 4 is not included.
why: It takes positions 1, 2 and 3: `a`, `s` and `t`.

## Cleaning up input

String methods return a **new** string. The original never changes:

```js
const raw = "  Merlin ";
const name = raw.trim();
console.log(name);                // Merlin
console.log(name.toUpperCase());  // MERLIN
console.log(name.toLowerCase());  // merlin
console.log(raw.length, name.length);   // 9 6
```

`trim()` removes white space at both ends. `includes("er")` tells you whether a text contains another.

?> After `const a = "hi"; a.toUpperCase();`, what is `a`?
+ `"hi"`
- `"HI"`
- `undefined`
hint: Can a string be changed?
why: Strings can't be changed. `toUpperCase()` returns a new string, which this code throws away.
