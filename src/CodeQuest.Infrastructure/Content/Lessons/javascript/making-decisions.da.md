## if og else

En `if` kører kun sin blok, når betingelsen er sand. `else` dækker det andet tilfælde:

```js
const hp = 20;
if (hp < 30) {
  console.log("Drink a potion");   // Drink a potion
} else {
  console.log("Fight on");
}
```

Sæt flere tilfælde på med `else if`. Den første sande betingelse vinder, og resten springes over.

?> Hvad udskriver dette?
```js
const n = 15;
if (n > 10) {
  console.log("big");
} else if (n > 5) {
  console.log("medium");
}
```
+ `big`
- `big` og derefter `medium`
- `medium`
- Ingenting
hint: Kun én gren i en `if`-kæde kører.
why: `n > 10` er sand, så den blok kører, og resten af kæden springes over.

## Sammenligning

Brug `===` (lig med) og `!==` (forskellig fra). De sammenligner både type og værdi. Den ældre `==` konverterer typerne først, hvilket kan give overraskelser:

```js
console.log(5 === 5);     // true
console.log("5" === 5);   // false
console.log("5" == 5);    // true
console.log(3 >= 4);      // false
```

?> Hvad er sandt?
+ `"1" !== 1`
- `"1" === 1`
- `2 > 2`
hint: `===` er falsk, når typerne er forskellige.
why: En streng og et tal er aldrig strengt ens, så `!==` er sand.

## Kombinér betingelser

`&&` betyder og, `||` betyder eller, `!` betyder ikke:

```js
const level = 12;
const hasKey = false;
console.log(level >= 10 && hasKey);   // false
console.log(level >= 10 || hasKey);   // true
console.log(!hasKey);                 // true
```

I en betingelse tæller disse som falske: `false`, `0`, `""`, `null`, `undefined` og `NaN`. Næsten alt andet tæller som sandt.

?> Hvilken af disse tæller som falsk i en `if`?
+ `""`
- `"0"`
- `[]`
hint: Tænk på den tomme streng over for en streng med et tegn i.
why: Den tomme streng er falsy. `"0"` har et tegn, og `[]` er et object, så begge er truthy.
