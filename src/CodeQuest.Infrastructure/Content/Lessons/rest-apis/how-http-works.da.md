## Requests og svar

HTTP er en **request/response**-protokol. En klient (en browser, en app, `curl`) sender en request til en server, og serveren sender præcis ét svar tilbage, et *response*. Hver udveksling står for sig selv: HTTP er **stateless** (tilstandsløs), så serveren husker ikke tidligere requests, medmindre du giver den noget at gå ud fra, for eksempel en cookie eller et token.

En request angiver en **metode** (hvad der skal ske) og et **mål** (hvilken ressource det gælder):

```http
GET /api/quests?kind=daily HTTP/1.1
Host: localhost:5275
Accept: application/json
```

Her bliver serveren på `localhost:5275` bedt om at *hente* ressourcen `/api/quests`, filtreret med query stringen `kind=daily`, og klienten fortæller, at den gerne vil have JSON tilbage.

?> Hvilken del af URL'en `http://localhost:5275/api/quests?kind=daily` er query stringen?
- `localhost:5275`
- `/api/quests`
+ `kind=daily`
- `http`
hint: Den kommer efter et bestemt tegn.
why: Alt efter `?` er query stringen, som består af par på formen `navn=værdi`. `/api/quests` er stien, og `localhost:5275` er host og port.

## Hvad et svar indeholder

Svaret begynder med en **statuslinje** med en trecifret statuskode. Derefter følger headere, en tom linje og eventuelt en **body**:

```http
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Content-Length: 45

[{"title":"Warm-up","target":1,"progress":0}]
```

Statuskoden er det første, du skal kigge på: `200 OK` betyder, at det lykkedes. Her er bodyen JSON, og det fortæller `Content-Type` klienten. I browserens udviklerværktøjer (fanen **Network**) kan du se alle requests og svar, og det er den bedste måde at se det i praksis på.

?> Hvilken header fortæller klienten, hvordan den skal læse svarets body?
- `Accept`
+ `Content-Type`
- `Host`
- `Content-Length`
hint: Én header beskriver, hvad klienten ønsker. En anden beskriver, hvad bodyen faktisk er.
why: `Content-Type` beskriver formatet på den body, der blev sendt. `Accept` er en request-header, der fortæller, hvad klienten gerne vil have.

## Headere

**Headere** er linjer på formen `Navn: værdi` med metadata om beskeden. Der er ikke forskel på store og små bogstaver i headernavne. Nogle af dem møder du hele tiden:

| Header | Sendes i | Formål |
|---|---|---|
| `Content-Type` | begge | Bodyens format, f.eks. `application/json` |
| `Accept` | request | Formater, som klienten kan håndtere |
| `Authorization` | request | Legitimationsoplysninger, f.eks. `Bearer <token>` |
| `Location` | svar | URL til en nyoprettet ressource eller målet for en omdirigering |
| `Cache-Control` | begge | Regler for caching |

Bodyen er til selve dataene. Headerne fortæller, hvordan de skal behandles.

?> En klient sender `Authorization: Bearer abc123`. Hvad gør den?
- Beder om et svar i JSON
+ Sender legitimationsoplysninger, så serveren kan se, hvem den er
- Fortæller serveren, at bodyen er et token
- Beder om en omdirigering
hint: Læs headerens navn.
why: `Authorization` indeholder legitimationsoplysninger. `Bearer` betyder "den, der har dette token" og er den metode, der bruges med JWT'er og access tokens fra OAuth.
