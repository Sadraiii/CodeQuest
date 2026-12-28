## Hvorfor overhovedet begrænse

En enkelt klient i en retry-loop kan bruge de tråde, databaseforbindelser og penge, som alle andre har brug for. En **rate limiter** sætter et loft over, hvor meget der må kaldes, og afviser resten tidligt.

Den beskytter mod uheld, bugs og grådige klienter. Den er **ikke** DDoS-beskyttelse: når en request når frem til din app, betaler du allerede for at modtage den. Store angreb skal stoppes foran din app.

```csharp
using Microsoft.AspNetCore.RateLimiting;

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter("summon", limit =>
    {
        limit.PermitLimit = 5;
        limit.Window = TimeSpan.FromMinutes(1);
    });
});

var app = builder.Build();
app.UseRateLimiter();

app.MapPost("/summon", () => "Et væsen dukker op")
    .RequireRateLimiting("summon");
```

Standardstatuskoden ved afvisning er `503`, som fortæller klienterne, at din server er i stykker. Sæt `429`. Hvis du selv kalder `UseRouting`, skal `UseRateLimiter` komme efter den, for at politikker pr. endpoint virker.

?> Du konfigurerer en limiter, men sætter aldrig `RejectionStatusCode`. Hvad får en afvist request?
- `429 Too Many Requests`
+ `503 Service Unavailable`
- `403 Forbidden`
- `400 Bad Request`
hint: Standarden er ikke den statuskode, der er lavet til formålet.
why: `RejectionStatusCode` er `503` som standard. Sæt den til `429`, så klienterne ved, at det er dem, der kalder for hurtigt.

## Fire algoritmer

| Limiter | Regel | Brug den til |
|---|---|---|
| Fixed window | N requests pr. periode, derefter nulstilles der | simple kvoter |
| Sliding window | som fixed, men perioden flytter sig i segmenter | at undgå bursts ved grænsen |
| Token bucket | hver request tager et token, og tokens fyldes op i jævnt tempo | korte bursts med et stabilt gennemsnit |
| Concurrency | højst N requests **på samme tid** | langsomt og dyrt arbejde |

Et fixed window på 5 pr. minut tillader 5 requests kl. 12:00:59 og 5 mere kl. 12:01:00, altså 10 på to sekunder. Hvis det gør ondt, så brug et sliding window eller en token bucket.

En concurrency limiter siger intet om requests pr. minut: hurtige requests kan strømme igennem den i en uendelighed.

?> Et rapport-endpoint tager 20 sekunder, og databasen kan køre 3 ad gangen. Hvilken limiter passer?
- Fixed window på 3 pr. minut
+ En concurrency limit på 3
- Token bucket med 3
- Sliding window på 3 pr. sekund
hint: Grænsen handler om, hvor mange der kører på én gang, ikke hvor mange der starter pr. minut.
why: En concurrency limiter sætter loft over igangværende requests og frigiver en plads, når en af dem er færdig.

## Én grænse for hver klient

`AddFixedWindowLimiter` opretter **én** tæller for hele politikken: en enkelt larmende spiller lukker alle andre ude. Opdel i stedet efter, hvem der kalder:

```csharp
using System.Threading.RateLimiting;

options.AddPolicy("per-player", context =>
    RateLimitPartition.GetTokenBucketLimiter(
        context.User.Identity?.Name ?? context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new TokenBucketRateLimiterOptions
        {
            TokenLimit = 10,
            TokensPerPeriod = 1,
            ReplenishmentPeriod = TimeSpan.FromSeconds(6),
        }));
```

Hvis du selv kalder `UseAuthentication`, så gør det før `UseRateLimiter`, ellers er `context.User` stadig tom, når limiteren læser den. Vær forsigtig med nøglerne til opdelingen: hver ny nøgle opretter en limiter, der ligger i hukommelsen, så brug aldrig noget, klienten frit kan finde på, f.eks. en selvvalgt header. IP-adresser er heller ikke perfekte: mange brugere kan dele én, og bag en reverse proxy ser du proxyens adresse, medmindre forwarded headers er konfigureret.

?> Hvorfor er en `X-Client-Id`-header fra klienten en dårlig nøgle til opdeling?
- Headere kan ikke læses i en limiter
+ En klient kan sende en ny værdi hver gang og få en frisk grænse
- Headere er altid ens for alle klienter
- Den gør svarene større
hint: Hvem bestemmer, hvad der står i headeren?
why: En ny værdi giver en ny partition med fuld kvote, og hver af dem koster hukommelse.

## Fortæl klienten, hvornår den må komme igen

En `429` er mere nyttig med `Retry-After` i sekunder:

```csharp
options.OnRejected = (context, token) =>
{
    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var wait))
    {
        context.HttpContext.Response.Headers.RetryAfter =
            ((int)Math.Ceiling(wait.TotalSeconds)).ToString();
    }
    return ValueTask.CompletedTask;
};
```

Ikke alle limiters kan svare på det: en concurrency limiter kan ikke vide, hvornår en plads bliver ledig. Tællerne ligger desuden i hver enkelt instans af appen. Med tre servere kan en grænse på 100 blive til 300, så håndhæv faste kvoter i en gateway eller et delt lager.

?> Din app kører i 3 instanser bag en load balancer, hver med en grænse på 100 pr. minut. Hvor meget kan én klient få igennem?
- 33 pr. minut
- Præcis 100 pr. minut
+ Op til 300 pr. minut
- Ingenting
hint: Deler instanserne deres tællere?
why: Hver instans tæller for sig selv, så requests fordelt på tre af dem kan i alt nå 300.
