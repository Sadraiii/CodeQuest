## Fra array til elementer

For at vise en liste laver du et array om til et array af elementer med `map`.

```jsx
export default function App() {
  const fruits = ["apple", "pear", "plum"];
  return (
    <ul>
      {fruits.map((fruit) => <li key={fruit}>{fruit}</li>)}
    </ul>
  );
}
```

Listen har tre punkter. Kommer der et nyt element i dit array, kommer der et nyt punkt på siden.

?> Hvilken array-metode bygger ét element pr. værdi?
- `forEach`
+ `map`
- `find`
- `reduceRight`
hint: Du skal have et nyt array tilbage.
why: `map` returnerer et nyt array med ét resultat pr. værdi, mens `forEach` ikke returnerer noget.

## Keys

Hvert element i en liste skal have en `key`, der er **unik blandt sine søskende** og **bliver ved med at være den samme** for samme post. React bruger den til at matche poster mellem renderinger, så et inputfelt eller anden state bliver ved den rigtige række.

Brug et id fra dine data. Array-indekset er en dårlig key, hvis poster kan tilføjes, fjernes eller skifte rækkefølge, og `Math.random()` giver en ny key hver gang.

```jsx
const tasks = [{ id: 7, title: "Read" }, { id: 9, title: "Code" }];

export default function App() {
  return <ul>{tasks.map((t) => <li key={t.id}>{t.title}</li>)}</ul>;
}
```

?> Hvad er den bedste key til en liste af brugere, der kan sorteres?
- Indekset i arrayet
- `Math.random()`
+ Brugerens id
hint: Din key skal følge brugeren, når rækkefølgen ændres.
why: Et id hører til selve posten, så det er det samme, uanset hvor posten havner.

## Filtrér først

Brug `filter` til at vælge, hvilke poster der skal vises, og derefter `map` til at tegne dem.

```jsx
const tasks = [
  { id: 1, title: "Read", done: true },
  { id: 2, title: "Code", done: false },
];

export default function App() {
  const open = tasks.filter((t) => !t.done);
  return (
    <>
      <p>{open.length} left</p>
      <ul>{open.map((t) => <li key={t.id}>{t.title}</li>)}</ul>
    </>
  );
}
```

Det viser `1 left` og det ene punkt `Code`.

?> Hvad giver `[1, 2, 3, 4].filter((n) => n > 2)`?
+ `[3, 4]`
- `[false, false, true, true]`
- `[1, 2]`
hint: `filter` beholder de værdier, hvor din funktion returnerer true.
why: Kun 3 og 4 er større end 2.
