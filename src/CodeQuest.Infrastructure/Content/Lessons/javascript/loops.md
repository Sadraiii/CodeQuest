## for loops

A `for` loop has three parts: where to start, how long to go on, and what to do after each round:

```js
for (let i = 1; i <= 3; i++) {
  console.log("Round", i);
}
```

This prints `Round 1`, `Round 2` and `Round 3`. `i++` adds 1 to `i`, and `i--` takes 1 away.

?> How many times does this loop run?
```js
for (let i = 0; i < 4; i++) {
  console.log(i);
}
```
+ 4
- 3
- 5
- It never stops
hint: Count the values of `i` that are less than 4.
why: `i` is 0, 1, 2 and 3. At 4 the condition is false.

## while loops

A `while` loop repeats as long as its condition is true. Use it when you don't know the number of rounds:

```js
let hp = 10;
while (hp > 0) {
  console.log("Hit! HP:", hp);   // 10, then 6, then 2
  hp -= 4;
}
console.log("Defeated");         // Defeated
```

Something in the loop must make the condition false, or it never stops.

?> What is `n` after this loop?
```js
let n = 1;
while (n < 10) {
  n = n * 3;
}
```
+ 27
- 9
- 10
hint: Follow `n`: 1, 3, 9, and check the condition again.
why: 9 is still less than 10, so the loop runs once more and `n` becomes 27.

## for...of and break

`for...of` visits each item of a string or an array. `break` leaves the loop, and `continue` skips to the next round:

```js
for (const letter of "abcd") {
  if (letter === "b") continue;
  if (letter === "d") break;
  console.log(letter);   // a, then c
}
```

?> Which statement stops a loop completely?
+ `break`
- `continue`
- `stop`
hint: One skips a round, the other ends the loop.
why: `break` leaves the loop. `continue` only jumps to the next round.
