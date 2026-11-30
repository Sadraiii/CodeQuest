## Paging large collections

Returning every row at once gets slower as data grows and can overload the client. **Pagination** returns one page at a time. The simplest form uses `page` and `pageSize` in the query string:

```csharp
app.MapGet("/quests", async (GameDb db, int page = 1, int pageSize = 20) =>
{
    page = Math.Max(page, 1);
    pageSize = Math.Clamp(pageSize, 1, 100);       // never trust the client's size

    var total = await db.Quests.CountAsync();
    var items = await db.Quests
        .OrderBy(q => q.Id)                         // a stable order is essential
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(q => new QuestResponse(q.Id, q.Title))
        .ToListAsync();

    return TypedResults.Ok(new PagedResponse<QuestResponse>(items, page, pageSize, total));
});

public record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
```

Always sort before paging, or rows can appear on two pages or none. Cap `pageSize` so a client can't ask for a million rows.

?> With `page = 3` and `pageSize = 20`, how many rows does `Skip` pass over?
- 20
+ 40
- 60
- 3
hint: Pages 1 and 2 come before page 3.
why: `Skip((3 - 1) * 20)` skips the first 40 rows, so page 3 starts at row 41.

## Offset versus cursor paging

**Offset paging** (`Skip`/`Take`) is easy and lets users jump to any page, but the database still walks past every skipped row, so deep pages get slow. And if rows are inserted while someone is paging, items can shift between pages.

**Cursor paging** (also called keyset paging) remembers where the last page ended and continues from there:

```csharp
// GET /quests?after=120&pageSize=20
var items = await db.Quests
    .Where(q => q.Id > after)
    .OrderBy(q => q.Id)
    .Take(pageSize)
    .ToListAsync();
// The response includes the last Id (or an opaque cursor) for the next request.
```

It stays fast on huge tables and is stable while data changes, but you can only move forwards or backwards, not jump to page 57. Feeds and infinite scrolling usually use cursors.

?> Which approach suits an endless activity feed on a very large table?
- Offset paging with large page numbers
+ Cursor (keyset) paging
- Returning everything and paging in the browser
- No paging
hint: Which one avoids scanning past millions of skipped rows?
why: Cursor paging seeks straight to the last seen key with an index, so every page costs about the same, and new rows don't shift what the reader sees.

## Versioning an API

Once clients depend on your API, changes can break them. **Additive** changes are usually safe: a new endpoint, a new optional field. **Breaking** changes need a new version: removing or renaming a field, changing a type, or making an optional input required.

Common ways to carry the version:

| Style | Example |
|---|---|
| URL path | `GET /v2/heroes` |
| Query string | `GET /heroes?api-version=2.0` |
| Header | `GET /heroes` with `X-Api-Version: 2.0` |

```csharp
var v1 = app.MapGroup("/v1");
v1.MapGet("/heroes", () => TypedResults.Ok(new[] { new HeroV1("Ada") }));

var v2 = app.MapGroup("/v2");
v2.MapGet("/heroes", () => TypedResults.Ok(new[] { new HeroV2("Ada", "Code Mage") }));
```

Route groups are enough for simple cases. For larger APIs, the `Asp.Versioning.Http` package adds version-aware routing and reporting. Whatever you choose, keep old versions running for a published period and announce when they'll be retired.

?> Which change to a public API is breaking?
- Adding a new endpoint
- Adding an optional field to a response
+ Renaming a field in a response
- Adding an optional query parameter
hint: Which change makes existing client code stop finding something it uses?
why: Clients that read the old field name would suddenly find nothing. Additions are ignored by old clients, but renames and removals break them.
