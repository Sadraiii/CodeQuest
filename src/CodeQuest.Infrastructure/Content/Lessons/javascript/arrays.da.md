## En liste af værdier

Et **array** holder værdier i rækkefølge. Positionerne starter ved 0:

```js
const loot = ["potion", "sword", "gem"];
console.log(loot[0]);       // potion
console.log(loot.length);   // 3
console.log(loot.at(-1));   // gem
console.log(loot[10]);      // undefined
```

`at(-1)` tæller bagfra.

?> Hvad er `["a", "b", "c"][1]`?
+ `"b"`
- `"a"`
- `"c"`
- `1`
hint: Den første position er 0.
why: Position 1 er det andet element.

## Tilføj og fjern

`push` tilføjer til sidst, og `pop` fjerner og returnerer det sidste element. Et `const`-array kan godt få ændret sit indhold:

```js
const bag = ["rope"];
bag.push("torch", "map");
const last = bag.pop();
console.log(bag);    // [ 'rope', 'torch' ]
console.log(last);   // map
```

?> Hvad er `a.length` efter `const a = [1, 2]; a.push(3);`?
+ 3
- 2
- Det er en fejl, fordi `a` er en `const`
hint: `const` forhindrer, at navnet får en ny værdi. Det fryser ikke arrayet.
why: `push` ændrer selve arrayet, og det tillader `const`.

## Gå et array igennem

Brug `for...of` til at besøge hvert element. `join` laver én streng, og `includes` søger:

```js
const party = ["Ada", "Linus"];
for (const member of party) {
  console.log("Ready:", member);   // Ready: Ada, then Ready: Linus
}
console.log(party.join(" + "));      // Ada + Linus
console.log(party.includes("Ada"));  // true
console.log(party.indexOf("Linus")); // 1
```

?> Hvad giver `["x", "y"].join("-")`?
+ `"x-y"`
- `"xy-"`
- `["x", "-", "y"]`
hint: Skilletegnet står mellem elementerne.
why: `join` returnerer en streng med skilletegnet mellem hvert par af elementer.
