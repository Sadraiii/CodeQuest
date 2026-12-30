## Methods as values

A **delegate** is a type that holds a reference to a method with a matching signature. You will rarely declare your own, because `Action<...>` (returns nothing) and `Func<..., TResult>` (returns the last type) cover most cases:

```csharp
Func<int, int, int> combine = Math.Max;
Action<string> shout = text => Console.WriteLine(text.ToUpper());

Console.WriteLine(combine(3, 8));   // 8
combine = (a, b) => a + b;
Console.WriteLine(combine(3, 8));   // 11
shout("ready");                     // READY
```

This lets you pass behaviour into a method, which is what `Where` and `Select` do with your lambdas. A delegate is often enough where a one-method interface would be ceremony.

?> What is `Func<string, int, bool>`?
- A method taking a `string` that returns an `int` and a `bool`
+ A method taking a `string` and an `int` that returns a `bool`
- A method taking a `bool` that returns a `string`
- A method taking three arguments that returns nothing
hint: In a `Func`, which type argument is the return type?
why: The last type argument of `Func` is the result. The ones before it are the parameters.

## Closures capture variables

A lambda that uses a local from the surrounding method **captures the variable**, not a copy of its value. That surprises people in `for` loops:

```csharp
var byFor = new List<Func<int>>();
for (int i = 0; i < 3; i++) { byFor.Add(() => i); }
Console.WriteLine(string.Join(",", byFor.Select(f => f())));       // 3,3,3

var byForeach = new List<Func<int>>();
foreach (int n in new[] { 0, 1, 2 }) { byForeach.Add(() => n); }
Console.WriteLine(string.Join(",", byForeach.Select(f => f())));   // 0,1,2
```

A `for` loop has one `i` for the whole loop, and it ends at 3. `foreach` gives every iteration its own variable. In a `for` loop, copy first: `int copy = i;` and capture `copy`.

?> What does this print?
```csharp
int gold = 10;
Func<int> read = () => gold;
gold = 25;
Console.WriteLine(read());
```
- `10`
+ `25`
- `0`
- It doesn't compile
look: 2
hint: Does the lambda remember the value 10, or the variable `gold`?
why: The lambda captures the variable, so it reads whatever `gold` holds when it is called.

## Multicast delegates

`+=` adds another method to a delegate. Calling it runs them all, in the order they were added:

```csharp
Action<string> announce = s => Console.WriteLine($"Scribe: {s}");
announce += s => Console.WriteLine($"Bard: {s}");
announce("dragon!");
// Scribe: dragon!
// Bard: dragon!
```

Two limits matter. A multicast delegate with a return value hands back only the **last** result. And if one method throws, the ones after it are not called. If every listener must run, loop over `GetInvocationList()` and catch each call yourself.

?> Three methods are subscribed and the second one throws. What happens to the third?
- It runs, then the exception reaches the caller
+ It doesn't run
- It runs twice
- The exception is swallowed and all three run
hint: The methods run one after another on the same call stack.
why: The exception leaves the delegate invocation immediately, so methods later in the list are never reached.

## Events

An `event` is a delegate with a fence around it. Outside code can only `+=` and `-=`; only the declaring class can raise it or replace its list:

```csharp
var gate = new Gate();
gate.Opened += (sender, e) => Console.WriteLine($"{e.Who} entered");
gate.Open("Ada");   // Ada entered

class OpenedEventArgs(string who) : EventArgs
{
    public string Who => who;
}

class Gate
{
    public event EventHandler<OpenedEventArgs>? Opened;

    public void Open(string who) => Opened?.Invoke(this, new OpenedEventArgs(who));
}
```

`?.Invoke` matters: an event with no subscribers is `null`. With a plain public delegate field, any caller could write `gate.Opened = null;` and silently drop everyone else.

?> Which of these does the compiler reject outside `Gate`?
- `gate.Opened += OnOpened;`
- `gate.Opened -= OnOpened;`
+ `gate.Opened = null;`
- `gate.Open("Ada");`
hint: An event only exposes two operators to outsiders.
why: Outside the declaring class an event allows `+=` and `-=` only. Assignment and invocation belong to the owner.

## Unsubscribing and leaks

A publisher holds a reference to every subscriber's handler. If the publisher outlives the subscriber (a static event, or a singleton service), the subscriber is never garbage collected and keeps reacting. Unsubscribe when you're done, usually in `Dispose`.

```csharp
Action? tick = null;
tick += () => Console.WriteLine("tick");
tick -= () => Console.WriteLine("tick");   // a different instance: removes nothing
tick?.Invoke();                            // tick

Action stop = () => Console.WriteLine("tock");
tick += stop;
tick -= stop;                              // same instance: removed
```

To remove a lambda, keep it in a variable and pass that same variable to `-=`.

Don't use an event when the sender needs an answer or must know that exactly one party handled it. A method call or an interface says that plainly. And avoid `async` lambdas as handlers unless they catch their own exceptions: they become `async void`.

?> Why can a long-lived publisher cause a memory leak?
- Events allocate unmanaged memory
+ It keeps a reference to each subscribed handler, and so to the subscriber
- The garbage collector ignores classes with events
- Every raise creates a new copy of the subscriber
hint: What does the publisher have to remember in order to call you later?
why: A handler for an instance method references its object. While the publisher is reachable, so is every subscriber that never unsubscribed.
