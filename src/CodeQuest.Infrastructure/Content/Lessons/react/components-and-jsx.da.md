## En component er en funktion

En React-app er bygget af **components**: JavaScript-funktioner, der returnerer det, som skal stå på skærmen. En components navn begynder med stort, og du bruger den som et tag.

```jsx
function Greeting() {
  return <h1>Hello!</h1>;
}

export default function App() {
  return (
    <main>
      <Greeting />
      <Greeting />
    </main>
  );
}
```

Siden viser `Hello!` to gange. Skriv den én gang, og brug den så tit, du vil.

?> Hvorfor hedder det `<Greeting />` og ikke `<greeting />`?
- Tags med små bogstaver er en syntaksfejl
+ React opfatter et tag med småt som et HTML-element og ikke som din component
- Det er kun en stilregel uden virkning
- Små bogstaver er forbeholdt variabler
hint: Tænk over, hvordan React skelner `<div>` fra dine egne tags.
why: Navne med småt opfattes som HTML-tags, mens navne med stort henviser til components.

## Reglerne i JSX

Den HTML-lignende kode hedder **JSX**. Den er strengere end HTML:

- En component returnerer **ét** yderste element. Saml søskende i et forældreelement eller i et fragment `<>...</>`.
- Alle tags lukkes: `<br />`, `<img />`.
- `class` skrives `className`, og `for` skrives `htmlFor`.

```jsx
export default function App() {
  return (
    <>
      <h2 className="title">Menu</h2>
      <br />
    </>
  );
}
```

?> Hvilken return er gyldig JSX?
- `return <h1>A</h1><p>B</p>;`
+ `return <><h1>A</h1><p>B</p></>;`
- `return <img src="a.png">;`
hint: Ét yderste element, og alle tags skal lukkes.
why: Fragmentet giver de to søskende én forælder uden at føje et element til siden.

## JavaScript i tuborgklammer

Tuborgklammer sender dig tilbage til JavaScript. Skriv et vilkårligt **udtryk** i dem: en variabel, et regnestykke, et funktionskald. Attributter kan også få klammer.

```jsx
export default function App() {
  const name = "Ada";
  const level = 2;
  return <p title={name}>{name} is on level {level + 1}</p>;
}
```

Det viser `Ada is on level 3`.

?> Hvad viser `<p>{2 * 5} points</p>`?
+ `10 points`
- `2 * 5 points`
- `{10} points`
hint: Klammerne bliver regnet ud, før noget vises.
why: Udtrykket regnes ud, og værdien sættes ind i teksten.
