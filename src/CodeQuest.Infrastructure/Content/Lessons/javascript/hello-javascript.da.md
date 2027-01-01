## Din første linje

**JavaScript** er websidernes sprog, og det kører også uden for browseren, for eksempel i Node.js. `console.log()` udskriver en linje:

```js
console.log("Hello, world!");   // Hello, world!
```

Tekst står i anførselstegn. Semikolonet afslutter en sætning.

?> Hvad udskriver `console.log("Hi")`?
+ `Hi`
- `"Hi"`
- `console.log Hi`
- `undefined`
hint: Anførselstegnene viser, hvor teksten starter og slutter.
why: Anførselstegnene er en del af koden, ikke af teksten, så kun `Hi` udskrives.

## Flere værdier og regnestykker

Giv `console.log` flere værdier adskilt af kommaer, så sætter den et mellemrum mellem dem. Regnestykker bliver regnet ud først:

```js
console.log("Level", 3);        // Level 3
console.log("XP:", 40 + 2);     // XP: 42
console.log("40 + 2");          // 40 + 2
```

`//` starter en kommentar. JavaScript ignorerer resten af den linje.

?> Hvad udskriver dette?
```js
console.log("Gold:", 2 * 5);
```
+ `Gold: 10`
- `Gold: 2 * 5`
- `Gold:10`
hint: `2 * 5` står ikke i anførselstegn.
why: `2 * 5` regnes ud til 10, og kommaet giver ét mellemrum.

## Læs en linje

I kodeopgaverne her giver `readLine()` dig den næste linje input som tekst. Det er en hjælper i denne app og ikke en del af selve JavaScript. Gem linjen i en `const`, et navn for en værdi:

```js
const name = readLine();
console.log("Welcome,", name);
```

Med inputtet `Ada` udskriver det `Welcome, Ada`. Når der ikke er flere linjer, giver `readLine()` `undefined`, som betyder "ingen værdi".

?> Hvad giver `readLine()`, når alt input er læst?
+ `undefined`
- `0`
- En fejl stopper programmet
hint: Der er ingen værdi tilbage at give.
why: I disse opgaver returnerer `readLine()` `undefined` efter den sidste linje.
