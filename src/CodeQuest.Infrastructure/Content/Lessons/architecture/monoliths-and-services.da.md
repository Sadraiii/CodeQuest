## Ét program eller mange

En **monolit** udgives som én enhed. **Microservices** er små services, der udgives hver for sig, har hver deres data og taler sammen over netværket. En **modulær monolit** er én enhed med strenge grænser indeni.

?> Hvad er en modulær monolit?
+ Ét program, der udgives samlet, delt i klart adskilte moduler
- Mange services på én server
- Et program helt uden funktioner
hint: Én enhed udadtil, grænser indeni.
why: Du får klare grænser uden netværket imellem.

## Netværket er ikke et funktionskald

Et kald mellem services kan være langsomt, fejle eller lykkes, uden at du hører om det. De berømte **fejlantagelser om distribuerede systemer** begynder med "netværket er pålideligt" og "ventetiden er nul".

?> Hvad kan der ske for et kald over netværket, som et almindeligt funktionskald ikke rammes af?
- Det kan returnere et tal
+ Det kan få timeout, så du ikke ved, om det skete
- Det kan have parametre
hint: Tænk på et svar, der går tabt.
why: Arbejdet kan være udført, selv om svaret aldrig kom tilbage.

## Grænser først

En **bounded context** (fra domain-driven design) er en del af systemet, hvor ordene har én betydning: "ordre" betyder ét i butikken og noget andet på lageret. Gode grænser gør en monolit ren og gør det muligt at dele den senere.

Mange teams starter med ét program og deler først, når en del virkelig skal skaleres eller udgives for sig.

?> Et nyt team på tre bygger et nyt produkt. Hvad er en fornuftig start?
+ En modulær monolit
- Tyve microservices
- Slet ingen struktur
hint: Start enkelt, og hold grænserne.
why: Den er hurtig at bygge og drive, og grænserne holder muligheden for at dele åben.
