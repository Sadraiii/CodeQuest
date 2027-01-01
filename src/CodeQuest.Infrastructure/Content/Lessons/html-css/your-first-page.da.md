## Tags og elementer

En webside er en tekstfil skrevet i **HTML**. HTML mærker indhold op med **tags**. De fleste **elementer** har et starttag, noget indhold og et sluttag med en `/`.

```html
<p>I am a paragraph.</p>
<h1>I am a heading</h1>
```

Browseren viser indholdet, ikke tags. Elementer kan ligge inden i hinanden, og du lukker det inderste først.

?> Hvilken linje er et komplet afsnitselement?
+ `<p>Hello</p>`
- `<p>Hello<p>`
- `p Hello /p`
- `<p/>Hello`
hint: Sluttagget har et ekstra tegn.
why: Et starttag `<p>`, indholdet og et sluttag `</p>` udgør elementet.

## Sidens skelet

Alle sider har den samme ramme. `<!DOCTYPE html>` beder browseren om at følge den moderne standard. `<head>` rummer oplysninger om siden, og `<body>` rummer det, du ser.

```html
<!DOCTYPE html>
<html lang="en">
  <head>
    <meta charset="utf-8">
    <title>My garden</title>
  </head>
  <body>
    <h1>The garden</h1>
    <p>Tomatoes are ready.</p>
  </body>
</html>
```

`lang="en"` fortæller, hvilket sprog siden er skrevet i. `<meta charset="utf-8">` sørger for, at bogstaver som æ og é vises rigtigt.

?> Sæt siden i rækkefølge.
```order
<!DOCTYPE html>
<html lang="en">
  <head>
    <title>My garden</title>
  </head>
  <body>
    <h1>The garden</h1>
    <p>Tomatoes are ready.</p>
  </body>
</html>
```
hint: Head handler om siden, body er siden, og en overskrift kommer før sin tekst.
why: Doctype kommer først, derefter rummer `html` først `head` og så `body` med det, den besøgende læser.

## Titlen

`<title>` står i head. Den vises ikke på selve siden. Browseren viser den på fanebladet og bruger den til bogmærker, og søgemaskiner viser den ofte i deres resultater.

```html
<title>My garden</title>
```

Attributter giver et starttag flere detaljer og skrives som `name="value"`, ligesom `lang="en"` ovenfor.

?> Hvor ser du teksten fra `<title>`?
+ På browserens faneblad
- Som en stor overskrift på siden
- Nederst på siden
hint: Kig over siden, ikke på den.
why: Titlen navngiver dokumentet. En overskrift på siden er en `<h1>`.
