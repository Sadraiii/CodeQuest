## Generic functions

A **generic** has a type parameter, written in angle brackets. It stands for a type that is decided at each use, so one function works for many types without losing track of them:

```ts
function first<T>(items: T[]): T | undefined {
  return items[0];
}
const n = first([4, 5]);        // number | undefined
const s = first(["a", "b"]);    // string | undefined
console.log(n, s);              // 4 a
```

TypeScript works out `T` from the argument.

?> What is the type of `first([true])`?
+ `boolean | undefined`
- `T`
- `any`
- `unknown`
hint: `T` is replaced by the type of the items.
why: The items are booleans, so `T` is `boolean`.

## Generic classes and constraints

Classes can be generic too. `extends` limits what `T` may be:

```ts
class Box<T> {
  private items: T[] = [];
  add(item: T): void {
    this.items.push(item);
  }
  get size(): number {
    return this.items.length;
  }
}
function longest<T extends { length: number }>(a: T, b: T): T {
  return a.length >= b.length ? a : b;
}
const box = new Box<string>();
box.add("key");
console.log(box.size, longest("ab", "abc"));   // 1 abc
```

`private` means only the class's own code may use `items`.

?> Which call does `longest<T extends { length: number }>` reject?
+ `longest(1, 2)`
- `longest("a", "b")`
- `longest([1], [2, 3])`
hint: Which of these values have no `length`?
why: Numbers have no `length` property, so they don't meet the constraint.

## Modules

A file with `import` or `export` is a **module**. What it exports, other files can import. The rest stays private:

```ts
// dice.ts
export function double(n: number): number {
  return n * 2;
}
export type Roll = number;
```

```ts
// main.ts
import { double, type Roll } from "./dice";
const roll: Roll = 4;
console.log(double(roll));   // 8
```

The path `"./dice"` means the file `dice` in the same folder. `type` in the import says that `Roll` is only a type.

?> A function in `a.ts` is not exported. Can `b.ts` import it?
+ No
- Yes, with `import *`
- Yes, if the files are in the same folder
hint: What does a module share?
why: Only exported names can be imported from a module.
