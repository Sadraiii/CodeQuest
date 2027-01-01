## Start med det rigtige element

En **tilgængelig** side kan bruges af alle, også af folk, der bruger tastatur eller skærmlæser. Det rigtige HTML-element giver dig det meste gratis.

```html
<button type="button">Save</button>
```

En `<button>` kan nås med Tab, trykkes på med Enter eller mellemrum og bliver læst op som en knap. En `<div>`, der er stylet til at se ud på samme måde, gør ingen af delene.

?> Hvorfor er en `<button>` bedre end en `<div>`, man kan klikke på?
+ Den virker med tastaturet og bliver læst op som en knap
- Den er altid blå
- Den indlæses hurtigere
- Den kan få mere tekst
hint: Tænk på en, der ikke bruger mus.
why: Browseren har bygget tastaturunderstøttelse og knaprollen ind i `<button>`.

## Navne til alt

Alle betjeningselementer og billeder med betydning skal have et navn i tekst: en `<label>` til et felt, `alt` til et billede og en klar tekst i links og knapper. Når en knap kun viser et symbol, giver `aria-label` den et navn.

```html
<button type="button" aria-label="Close">×</button>
<img src="chart.png" alt="Sales doubled from May to June">
```

Brug ARIA, når HTML ikke har et element eller en attribut, der kan klare opgaven. Forkert ARIA er værre end ingen.

?> En knap viser kun et ikon af et forstørrelsesglas. Hvad mangler den?
+ Et tilgængeligt navn, f.eks. `aria-label="Search"`
- Et større ikon
- En `<div>` omkring sig
hint: Hvad ville en skærmlæser sige?
why: Uden et navn kan en skærmlæser kun sige "knap".

## Se og fokusere

Tekst skal have kontrast: retningslinjerne WCAG kræver mindst 4,5 til 1 for tekst i normal størrelse på niveau AA. Farve må ikke være den eneste måde at vise noget på. Brugere af tastatur skal kunne se, hvor de er, så fjern aldrig fokusmarkeringen uden at sætte noget i stedet.

```css
body { color: #222222; background-color: #ffffff; }

a:focus-visible, button:focus-visible {
  outline: 3px solid #1a5fb4;
  outline-offset: 2px;
}
```

Skriv sidens sprog i `<html lang="en">`, så en skærmlæser udtaler det rigtigt.

?> En formular markerer kun forkerte felter med en rød kant. Hvad mangler der?
+ En besked i tekst
- En mørkere rød
- En kant mere
hint: Ikke alle kan skelne farver.
why: Oplysninger må ikke afhænge af farve alene, så skriv med ord, hvad der er galt.
