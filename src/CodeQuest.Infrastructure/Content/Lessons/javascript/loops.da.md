## for-loops

En `for`-loop har tre dele: hvor den starter, hvor længe den fortsætter, og hvad der sker efter hver runde:

```js
for (let i = 1; i <= 3; i++) {
  console.log("Round", i);
}
```

Det udskriver `Round 1`, `Round 2` og `Round 3`. `i++` lægger 1 til `i`, og `i--` trækker 1 fra.

?> Hvor mange gange kører dette loop?
```js
for (let i = 0; i < 4; i++) {
  console.log(i);
}
```
+ 4
- 3
- 5
- Den stopper aldrig
hint: Tæl de værdier af `i`, der er mindre end 4.
why: `i` er 0, 1, 2 og 3. Ved 4 er betingelsen falsk.

## while-loops

En `while`-loop gentager, så længe dens betingelse er sand. Brug den, når du ikke kender antallet af runder:

```js
let hp = 10;
while (hp > 0) {
  console.log("Hit! HP:", hp);   // 10, then 6, then 2
  hp -= 4;
}
console.log("Defeated");         // Defeated
```

Noget i loopet skal gøre betingelsen falsk, ellers stopper den aldrig.

?> Hvad er `n` efter dette loop?
```js
let n = 1;
while (n < 10) {
  n = n * 3;
}
```
+ 27
- 9
- 10
hint: Følg `n`: 1, 3, 9, og tjek betingelsen igen.
why: 9 er stadig mindre end 10, så loopet kører en gang til, og `n` bliver 27.

## for...of og break

`for...of` besøger hvert element i en streng eller et array. `break` forlader loopet, og `continue` springer til næste runde:

```js
for (const letter of "abcd") {
  if (letter === "b") continue;
  if (letter === "d") break;
  console.log(letter);   // a, then c
}
```

?> Hvilken sætning stopper et loop helt?
+ `break`
- `continue`
- `stop`
hint: Den ene springer en runde over, den anden afslutter loopet.
why: `break` forlader loopet. `continue` hopper kun til næste runde.
