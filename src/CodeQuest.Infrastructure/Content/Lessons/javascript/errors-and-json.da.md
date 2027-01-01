## try og catch

Når noget går galt, **kaster** JavaScript en fejl. Fanger du den ikke, stopper programmet:

```js
try {
  const hero = null;
  console.log(hero.name);
} catch (error) {
  console.log(error.name);   // TypeError
}
console.log("Still running");   // Still running
```

Resten af `try`-blokken springes over, og `catch` kører i stedet. En `finally`-blok kører i begge tilfælde.

?> Hvad udskriver dette?
```js
try {
  console.log("A");
  null.x;
  console.log("B");
} catch {
  console.log("C");
}
```
+ `A` og derefter `C`
- `A`, `B` og derefter `C`
- Kun `C`
- Ingenting
look: 3
hint: Fejlen sker mellem `A` og `B`.
why: `A` udskrives, den næste linje kaster en fejl, så `B` springes over, og `catch` udskriver `C`.

## Kast dine egne

Brug `throw` med en `Error`, når din kode ikke kan fortsætte:

```js
function withdraw(gold, amount) {
  if (amount > gold) {
    throw new Error("Not enough gold");
  }
  return gold - amount;
}
try {
  withdraw(5, 10);
} catch (error) {
  console.log(error.message);   // Not enough gold
}
```

?> Hvilken property indeholder den tekst, du gav `new Error("Oops")`?
+ `message`
- `text`
- `value`
hint: Det er fejlens besked.
why: `error.message` er `"Oops"`, og `error.name` er `"Error"`.

## JSON

**JSON** er et tekstformat til data. `JSON.stringify` laver en værdi om til tekst, og `JSON.parse` laver tekst om til en værdi igen:

```js
const text = JSON.stringify({ name: "Ada", hp: 90 });
console.log(text);                    // {"name":"Ada","hp":90}
console.log(JSON.parse(text).hp + 1); // 91
try {
  JSON.parse("{name: 'Ada'}");
} catch (error) {
  console.log(error.name);            // SyntaxError
}
```

JSON kræver dobbelte anførselstegn om navne og strenge.

?> Hvad er gyldig JSON?
+ `{"a": 1}`
- `{a: 1}`
- `{'a': 1}`
hint: Navne kræver en bestemt slags anførselstegn.
why: I JSON skal navnene på properties være strenge i dobbelte anførselstegn.
