## En flex-container

`display: flex` på et element gør dets **direkte børn** til flex items. Som standard stiller de sig på række.

```html
<div class="bar">
  <span>Home</span>
  <span>Shop</span>
  <span>Help</span>
</div>
```

```css
.bar {
  display: flex;
  gap: 16px;
}
```

`gap` sætter 16px mellem elementerne. `flex-direction: column` stabler dem i stedet.

?> Hvilke elementer bliver til flex items?
+ Flex-containerens direkte børn
- Alle elementer inde i den, uanset dybde
- Kun containeren selv
- Kun det første barn
hint: Børnebørn bliver ikke påvirket.
why: Flexbox opstiller ét niveau: containerens egne børn.

## To akser

**Hovedaksen** går i den retning, `flex-direction` angiver, og **tværaksen** går på tværs af den. `justify-content` virker på hovedaksen, `align-items` på tværaksen.

```css
.bar {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
```

I en række skubber det det første og sidste element ud i enderne, fordeler pladsen mellem elementerne og centrerer dem lodret.

?> Gør bjælken færdig: elementerne spredes ud på tværs og centreres fra top til bund.
```fill
.bar {
  display: «flex»;
  «justify-content»: space-between;
  «align-items»: center;
}
```
decoy: block
decoy: text-align
decoy: float
hint: Én egenskab virker langs rækken, den anden på tværs.
why: `justify-content` fordeler elementerne langs hovedaksen, og `align-items` placerer dem på tværaksen.

## Vokse og ombryde

`flex: 1` på et element lader det tage en andel af den ledige plads. Elementer med den samme værdi får lige store andele. `flex-wrap: wrap` lader elementer rykke ned på en ny linje, når de ikke kan være der.

```css
.bar { display: flex; flex-wrap: wrap; }
.search { flex: 1; }
```

Her tager elementet med klassen `search` al den plads, de andre efterlader.

?> To elementer har begge `flex: 1` i en række med ledig plads. Hvor brede er de, hvis indholdet kan være der?
+ Lige brede
- Så brede som deres tekst
- Det første tager det hele
hint: Samme tal, samme andel.
why: `flex: 1` lader begge starte fra nul og deler pladsen ligeligt.
