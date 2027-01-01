## Elementer, der siger, hvad de er

En `<div>` er en kasse uden betydning. **Semantiske** elementer siger, hvad deres indhold er. Skærmlæsere kan hoppe mellem dem, og koden er lettere at læse.

```html
<header>Site name and logo</header>
<nav>Links to other pages</nav>
<main>The content of this page</main>
<footer>Contact and copyright</footer>
```

De ligner en `<div>`, indtil du giver dem en stil. Forskellen ligger i betydningen.

?> Hvilket element rummer sidens hovedindhold?
+ `<main>`
- `<div>`
- `<header>`
- `<footer>`
hint: Navnet siger det.
why: `<main>` er det indhold, der er særligt for denne side. Brug én synlig `<main>` pr. side.

## Artikler og sektioner

`<article>` er et stykke, der giver mening for sig selv, f.eks. et blogindlæg eller et produktkort. `<section>` er en del af siden om ét emne, som regel med en overskrift. `<aside>` er til sidebemærkninger.

```html
<main>
  <article>
    <h2>Autumn walk</h2>
    <p>The leaves have turned.</p>
  </article>
  <aside>
    <p>More walks soon.</p>
  </aside>
</main>
```

?> En side viser ti forumindlæg, der hver er komplette i sig selv. Hvilket element passer til hvert indlæg?
+ `<article>`
- `<nav>`
- `<footer>`
hint: Kunne du læse ét indlæg alene et andet sted?
why: Indhold, der kan stå alene, er en `<article>`.

## Navigation og knapper

Læg de vigtigste grupper af links i `<nav>`, som regel som en liste. Brug `<a>` til at **gå** et sted hen og `<button>` til at **gøre** noget. En `<div>`, man kan klikke på, kan ikke nås med tastaturet uden ekstra arbejde.

```html
<nav>
  <ul>
    <li><a href="index.html">Home</a></li>
    <li><a href="shop.html">Shop</a></li>
  </ul>
</nav>
<button type="button">Add to basket</button>
```

?> Hvilket element bør "Slet denne note" være?
+ `<button>`
- `<a href="#">`
- `<div>`
hint: Går man et sted hen, eller gør man noget?
why: Den udfører en handling, og en knap virker med tastatur og skærmlæsere uden ekstra arbejde.
