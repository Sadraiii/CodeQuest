## A list of values

An **array** holds values in order. Positions start at 0:

```js
const loot = ["potion", "sword", "gem"];
console.log(loot[0]);       // potion
console.log(loot.length);   // 3
console.log(loot.at(-1));   // gem
console.log(loot[10]);      // undefined
```

`at(-1)` counts from the end.

?> What is `["a", "b", "c"][1]`?
+ `"b"`
- `"a"`
- `"c"`
- `1`
hint: The first position is 0.
why: Position 1 is the second item.

## Adding and removing

`push` adds at the end, and `pop` removes and returns the last item. A `const` array can still change its contents:

```js
const bag = ["rope"];
bag.push("torch", "map");
const last = bag.pop();
console.log(bag);    // [ 'rope', 'torch' ]
console.log(last);   // map
```

?> After `const a = [1, 2]; a.push(3);`, what is `a.length`?
+ 3
- 2
- It is an error, because `a` is a `const`
hint: `const` stops you giving the name a new value. It does not freeze the array.
why: `push` changes the array itself, which `const` allows.

## Going through an array

Use `for...of` to visit each item. `join` makes one string, and `includes` searches:

```js
const party = ["Ada", "Linus"];
for (const member of party) {
  console.log("Ready:", member);   // Ready: Ada, then Ready: Linus
}
console.log(party.join(" + "));      // Ada + Linus
console.log(party.includes("Ada"));  // true
console.log(party.indexOf("Linus")); // 1
```

?> What does `["x", "y"].join("-")` give?
+ `"x-y"`
- `"xy-"`
- `["x", "-", "y"]`
hint: The separator goes between the items.
why: `join` returns a string with the separator between each pair of items.
