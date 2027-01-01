## Template literals

Tekst mellem backticks er en **template literal**. Alt inden i `${ }` bliver regnet ud og sat ind i teksten:

```js
const hero = "Ada";
const level = 4;
console.log(`${hero} is level ${level}`);   // Ada is level 4
console.log(`Next: ${level + 1}`);          // Next: 5
```

?> Hvad udskriver dette?
```js
const gold = 7;
console.log(`Gold: ${gold * 2}`);
```
+ `Gold: 14`
- `Gold: ${gold * 2}`
- `Gold: 7 * 2`
- `Gold: 72`
hint: Teksten står i backticks, ikke i almindelige anførselstegn.
why: Inden i backticks bliver `${gold * 2}` regnet ud og sat ind.

## Længde, tegn og dele

`length` tæller tegnene. Positionerne starter ved 0:

```js
const word = "dragon";
console.log(word.length);       // 6
console.log(word[0]);           // d
console.log(word.slice(0, 3));  // dra
console.log(word.slice(3));     // gon
```

`slice(start, end)` tager tegnene fra `start` op til, men ikke med, `end`.

?> Hvad giver `"castle".slice(1, 4)`?
+ `"ast"`
- `"cas"`
- `"astl"`
hint: Position 0 er `c`, og position 4 er ikke med.
why: Den tager position 1, 2 og 3: `a`, `s` og `t`.

## Ryd op i input

Strengmetoder returnerer en **ny** streng. Den oprindelige ændrer sig aldrig:

```js
const raw = "  Merlin ";
const name = raw.trim();
console.log(name);                // Merlin
console.log(name.toUpperCase());  // MERLIN
console.log(name.toLowerCase());  // merlin
console.log(raw.length, name.length);   // 9 6
```

`trim()` fjerner blanktegn i begge ender. `includes("er")` fortæller, om en tekst indeholder en anden.

?> Hvad er `a` efter `const a = "hi"; a.toUpperCase();`?
+ `"hi"`
- `"HI"`
- `undefined`
hint: Kan man ændre en streng?
why: Strenge kan ikke ændres. `toUpperCase()` returnerer en ny streng, som denne kode smider væk.
