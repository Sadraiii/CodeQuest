## map og filter

De tager en funktion og returnerer et **nyt** array. `map` ændrer hvert element, `filter` beholder de elementer, hvor funktionen siger true:

```js
const scores = [40, 75, 90];
console.log(scores.map((s) => s + 5));      // [ 45, 80, 95 ]
console.log(scores.filter((s) => s > 50));  // [ 75, 90 ]
console.log(scores);                        // [ 40, 75, 90 ]
```

?> Gør koden færdig: læg først 5 til hver score, og behold derefter kun dem over 50.
```fill
const scores = [40, 75, 90];
console.log(scores.«map»((s) => s «+» 5));
console.log(scores.«filter»((s) => s «>» 50));
```
decoy: forEach
decoy: find
decoy: <
hint: Én metode ændrer hvert element, den anden vælger nogle ud.
why: `map` laver et nyt array, hvor hver score er ændret, og `filter` beholder dem, hvor testen er sand.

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
