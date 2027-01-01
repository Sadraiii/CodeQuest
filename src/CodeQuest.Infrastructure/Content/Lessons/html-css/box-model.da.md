## Fire lag

Hvert element er en kasse. Indefra og ud: **indhold**, **padding** (luft inden for kanten), **border** (kanten) og **margin** (luft uden for den).

```css
.card {
  padding: 16px;
  border: 2px solid black;
  margin: 24px;
}
```

Baggrundsfarven dækker indholdet og padding, ikke margin.

?> Hvilken egenskab giver luft mellem teksten og kanten?
+ `padding`
- `margin`
- `width`
- `border`
hint: Det er luften inde i kassen.
why: `padding` ligger inden for kanten, `margin` uden for.

## Hvad width betyder

Som standard er `width` kun indholdet. Padding og kant lægges oveni.

```css
.card {
  width: 200px;
  padding: 16px;
  border: 2px solid black;
}
```

Denne kasse er 236px bred på skærmen: 200 + 16 + 16 + 2 + 2. Med `box-sizing: border-box` tæller padding og kant med i `width`, så kassen er 200px.

```css
*, *::before, *::after { box-sizing: border-box; }
```

Mange sider starter med den regel.

?> Hvor bred er en kasse med `width: 100px; padding: 10px;` uden kant og med standardværdien for `box-sizing`?
+ 120px
- 100px
- 110px
hint: Der er padding i begge sider.
why: 100 + 10 til venstre + 10 til højre.

## Marginer

Flere værdier går med uret: top, højre, bund, venstre. Med to er den første top og bund, den anden venstre og højre.

```css
.card {
  width: 300px;
  margin: 0 auto;
}
```

`auto` til venstre og højre deler den ledige plads ligeligt, og det centrerer en blok, der har en bredde. Lodrette marginer på blokke, der mødes, kan **smelte sammen**: 20px og 30px giver en afstand på 30px, ikke 50px.

?> Hvad gør `margin: 0 auto;` ved en blok med `width: 300px`?
+ Centrerer den vandret
- Centrerer dens tekst
- Fjerner dens bredde
hint: Den ledige plads i de to sider bliver delt.
why: Lige store automatiske marginer i begge sider placerer blokken i midten. Tekst centreres med `text-align`.
