## To slags lister

`<ul>` er en **usorteret** liste, der vises med punkter. `<ol>` er en **sorteret** liste, der vises med tal. I begge er hvert punkt en `<li>`.

```html
<ol>
  <li>Boil water</li>
  <li>Add tea</li>
</ol>
```

Brug `<ol>`, når rækkefølgen betyder noget, som i en opskrift.

?> Du skriver trinene til at installere et program. Hvilket element passer bedst?
+ `<ol>`
- `<ul>`
- `<li>` for sig selv
- `<table>`
hint: Ville det gøre noget, hvis trinene blev blandet?
why: Rækkefølgen betyder noget, så det er en sorteret liste. `<li>` hører til inde i en liste.

## Tabeller

En tabel er til data med rækker **og** kolonner. `<tr>` er en række, `<th>` en overskriftscelle og `<td>` en datacelle.

```html
<table>
  <tr><th>Fruit</th><th>Price</th></tr>
  <tr><td>Apple</td><td>3</td></tr>
  <tr><td>Pear</td><td>4</td></tr>
</table>
```

Denne tabel har tre rækker og to kolonner. Brug ikke tabeller til at placere ting på en side; det klarer CSS.

?> Hvilket element er en enkelt række?
+ `<tr>`
- `<td>`
- `<th>`
hint: Navnet står for "table row".
why: `<tr>` er en række. `<th>` og `<td>` er cellerne i den.

## Overskrifter og tabeltitel

`<caption>` giver tabellen et navn. `scope` på en overskriftscelle siger, om den er overskrift for en kolonne eller en række, og det hjælper skærmlæsere. `<thead>` og `<tbody>` grupperer rækkerne.

```html
<table>
  <caption>Fruit prices</caption>
  <thead>
    <tr><th scope="col">Fruit</th><th scope="col">Price</th></tr>
  </thead>
  <tbody>
    <tr><th scope="row">Apple</th><td>3</td></tr>
  </tbody>
</table>
```

Udelader du `<tbody>`, tilføjer browseren selv en omkring dine rækker.

?> Hvad siger `scope="col"` om en `<th>`?
+ Den er overskrift for sin kolonne
- Den fylder to kolonner
- Den er skjult
hint: `col` er en forkortelse af et ord, du kender.
why: `scope` siger, hvilke celler overskriften beskriver.
