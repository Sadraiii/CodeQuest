## Named values

An **object** keeps values under names, called **properties**:

```js
const hero = { name: "Ada", hp: 80 };
hero.hp += 10;
hero.title = "Knight";
console.log(hero.name, hero["hp"]);   // Ada 90
console.log(hero);                    // { name: 'Ada', hp: 90, title: 'Knight' }
console.log(hero.mana);               // undefined
```

Use a dot when you know the name, and brackets when the name is in a variable.

?> With `const key = "hp";`, which reads the property `hp` of `hero`?
+ `hero[key]`
- `hero.key`
- `hero["key"]`
- `hero(key)`
hint: One of these looks for a property literally called `key`.
why: Brackets use the value of the variable, so `hero[key]` means `hero["hp"]`.

## Destructuring and spread

**Destructuring** takes properties out into variables. **Spread** (`...`) copies properties into a new object:

```js
const hero = { name: "Ada", hp: 80 };
const { name, hp } = hero;
console.log(name, hp);          // Ada 80
const healed = { ...hero, hp: 100 };
console.log(healed.hp, hero.hp);   // 100 80
```

The copy is **shallow**: objects nested inside are still shared.

?> What is `b.x` after `const a = { x: 1 }; const b = a; b.x = 2;`, and what is `a.x`?
+ Both are 2
- `b.x` is 2 and `a.x` is 1
- Both are 1
hint: Does `const b = a` make a copy?
why: Both names point to the same object, so a change through one is seen through the other.

## Going through an object

`Object.keys`, `Object.values` and `Object.entries` give arrays you can loop over:

```js
const stock = { potion: 2, gem: 5 };
for (const [item, count] of Object.entries(stock)) {
  console.log(`${item}: ${count}`);   // potion: 2, then gem: 5
}
console.log("gem" in stock);          // true
console.log(stock.map?.name);         // undefined
```

`?.` (**optional chaining**) gives `undefined` instead of an error when what is before it is `null` or `undefined`.

?> What does `Object.keys({ a: 1, b: 2 })` give?
+ `["a", "b"]`
- `[1, 2]`
- `2`
hint: Keys are the names, values are what they hold.
why: `Object.keys` returns an array of the property names.
