## Exceptions are for the unexpected

An exception unwinds the call stack until a matching `catch` is found. That is the right tool when a method cannot keep its promise. It is the wrong tool for outcomes you expect every day, such as a user typing letters where a number belongs:

```csharp
foreach (string text in new[] { "42", "forty" })
{
    if (int.TryParse(text, out int gold))
    {
        Console.WriteLine($"{gold} gold");
    }
    else
    {
        Console.WriteLine($"Not a number: {text}");
    }
}
```

`TryParse`, `TryGetValue` and friends return `false` instead of throwing. When you must throw, pick the most precise type: `ArgumentNullException.ThrowIfNull(name)`, `ArgumentOutOfRangeException.ThrowIfNegative(amount)`, or `InvalidOperationException` for a call that is wrong in the object's current state.

?> A lookup by player name often finds nothing, and that is normal. What fits best?
- Throw a custom exception each time
+ A `Try...` method that returns `bool`
- Catch `Exception` around every lookup
- Return an exception object instead of the player
hint: How does `Dictionary` let you ask for a key that may be missing?
why: An expected miss is not exceptional. A `Try` method states that clearly and avoids the cost and noise of throwing.

## Catch narrowly, filter with `when`

Catch only what you can actually handle. `catch (Exception)` at a random depth turns a bug into silent wrong data. A `when` filter narrows further:

```csharp
foreach (int status in new[] { 404, 503 })
{
    try
    {
        throw new HttpRequestException("failed", null, (System.Net.HttpStatusCode)status);
    }
    catch (HttpRequestException e) when ((int?)e.StatusCode == 404)
    {
        Console.WriteLine("No such quest");
    }
    catch (HttpRequestException e)
    {
        Console.WriteLine($"Server trouble: {(int?)e.StatusCode}");
    }
}
// No such quest
// Server trouble: 503
```

If the filter is `false`, the `catch` is skipped as if it weren't there, and the search goes on with the stack still intact.

?> What happens when a `when` filter evaluates to `false`?
- The exception is swallowed
- The program ends immediately
+ That `catch` is skipped and the next matching one is considered
- The `try` block runs again
hint: The filter is part of deciding whether this handler matches.
why: A false filter means the clause doesn't match, so the runtime keeps searching the later clauses and then the callers.

## Rethrow without losing the trail

```csharp
try
{
    LoadSave();
}
catch (FormatException)
{
    Console.WriteLine("Save file is damaged");
    throw;              // keeps the original stack trace
}
```

`throw ex;` restarts the stack trace at that line and hides where the failure began. When you want to add meaning, wrap the original as the inner exception:

```csharp
class SaveCorruptException(string message, Exception inner) : Exception(message, inner);

// inside a catch (FormatException e) block:
throw new SaveCorruptException("Slot 1 cannot be read", e);
```

A custom exception is worth writing only if some caller will catch it specifically. A published library should also offer the usual `()`, `(string)` and `(string, Exception)` constructors.

?> Inside `catch (IOException ex)`, which line preserves the original stack trace?
- `throw ex;`
+ `throw;`
- `throw new IOException(ex.Message);`
- `return ex;`
hint: The bare form names no exception object.
why: `throw;` rethrows the exception currently being handled with its trace intact. `throw ex;` resets it, and a new exception without an inner one loses it altogether.

## `using` and `IDisposable`

The garbage collector reclaims memory, but not promptly your file handles, sockets or database connections. Types that own such things implement `IDisposable`, and `using` calls `Dispose` for you, also when an exception flies past:

```csharp
void Raid()
{
    using var map = new Resource("map");
    using var torch = new Resource("torch");
    throw new InvalidOperationException("ambush");
}

try { Raid(); }
catch (InvalidOperationException e) { Console.WriteLine(e.Message); }
// closed torch
// closed map
// ambush

class Resource(string name) : IDisposable
{
    public void Dispose() => Console.WriteLine($"closed {name}");
}
```

Disposal runs in reverse order of declaration, and it runs before the outer `catch` body.

?> Two `using var` declarations are made, first `a`, then `b`. Which is disposed first?
- `a`
+ `b`
- Both at once, in no defined order
- Neither, until the garbage collector runs
hint: Think of a stack: what went on last comes off first.
why: `using` declarations dispose in reverse order at the end of the scope, so something built on top of an earlier resource closes before it.

## `await using`, and what not to dispose

If closing means I/O, such as flushing a stream to disk, the type can implement `IAsyncDisposable`. Use `await using` so the thread isn't blocked:

```csharp
await using var file = new FileStream("log.txt", FileMode.Append);
await file.WriteAsync("quest done\n"u8.ToArray());
```

Dispose what **you** create and own. Don't dispose a service the DI container gave you; the container does that. And don't create and dispose an `HttpClient` for every request: connections linger and you can run out of ports. Reuse one, or get it from `IHttpClientFactory`.

?> A class receives a `DbContext` through its constructor from the DI container. Who should dispose it?
- The class, at the end of each method
- The class, in a finalizer
+ The container, when the scope ends
- Nobody, contexts are never disposed
hint: Who created it?
why: The container created the instance and tracks its lifetime. Disposing it yourself would break anyone else in the same scope who still uses it.
