## Rækker og kolonner

`display: grid` opstiller et elements direkte børn i rækker og kolonner. `grid-template-columns` siger, hvor mange kolonner der er, og hvor bred hver af dem er.

```css
.gallery {
  display: grid;
  grid-template-columns: 100px 200px;
  gap: 10px;
}
```

To kolonner på 100px og 200px med 10px imellem. Børnene fylder cellerne fra venstre mod højre, og der kommer nye rækker efter behov.

?> Et grid har to kolonner og fem børn. Hvor mange rækker bruger det?
+ 3
- 2
- 5
- 4
hint: Fyld to ad gangen.
why: To, to og en: tre rækker.

## Enheden fr

`fr` er en **brøkdel** af den ledige plads. `repeat()` sparer dig for at skrive det samme.

```css
.gallery {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 10px;
}
```

I et 620px bredt galleri tager de to mellemrum 20px, og hver kolonne får 200px. `1fr 2fr` ville gøre den anden kolonne dobbelt så bred som den første.

?> Et grid er 300px bredt med `grid-template-columns: 1fr 2fr` og uden gap. Hvor bred er den første kolonne, hvis indholdet kan være der?
+ 100px
- 150px
- 200px
hint: Der er tre andele i alt.
why: 300px delt i tre andele er 100px hver, og den første kolonne har en.

## Spænd og tilpas

Et element kan dække mere end én kolonne med `grid-column: span 2`.

```css
.wide { grid-column: span 2; }
```

Vil du lade antallet af kolonner følge skærmens bredde, så kombinér `auto-fit` og `minmax()`:

```css
.gallery {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
}
```

Hver kolonne er mindst 200px, og der laves så mange, som der er plads til.

?> Hvad gør `grid-column: span 2`?
+ Får elementet til at dække to kolonner
- Sætter elementet i den anden kolonne
- Giver grid'et to kolonner
hint: At spænde er at strække sig hen over noget.
why: Elementet får bredden af to kolonner og mellemrummet mellem dem.
