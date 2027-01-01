## Problemet: props gennem mange lag

Nogle gange skal data rejse gennem mange components, der ikke selv bruger dem, bare for at nå en langt nede. Med **context** kan en forælder tilbyde en værdi til hele sit undertræ.

Opret den én gang uden for alle components:

```jsx
import { createContext } from "react";

const ThemeContext = createContext("light");
```

`"light"` er standardværdien, som kun bruges, når der ikke er nogen provider over din component.

?> Hvornår bruges den værdi, du giver til `createContext`?
- Altid, før providerens værdi
+ Når der ikke er en provider til den context over din component
- Aldrig
- Kun ved den første rendering
hint: Det er en reserve.
why: Standardværdien gælder kun, når der ikke findes en passende provider højere oppe.

## Tilbyd og læs

Render din context med en prop ved navn `value` for at tilbyde den, og læs den med `useContext`.

```jsx
import { createContext, useContext } from "react";

const ThemeContext = createContext("light");

function Label() {
  const theme = useContext(ThemeContext);
  return <p>{theme}</p>;
}

export default function App() {
  return (
    <ThemeContext value="dark">
      <Label />
    </ThemeContext>
  );
}
```

Det viser `dark`. Skrivemåden `<ThemeContext value>` kræver React 19. Ældre kode skriver `<ThemeContext.Provider value>`.

?> Der er en provider med `"a"` yderst og en med `"b"` inderst. Hvad læser en component inde i begge?
- `"a"`
- Begge
+ `"b"`
hint: Det er den nærmeste, der tæller.
why: `useContext` læser værdien fra den nærmeste provider ovenover.

## Context med state

Skal værdien kunne ændre sig, så gem den i state i den component, der har din provider. Alle components, der læser din context, renderes igen med den nye værdi.

```jsx
const [theme, setTheme] = useState("light");

<ThemeContext value={theme}>
  <Toolbar />
  <button onClick={() => setTheme("dark")}>Dark</button>
</ThemeContext>
```

Prøv først med props eller `children`: Context er til data, som mange fjerne components har brug for, fx temaet eller den bruger, der er logget ind.

?> Hvordan ændrer du en context-værdi undervejs?
+ Gemmer den i state og sender din state som `value`
- Tildeler en værdi til context-objectet
- Kalder `useContext` med en ny værdi
hint: Ændringer i React kommer fra state.
why: Når din state ændres, sender din provider den nye værdi videre, og læserne renderes igen.
