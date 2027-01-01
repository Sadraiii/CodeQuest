## Et styret inputfelt

Et inputfelt er **styret** (controlled), når React-state bestemmer dets værdi. Giv det `value`, og opdatér din state i `onChange`.

```jsx
import { useState } from "react";

export default function App() {
  const [name, setName] = useState("");
  return (
    <>
      <input value={name} onChange={(e) => setName(e.target.value)} />
      <p>Hello, {name}</p>
    </>
  );
}
```

Hvert tastetryk opdaterer din state, så hilsenen følger med. Med `value`, men uden `onChange`, kan der ikke skrives i feltet.

?> Hvor kommer teksten i et styret inputfelt fra?
+ Fra React-state
- Fra HTML-filen
- Fra en global variabel, browseren holder
- Fra attributten `name`
hint: Se på din prop `value`.
why: Feltet viser altid den `value`, det får, og den kommer fra state.

## Andre felter

En checkbox bruger `checked` og `e.target.checked`. En `select` får `value` på selve `select`-tagget. En `textarea` bruger `value` ligesom et inputfelt.

```jsx
const [agree, setAgree] = useState(false);
const [size, setSize] = useState("m");

<input type="checkbox" checked={agree} onChange={(e) => setAgree(e.target.checked)} />
<select value={size} onChange={(e) => setSize(e.target.value)}>
  <option value="s">Small</option>
  <option value="m">Medium</option>
</select>
```

`e.target.value` er altid en **streng**, også ved `type="number"`. Lav den om med `Number(...)`, når du skal regne.

?> Hvad er `e.target.value` i et talfelt, der viser 42?
- Tallet `42`
+ Strengen `"42"`
- `true`
hint: Værdier i formularer læses som tekst.
why: DOM'en giver værdien som en streng, så lav den om, før du regner.

## Indsend og udled

Saml felterne i en `form`, og håndtér `onSubmit`, så Enter også virker. Kald `e.preventDefault()`, så siden ikke genindlæses. Det, du kan **regne ud** fra din state, fx om knappen er deaktiveret, skal ikke have sin egen state.

```jsx
const [name, setName] = useState("");
const empty = name.trim() === "";

function handleSubmit(e) {
  e.preventDefault();
  console.log("Saved " + name.trim());
  setName("");
}

<form onSubmit={handleSubmit}>
  <input value={name} onChange={(e) => setName(e.target.value)} />
  <button disabled={empty}>Save</button>
</form>
```

?> Hvordan bør du gemme, om feltet er tomt?
- I en ekstra state-variabel, du holder ajour
- I feltets `title`
+ Ingen steder: Regn det ud fra `name` under renderingen
hint: Kun én kilde til sandheden.
why: En værdi, der følger af din state, regnes ud under renderingen, så den aldrig kan komme ud af trit.
