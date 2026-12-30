## Når data bliver til script

Cross-site scripting (XSS) sker, når tekst fra en bruger ender i en side som kode. Browseren kan ikke se, hvilke dele af HTML-koden du har skrevet, og hvilke dele nogen har tastet ind i en formular.

```python
# Sårbart: kommentaren sættes direkte ind på siden
page = "<li>" + comment + "</li>"
```

Hvis kommentaren er `<img src=x onerror="alert(1)">`, kører hver besøgendes browser det stykke JavaScript. Koden kører som dit site, så den kan læse det, siden viser, og sende requests med den besøgendes login.

Der er tre almindelige former. **Stored** XSS gemmes på serveren og sendes til andre. **Reflected** XSS kommer retur direkte fra requesten, for eksempel et søgeord fra et link. **DOM-baseret** XSS sker helt i din egen JavaScript, når den flytter data som `location.hash` ind på siden på en usikker måde.

?> En server bygger en søgeside, der viser "Ingen resultater for ..." med værdien `q` fra URL'en uden at encode den. En angriber sender en kollega et link med script i `q`. Hvilken slags XSS er det?
- Stored
+ Reflected
- DOM-baseret
- Ingen, fordi intet bliver gemt
hint: Spørg, hvor scriptet var, fra angriberen sendte det, til offerets browser kørte det.
why: Serveren tager scriptet fra requesten og spejler det ind i svaret. Intet behøver at blive gemt, for at offeret bliver ramt.

## Encode på vej ud

Den vigtigste rettelse er **output encoding**: lav tegn, der betyder noget i HTML, om til harmløs tekst, i det øjeblik du skriver dem ind på siden.

```python
import html

page = "<li>" + html.escape(comment) + "</li>"
# <script> bliver til &lt;script&gt;, som vises og ikke køres
```

Template-systemer gør det som regel for dig. Razor encoder `@comment`, og React encoder `{comment}`. Problemerne begynder, når nogen slår det fra: `MarkupString` i Blazor, `Html.Raw` i Razor, `dangerouslySetInnerHTML` i React, `|safe` i Jinja. Søg efter dem først, når du laver code review.

I browserkode skal du vælge en metode, der kun nogensinde skriver tekst:

```javascript
box.innerHTML = comment;    // tolkes som HTML: usikkert
box.textContent = comment;  // vises som tekst: sikkert
```

Den rigtige encoding afhænger af stedet. HTML-tekst, en attribut i anførselstegn, en URL og en JavaScript-streng kræver hver deres. Sæt slet ikke brugerdata direkte ind i `<script>` eller `<style>`.

?> Hvilken linje er sikker, når `name` kommer fra en bruger?
```javascript
const a = () => title.innerHTML = "Hi " + name;
const b = () => title.textContent = "Hi " + name;
const c = () => title.outerHTML = "<h1>" + name + "</h1>";
const d = () => title.insertAdjacentHTML("beforeend", name);
```
- `a`
+ `b`
- `c`
- `d`
hint: Tre af dem giver strengen til HTML-parseren.
why: `textContent` tolker aldrig sin værdi som HTML, så eventuelle tags i `name` vises som almindelige tegn.

## Lag bag encodingen

Nogle gange må brugere skrive formateret tekst. Encoding ville vise tags som tekst, så i stedet skal du **sanitize**: et vedligeholdt bibliotek som DOMPurify fjerner alt, der kan køre. Skriv ikke dit eget filter. At fjerne ordet `<script>` overser `onerror`, `javascript:`-links og meget andet.

To indstillinger begrænser skaden, hvis noget slipper igennem:

- En **Content-Security-Policy**-header fortæller browseren, hvilke scripts der må køre. `script-src 'self'` tillader kun scriptfiler fra dit eget site og blokerer inline handlers.
- Cookie-flaget `HttpOnly` forhindrer JavaScript i at læse session-cookien.

Ingen af dem retter fejlen. Et script, der ikke kan læse cookien, kan stadig sende requests som den besøgende.

Vil du prøve XSS selv, så brug en bevidst sårbar app på din egen computer (en telefon kan ikke køre den), for eksempel OWASP Juice Shop, der kun er udstillet til din egen maskine:

```text
docker run --rm -p 127.0.0.1:3000:3000 bkimminich/juice-shop
```

?> Din session-cookie er `HttpOnly`, men en side har stored XSS. Hvad kan det indsprøjtede script stadig gøre?
- Ingenting, da det ikke kan læse cookien
+ Sende requests til dit site, mens offeret er logget ind
- Læse cookien med `document.cookie`
- Ændre serverens kildekode
hint: Tænk på, hvad browseren selv sætter på en request.
why: Browseren sætter stadig cookien på requests fra din side. Scriptet behøver aldrig at se den.

## Forfalskede requests: CSRF

Cross-site request forgery (CSRF) udnytter den samme vane hos browseren. Cookies sendes automatisk, også når et andet website får requesten til at ske.

```html
<!-- på en side, angriberen styrer -->
<form action="https://bank.example/transfer" method="post">
  <input type="hidden" name="to" value="attacker">
  <input type="hidden" name="amount" value="500">
</form>
<script>document.forms[0].submit();</script>
```

Hvis offeret er logget ind i banken, og intet andet bliver tjekket, ser banken en gyldig session og laver overførslen. Angriberen læser ikke svaret og behøver heller ikke at gøre det. Målet er **ændringen** på serveren.

XSS kører inde i dit site. CSRF kommer udefra og låner kun den besøgendes login.

?> Hvilken request er det mest interessante CSRF-mål?
- `GET /help`
- `GET /products?page=2`
+ `POST /account/email` med en session-cookie
- `POST /api/notes`, der kun godkendes af en `Authorization`-header, som din JavaScript tilføjer
hint: Find en request, der ændrer noget og godkendes af noget, browseren selv sætter på.
why: Den ændrer data og bygger på en cookie. Et andet site kan ikke få browseren til at tilføje din apps egen `Authorization`-header.

## Sådan stopper du CSRF

Brug først det, dit framework tilbyder. Den almindelige metode er et **anti-forgery-token**: serveren lægger en uforudsigelig værdi i formularen og afviser enhver request, der ændrer noget, hvis den ikke sender værdien tilbage. Et andet site kan ikke læse din side, så det kan ikke få værdien at vide. ASP.NET Core og Django har det indbygget.

Tilføj også dette:

```text
Set-Cookie: session=...; Secure; HttpOnly; SameSite=Lax
```

`SameSite=Lax` holder cookien væk fra cross-site POST, men der er huller. Subdomæner under det samme site tæller som samme site, og en top-level GET får stadig cookien med. Skift derfor aldrig data med GET. Serveren kan også afvise requests, hvor headeren `Sec-Fetch-Site` eller `Origin` viser et andet site.

Ret også XSS. Et script, der kører i din egen side, kan læse tokenet og sende det.

?> En app bruger `SameSite=Lax` og sletter en note med `GET /notes/7/delete`. Hvad er galt?
- Intet, for `Lax` blokerer alle cross-site requests
+ Et klik på et link fra et andet site sender stadig cookien, så noten bliver slettet
- `GET`-requests har aldrig cookies med
- Cookien skal have `HttpOnly` for at blokere CSRF
hint: Læs igen, hvad `Lax` lader slippe igennem.
why: En top-level navigation med GET får en Lax-cookie med. Sletning bør være en POST eller DELETE med et token.
