## Interfaces

An **interface** describes the shape of an object. Any object with the right properties fits, whatever it was made from:

```ts
interface Hero {
  name: string;
  hp: number;
  title?: string;
}
const ada: Hero = { name: "Ada", hp: 80 };
console.log(ada.name, ada.title ?? "no title");   // Ada no title
```

A `?` makes a property optional. `??` gives the right side when the left is `null` or `undefined`.

?> Which object fits `interface Point { x: number; y: number }`?
+ `{ x: 1, y: 2 }`
- `{ x: 1 }`
- `{ x: "1", y: "2" }`
- `{ a: 1, b: 2 }`
hint: Every required property must be there with the right type.
why: Only the first has both `x` and `y` as numbers.

## Literal types and type aliases

A string can be a type of its own. `type` gives any type a name:

```ts
type Direction = "north" | "south";
function move(position: number, way: Direction): number {
  return way === "north" ? position + 1 : position - 1;
}
console.log(move(5, "north"));   // 6
```

`move(5, "up")` is a type error, so typos are caught early. `test ? a : b` gives `a` when the test is true, otherwise `b`.

?> With `type Size = "S" | "M";`, which is allowed?
+ `const s: Size = "M";`
- `const s: Size = "L";`
- `const s: Size = "s";`
hint: Only the listed strings fit, with the same capitals.
why: The type is exactly the strings `"S"` and `"M"`.

## Discriminated unions

Give each object type a common property with a different literal value. Checking it tells TypeScript which one you have:

```ts
type Loot =
  | { kind: "gold"; amount: number }
  | { kind: "item"; name: string };

function describe(loot: Loot): string {
  switch (loot.kind) {
    case "gold": return `${loot.amount} gold`;
    case "item": return loot.name;
  }
}
console.log(describe({ kind: "gold", amount: 5 }));   // 5 gold
```

If you add a third kind and forget its `case`, this function no longer type-checks.

?> Inside `case "item":`, which property can you use?
+ `loot.name`
- `loot.amount`
- Neither
hint: TypeScript has narrowed `loot` to one of the two shapes.
why: In that branch `loot` is the item shape, which has `name` and no `amount`.
