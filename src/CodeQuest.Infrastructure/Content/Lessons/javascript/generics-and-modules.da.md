## Generiske funktioner

En **generic** har en typeparameter, skrevet i vinkelparenteser. Den står for en type, der bestemmes ved hver brug, så én funktion virker for mange typer uden at miste overblikket over dem:

```ts
function first<T>(items: T[]): T | undefined {
  return items[0];
}
const n = first([4, 5]);        // number | undefined
const s = first(["a", "b"]);    // string | undefined
console.log(n, s);              // 4 a
```

TypeScript regner `T` ud fra argumentet.

?> Hvilken type har `first([true])`?
+ `boolean | undefined`
- `T`
- `any`
- `unknown`
hint: `T` erstattes af elementernes type.
why: Elementerne er booleans, så `T` er `boolean`.

## Generiske klasser og begrænsninger

Klasser kan også være generiske. `extends` begrænser, hvad `T` må være:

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

`private` betyder, at kun klassens egen kode må bruge `items`.

?> Hvilket kald afviser `longest<T extends { length: number }>`?
+ `longest(1, 2)`
- `longest("a", "b")`
- `longest([1], [2, 3])`
hint: Hvilke af værdierne har ingen `length`?
why: Tal har ingen property `length`, så de opfylder ikke begrænsningen.

## Moduler

En fil med `import` eller `export` er et **modul**. Det, den eksporterer, kan andre filer importere. Resten forbliver privat:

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

Stien `"./dice"` betyder filen `dice` i samme mappe. `type` i importen siger, at `Roll` kun er en type.

?> En funktion i `a.ts` er ikke eksporteret. Kan `b.ts` importere den?
+ Nej
- Ja, med `import *`
- Ja, hvis filerne ligger i samme mappe
hint: Hvad deler et modul?
why: Kun eksporterede navne kan importeres fra et modul.
