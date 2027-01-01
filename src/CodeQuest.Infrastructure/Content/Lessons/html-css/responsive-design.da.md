## Viewport

En **responsiv** side virker både på en telefon og på en bred skærm. Start med denne linje i head:

```html
<meta name="viewport" content="width=device-width, initial-scale=1">
```

Uden den stiller browsere på telefoner som regel siden op, som om skærmen var meget bredere, og formindsker den bagefter, så teksten bliver bittelille.

?> Hvad beder `width=device-width` om?
+ Opstil siden i bredden på enhedens skærm
- Gør alle billeder lige så brede som skærmen
- Forhindr den besøgende i at zoome
- Hent en mindre udgave af siden
hint: Det handler om den bredde, opstillingen beregnes ud fra.
why: Opstillingens bredde følger enheden i stedet for en bred standard fra computeren.

## Fleksible størrelser

Faste bredder ødelægger små skærme. Brug grænser og relative enheder i stedet.

```css
img {
  max-width: 100%;
  height: auto;
}
main {
  max-width: 40rem;
  margin: 0 auto;
}
```

Nu krymper et billede sammen med sin container, men bliver aldrig større end sin egen størrelse. Tekstspalten er højst 40rem bred og smallere, når skærmen er det.

?> Hvilken regel holder et stort billede inden for en smal spalte?
+ `max-width: 100%`
- `width: 2000px`
- `min-width: 100%`
hint: Du skal bruge en øvre grænse.
why: `max-width: 100%` begrænser billedet til containerens bredde.

## Media queries

En **media query** anvender kun regler, når en betingelse er opfyldt. Skriv til den lille skærm først, og tilføj derefter det, bredere skærme skal bruge.

```css
.layout {
  display: grid;
  grid-template-columns: 1fr;
}

@media (min-width: 600px) {
  .layout {
    grid-template-columns: 200px 1fr;
  }
}
```

Under 600px er der én kolonne. Fra 600px og op er der to. Den sidste regel vinder, så lad media query'en stå efter den regel, den ændrer.

?> Hvor mange kolonner er der med CSS'en ovenfor på en skærm, der er 600px bred?
+ To
- En
- Ingen
hint: `min-width` tager selve tallet med.
why: `(min-width: 600px)` er sand ved 600px og derover.
