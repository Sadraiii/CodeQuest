## Skriv farver

`color` sætter tekstfarven og `background-color` farven bag teksten. En farve kan være et navn, en **hex**-kode eller `rgb()`.

```css
h1 { color: rebeccapurple; }
h2 { color: #663399; }
h3 { color: rgb(102, 51, 153); }
```

Alle tre er den samme farve. Hex er rød, grøn og blå med to cifre hver, fra `00` til `ff`. `hsl()` er en fjerde måde: farvetone, mætning og lyshed.

?> Hvilken farve er `#ff0000`?
+ Rød
- Grøn
- Blå
- Sort
hint: Cifrene læses som rød, grøn, blå.
why: Rød er på det højeste, `ff`, og grøn og blå er nul.

## Skrifttyper og størrelser

`font-family` tager en liste. Browseren bruger den første skrifttype, den har, så slut med en generisk familie som `serif` eller `sans-serif`.

```css
body {
  font-family: Georgia, serif;
  font-size: 1rem;
  line-height: 1.5;
}
h1 { font-size: 2rem; }
```

`rem` måles i forhold til rodelementets skriftstørrelse, som regel 16px, så `2rem` er som regel 32px. Den følger læserens egen indstilling, og det gør `px` ikke.

?> Rodens skriftstørrelse er 16px. Hvor stor er `1.5rem`?
+ 24px
- 16px
- 15px
hint: Gang tallene.
why: 1,5 × 16px = 24px.

## Vægt, stil og kontrast

`font-weight: bold` er det samme som `700`. `font-style: italic` gør teksten skrå, og `text-align` placerer den.

```css
.lead {
  font-weight: bold;
  text-align: center;
  color: #222222;
  background-color: #ffffff;
}
```

Sørg for nok **kontrast** mellem tekst og baggrund. Lysegråt på hvidt er svært at læse for mange.

?> Hvilket par er lettest at læse?
+ `#222222` på `#ffffff`
- `#cccccc` på `#ffffff`
- `#333333` på `#222222`
hint: Find den største forskel mellem lyst og mørkt.
why: Meget mørk tekst på hvid har høj kontrast.
