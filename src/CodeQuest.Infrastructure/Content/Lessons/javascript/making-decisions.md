## if and else

An `if` runs its block only when the condition is true. `else` covers the other case:

```js
const hp = 20;
if (hp < 30) {
  console.log("Drink a potion");   // Drink a potion
} else {
  console.log("Fight on");
}
```

Chain more cases with `else if`. The first condition that is true wins, and the rest are skipped.

?> What does this print?
```js
const n = 15;
if (n > 10) {
  console.log("big");
} else if (n > 5) {
  console.log("medium");
}
```
+ `big`
- `big` and then `medium`
- `medium`
- Nothing
hint: Only one branch of an `if` chain runs.
why: `n > 10` is true, so that block runs and the rest of the chain is skipped.

## Comparing

Use `===` (equal) and `!==` (not equal). They compare both type and value. The older `==` converts types first, which gives surprises:

```js
console.log(5 === 5);     // true
console.log("5" === 5);   // false
console.log("5" == 5);    // true
console.log(3 >= 4);      // false
```

?> Which is true?
+ `"1" !== 1`
- `"1" === 1`
- `2 > 2`
hint: `===` is false when the types differ.
why: A string and a number are never strictly equal, so `!==` is true.

## Combining conditions

`&&` means and, `||` means or, `!` means not:

```js
const level = 12;
const hasKey = false;
console.log(level >= 10 && hasKey);   // false
console.log(level >= 10 || hasKey);   // true
console.log(!hasKey);                 // true
```

In a condition, these count as false: `false`, `0`, `""`, `null`, `undefined` and `NaN`. Almost everything else counts as true.

?> Which of these counts as false in an `if`?
+ `""`
- `"0"`
- `[]`
hint: Think of the empty string compared with a string that has a character in it.
why: The empty string is falsy. `"0"` has a character and `[]` is an object, so both are truthy.
