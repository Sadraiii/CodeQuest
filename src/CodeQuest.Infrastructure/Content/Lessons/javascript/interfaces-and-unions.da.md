## Interfaces

Et **interface** beskriver formen på et object. Ethvert object med de rigtige properties passer, uanset hvad det er lavet af:

```ts
interface Hero {
  name: string;
  hp: number;
  title?: string;
}
const ada: Hero = { name: "Ada", hp: 80 };
console.log(ada.name, ada.title ?? "no title");   // Ada no title
```

Et `?` gør en property valgfri. `??` giver højre side, når venstre er `null` eller `undefined`.

?> Hvilket object passer til `interface Point { x: number; y: number }`?
+ `{ x: 1, y: 2 }`
- `{ x: 1 }`
- `{ x: "1", y: "2" }`
- `{ a: 1, b: 2 }`
hint: Alle påkrævede properties skal være der med den rigtige type.
why: Kun det første har både `x` og `y` som tal.

## Literal types og typealiasser

En streng kan være en type i sig selv. `type` giver en hvilken som helst type et navn:

```ts
type Direction = "north" | "south";
function move(position: number, way: Direction): number {
  return way === "north" ? position + 1 : position - 1;
}
console.log(move(5, "north"));   // 6
```

`move(5, "up")` er en typefejl, så tastefejl fanges tidligt. `test ? a : b` giver `a`, når testen er sand, ellers `b`.

?> Hvad er tilladt med `type Size = "S" | "M";`?
+ `const s: Size = "M";`
- `const s: Size = "L";`
- `const s: Size = "s";`
hint: Kun de nævnte strenge passer, med samme store og små bogstaver.
why: Typen er præcis strengene `"S"` og `"M"`.

## Discriminated unions

Giv hver objecttype en fælles property med en forskellig literal værdi. Når du tjekker den, ved TypeScript, hvilken du har:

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

Tilføjer du en tredje slags og glemmer dens `case`, består funktionen ikke længere typetjekket.

?> Hvilken property kan du bruge inde i `case "item":`?
+ `loot.name`
- `loot.amount`
- Ingen af dem
hint: TypeScript har indsnævret `loot` til en af de to former.
why: I den gren har `loot` formen for item, som har `name` og ikke `amount`.
