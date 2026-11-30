## Why async?

Some work means **waiting**: reading a file, calling a web API, querying a database. If a thread just sits blocked while it waits, it can't do anything else. In a web server that limits how many requests you can handle; in a UI it freezes the screen.

`async` and `await` let a method **pause while it waits** and give its thread back, then carry on when the result arrives:

```csharp
using var http = new HttpClient();

string page = await http.GetStringAsync("https://example.com");
Console.WriteLine(page.Length);
```

`GetStringAsync` returns a `Task<string>`: a promise of a string in the future. `await` waits for it without blocking the thread, then gives you the `string`.

?> Why should a web server use async for a slow database query?
- It makes the query itself run faster
+ The thread can serve other requests while the query waits
- It stops the query from failing
- It runs the query on the client instead
hint: The database does the work. What is the server's thread doing meanwhile?
why: Async doesn't speed up the query, but the thread isn't stuck waiting, so the same server can handle more requests at once.

## Writing async methods

Mark a method `async` and return `Task` (no result) or `Task<T>` (a result of type `T`). By convention, the name ends in `Async`:

```csharp
static async Task<int> LoadGoldAsync(string path)
{
    string text = await File.ReadAllTextAsync(path);
    return int.Parse(text);
}

int gold = await LoadGoldAsync("gold.txt");
```

Inside, you `return` a plain `int`; the compiler wraps it in the `Task<int>`. Async spreads upward: a caller that awaits must itself be async. Avoid `async void` except for event handlers, because the caller can't await it or catch its exceptions.

?> What should the return type of an async method be if it produces a `string`?
- `string`
- `async string`
+ `Task<string>`
- `void`
hint: The caller gets the result later, not right away.
why: An async method that produces a value returns `Task<T>`, here `Task<string>`. Callers `await` it to get the string.

## Running work at the same time

Awaiting one call after another runs them in sequence. To wait for several independent operations at once, start them all and use `Task.WhenAll`:

```csharp
Task<string> woods = http.GetStringAsync("https://example.com/woods");
Task<string> citadel = http.GetStringAsync("https://example.com/citadel");

string[] pages = await Task.WhenAll(woods, citadel);   // both downloads overlap
```

Don't block on tasks with `.Result` or `.Wait()`: it ties up the thread and can deadlock in some apps. Pass a `CancellationToken` to long operations so callers can cancel them.

?> Two independent downloads each take about 1 second. Roughly how long does `await Task.WhenAll(a, b)` take, if both tasks were started first?
- About 2 seconds
+ About 1 second
- About 0.5 seconds
- It depends on how many CPU cores you have
hint: Are the two downloads waiting one after the other, or at the same time?
why: Both requests are in flight together, so the total is roughly the slower of the two, about 1 second, not the sum.
