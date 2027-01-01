## map og filter

De tager en funktion og returnerer et **nyt** array. `map` ændrer hvert element, `filter` beholder de elementer, hvor funktionen siger true:

```js
const scores = [40, 75, 90];
console.log(scores.map((s) => s + 5));      // [ 45, 80, 95 ]
console.log(scores.filter((s) => s > 50));  // [ 75, 90 ]
console.log(scores);                        // [ 40, 75, 90 ]
```

?> Hvad giver `[1, 2, 3].map((n) => n * n)`?
+ `[1, 4, 9]`
- `[2, 4, 6]`
- `14`
- `[1, 2, 3]`
hint: `map` giver ét resultat for hvert element.
why: Hvert tal ganges med sig selv, og resultaterne bliver til et nyt array.

## find, some, every og reduce

```js
const scores = [40, 75, 90];
console.log(scores.find((s) => s > 50));    // 75
console.log(scores.some((s) => s > 80));    // true
console.log(scores.every((s) => s > 50));   // false
console.log(scores.reduce((sum, s) => sum + s, 0));   // 205
```

`find` giver det første match eller `undefined`. `reduce` bærer en værdi med sig: her starter `sum` på 0 og vokser med hver score. Giv altid `reduce` en startværdi, ellers kaster et tomt array en `TypeError`.

?> Hvad giver `[5, 6].reduce((sum, n) => sum + n, 10)`?
+ `21`
- `11`
- `10`
hint: Det sidste argument er der, hvor `sum` starter.
why: 10 + 5 er 15, og 15 + 6 er 21.

## Sortering

`sort` ændrer selve arrayet, og uden en funktion sammenligner den værdierne **som tekst**. Giv den en sammenligningsfunktion til tal, og kopiér først, hvis du vil beholde originalen:

```js
const points = [10, 9, 1];
console.log([...points].sort());                  // [ 1, 10, 9 ]
console.log([...points].sort((a, b) => a - b));   // [ 1, 9, 10 ]
console.log(points);                              // [ 10, 9, 1 ]
```

Brug `b - a` for at få de største først.

?> Hvorfor giver `[10, 9].sort()` `[10, 9]`?
+ Den sammenligner dem som tekst, og "1" kommer før "9"
- `sort` gør ingenting uden en funktion
- Tal kan ikke sorteres
hint: Tænk på, hvordan ord står i en ordbog.
why: Uden en sammenligningsfunktion laves elementerne om til strenge, og `"10"` kommer før `"9"`.
