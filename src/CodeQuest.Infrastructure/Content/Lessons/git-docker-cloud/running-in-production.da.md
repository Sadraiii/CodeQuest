## Skalering

For at betjene flere brugere kan du **skalere op** (en større maskine) eller **skalere ud** (flere kopier bag en load balancer). At skalere ud klarer også tabet af én kopi, hvis appen gemmer data et fælles sted og ikke inde i én kopi.

?> Hvad vil det sige at skalere ud?
+ At tilføje flere kopier af appen
- At købe en større maskine
- At skifte til et andet sprog
hint: Ud betyder til siden, op betyder større.
why: En load balancer fordeler requests mellem kopierne.

## Se, hvad der sker

**Logs** registrerer hændelser, **metrics** er tal over tid, for eksempel requests pr. sekund, og **alerts** giver nogen besked, når et tal går galt. Et **health check** lader platformen udskifte en kopi, der ikke længere svarer.

?> Hvad kan platformen med et health check?
+ Opdage en ødelagt kopi og udskifte den
- Rette fejl i koden
- Sænke prisen
hint: Det er et jævnligt "lever du?".
why: Når tjekket fejler, kan trafikken flyttes væk, og en ny kopi startes.

## Adgang og pris

- **Least privilege**: giv hver person og hvert program kun den adgang, der er brug for.
- Slå login med flere faktorer til på konti.
- Sæt et **budget** med alerts. En glemt maskine bliver ved med at koste. En budget-alert advarer; den stopper ikke forbruget af sig selv.

?> Du har sat en budget-alert, og den udløses. Hvad sker der med dine maskiner?
+ De kører videre, indtil nogen gør noget
- De bliver alle slettet
- Regningen refunderes
hint: En alert er en besked.
why: Azure-budgetter giver besked, når en grænse passeres. Ressourcer stoppes ikke, medmindre du selv sætter det op.
