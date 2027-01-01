## Send data ned

Med **props** giver en forælder en component dens data. Du skriver dem som attributter, og din component modtager dem som ét object.

```jsx
function Player(props) {
  return <p>{props.name}: {props.xp} XP</p>;
}

export default function App() {
  return <Player name="Ada" xp={120} />;
}
```

Det viser `Ada: 120 XP`. Tekst kan skrives i anførselstegn, alt andet skrives i tuborgklammer.

?> Hvordan sender du **tallet** 5 som en prop ved navn `count`?
- `count="5"`
+ `count={5}`
- `count=5`
- `count='number 5'`
hint: Anførselstegn giver altid en streng.
why: Klammerne indeholder en JavaScript-værdi, så `{5}` er et tal, mens `"5"` er en streng.

## Destructuring og standardværdier

De fleste components pakker deres props ud direkte i parameterlisten. En standardværdi bruges, når en prop udelades.

```jsx
function Player({ name, xp = 0 }) {
  return <p>{name}: {xp} XP</p>;
}

export default function App() {
  return <Player name="Bo" />;
}
```

Det viser `Bo: 0 XP`.

Props kan **kun læses**. En component ændrer aldrig sine egne props. Forælderen sender i stedet nye.

?> Hvad må en component gøre med sine props?
+ Læse dem, men aldrig ændre dem
- Opdatere dem, når brugeren klikker
- Kopiere dem til globale variabler
hint: Det er forælderen, der ejer dataene.
why: En component må ikke ændre sine props. Data, der ændrer sig, hører til i state.

## children

Det, du skriver **mellem** tags, kommer ind som den prop, der hedder `children`. Det gør det nemt at lave indpakninger som kort og paneler.

```jsx
function Card({ title, children }) {
  return (
    <section>
      <h2>{title}</h2>
      {children}
    </section>
  );
}

export default function App() {
  return (
    <Card title="News">
      <p>Level up!</p>
    </Card>
  );
}
```

?> Hvordan får `Box` fat i `<em>` i `<Box><em>hi</em></Box>`?
- Som en prop ved navn `content`
- Den kan ikke få fat i den
+ Som den prop, der hedder `children`
hint: Navnet siger, at det er det, der står indeni.
why: Indlejret JSX sendes som `children`, og din component bestemmer, hvor det skal stå.
