## Én form for alle fejl

En klient skal kunne læse enhver fejl på samme måde. HTTP har en standard til det: **problem details** (RFC 9457), en JSON-body, der sendes som `application/problem+json`.

```json
{
  "type": "https://example.com/problems/hero-busy",
  "title": "Helten er allerede på et quest",
  "status": 409,
  "detail": "Ada kommer tilbage om 3 timer."
}
```

`type` identificerer, hvilken slags problem der er tale om, og det er den, klienter skal forgrene sig på. `title` er et kort navn for den slags, `detail` forklarer netop dette tilfælde, og `status` gentager statuskoden. Den typiske fejl er at opfinde en ny form for hvert endpoint eller at sende `200` med `{ "error": ... }`, som skjuler fejlen for klienter, logfiler og caches.

?> Hvilket felt skal en klient bruge til at skelne én slags problem fra en anden?
- `detail`
+ `type`
- `title`
- `traceId`
hint: Tekst, der er skrevet til mennesker, kan blive omformuleret eller oversat.
why: `type` er en stabil identifikator for problemet. `title` og `detail` er til mennesker.

## Grib alt ét sted

Pak ikke hvert endpoint ind i `try`/`catch`. Registrér problem details, og lad middlewaren tage sig af det, der slipper ud:

```csharp
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();     // ubehandlet exception -> 500 med problem details
app.UseStatusCodePages();      // tomme 4xx og 5xx, f.eks. en ukendt rute -> problem details
```

Med denne kode giver en ubehandlet exception også problem details i Development: `UseExceptionHandler` griber den, før developer exception page når at gøre det. Den side viser stack traces og requestens headere, så slå den aldrig til i produktion. Problem details udelades, hvis requestens `Accept`-header udelukker JSON.

?> Hvad får en request til en URL, der ikke matcher noget endpoint, med koden ovenfor?
- En tom `404`
+ En `404` med problem details i bodyen
- En `500` med et stack trace
- En `200` med en fejlbesked
hint: Hvilken middleware fylder svar ud, som har en statuskode, men ingen body?
why: `UseStatusCodePages` sætter en body på tomme fejlsvar, og når `AddProblemDetails` er registreret, er den body problem details.

## Forventede fejl er ikke exceptions

En helt, der mangler, eller et forkert input er et normalt udfald. Returnér det:

```csharp
app.MapPost("/quests/{id:int}/start", (int id, QuestBoard board) =>
    board.TryStart(id)
        ? Results.NoContent()
        : Results.Problem(
            type: "https://example.com/problems/hero-busy",
            title: "Helten er allerede på et quest",
            statusCode: StatusCodes.Status409Conflict));
```

At kaste en exception for et udfald, du allerede kender, koster mere og skjuler hensigten: den, der læser dit endpoint, kan ikke se, at `409` er muligt. Gem exceptions til det, du ikke havde planlagt.

?> En spiller vil starte et quest, der allerede er taget, og din kode ved det. Hvad skal endpointet gøre?
- Kaste en exception og lade middlewaren svare `500`
+ Returnere et problem-resultat med `409`
- Returnere `200` med `success: false`
- Lukke forbindelsen
hint: Er det en bug i din server?
why: Det er en forventet konflikt, som skyldes requesten, så returnér et 4xx-problem. En `500` ville fortælle klienten, at din server er gået i stykker.

## Oversæt exceptions med IExceptionHandler

Når et bibliotek kaster noget, der faktisk svarer til en bestemt statuskode, så oversæt det ét sted:

```csharp
using Microsoft.AspNetCore.Diagnostics;

public class TimeoutHandler(IProblemDetailsService problems) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken token)
    {
        if (exception is not TimeoutException) return false;   // næste handler

        context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        return await problems.TryWriteAsync(new()
        {
            HttpContext = context,
            ProblemDetails = { Title = "Prøv igen om lidt", Status = 503 },
        });
    }
}
```

Registrér den med `builder.Services.AddExceptionHandler<TimeoutHandler>();`, og behold `app.UseExceptionHandler()`. Handlere køres i den rækkefølge, de blev registreret, indtil en af dem returnerer `true`. De er singletons, så injicér ikke scoped services i konstruktøren.

Fra og med .NET 10 registrerer middlewaren ingen diagnostik for en exception, som en handler siger, den har håndteret. Hvis du vil have den i loggen, så log den i din handler.

Kopiér ikke `exception.Message` over i `detail` ved uventede fejl: beskederne kan nævne tabeller, stier eller værtsnavne.

?> To handlere er registreret, `NotFoundHandler` først. Den returnerer `false` for en `TimeoutException`. Hvad sker der?
- Requesten fejler uden noget svar
+ Den næste registrerede handler prøves
- Exceptionen kastes videre til klienten
- `NotFoundHandler` prøves igen
hint: Hvad siger `false` om, hvem der har ansvaret?
why: `false` betyder "ikke min", så middlewaren går videre til den næste handler og til standardsvaret, hvis ingen tager den.
