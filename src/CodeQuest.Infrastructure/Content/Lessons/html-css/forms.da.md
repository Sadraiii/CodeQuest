## Felter og labels

En `<form>` samler det, en besøgende skriver. Hver `<input>` skal have en `<label>`. Forbind dem ved at give input et `id` og label en `for` med den samme værdi.

```html
<label for="city">City</label>
<input id="city" name="city" type="text">
```

Nu læser en skærmlæser teksten op sammen med feltet, og et klik på teksten sætter markøren i feltet. En `placeholder` er ikke en label: den forsvinder, når du skriver.

?> Hvad forbinder en label med dens input?
+ Labelens `for` svarer til inputtets `id`
- Labelens `for` svarer til inputtets `type`
- De skal bare stå på den samme linje
- Etiketten og feltet har samme `class`
hint: En attribut på hver med den samme værdi.
why: `for="city"` peger på elementet med `id="city"`.

## Typer af input

`type` fortæller browseren, hvad feltet er til. Så kan den tjekke værdien og vise et passende tastatur på en telefon.

```html
<input type="email" name="email" required>
<input type="number" name="age" min="13">
<input type="password" name="secret" minlength="8">
<input type="checkbox" name="news">
```

`required`, `min` og `minlength` forhindrer, at formularen sendes, så længe reglen er brudt. Serveren skal stadig tjekke alt, for enhver kan komme uden om tjek i browseren.

?> Hvilken attribut forhindrer, at en formular sendes, mens et felt er tomt?
+ `required`
- `name`
- `placeholder`
hint: Feltet er ikke valgfrit.
why: `required` får browseren til at kræve en værdi.

## Send formularen

Hvert felts `name` er nøglen, der bliver sendt. Et felt uden `name` kommer ikke med. `action` er adressen, der modtager data, og `method` er måden: `get` lægger dem i adressen, `post` i kroppen på anmodningen.

```html
<form action="/signup" method="post">
  <label for="mail">Email</label>
  <input id="mail" name="mail" type="email">
  <button type="submit">Sign up</button>
</form>
```

?> En formular har `<input id="nick" type="text">` og intet `name`. Hvad bliver der sendt for det felt?
+ Ingenting
- `nick=` og den indtastede tekst
- `text=` og den indtastede tekst
hint: Hvilken attribut er nøglen?
why: Kun felter med et `name` bliver sendt. `id` er til label, CSS og scripts.
