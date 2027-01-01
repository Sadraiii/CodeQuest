## Løft den op

To søskende-components kan ikke se hinandens state. Når begge skal bruge de samme data, så **flyt din state op til deres nærmeste fælles forælder**, og send den ned som props. Det hedder at løfte state op.

```jsx
import { useState } from "react";

function Display({ value }) {
  return <p>Value: {value}</p>;
}

export default function App() {
  const [value, setValue] = useState(0);
  return (
    <>
      <button onClick={() => setValue(value + 1)}>Add</button>
      <Display value={value} />
    </>
  );
}
```

?> To components skal vise det samme tal. Hvor skal din state ligge?
- I dem begge
+ I deres nærmeste fælles forælder
- I en global variabel
- I en fil for sig
hint: Data løber nedad.
why: Forælderen har ét eksemplar og giver det til begge, så de ikke kan blive uenige.

## Callbacks sendes ned

Et barn kan ikke ændre sine props, så forælderen sender også en **funktion**, som barnet kalder.

```jsx
import { useState } from "react";

function Choice({ label, selected, onSelect }) {
  return <button aria-pressed={selected} onClick={onSelect}>{label}</button>;
}

export default function App() {
  const [pick, setPick] = useState("tea");
  return ["tea", "coffee"].map((d) => (
    <Choice key={d} label={d} selected={pick === d} onSelect={() => setPick(d)} />
  ));
}
```

Kun én knap er trykket ind ad gangen, fordi der kun er én `pick`.

?> Hvordan fortæller et barn sin forælder, at der blev klikket på det?
+ Ved at kalde en funktion, det har fået som prop
- Ved at tildele en værdi til sine props
- Ved at returnere en værdi fra sin component
hint: Forælderen giver barnet noget, det kan kalde.
why: Forælderen sender en callback, og når den kaldes, kan forælderen opdatere sin state.

## Én kilde til sandheden

Hver oplysning **ejes** af én component. Kopiér ikke en prop over i state, og gem ikke det, du kan regne ud.

```jsx
function Total({ prices }) {
  const total = prices.reduce((sum, p) => sum + p, 0);
  return <p>Total: {total}</p>;
}

export default function App() {
  return <Total prices={[5, 10]} />;
}
```

Det viser `Total: 15`, og det passer stadig, når `prices` ændres.

?> Du har en liste i state og vil vise dens længde. Hvad gør du?
- Tilføjer en state ved navn `length` og opdaterer den også
- Kopierer listen over i en ekstra state
+ Læser `list.length` under renderingen
hint: Kan det regnes ud fra det, du allerede har?
why: Udledte værdier regnes ud ved hver rendering og bliver aldrig forældede.
