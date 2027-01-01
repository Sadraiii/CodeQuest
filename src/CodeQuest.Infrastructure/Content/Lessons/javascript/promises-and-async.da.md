## Senere

Noget tager tid: en timer, en download. JavaScript står ikke stille. Det kører resten af din kode først og vender så tilbage:

```js
console.log("A");
setTimeout(() => console.log("B"), 0);
console.log("C");
```

Det udskriver `A`, `C`, `B`. Selv med 0 millisekunder venter timeren, til den kørende kode er færdig.

?> Hvad udskriver dette først?
```js
setTimeout(() => console.log("slow"), 100);
console.log("fast");
```
+ `fast`
- `slow`
- Ingenting, før der er gået 100 ms
- Begge på samme tid
hint: `setTimeout` planlægger kun funktionen.
why: Timeren planlægges, og programmet går direkte videre til næste linje.

## Promises, async og await

Et **promise** er en værdi, der kommer senere. Det ender enten som **fulfilled** med et resultat eller **rejected** med en fejl. Inde i en `async`-funktion sætter `await` den funktion på pause, indtil promiset er færdigt:

```js
const wait = (ms, value) => new Promise((resolve) => setTimeout(() => resolve(value), ms));

async function main() {
  console.log("Loading");           // Loading
  const hero = await wait(20, "Ada");
  console.log("Got", hero);         // Got Ada
}
main();
```

Et afvist promise får `await` til at kaste en fejl, så du kan bruge `try` og `catch`.

?> Sæt `main` i rækkefølge, så den siger, at den indlæser, venter på helten og derefter hilser.
```order
async function main() {
  console.log("Loading");
  const hero = await wait(20, "Ada");
  console.log("Got", hero);
}
main();
```
hint: Beskeden skal komme før ventetiden, og helten kan først bruges bagefter.
why: `await` sætter `main` på pause, indtil promiset har sin værdi, så linjen efter kan bruge `hero`.

## Vent på flere

`Promise.all` venter på flere promises på én gang og giver deres resultater i den rækkefølge, du skrev dem, ikke den rækkefølge, de blev færdige i:

```js
const wait = (ms, value) => new Promise((resolve) => setTimeout(() => resolve(value), ms));

async function main() {
  const results = await Promise.all([wait(30, "slow"), wait(10, "quick")]);
  console.log(results);   // [ 'slow', 'quick' ]
}
main();
```

De to ventetider overlapper, så det tager omkring 30 ms, ikke 40. Bliver ét promise afvist, bliver `Promise.all` også afvist.

?> To ventetider på 1 sekund gives til `Promise.all`. Hvor længe tager det cirka?
+ 1 sekund
- 2 sekunder
- Ingen tid
hint: Begge timere startes, før nogen venter.
why: Timerne kører samtidig, så de er færdige efter cirka et sekund.
