## Værdier med navne

Et **object** gemmer værdier under navne, som kaldes **properties**:

```js
const hero = { name: "Ada", hp: 80 };
hero.hp += 10;
hero.title = "Knight";
console.log(hero.name, hero["hp"]);   // Ada 90
console.log(hero);                    // { name: 'Ada', hp: 90, title: 'Knight' }
console.log(hero.mana);               // undefined
```

Brug punktum, når du kender navnet, og kantede parenteser, når navnet ligger i en variabel.

?> Hvad læser propertyen `hp` på `hero`, når `const key = "hp";`?
+ `hero[key]`
- `hero.key`
- `hero["key"]`
- `hero(key)`
hint: En af dem leder efter en property, der bogstaveligt hedder `key`.
why: Kantede parenteser bruger variablens værdi, så `hero[key]` betyder `hero["hp"]`.

## Destructuring og spread

**Destructuring** trækker properties ud i variabler. **Spread** (`...`) kopierer properties ind i et nyt object:

```js
const hero = { name: "Ada", hp: 80 };
const { name, hp } = hero;
console.log(name, hp);          // Ada 80
const healed = { ...hero, hp: 100 };
console.log(healed.hp, hero.hp);   // 100 80
```

Kopien er **overfladisk** (shallow): objects indeni deles stadig.

?> Hvad er `b.x` og `a.x` efter `const a = { x: 1 }; const b = a; b.x = 2;`?
+ Begge er 2
- `b.x` er 2, og `a.x` er 1
- Begge er 1
hint: Laver `const b = a` en kopi?
why: Begge navne peger på det samme object, så en ændring gennem det ene ses gennem det andet.

## Gå et object igennem

`Object.keys`, `Object.values` og `Object.entries` giver arrays, du kan loope over:

```js
const stock = { potion: 2, gem: 5 };
for (const [item, count] of Object.entries(stock)) {
  console.log(`${item}: ${count}`);   // potion: 2, then gem: 5
}
console.log("gem" in stock);          // true
console.log(stock.map?.name);         // undefined
```

`?.` (**optional chaining**) giver `undefined` i stedet for en fejl, når det foran er `null` eller `undefined`.

?> Hvad giver `Object.keys({ a: 1, b: 2 })`?
+ `["a", "b"]`
- `[1, 2]`
- `2`
hint: Nøglerne er navnene, værdierne er det, de indeholder.
why: `Object.keys` returnerer et array med navnene på properties.
