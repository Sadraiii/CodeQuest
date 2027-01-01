## JavaScript with types

**TypeScript** is JavaScript with type annotations. A checker reads them before the program runs and reports mistakes. Then the types are removed and plain JavaScript runs:

```ts
const name: string = "Ada";
let level: number = 3;
level = level + 1;
console.log(name, level);   // Ada 4
```

Writing `level = "four"` would be a type error. You often don't need the annotation: `let level = 3` is **inferred** as `number`.

?> What is the type of `x` after `let x = "hi";`?
+ `string`
- `any`
- It has no type until you write one
- `number`
hint: TypeScript looks at the first value.
why: The type is inferred from the value, so `x` is a `string`.

## Functions and arrays

Annotate parameters, and the return type if you like. An array of numbers is `number[]`:

```ts
function total(prices: number[]): number {
  return prices.reduce((sum, p) => sum + p, 0);
}
console.log(total([3, 4]));   // 7
```

Calling `total("34")` is caught before the program runs. A `?` marks an optional parameter: `(name: string, title?: string)`.

?> What is the type of a list of strings?
+ `string[]`
- `[string]`
- `list<string>`
hint: Put brackets after the item type.
why: `string[]` is an array of strings. `[string]` would be a tuple with exactly one string.

## Unions and narrowing

A **union** `A | B` means "one of these". Before you use something that only one of them has, check which you got. That is **narrowing**:

```ts
function show(id: number | string): string {
  if (typeof id === "string") {
    return id.toUpperCase();
  }
  return id.toFixed(1);
}
console.log(show("ab"), show(7));   // AB 7.0
```

With `strict` on, `readLine()` has the type `string | undefined`, so you must handle the missing line, for example with `readLine() ?? ""`.

?> Why can't you write `id.toUpperCase()` before the `typeof` check?
+ `id` might be a number, which has no `toUpperCase`
- `toUpperCase` is not allowed in TypeScript
- Unions can't be used at all
hint: Think about every type `id` could be.
why: Only methods that exist on every member of the union can be used without narrowing.
