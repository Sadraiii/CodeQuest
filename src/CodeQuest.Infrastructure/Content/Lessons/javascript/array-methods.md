## map and filter

These take a function and return a **new** array. `map` changes each item, `filter` keeps the items where the function says true:

```js
const scores = [40, 75, 90];
console.log(scores.map((s) => s + 5));      // [ 45, 80, 95 ]
console.log(scores.filter((s) => s > 50));  // [ 75, 90 ]
console.log(scores);                        // [ 40, 75, 90 ]
```

?> Finish the code: first add 5 to every score, then keep only those above 50.
```fill
const scores = [40, 75, 90];
console.log(scores.«map»((s) => s «+» 5));
console.log(scores.«filter»((s) => s «>» 50));
```
decoy: forEach
decoy: find
decoy: <
hint: One method changes every item, the other picks some.
why: `map` makes a new array with every score changed, and `filter` keeps those where the test is true.

## find, some, every and reduce

```js
const scores = [40, 75, 90];
console.log(scores.find((s) => s > 50));    // 75
console.log(scores.some((s) => s > 80));    // true
console.log(scores.every((s) => s > 50));   // false
console.log(scores.reduce((sum, s) => sum + s, 0));   // 205
```

`find` gives the first match or `undefined`. `reduce` carries a value along: here `sum` starts at 0 and grows with each score. Always give `reduce` a start value, or an empty array throws a `TypeError`.

?> What does `[5, 6].reduce((sum, n) => sum + n, 10)` give?
+ `21`
- `11`
- `10`
hint: The last argument is where `sum` starts.
why: 10 + 5 is 15, and 15 + 6 is 21.

## Sorting

`sort` changes the array itself, and without a function it compares values **as text**. Give it a compare function for numbers, and copy first if you want to keep the original:

```js
const points = [10, 9, 1];
console.log([...points].sort());                  // [ 1, 10, 9 ]
console.log([...points].sort((a, b) => a - b));   // [ 1, 9, 10 ]
console.log(points);                              // [ 10, 9, 1 ]
```

Use `b - a` for largest first.

?> Why does `[10, 9].sort()` give `[10, 9]`?
+ It compares them as text, and "1" comes before "9"
- `sort` does nothing without a function
- Numbers can't be sorted
hint: Think of how words are ordered in a dictionary.
why: Without a compare function the items are turned into strings, and `"10"` sorts before `"9"`.
