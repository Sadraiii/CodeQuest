## Saying how long a response lasts

The fastest request is the one never sent. `Cache-Control` tells browsers and proxies what they may reuse:

| Header value | Meaning |
|---|---|
| `max-age=60` | reuse for 60 seconds |
| `private, max-age=60` | only the user's own cache may store it |
| `no-cache` | store it, but check with the server before reuse |
| `no-store` | don't store it at all |

```csharp
app.MapGet("/realms", (HttpContext context) =>
{
    context.Response.Headers.CacheControl = "public, max-age=300";
    return new[] { "Gateway Plains" };
});
```

The common mistake is `public` on a response that depends on who is asking, so a shared cache hands one player's data to another. Don't cache what must be current, such as a balance before a purchase.

?> What does `Cache-Control: no-cache` allow?
- Nothing may be stored
+ Storing the response, but revalidating it before each reuse
- Caching only in shared proxies
- Caching forever
hint: There is a separate directive for "never write this down".
why: `no-cache` means "check with the server first". `no-store` is the one that forbids keeping a copy.

## ETags: ask if it changed

An **ETag** is a version label for a representation. The client sends it back in `If-None-Match`, and if it still matches, the server answers `304 Not Modified` with no body.

```csharp
app.MapGet("/heroes/{id:int}", (int id, HttpContext context, HeroStore store) =>
{
    if (store.Find(id) is not { } hero) return Results.NotFound();

    string etag = $"\"{hero.Version}\"";          // the quotes are part of the value
    context.Response.Headers.ETag = etag;

    return context.Request.Headers.IfNoneMatch == etag
        ? Results.StatusCode(StatusCodes.Status304NotModified)
        : Results.Ok(hero);
});
```

This handles the single tag a client normally sends; the header may also carry a list or `*`. It saves bandwidth, not the database read, since you still load the hero to know its version.

?> A `GET` sends `If-None-Match: "7"` and the hero is still at version 7. What comes back?
- `200` with the full hero
+ `304` with no body
- `412 Precondition Failed`
- `204 No Content`
hint: The client already holds this version.
why: For `GET` and `HEAD`, a matching `If-None-Match` means the cached copy is still good, so the server answers `304`.

## If-Match: stop lost updates

Ada and Linus both load a hero at version 7. Ada saves. Linus saves over it without ever seeing Ada's change. That is a **lost update**.

The fix: the client sends the version it edited in `If-Match`, and the server refuses a stale one.

```http
PUT /heroes/1 HTTP/1.1
Host: api.example.com
If-Match: "7"
```

If the current ETag differs, answer `412 Precondition Failed`. If you require the header and it is missing, answer `428 Precondition Required`. `If-Match` uses *strong* comparison: a weak tag such as `W/"7"` never matches.

Checking and then writing in two steps leaves a gap for a second request. Let the database do the check as part of the update, for example with an EF Core concurrency token:

```csharp
public class Hero
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    [ConcurrencyCheck]
    public int Version { get; set; }
}
```

Set the token's original value to the client's version and increment `Version`. `SaveChangesAsync` throws `DbUpdateConcurrencyException` if the row moved on.

?> Why isn't `if (ifMatch == current) Save();` enough on its own?
- ETags can't be compared as strings
+ Another request can change the data between the check and the save
- `If-Match` is only allowed on `GET`
- The server can't read `If-Match`
hint: Servers handle many requests at once.
why: Two requests can both pass the check before either saves. The comparison has to be part of the write itself.

## Output caching

**Output caching** keeps whole responses on the server, so the endpoint doesn't run again.

```csharp
builder.Services.AddOutputCache();

var app = builder.Build();
app.UseOutputCache();          // after UseAuthentication and UseAuthorization

app.MapGet("/leaderboard", (Leaderboard board) => board.Top(10))
    .CacheOutput(policy => policy.Expire(TimeSpan.FromSeconds(30)).Tag("scores"));
```

By default it only caches `200` responses to `GET` and `HEAD`, and skips requests that are authenticated and responses that set cookies. When scores change, call `EvictByTagAsync("scores", token)` on `IOutputCacheStore`.

Don't use it for per-user data, and remember that the default store is in memory: with several servers, each has its own copy.

?> With default settings, is the response to a signed-in user's `GET` cached?
- Yes, per user
+ No
- Yes, and shared with everyone
- Only if it has an ETag
hint: What could go wrong if it were shared?
why: The default policy skips authenticated requests, so one user's response can't be served to another.
