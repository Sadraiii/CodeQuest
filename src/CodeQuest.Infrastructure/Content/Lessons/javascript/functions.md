## Writing a function

A function is a named piece of code. **Parameters** receive the values, and `return` sends a result back:

```js
function double(n) {
  return n * 2;
}
console.log(double(21));   // 42
```

Without `return`, a function gives `undefined`.

?> What does this print?
```js
function add(a, b) {
  a + b;
}
console.log(add(2, 3));
```
+ `undefined`
- `5`
- `a + b`
- `23`
look: 2
hint: Does the function send anything back?
why: The sum is calculated but never returned, so the call gives `undefined`.

## Default values

A parameter can have a default, used when no value (or `undefined`) is passed:

```js
function greet(name, word = "Hello") {
  return `${word}, ${name}!`;
}
console.log(greet("Ada"));          // Hello, Ada!
console.log(greet("Ada", "Hi"));    // Hi, Ada!
```

?> With `function f(x = 10) { return x; }`, what is `f(0)`?
+ `0`
- `10`
- `undefined`
hint: The default is only used when nothing, or `undefined`, is passed.
why: 0 is a real value, so the default is not used.

## Arrow functions

An **arrow function** is a shorter way to write a function. With a single expression and no braces, the value is returned automatically:

```js
const square = (n) => n * n;
const area = (w, h) => {
  const result = w * h;
  return result;
};
console.log(square(5), area(3, 4));   // 25 12
```

Functions are values: you can keep them in variables and pass them to other functions.

?> Which arrow function returns its number plus one?
+ `(n) => n + 1`
- `(n) => { n + 1 }`
- `n + 1 => (n)`
hint: With braces you need the word `return`.
why: Without braces the expression is returned. With braces and no `return` you get `undefined`.
