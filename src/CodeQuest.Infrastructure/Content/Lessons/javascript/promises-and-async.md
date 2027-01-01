## Later

Some things take time: a timer, a download. JavaScript doesn't stand still. It runs the rest of your code first, then comes back:

```js
console.log("A");
setTimeout(() => console.log("B"), 0);
console.log("C");
```

This prints `A`, `C`, `B`. Even with 0 milliseconds, the timer waits until the running code is finished.

?> What does this print first?
```js
setTimeout(() => console.log("slow"), 100);
console.log("fast");
```
+ `fast`
- `slow`
- Nothing until 100 ms have passed
- Both at the same time
hint: `setTimeout` only schedules the function.
why: The timer is scheduled and the program goes straight on to the next line.

## Promises, async and await

A **promise** is a value that arrives later. It ends up **fulfilled** with a result, or **rejected** with an error. Inside an `async` function, `await` pauses that function until the promise is done:

```js
const wait = (ms, value) => new Promise((resolve) => setTimeout(() => resolve(value), ms));

async function main() {
  console.log("Loading");           // Loading
  const hero = await wait(20, "Ada");
  console.log("Got", hero);         // Got Ada
}
main();
```

A rejected promise makes `await` throw, so you can use `try` and `catch`.

?> Put `main` in order so it says it is loading, waits for the hero and then greets them.
```order
async function main() {
  console.log("Loading");
  const hero = await wait(20, "Ada");
  console.log("Got", hero);
}
main();
```
hint: The message has to come before the wait, and the hero can only be used after it.
why: `await` pauses `main` until the promise has its value, so the line after it can use `hero`.

## Waiting for many

`Promise.all` waits for several promises at once and gives their results in the order you listed them, not the order they finished:

```js
const wait = (ms, value) => new Promise((resolve) => setTimeout(() => resolve(value), ms));

async function main() {
  const results = await Promise.all([wait(30, "slow"), wait(10, "quick")]);
  console.log(results);   // [ 'slow', 'quick' ]
}
main();
```

The two waits overlap, so this takes about 30 ms, not 40. If one promise is rejected, `Promise.all` is rejected too.

?> Two 1-second waits go into `Promise.all`. About how long does it take?
+ 1 second
- 2 seconds
- No time at all
hint: Both timers are started before anyone waits.
why: The timers run at the same time, so they finish after about one second.
