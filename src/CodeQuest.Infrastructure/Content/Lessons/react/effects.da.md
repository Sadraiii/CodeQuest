## Ud over React

En rendering bør kun regne ud, hvad der skal vises. En **effect** bruges til at holde noget **uden for** React i trit: en timer, et abonnement, en forbindelse. `useEffect` kører den, efter at React har opdateret siden.

```jsx
import { useEffect, useState } from "react";

export default function App() {
  const [status, setStatus] = useState("Waiting");
  useEffect(() => {
    const id = setTimeout(() => setStatus("Ready"), 100);
    return () => clearTimeout(id);
  }, []);
  return <p>{status}</p>;
}
```

Siden viser først `Waiting` og derefter `Ready`. Kan du regne noget ud under renderingen, eller sker det på grund af et klik, har du ikke brug for en effect.

?> Hvilken opgave passer godt til en effect?
- At lægge to tal sammen og vise summen
- At gemme, når brugeren klikker på Gem
+ At holde en timer kørende, så længe din component er på skærmen
- At bygge en liste ud fra et array, der allerede findes
hint: Noget uden for React, der skal følge din component.
why: Udregninger hører til i renderingen og brugerens handlinger i handlers. En timer er et system udefra.

## Afhængigheder

Det andet argument er en liste over de værdier fra din component, som din effect bruger.

- `[roomId]`: kører efter første rendering og igen, når `roomId` ændres.
- `[]`: kører kun efter første rendering.
- Udeladt: kører efter **hver** rendering.

```jsx
useEffect(() => {
  console.log("Room " + roomId);
}, [roomId]);
```

?> Hvornår kører en effect med `[]` i den færdige app?
+ Én gang, efter at din component er dukket op første gang
- Efter hver rendering
- Før første rendering
hint: En tom liste ændrer sig aldrig.
why: Uden afhængigheder, der kan ændre sig, køres den ikke igen. Under udvikling kører Strict Mode den en ekstra gang for at teste oprydningen.

## Ryd op

Returnér en funktion, der fortryder din effect. React kalder den, **før din effect kører igen**, og når din component fjernes.

```jsx
useEffect(() => {
  console.log("Join " + room);
  return () => console.log("Leave " + room);
}, [room]);
```

Skifter `room` fra `a` til `b`, udskrives `Leave a` og derefter `Join b`. Oprydningen ser stadig den gamle værdi.

?> Sæt effekten i rækkefølge: gå ind i rummet, og forlad det, når rummet skifter.
```order
useEffect(() => {
  console.log("Join " + room);
  return () => console.log("Leave " + room);
}, [room]);
```
hint: Oprydningen er det, effekten giver tilbage, efter at den har gjort sit arbejde.
why: Effekten går ind, returnerer funktionen, der forlader, og `[room]` får React til at køre begge igen, når rummet skifter.
