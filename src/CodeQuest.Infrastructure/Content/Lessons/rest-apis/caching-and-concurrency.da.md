## Sig, hvor længe et svar holder

Den hurtigste request er den, der aldrig bliver sendt. `Cache-Control` fortæller browsere og proxyer, hvad de må genbruge:

| Værdi i headeren | Betydning |
|---|---|
| `max-age=60` | genbrug i 60 sekunder |
| `private, max-age=60` | kun brugerens egen cache må gemme det |
| `no-cache` | gem det, men spørg serveren, før det genbruges |
| `no-store` | gem det slet ikke |

```csharp
app.MapGet("/realms", (HttpContext context) =>
{
    context.Response.Headers.CacheControl = "public, max-age=300";
    return new[] { "Gateway Plains" };
});
```

Den typiske fejl er `public` på et svar, der afhænger af, hvem der spørger, så en delt cache giver én spillers data til en anden. Cache ikke det, der skal være aktuelt, f.eks. en saldo lige før et køb.

?> Hvad tillader `Cache-Control: no-cache`?
- Intet må gemmes
+ At gemme svaret, men validere det igen før hver genbrug
- Kun caching i delte proxyer
- Caching for altid
hint: Der findes et andet direktiv for "skriv aldrig det her ned".
why: `no-cache` betyder "spørg serveren først". Det er `no-store`, der forbyder at gemme en kopi.

## ETags: spørg, om noget har ændret sig

En **ETag** er en versionsmærkat på en repræsentation. Klienten sender den tilbage i `If-None-Match`, og hvis den stadig passer, svarer serveren `304 Not Modified` uden body.

```csharp
app.MapGet("/heroes/{id:int}", (int id, HttpContext context, HeroStore store) =>
{
    if (store.Find(id) is not { } hero) return Results.NotFound();

    string etag = $"\"{hero.Version}\"";          // anførselstegnene er en del af værdien
    context.Response.Headers.ETag = etag;

    return context.Request.Headers.IfNoneMatch == etag
        ? Results.StatusCode(StatusCodes.Status304NotModified)
        : Results.Ok(hero);
});
```

Koden her klarer den ene tag, som en klient normalt sender. Din header kan også indeholde en liste eller `*`. Du sparer båndbredde, men ikke læsningen i databasen, for du skal stadig hente helten for at kende versionen.

?> En `GET` sender `If-None-Match: "7"`, og helten er stadig i version 7. Hvad kommer der tilbage?
- `200` med hele helten
+ `304` uden body
- `412 Precondition Failed`
- `204 No Content`
hint: Klienten har allerede denne version.
why: For `GET` og `HEAD` betyder en `If-None-Match`, der passer, at kopien i cachen stadig duer, så serveren svarer `304`.

## If-Match: stop tabte opdateringer

Ada og Linus henter begge en helt i version 7. Ada gemmer. Linus gemmer oveni uden nogensinde at have set Adas ændring. Det er en **lost update**.

Løsningen er, at klienten sender den version, den har redigeret, i `If-Match`, og at serveren afviser en forældet version.

```http
PUT /heroes/1 HTTP/1.1
Host: api.example.com
If-Match: "7"
```

Hvis den aktuelle ETag er en anden, så svar `412 Precondition Failed`. Hvis du kræver headeren, og den mangler, så svar `428 Precondition Required`. `If-Match` bruger *stærk* sammenligning: en svag tag som `W/"7"` passer aldrig.

Hvis du først tjekker og bagefter skriver i to trin, er der et hul, hvor en anden request kan nå ind. Lad databasen tjekke som en del af selve opdateringen, f.eks. med et concurrency token i EF Core:

```csharp
public class Hero
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    [ConcurrencyCheck]
    public int Version { get; set; }
}
```

Sæt den oprindelige værdi af dit token til klientens version, og tæl `Version` op. `SaveChangesAsync` kaster `DbUpdateConcurrencyException`, hvis rækken har flyttet sig.

?> Hvorfor er `if (ifMatch == current) Save();` ikke nok i sig selv?
- ETags kan ikke sammenlignes som strenge
+ En anden request kan ændre dine data mellem tjekket og gemningen
- `If-Match` må kun bruges med `GET`
- Serveren kan ikke læse `If-Match`
hint: Servere håndterer mange requests på samme tid.
why: To requests kan begge komme igennem tjekket, før nogen af dem har gemt. Sammenligningen skal være en del af selve skrivningen.

## Output caching

**Output caching** gemmer hele svar på serveren, så dit endpoint ikke kører igen.

```csharp
builder.Services.AddOutputCache();

var app = builder.Build();
app.UseOutputCache();          // efter UseAuthentication og UseAuthorization

app.MapGet("/leaderboard", (Leaderboard board) => board.Top(10))
    .CacheOutput(policy => policy.Expire(TimeSpan.FromSeconds(30)).Tag("scores"));
```

Som standard caches kun `200`-svar på `GET` og `HEAD`, og autentificerede requests og svar, der sætter cookies, springes over. Når stillingen ændrer sig, kalder du `EvictByTagAsync("scores", token)` på `IOutputCacheStore`.

Brug det ikke til data, der hører til én bruger, og husk, at standardlageret ligger i hukommelsen: med flere servere har hver sin egen kopi.

?> Bliver svaret på en `GET` fra en bruger, der er logget ind, cachet med standardindstillingerne?
- Ja, pr. bruger
+ Nej
- Ja, og det deles med alle
- Kun hvis det har en ETag
hint: Hvad kunne gå galt, hvis svaret blev delt?
why: Standardpolitikken springer autentificerede requests over, så én brugers svar ikke kan blive sendt til en anden.
