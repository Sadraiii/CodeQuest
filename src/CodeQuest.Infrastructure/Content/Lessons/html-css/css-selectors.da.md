## En CSS-regel

**CSS** bestemmer, hvordan en side ser ud. En regel har en **selektor**, der siger, hvilke elementer den gælder for, og **erklæringer** i krøllede parenteser, hver med en egenskab og en værdi.

```css
p {
  color: navy;
  text-align: center;
}
```

Læg reglerne i en fil, og link til den i head med `<link rel="stylesheet" href="style.css">`, eller skriv dem i et `<style>`-element.

?> Hvad er `h1` i `h1 { color: red; }`?
+ Selektoren
- Egenskaben
- Værdien
- Deklarationen
hint: Den vælger, hvad reglen handler om.
why: Selektoren vælger elementerne. `color` er egenskaben og `red` værdien.

## Typer, klasser og id'er

En **typeselektor** er elementets navn. En **klasseselektor** starter med `.` og rammer alle elementer med den klasse. En **id-selektor** starter med `#` og rammer det ene element med det id.

```html
<h1 id="top">Tasks</h1>
<p class="done">Water the plants</p>
```

```css
h1 { color: teal; }
.done { color: gray; }
#top { text-align: center; }
```

Et element kan have flere klasser: `class="done urgent"`.

?> Hvilken selektor rammer alle elementer med `class="price"`?
+ `.price`
- `#price`
- `price`
hint: Et enkelt tegn foran betyder "klasse".
why: `.price` er en klasseselektor. `#price` leder efter et id og `price` efter et element, der hedder price.

## Kombinér og vind

`li.done` betyder en `<li>`, der har klassen `done`. `nav a` med et mellemrum betyder alle `<a>` et sted inde i en `<nav>`.

Når to regler sætter den samme egenskab, vinder den mest **specifikke** selektor: et id slår en klasse, og en klasse slår en type. Er de lige specifikke, vinder den sidste regel.

```css
p { color: blue; }
.note { color: green; }
p { color: black; }
```

En `<p class="note">` er grøn her.

?> Hvilken farve får `<p class="note">`?
```css
.note { color: red; }
p { color: blue; }
```
+ Rød
- Blå
- Sort
hint: Rækkefølgen tæller kun mellem lige specifikke selektorer.
why: En klasseselektor er mere specifik end en typeselektor, også når den står først.
