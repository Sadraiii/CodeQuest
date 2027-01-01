## Replace, don't mutate

React compares the new state with the old using `Object.is`. Change an object in place and it is still **the same object**, so React sees no change. Make a new one instead, copying with spread `...`.

```jsx
const [user, setUser] = useState({ name: "Ada", xp: 10 });

// Wrong: user.xp += 5; setUser(user);
setUser({ ...user, xp: user.xp + 5 });
```

The spread copies every property, and the ones written after it win.

?> Why does `user.xp = 20; setUser(user);` not redraw?
- Numbers cannot be changed
+ It is the same object as before, so React sees no change
- `setUser` only works with strings
- `user` is declared with `const`
hint: React compares the old and new value by identity.
why: The reference is unchanged, so React skips the render.

## Arrays

Pick methods that **return a new array**.

| Task | Use | Avoid |
| --- | --- | --- |
| Add | `[...items, x]` | `push` |
| Remove | `filter` | `splice` |
| Change one | `map` | `items[i] = x` |
| Sort | `toSorted` | `sort` |

```javascript
const items = [1, 2, 3];
console.log([...items, 4]);                       // [ 1, 2, 3, 4 ]
console.log(items.filter((n) => n !== 2));        // [ 1, 3 ]
console.log(items.map((n) => n === 2 ? 20 : n));  // [ 1, 20, 3 ]
console.log(items);                               // [ 1, 2, 3 ]
```

?> Which removes the item with id 3 without mutating?
+ `setItems(items.filter((i) => i.id !== 3))`
- `items.splice(2, 1); setItems(items)`
- `setItems(items.pop())`
hint: You want a new array with everything except that one.
why: `filter` returns a new array and leaves the old one alone.

## Nested data

Spread copies only **one level**. To change something nested, copy every level on the way down.

```javascript
const player = { name: "Ada", home: { city: "Aarhus", zip: 8000 } };
const moved = { ...player, home: { ...player.home, city: "Odense" } };
console.log(moved.home.city, player.home.city);  // Odense Aarhus
```

The same goes for an object in an array: `map`, and spread the one you change.

?> After `const b = { ...a };`, what is `b.home`?
- A deep copy of `a.home`
+ The very same object as `a.home`
- `undefined`
hint: Only the outer object is new.
why: Spread is shallow: nested objects are shared until you copy them too.
