## Håndtér et klik

Giv et element en prop til en event handler, fx `onClick`. Du sender **selve funktionen**, og React kalder den, når hændelsen sker.

```jsx
export default function App() {
  function handleClick() {
    console.log("Clicked");
  }
  return <button onClick={handleClick}>Go</button>;
}
```

Skriver du `onClick={handleClick()}`, bliver funktionen kaldt under renderingen og ikke ved klik.

?> Hvilken linje kører `save`, når der klikkes på knappen?
+ `<button onClick={save}>`
- `<button onClick={save()}>`
- `<button onclick="save">`
- `<button click={save}>`
hint: Aflevér funktionen uden at kalde den.
why: `onClick={save}` sender funktionen. Med `()` kører den under renderingen.

## Send argumenter med

Vil du sende en værdi med, pakker du kaldet ind i en arrow-funktion.

```jsx
export default function App() {
  const order = (drink) => console.log("One " + drink);
  return <button onClick={() => order("tea")}>Tea</button>;
}
```

Et klik udskriver `One tea`. Handlers kan også sendes som props, så et barn kan melde tilbage til sin forælder. Efter fast skik begynder den slags props med `on`.

?> Hvad gør `onClick={() => add(2)}`?
- Kalder `add(2)` med det samme
+ Kalder `add(2)`, hver gang der klikkes på knappen
- Kalder `add` med event-objectet
hint: Det er arrow-funktionen, React gemmer.
why: React gemmer arrow-funktionen og kører den ved klik, og så kaldes `add(2)`.

## Event-objectet og bobling

Din handler modtager et **event-object**. Hændelser bobler opad: Efter knappens handler kører forælderens `onClick` også. `e.stopPropagation()` stopper det, og `e.preventDefault()` stopper browserens standardhandling, fx at en formular genindlæser siden.

```jsx
export default function App() {
  return (
    <div onClick={() => console.log("box")}>
      <button onClick={() => console.log("button")}>A</button>
      <button onClick={(e) => { e.stopPropagation(); console.log("only me"); }}>B</button>
    </div>
  );
}
```

Et klik på A udskriver `button` og derefter `box`. Et klik på B udskriver kun `only me`.

?> Hvad gør `e.preventDefault()`?
- Forhindrer hændelsen i at nå forældrene
- Fjerner din handler
+ Stopper browserens indbyggede handling for hændelsen
hint: "Default" er det, browseren ville gøre af sig selv.
why: Den annullerer standardhandlingen. Det er `stopPropagation()`, der stopper boblingen.
