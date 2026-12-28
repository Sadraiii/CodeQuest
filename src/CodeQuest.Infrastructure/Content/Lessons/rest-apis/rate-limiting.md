## Why limit at all

One client in a retry loop can use up the threads, database connections and money that everyone else needs. A **rate limiter** caps how much a caller may do and rejects the rest early.

It protects against accidents, bugs and greedy clients. It is **not** DDoS protection: by the time a request reaches your app, you are already paying to receive it. Large attacks have to be stopped in front of the app.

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

app.MapPost("/summon", () => "A creature appears")
    .RequireRateLimiting("summon");
```

The default rejection status is `503`, which tells clients your server is broken. Set `429`. If you call `UseRouting` yourself, `UseRateLimiter` must come after it for per-endpoint policies to work.

?> You configure a limiter but never set `RejectionStatusCode`. What does a rejected request get?
- `429 Too Many Requests`
+ `503 Service Unavailable`
- `403 Forbidden`
- `400 Bad Request`
hint: The default is not the status code made for this.
why: `RejectionStatusCode` defaults to `503`. Set it to `429` so clients know they are the ones going too fast.

## Four algorithms

| Limiter | Rule | Use it for |
|---|---|---|
| Fixed window | N requests per period, then reset | simple quotas |
| Sliding window | like fixed, but the period moves in segments | avoiding bursts at the boundary |
| Token bucket | each request takes a token, tokens refill steadily | allowing short bursts with a steady average |
| Concurrency | at most N requests **at the same time** | slow, expensive work |

A fixed window of 5 per minute allows 5 requests at 12:00:59 and 5 more at 12:01:00, so 10 in two seconds. If that hurts, use a sliding window or a token bucket.

The concurrency limiter says nothing about requests per minute: fast requests can flow through it endlessly.

?> A report endpoint takes 20 seconds and the database can run 3 at once. Which limiter fits?
- Fixed window of 3 per minute
+ Concurrency limit of 3
- Token bucket of 3
- Sliding window of 3 per second
hint: The limit is about how many run at once, not how many start per minute.
why: A concurrency limiter caps requests in progress, and frees a slot when one finishes.

## One limit per caller

`AddFixedWindowLimiter` creates **one** counter for the whole policy: a single noisy player locks out everyone. Partition by caller instead:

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

If you call `UseAuthentication` yourself, put it before `UseRateLimiter`, or `context.User` is still empty when the limiter reads it. Be careful with partition keys: every distinct key creates a limiter held in memory, so never key on something the client can invent freely, such as a custom header. IP addresses are imperfect too: many users can share one, and behind a reverse proxy you see the proxy's address unless forwarded headers are configured.

?> Why is a client-supplied `X-Client-Id` header a poor partition key?
- Headers can't be read in a limiter
+ A client can send a new value every time to get a fresh limit
- Headers are always the same for all clients
- It makes responses larger
hint: Who decides what the header says?
why: A new value means a new partition with a full allowance, and each one costs memory.

## Telling the client when to return

A `429` is more useful with `Retry-After`, in seconds:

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

Not every limiter can say: a concurrency limiter can't know when a slot will free up. Counters also live in each app instance. With three servers, a limit of 100 can mean 300, so enforce hard quotas in a gateway or a shared store.

?> Your app runs as 3 instances behind a load balancer, each with a limit of 100 per minute. What can one client get through?
- 33 per minute
- Exactly 100 per minute
+ Up to 300 per minute
- Nothing
hint: Do the instances share their counters?
why: Each instance counts on its own, so requests spread across three of them can total 300.
