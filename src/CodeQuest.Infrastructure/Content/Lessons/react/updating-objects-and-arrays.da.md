## Erstat i stedet for at ændre

React sammenligner den nye state med den gamle med `Object.is`. Ændrer du et object direkte, er det stadig **det samme object**, så React ser ingen ændring. Lav i stedet et nyt, og kopiér med spread `...`.

```jsx
const [user, setUser] = useState({ name: "Ada", xp: 10 });

// Wrong: user.xp += 5; setUser(user);
setUser({ ...user, xp: user.xp + 5 });
```

Spread kopierer alle egenskaber, og dem, der skrives efter, vinder.

?> Hvorfor tegner `user.xp = 20; setUser(user);` ikke noget på ny?
- Tal kan ikke ændres
+ Det er det samme object som før, så React ser ingen ændring
- `setUser` virker kun med strenge
- `user` er erklæret med `const`
hint: React sammenligner den gamle og den nye værdi på identitet.
why: Referencen er uændret, så React springer renderingen over.

## Arrays

Vælg metoder, der **returnerer et nyt array**.

| Opgave | Brug | Undgå |
| --- | --- | --- |
| Tilføj | `[...items, x]` | `push` |
| Fjern | `filter` | `splice` |
| Ret én | `map` | `items[i] = x` |
| Sortér | `toSorted` | `sort` |

```javascript
const items = [1, 2, 3];
console.log([...items, 4]);                       // [ 1, 2, 3, 4 ]
console.log(items.filter((n) => n !== 2));        // [ 1, 3 ]
console.log(items.map((n) => n === 2 ? 20 : n));  // [ 1, 20, 3 ]
console.log(items);                               // [ 1, 2, 3 ]
```

?> Hvad fjerner posten med id 3 uden at ændre det gamle array?
+ `setItems(items.filter((i) => i.id !== 3))`
- `items.splice(2, 1); setItems(items)`
- `setItems(items.pop())`
hint: Du vil have et nyt array med alt andet end den ene.
why: `filter` returnerer et nyt array og lader det gamle være.

## Indlejrede data

Spread kopierer kun **ét niveau**. Vil du ændre noget indlejret, skal du kopiere hvert niveau på vejen ned.

```javascript
const player = { name: "Ada", home: { city: "Aarhus", zip: 8000 } };
const moved = { ...player, home: { ...player.home, city: "Odense" } };
console.log(moved.home.city, player.home.city);  // Odense Aarhus
```

Det samme gælder et object i et array: Brug `map`, og kopiér det, du ændrer, med spread.

?> Hvad er `b.home` efter `const b = { ...a };`?
- En dyb kopi af `a.home`
+ Præcis det samme object som `a.home`
- `undefined`
hint: Kun det yderste object er nyt.
why: Spread er overfladisk: Indlejrede objects deles, indtil du også kopierer dem.
