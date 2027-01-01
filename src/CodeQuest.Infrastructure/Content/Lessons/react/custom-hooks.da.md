## Din egen hook

Når to components skal bruge den samme logik med state, så flyt den til en funktion, hvis navn begynder med `use`. Det er en **custom hook**, og den må kalde andre hooks.

```jsx
import { useState } from "react";

function useCounter(start) {
  const [count, setCount] = useState(start);
  const add = () => setCount((c) => c + 1);
  return [count, add];
}

export default function App() {
  const [likes, like] = useCounter(0);
  return <button onClick={like}>{likes}</button>;
}
```

?> Hvad er et korrekt navn til en hook, der følger vinduets størrelse?
- `windowSize`
- `getWindowSize`
+ `useWindowSize`
- `WindowSize`
hint: Reacts egne hooks har et fælles præfiks.
why: Præfikset `use` fortæller både folk og værktøjer, at funktionen følger reglerne for hooks.

## Fælles logik, adskilt state

En custom hook deler **logik** og ikke data. Hvert kald får sin egen state.

```jsx
const [apples, addApple] = useCounter(0);
const [pears, addPear] = useCounter(0);
```

Kalder du `addApple`, rører det ikke `pears`. Vil du dele den **samme** state, så løft den op, eller brug context.

?> To components kalder `useCounter(0)`. Den ene tæller til 3. Hvad viser den anden?
+ 0
- 3
- En fejl
hint: Hvert kald laver en ny `useState`.
why: State hører til det enkelte kald af din hook og ikke til selve din hook.

## Hooks med effects

Hooks er et godt sted til effects: Din component siger, hvad den vil have, og din hook tager sig af detaljerne og oprydningen.

```jsx
function useDelayed(value) {
  const [shown, setShown] = useState("");
  useEffect(() => {
    const id = setTimeout(() => setShown(value), 300);
    return () => clearTimeout(id);
  }, [value]);
  return shown;
}
```

Kald den med `const query = useDelayed(text);`. Den forsinkede kopi opdateres først, når `text` har været uændret i 300 millisekunder.

?> Hvor må en custom hook kaldes?
- Hvor som helst, også i et loop
+ På øverste niveau i en component eller en anden hook
- Kun i `App`
hint: Samme regler som for `useState`.
why: En custom hook kalder hooks, så den følger reglerne for hooks.
