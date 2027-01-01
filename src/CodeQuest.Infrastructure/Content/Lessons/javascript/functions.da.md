## Skriv en funktion

En funktion er et stykke kode med et navn. **Parametre** modtager værdierne, og `return` sender et resultat tilbage:

```js
function double(n) {
  return n * 2;
}
console.log(double(21));   // 42
```

Uden `return` giver en funktion `undefined`.

?> Hvad udskriver dette?
```js
function add(a, b) {
  a + b;
}
console.log(add(2, 3));
```
+ `undefined`
- `5`
- `a + b`
- `23`
look: 2
hint: Sender funktionen noget tilbage?
why: Summen regnes ud, men returneres aldrig, så kaldet giver `undefined`.

## Standardværdier

En parameter kan have en standardværdi, som bruges, når der ikke gives en værdi (eller `undefined`):

```js
function greet(name, word = "Hello") {
  return `${word}, ${name}!`;
}
console.log(greet("Ada"));          // Hello, Ada!
console.log(greet("Ada", "Hi"));    // Hi, Ada!
```

?> Hvad er `f(0)` med `function f(x = 10) { return x; }`?
+ `0`
- `10`
- `undefined`
hint: Standardværdien bruges kun, når der ikke gives noget, eller når der gives `undefined`.
why: 0 er en rigtig værdi, så standardværdien bruges ikke.

## Arrow functions

En **arrow function** er en kortere måde at skrive en funktion på. Med et enkelt udtryk uden klammer returneres værdien automatisk:

```js
const square = (n) => n * n;
const area = (w, h) => {
  const result = w * h;
  return result;
};
console.log(square(5), area(3, 4));   // 25 12
```

Funktioner er værdier: du kan gemme dem i variabler og give dem videre til andre funktioner.

?> Hvilken arrow function returnerer sit tal plus en?
+ `(n) => n + 1`
- `(n) => { n + 1 }`
- `n + 1 => (n)`
hint: Med klammer skal du bruge ordet `return`.
why: Uden klammer returneres udtrykket. Med klammer og uden `return` får du `undefined`.
