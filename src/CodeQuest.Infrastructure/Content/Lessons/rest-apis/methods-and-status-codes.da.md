## Metoden fortæller, hvad der skal ske

Et REST API stiller **ressourcer** til rådighed på URL'er, og HTTP-**metoden** fortæller, hvad der skal ske med dem:

| Metode | Betydning | Eksempel |
|---|---|---|
| `GET` | Læs | `GET /quests/7` |
| `POST` | Opret (eller udfør en handling) | `POST /quests` |
| `PUT` | Erstat det hele | `PUT /quests/7` |
| `PATCH` | Ret en del af den | `PATCH /quests/7` |
| `DELETE` | Slet | `DELETE /quests/7` |

Brug navneord i URL'en (`/quests`), og lad metoden være udsagnsordet. Undgå URL'er som `/getQuests` eller `/deleteQuest?id=7`.

?> Du vil kun ændre titlen på en mission. Hvilken metode passer bedst?
- `PUT`
+ `PATCH`
- `POST`
- `GET`
hint: Én metode erstatter hele ressourcen, og en anden ændrer kun en del af den.
why: `PATCH` foretager en delvis opdatering. `PUT` erstatter hele ressourcen, så der skulle du sende alle felter med.

## Sikre og idempotente metoder

To egenskaber fortæller klienter, hvad de trygt kan gøre med en request:

- **Sikre** metoder (*safe*) ændrer ikke noget på serveren: `GET`, `HEAD`, `OPTIONS`.
- **Idempotente** metoder har samme effekt, uanset om du sender dem én eller ti gange: alle de sikre samt `PUT` og `DELETE`.

`POST` er ingen af delene: sender du `POST /quests` to gange, får du to missioner. Derfor advarer browseren, før den sender en formular igen, og derfor er kode, der automatisk prøver igen, forsigtig med `POST`. `PATCH` er heller ikke garanteret idempotent.

?> På grund af en netværksfejl ved du ikke, om din request nåede frem. Hvilken kan du trygt bare sende igen?
- `POST /orders`
+ `DELETE /orders/42`
- `PATCH /counters/1` med "læg 1 til"
- Ingen af dem
hint: Hvilken af dem ender med samme tilstand, uanset hvor mange gange den udføres?
why: `DELETE` er idempotent. Når den er lykkedes første gang, er ordren væk, og flere forsøg ændrer ikke mere (selvom det andet kald måske svarer `404`).

## Statuskoder

Det første ciffer i statuskoden viser, hvilken gruppe den hører til:

| Interval | Betydning | Almindelige koder |
|---|---|---|
| `2xx` | Succes | `200 OK`, `201 Created`, `204 No Content` |
| `3xx` | Omdirigering | `301 Moved Permanently`, `304 Not Modified` |
| `4xx` | Klientfejl | `400 Bad Request`, `401 Unauthorized`, `403 Forbidden`, `404 Not Found`, `409 Conflict` |
| `5xx` | Serverfejl | `500 Internal Server Error`, `503 Service Unavailable` |

`4xx` betyder "ret din request", og `5xx` betyder "det er vores fejl, ikke din". Trods navnet betyder `401`, at du **ikke er autentificeret** (der mangler gyldige legitimationsoplysninger), mens `403` betyder, at du er autentificeret, men **ikke har adgang**.

?> En bruger, der er logget ind, prøver at slette en andens konto og har ikke lov til det. Hvilken kode passer?
- `401 Unauthorized`
+ `403 Forbidden`
- `404 Not Found`
- `500 Internal Server Error`
hint: Serveren ved godt, hvem brugeren er. Problemet er det, brugeren prøver at gøre.
why: `403` betyder, at serveren ved, hvem du er, men at du mangler rettigheder. `401` er til manglende eller ugyldige legitimationsoplysninger.
