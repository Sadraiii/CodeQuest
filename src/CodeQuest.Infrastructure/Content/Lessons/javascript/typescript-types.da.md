## JavaScript med typer

**TypeScript** er JavaScript med typeannotationer. Et tjekprogram læser dem, før programmet kører, og melder fejl. Derefter fjernes typerne, og almindelig JavaScript kører:

```ts
const name: string = "Ada";
let level: number = 3;
level = level + 1;
console.log(name, level);   // Ada 4
```

At skrive `level = "four"` ville være en typefejl. Ofte behøver du ikke annotationen: `let level = 3` **udledes** til at være `number`.

?> Hvilken type har `x` efter `let x = "hi";`?
+ `string`
- `any`
- Den har ingen type, før du skriver en
- `number`
hint: TypeScript ser på den første værdi.
why: Typen udledes af værdien, så `x` er en `string`.

## Funktioner og arrays

Sæt typer på parametrene og eventuelt på returværdien. Et array af tal er `number[]`:

```ts
function total(prices: number[]): number {
  return prices.reduce((sum, p) => sum + p, 0);
}
console.log(total([3, 4]));   // 7
```

Et kald som `total("34")` fanges, før programmet kører. Et `?` markerer en valgfri parameter: `(name: string, title?: string)`.

?> Hvilken type har en liste af strenge?
+ `string[]`
- `[string]`
- `list<string>`
hint: Sæt kantede parenteser efter elementets type.
why: `string[]` er et array af strenge. `[string]` ville være en tuple med præcis én streng.

## Unions og narrowing

En **union** `A | B` betyder "en af disse". Før du bruger noget, som kun den ene har, skal du tjekke, hvad du har fået. Det kaldes **narrowing**:

```ts
function show(id: number | string): string {
  if (typeof id === "string") {
    return id.toUpperCase();
  }
  return id.toFixed(1);
}
console.log(show("ab"), show(7));   // AB 7.0
```

Med `strict` slået til har `readLine()` typen `string | undefined`, så du skal håndtere den manglende linje, for eksempel med `readLine() ?? ""`.

?> Hvorfor kan du ikke skrive `id.toUpperCase()` før `typeof`-tjekket?
+ `id` kunne være et tal, som ikke har `toUpperCase`
- `toUpperCase` er ikke tilladt i TypeScript
- Unions kan slet ikke bruges
hint: Tænk på alle de typer, `id` kan have.
why: Kun metoder, der findes på alle medlemmer af unionen, kan bruges uden narrowing.
