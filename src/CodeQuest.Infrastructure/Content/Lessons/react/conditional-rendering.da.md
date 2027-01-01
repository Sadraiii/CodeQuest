## if og den betingede operator

En component er en funktion, så en almindelig `if` kan vælge, hvad der returneres. Inde i JSX bruger du den betingede operator `betingelse ? a : b`.

```jsx
function Status({ online }) {
  return <p>{online ? "Online" : "Away"}</p>;
}

export default function App() {
  return <Status online={false} />;
}
```

Det viser `Away`.

?> Hvorfor bruge `? :` i stedet for `if` inde i klammerne?
- `if` er langsommere
+ Klammerne tager et udtryk, og `if` er en sætning
- `if` kan ikke sammenligne strenge
- `if` virker kun i klassekomponenter
hint: Tænk på, hvad der må stå inde i `{}`.
why: Kun udtryk, som giver en værdi, kan stå i klammerne.

## && og nulfælden

`betingelse && <p/>` viser elementet, når betingelsen er sand, og ingenting, når den er `false`. Men `0 && ...` giver `0`, og React **viser** nuller.

```jsx
export default function App() {
  const count = 0;
  return (
    <>
      <div id="a">{count && <b>new</b>}</div>
      <div id="b">{count > 0 && <b>new</b>}</div>
    </>
  );
}
```

Den første `div` viser `0`, den anden er tom. Sæt en rigtig sammenligning på venstre side.

?> Hvad viser `<p>{n && "items"}</p>`, når `const n = 0;`?
+ `0`
- `items`
- Ingenting
hint: `&&` returnerer sin venstre side, når den er falsy.
why: Udtrykket er `0`, og tal bliver vist.

## Vis ingenting

`null`, `undefined`, `true` og `false` viser ingenting. En component kan returnere `null` for at være usynlig. Du kan også gemme JSX i en variabel.

```jsx
function Warning({ show }) {
  if (!show) return null;
  return <p>Careful!</p>;
}

export default function App() {
  let message = <p>Empty</p>;
  const items = ["a"];
  if (items.length > 0) {
    message = <p>{items.length} item</p>;
  }
  return <>{message}<Warning show={false} /></>;
}
```

Siden viser kun `1 item`.

?> Hvad viser en component, der returnerer `null`?
- Teksten `null`
- En tom `div`
+ Slet ingenting
hint: `null` betyder, at der ikke er noget.
why: React viser ingenting for `null`.
