## Del store samlinger op i sider

At returnere alle rækker på én gang bliver langsommere, efterhånden som datamængden vokser, og det kan overbelaste klienten. Med **paginering** returnerer du én side ad gangen. Den enkleste form bruger `page` og `pageSize` i query stringen:

```csharp
app.MapGet("/quests", async (GameDb db, int page = 1, int pageSize = 20) =>
{
    page = Math.Max(page, 1);
    pageSize = Math.Clamp(pageSize, 1, 100);       // stol aldrig på klientens størrelse

    var total = await db.Quests.CountAsync();
    var items = await db.Quests
        .OrderBy(q => q.Id)                         // en fast rækkefølge er afgørende
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(q => new QuestResponse(q.Id, q.Title))
        .ToListAsync();

    return TypedResults.Ok(new PagedResponse<QuestResponse>(items, page, pageSize, total));
});

public record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
```

Sortér altid, før du deler op i sider, ellers kan rækker dukke op på to sider eller slet ingen. Sæt en øvre grænse for `pageSize`, så en klient ikke kan bede om en million rækker.

?> Hvor mange rækker springer `Skip` over med `page = 3` og `pageSize = 20`?
- 20
+ 40
- 60
- 3
hint: Side 1 og 2 kommer før side 3.
why: `Skip((3 - 1) * 20)` springer de første 40 rækker over, så side 3 begynder ved række 41.

## Offset eller cursor

**Offset-paginering** (`Skip`/`Take`) er nem og lader brugeren hoppe til en vilkårlig side, men databasen skal stadig forbi hver eneste række, der springes over, så sider langt inde bliver langsomme. Og hvis der indsættes rækker, mens nogen bladrer, kan elementer flytte sig fra én side til en anden.

**Cursor-paginering** (også kaldet keyset-paginering) husker, hvor den forrige side sluttede, og fortsætter derfra:

```csharp
// GET /quests?after=120&pageSize=20
var items = await db.Quests
    .Where(q => q.Id > after)
    .OrderBy(q => q.Id)
    .Take(pageSize)
    .ToListAsync();
// Svaret indeholder det sidste Id (eller en opak cursor) til næste request.
```

Den er hurtig selv på enorme tabeller og stabil, når data ændrer sig, men du kan kun gå frem eller tilbage, ikke hoppe til side 57. Feeds og uendelig scrolling bruger som regel cursors.

?> Hvilken løsning passer til et uendeligt aktivitetsfeed på en meget stor tabel?
- Offset-paginering med høje sidetal
+ Cursor-paginering (keyset)
- At returnere alt og dele det op i sider i browseren
- Ingen paginering
hint: Hvilken af dem undgår at skulle forbi millioner af rækker, der alligevel springes over?
why: Cursor-paginering bruger et indeks til at gå direkte til den senest sete nøgle, så alle sider koster omtrent det samme, og nye rækker forskubber ikke det, læseren ser.

## Versionering af et API

Når klienter først er afhængige af dit API, kan ændringer ødelægge noget for dem. Ændringer, der kun **tilføjer** noget, er som regel ufarlige: et nyt endpoint eller et nyt valgfrit felt. **Breaking changes** kræver en ny version: at fjerne eller omdøbe et felt, ændre en type eller gøre et valgfrit input obligatorisk.

Almindelige måder at angive versionen på:

| Metode | Eksempel |
|---|---|
| Sti i URL'en | `GET /v2/heroes` |
| Query string | `GET /heroes?api-version=2.0` |
| Header | `GET /heroes` med `X-Api-Version: 2.0` |

```csharp
var v1 = app.MapGroup("/v1");
v1.MapGet("/heroes", () => TypedResults.Ok(new[] { new HeroV1("Ada") }));

var v2 = app.MapGroup("/v2");
v2.MapGet("/heroes", () => TypedResults.Ok(new[] { new HeroV2("Ada", "Code Mage") }));
```

Route groups er nok i enkle tilfælde. Til større API'er tilføjer pakken `Asp.Versioning.Http` routing, der tager højde for versionen, og oplyser klienterne om, hvilke versioner der findes. Uanset hvad du vælger, skal du holde gamle versioner i drift i en periode, du har meldt ud, og fortælle, hvornår de bliver lukket.

?> Hvilken ændring i et offentligt API er en breaking change?
- At tilføje et nyt endpoint
- At tilføje et valgfrit felt i et svar
+ At omdøbe et felt i et svar
- At tilføje en valgfri query-parameter
hint: Hvilken ændring gør, at eksisterende klientkode ikke længere kan finde noget, den bruger?
why: Klienter, der læser det gamle feltnavn, ville pludselig ikke finde noget. Gamle klienter ignorerer det, der bliver tilføjet, men går i stykker, når noget omdøbes eller fjernes.
