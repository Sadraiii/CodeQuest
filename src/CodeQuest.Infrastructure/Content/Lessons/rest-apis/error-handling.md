## One shape for every error

A client should be able to read any failure the same way. HTTP has a standard for that: **problem details** (RFC 9457), a JSON body sent as `application/problem+json`.

```json
{
  "type": "https://example.com/problems/hero-busy",
  "title": "Hero is already on a quest",
  "status": 409,
  "detail": "Ada returns in 3 hours."
}
```

`type` identifies the kind of problem and is what clients should branch on. `title` is a short name for that kind, `detail` explains this occurrence, and `status` repeats the status code. The common mistake is inventing a new shape per endpoint, or sending `200` with `{ "error": ... }`, which hides the failure from clients, logs and caches.

?> Which member should a client use to tell one kind of problem from another?
- `detail`
+ `type`
- `title`
- `traceId`
hint: Text written for people may be reworded or translated.
why: `type` is a stable identifier for the problem. `title` and `detail` are for people to read.

## Catch everything once

Don't wrap every endpoint in `try`/`catch`. Register problem details and let the middleware handle what escapes:

```csharp
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();     // unhandled exception -> 500 problem details
app.UseStatusCodePages();      // empty 4xx and 5xx, such as an unknown route -> problem details
```

With this code, an unhandled exception gives problem details in Development too: `UseExceptionHandler` catches it before the developer exception page can. That page shows stack traces and request headers, so never turn it on in production. Problem details are skipped if the request's `Accept` header rules out JSON.

?> With the code above, what does a request to a URL that matches no endpoint get?
- An empty `404`
+ A `404` with a problem details body
- A `500` with a stack trace
- A `200` with an error message
hint: Which middleware fills in responses that have a status code but no body?
why: `UseStatusCodePages` adds a body to empty error responses, and with `AddProblemDetails` registered that body is problem details.

## Expected failures are not exceptions

A missing hero or a bad input is a normal outcome. Return it:

```csharp
app.MapPost("/quests/{id:int}/start", (int id, QuestBoard board) =>
    board.TryStart(id)
        ? Results.NoContent()
        : Results.Problem(
            type: "https://example.com/problems/hero-busy",
            title: "Hero is already on a quest",
            statusCode: StatusCodes.Status409Conflict));
```

Throwing for an outcome you already know about costs more and buries the intent: the reader of the endpoint can't see that `409` is possible. Keep exceptions for what you did not plan for.

?> A player asks to start a quest that is already taken, and your code knows this. What should the endpoint do?
- Throw an exception and let the middleware answer `500`
+ Return a `409` problem result
- Return `200` with `success: false`
- Close the connection
hint: Is this a bug in your server?
why: It is an expected conflict caused by the request, so return a 4xx problem. A `500` would tell the client your server broke.

## Mapping exceptions with IExceptionHandler

When a library throws something that does mean a specific status, translate it in one place:

```csharp
using Microsoft.AspNetCore.Diagnostics;

public class TimeoutHandler(IProblemDetailsService problems) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken token)
    {
        if (exception is not TimeoutException) return false;   // next handler

        context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        return await problems.TryWriteAsync(new()
        {
            HttpContext = context,
            ProblemDetails = { Title = "Try again shortly", Status = 503 },
        });
    }
}
```

Register it with `builder.Services.AddExceptionHandler<TimeoutHandler>();` and keep `app.UseExceptionHandler()`. Handlers run in the order they were registered until one returns `true`. They are singletons, so don't inject scoped services into the constructor.

Since .NET 10, the middleware records no diagnostics for an exception a handler says it handled. If you need it in the logs, log it in the handler.

Don't copy `exception.Message` into `detail` for unexpected errors: messages can name tables, paths or hosts.

?> Two handlers are registered, `NotFoundHandler` first. It returns `false` for a `TimeoutException`. What happens?
- The request fails with no response
+ The next registered handler is tried
- The exception is thrown to the client
- `NotFoundHandler` is retried
hint: What does `false` say about who is responsible?
why: `false` means "not mine", so the middleware moves on to the next handler, and to the default response if none takes it.
