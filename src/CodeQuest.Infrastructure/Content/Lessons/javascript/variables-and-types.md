## const and let

A variable is a name for a value. Use `const` when the name will always point to the same value, and `let` when you will give it a new one:

```js
const hero = "Ada";
let hp = 100;
hp = hp - 30;
console.log(hero, hp);   // Ada 70
```

Giving a `const` a new value throws a `TypeError`. You may meet `var` in old code. Prefer `const` and `let`.

?> Which line causes an error?
```js
const a = 1;
let b = 2;
b = 3;
a = 4;
```
+ `a = 4;`
- `b = 3;`
- `let b = 2;`
- None of them
look: 4
hint: One of the names was declared with `const`.
why: `a` is a `const`, so it can't be given a new value.

## Types

Every value has a type, and `typeof` tells you which:

```js
console.log(typeof 42);        // number
console.log(typeof "42");      // string
console.log(typeof true);      // boolean
console.log(typeof undefined); // undefined
console.log(typeof null);      // object
```

There is one `number` type for both whole numbers and decimals. `null` means "empty on purpose". That `typeof null` says `object` is an old mistake that has been kept.

?> What does `typeof 3.5` give?
+ `"number"`
- `"float"`
- `"decimal"`
hint: JavaScript does not separate whole numbers from decimals.
why: Both `3` and `3.5` are of type `number`.

## Text to number

Input arrives as text, and `+` joins text. Turn it into a number with `Number()` before you calculate:

```js
const text = "40";
console.log(text + 2);          // 402
console.log(Number(text) + 2);  // 42
console.log(Number("abc"));     // NaN
```

`NaN` means "not a number". Test for it with `Number.isNaN(value)`.

?> What does `"5" + 5` give?
+ `"55"`
- `10`
- An error
hint: One side is a string.
why: When one side of `+` is a string, the other is turned into a string and they are joined.
