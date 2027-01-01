## const og let

En variabel er et navn for en værdi. Brug `const`, når navnet altid skal pege på den samme værdi, og `let`, når du vil give det en ny:

```js
const hero = "Ada";
let hp = 100;
hp = hp - 30;
console.log(hero, hp);   // Ada 70
```

Giver du en `const` en ny værdi, kastes en `TypeError`. Du kan møde `var` i gammel kode. Brug hellere `const` og `let`.

?> Hvilken linje giver en fejl?
```js
const a = 1;
let b = 2;
b = 3;
a = 4;
```
+ `a = 4;`
- `b = 3;`
- `let b = 2;`
- Ingen af dem
look: 4
hint: Et af navnene er erklæret med `const`.
why: `a` er en `const`, så den kan ikke få en ny værdi.

## Typer

Hver værdi har en type, og `typeof` fortæller hvilken:

```js
console.log(typeof 42);        // number
console.log(typeof "42");      // string
console.log(typeof true);      // boolean
console.log(typeof undefined); // undefined
console.log(typeof null);      // object
```

Der er én `number`-type til både heltal og decimaltal. `null` betyder "tom med vilje". At `typeof null` siger `object`, er en gammel fejl, som man har beholdt.

?> Hvad giver `typeof 3.5`?
+ `"number"`
- `"float"`
- `"decimal"`
hint: JavaScript skelner ikke mellem heltal og decimaltal.
why: Både `3` og `3.5` har typen `number`.

## Fra tekst til tal

Input kommer ind som tekst, og `+` sætter tekst sammen. Lav det om til et tal med `Number()`, før du regner:

```js
const text = "40";
console.log(text + 2);          // 402
console.log(Number(text) + 2);  // 42
console.log(Number("abc"));     // NaN
```

`NaN` betyder "ikke et tal" (not a number). Test for det med `Number.isNaN(value)`.

?> Hvad giver `"5" + 5`?
+ `"55"`
- `10`
- En fejl
hint: Den ene side er en streng.
why: Når den ene side af `+` er en streng, laves den anden om til en streng, og de sættes sammen.
