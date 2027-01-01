## Seks overskriftsniveauer

HTML har overskrifter fra `<h1>` til `<h6>`. Tallet er **niveauet**, ikke størrelsen: `<h1>` navngiver hele siden, `<h2>` et afsnit af den, `<h3>` en del af det afsnit.

```html
<h1>Baking bread</h1>
<h2>Ingredients</h2>
<h2>Method</h2>
<h3>Kneading</h3>
```

Brug én `<h1>`, og spring ikke niveauer over. Brugere af skærmlæsere hopper ofte fra overskrift til overskrift. Vil du ændre, hvor stor en overskrift ser ud, så brug CSS.

?> Et afsnit under en `<h2>` skal have sin egen underoverskrift. Hvilket element passer?
+ `<h3>`
- `<h1>`
- `<h5>`
- `<h6>`
hint: Gå ét trin ned.
why: Niveauerne viser strukturen, så en del af et `<h2>`-afsnit får en `<h3>`.

## Afsnit og mellemrum

Tekst står i `<p>`-elementer. Browseren **samler** mellemrum og linjeskift i din fil til et enkelt mellemrum.

```html
<p>Flour,
      water     and salt.</p>
```

Det vises som `Flour, water and salt.` på én linje, hvis vinduet er bredt nok. Vil du have et nyt afsnit, så skriv en ny `<p>`. `<br>` tvinger et linjeskift, hvor skiftet er en del af teksten, som i en adresse eller et digt.

?> Du trykker Enter tre gange inde i en `<p>`. Hvad ser den besøgende mellem ordene?
+ Et mellemrum
- Tre tomme linjer
- Slet ingenting
hint: Din fils opstilling er ikke sidens opstilling.
why: En hvilken som helst række af mellemrum og linjeskift vises som ét mellemrum.

## Giv ordene betydning

`<strong>` siger, at et stykke tekst er **vigtigt**. Browsere viser det med fed. `<em>` markerer **eftertryk**, det ord, du ville lægge tryk på, hvis du læste højt. Browsere viser det i kursiv.

```html
<p><strong>Warning:</strong> the oven is hot.</p>
<p>I said <em>warm</em> water, not hot.</p>
```

Vælg dem for deres betydning. Vil du kun have et bestemt udseende, så brug CSS.

?> Hvilket element siger, at en tekst er vigtig?
+ `<strong>`
- `<br>`
- `<h6>`
hint: Tænk på en advarsel.
why: `<strong>` markerer vigtighed. `<br>` er et linjeskift, og `<h6>` er en overskrift.
