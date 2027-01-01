## Én funktion til alle opdateringer

Når mange handlers ændrer den samme state, så flyt logikken til en **reducer**: en funktion, der får den nuværende state og en **action** og returnerer den næste state.

```javascript
function reducer(count, action) {
  switch (action.type) {
    case "add": return count + action.amount;
    case "reset": return 0;
    default: throw new Error("Unknown action: " + action.type);
  }
}

console.log(reducer(5, { type: "add", amount: 2 }));  // 7
console.log(reducer(5, { type: "reset" }));           // 0
```

?> Hvad returnerer en reducer?
- Ingenting, for den ændrer state direkte
+ Den næste state
- Actionen
- En funktion, der renderer komponenten
hint: Resultatet er det, du ser næste gang.
why: En reducer får state og action og returnerer den nye state.

## useReducer

`useReducer(reducer, initialState)` giver dig din state og en funktion, der hedder `dispatch`. Dine handlers siger bare, **hvad der skete**.

```jsx
import { useReducer } from "react";

function reducer(count, action) {
  if (action.type === "add") return count + 1;
  return count;
}

export default function App() {
  const [count, dispatch] = useReducer(reducer, 0);
  return <button onClick={() => dispatch({ type: "add" })}>{count}</button>;
}
```

?> Hvad får `dispatch` med?
+ En action, der beskriver, hvad der skete
- Den nye state
- Reducer-funktionen
hint: Det er din reducer, der bestemmer, hvad den nye state er.
why: Du sender en action af sted, og React giver den til din reducer sammen med den nuværende state.

## Hold den ren

En reducer skal være **ren**: samme input, samme output, ingen requests, ingen timere og ingen ændringer af det, den får ind. Returnér nye objects og arrays.

```javascript
function reducer(todos, action) {
  switch (action.type) {
    case "added": return [...todos, action.text];
    case "removed": return todos.filter((t) => t !== action.text);
    default: return todos;
  }
}

const before = ["a"];
const after = reducer(before, { type: "added", text: "b" });
console.log(before, after);  // [ 'a' ] [ 'a', 'b' ]
```

?> Hvad må du **ikke** gøre inde i en reducer?
- Bruge `map` til at bygge et nyt array
- Bruge en `switch`
+ Kalde `todos.push(item)` på den nuværende state
hint: Den gamle state skal forblive, som den var.
why: `push` ændrer state, og så opdager React måske ikke ændringen.
