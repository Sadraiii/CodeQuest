## Hukommelse til en component

En almindelig variabel bliver glemt ved næste rendering, og at ændre den tegner ikke noget på ny. **State** bliver husket mellem renderinger, og når den ændres, renderer React igen.

```jsx
import { useState } from "react";

export default function App() {
  const [count, setCount] = useState(0);
  return <button onClick={() => setCount(count + 1)}>{count}</button>;
}
```

`useState(0)` returnerer den aktuelle værdi og en funktion, der sætter den. `0` bruges kun første gang.

?> Gør tælleren færdig, så hvert klik lægger én til.
```fill
const [count, «setCount»] = «useState»(0);
return <button «onClick»={() => setCount(count + 1)}>{count}</button>;
```
decoy: useRef
decoy: onChange
decoy: count++
hint: State er en værdi og den funktion, der ændrer den.
why: `useState` giver værdien og dens setter, og `onClick` kalder setteren, så React tegner knappen igen.

## State er et øjebliksbillede

Inden for én rendering ændrer state-variablen sig aldrig. Når du sætter den, virker det i den **næste** rendering. Afhænger den nye værdi af den gamle, så send en **updater-funktion**.

```jsx
import { useState } from "react";

export default function App() {
  const [count, setCount] = useState(0);
  function addThree() {
    setCount((c) => c + 1);
    setCount((c) => c + 1);
    setCount((c) => c + 1);
  }
  return <button onClick={addThree}>{count}</button>;
}
```

Ét klik viser `3`. Med `setCount(count + 1)` tre gange ville der stå `1`.

?> `n` er 5. Hvad er den efter `setN(n + 1); setN(n + 1);`?
+ 6
- 7
- 5
hint: Begge linjer ser den samme `n`.
why: Hvert kald sætter 5 + 1, fordi `n` stadig er 5 i denne rendering.

## Regler for hooks

`useState` er en **hook**. Kald hooks øverst i din component og aldrig inde i en betingelse, et loop eller en handler: React skelner dem fra hinanden på den rækkefølge, de kaldes i.

Hver forekomst af en component har sin **egen** state. To tællere på siden tæller hver for sig.

?> Hvor må du kalde `useState`?
- Inde i en `if`
- Inde i en klik-handler
+ På øverste niveau i en component
hint: Rækkefølgen af kaldene skal være den samme ved hver rendering.
why: Hooks matches på kaldenes rækkefølge, så de skal altid køre på øverste niveau.
