## Links

Elementet `<a>` laver et link. Attributten `href` siger, hvor det fører hen, og indholdet er det, man klikker på.

```html
<a href="https://developer.mozilla.org/">Read the MDN docs</a>
```

Skriv en linktekst, der giver mening i sig selv. "Read the MDN docs" siger mere end "click here".

?> Hvilken attribut indeholder adressen, som et link fører til?
+ `href`
- `src`
- `link`
- `url`
hint: Det er en forkortelse af "hypertext reference".
why: `href` indeholder målet. `src` bruges af elementer, der henter en fil ind på siden, f.eks. `<img>`.

## Relative adresser

En adresse med `https://` er **absolut**: den virker fra alle steder. En **relativ** adresse tager udgangspunkt i, hvor den aktuelle side ligger.

```html
<a href="about.html">About us</a>
<a href="blog/first.html">First post</a>
<a href="../index.html">Up one folder</a>
```

`about.html` ligger ved siden af siden, `blog/first.html` ligger i mappen `blog`, og `..` betyder mappen ovenover.

?> Siden `site/index.html` linker til `img/cat.png`. Hvilken fil er der tale om?
+ `site/img/cat.png`
- `img/cat.png` øverst på computeren
- `site/index.html/img/cat.png`
hint: Start i den mappe, den aktuelle side ligger i.
why: En relativ adresse læses ud fra den mappe, siden ligger i.

## Billeder

`<img>` viser et billede. Det har intet indhold og intet sluttag. `src` er filen, og `alt` er teksten, der bruges, når billedet ikke kan ses: af skærmlæsere, eller når det ikke kan hentes.

```html
<img src="fox.jpg" alt="A fox asleep in the snow" width="400" height="300">
```

Beskriv det, der betyder noget ved billedet. Er det ren pynt, så skriv `alt=""`, så skærmlæsere springer det over. `width` og `height` lader browseren holde plads til billedet, mens det hentes.

?> Hvad bør `alt` være på en streg, der kun er til pynt?
+ Tom: `alt=""`
- `alt="image"`
- Udelad attributten
hint: Du vil med vilje have skærmlæseren til at tie stille.
why: En tom `alt` siger "spring mig over". Uden attributten læser nogle skærmlæsere filnavnet op.
