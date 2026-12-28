## A first test

xUnit.net is a common test framework for .NET. Its current package line is called `xunit.v3`, and new projects come from its templates:

```bash
dotnet new install xunit.v3.templates
dotnet new xunit3 -o Game.Tests
dotnet test
```

A `[Fact]` is one test. Arrange the objects, act once, then assert:

```csharp
public class Purse
{
    public int Gold { get; private set; }
    public void Earn(int amount) => Gold += amount;
}

public class PurseTests
{
    [Fact]
    public void Earning_adds_to_the_balance()
    {
        var purse = new Purse();

        purse.Earn(5);
        purse.Earn(7);

        Assert.Equal(12, purse.Gold);
    }
}
```

The expected value goes first in `Assert.Equal`; swap them and the failure message lies to you. Name the test after the behaviour, so a red test explains itself.

?> In `Assert.Equal(12, purse.Gold)`, what is `12`?
- The actual value
+ The expected value
- A tolerance
- The number of retries
hint: The order matters for the failure message.
why: xUnit's signature is `Assert.Equal(expected, actual)`. Reversing them still passes or fails the same, but reports the values the wrong way round.

## Theories: one test, many rows

A `[Theory]` runs once per `[InlineData]` row, and each row passes or fails on its own:

```csharp
public class DamageTests
{
    [Theory]
    [InlineData(10, 3, 7)]
    [InlineData(5, 5, 0)]
    [InlineData(2, 9, 0)]
    public void Armour_never_heals(int hit, int armour, int expected) =>
        Assert.Equal(expected, Math.Max(0, hit - armour));
}
```

Choose rows at the edges: equal values, zero, one past the limit. Ten rows from the middle of the range test the same path ten times. Don't compute `expected` with the same formula as the code under test, or the test agrees with the bug.

?> A theory has three `[InlineData]` rows and the second fails. What is reported?
- The whole theory fails and row 3 is skipped
+ Rows 1 and 3 pass, row 2 fails
- Only the first row runs
- It doesn't compile
hint: Is each row its own test case?
why: Every data row is a separate test case, so one failure doesn't stop the others.

## Fresh state for every test

xUnit creates a **new instance of the test class for every test**. The constructor is the setup; implement `IDisposable` or `IAsyncLifetime` for teardown. Fields are never shared by accident:

```csharp
public class QueueTests
{
    private readonly Queue<string> quests = new(["rats"]);

    [Fact]
    public void Dequeue_empties_it() { quests.Dequeue(); Assert.Empty(quests); }

    [Fact]
    public void Starts_with_one_quest() => Assert.Single(quests);
}
```

Both pass, in any order. When setup is expensive, such as starting a database, share it with `IClassFixture<T>`. Then you are responsible for tests not leaving data behind.

?> Test A clears a list field that test B reads. Both are instance fields set in the constructor. Does A affect B?
- Yes, if A runs first
+ No, each test gets its own instance
- Only when run in the same file
- Yes, fields are static in test classes
hint: How many objects of the test class are created for two tests?
why: Each test runs on a fresh instance, so the constructor rebuilds the fields every time.

## Exceptions and async

```csharp
static void Spend(int amount) =>
    ArgumentOutOfRangeException.ThrowIfNegative(amount);

[Fact]
public void Negative_amounts_are_rejected() =>
    Assert.Throws<ArgumentOutOfRangeException>(() => Spend(-1));

[Fact]
public async Task Loading_a_missing_file_fails() =>
    await Assert.ThrowsAsync<FileNotFoundException>(
        () => File.ReadAllTextAsync("missing.sav", TestContext.Current.CancellationToken));
```

`Assert.Throws<T>` wants exactly `T`; a subclass fails it. Use `Assert.ThrowsAny<T>` to accept derived types. Async tests return `Task`, and `ThrowsAsync` must be awaited, or the test can pass before the assertion has run. `TestContext.Current.CancellationToken` lets a cancelled or timed out run stop your work.

?> Code throws `ArgumentNullException`. What does `Assert.Throws<ArgumentException>` do?
- Passes, because it is a subclass
+ Fails, because the type isn't exactly `ArgumentException`
- Fails to compile
- Passes with a warning
hint: `Throws` and `ThrowsAny` differ in one thing.
why: `Throws` checks the exact type. `ThrowsAny<ArgumentException>` would accept the derived `ArgumentNullException`.

## Control what you can't control

A test that reads the real clock or the network fails on some mornings and not others. Depend on an abstraction and pass a fake. For time, .NET ships `TimeProvider`:

```csharp
class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}

class Shop(TimeProvider clock)
{
    public bool IsWeekend() =>
        clock.GetUtcNow().DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
}
```

In the app, pass `TimeProvider.System`; in a test, `new FixedClock(...)`.

Don't mock everything. Plain calculations and records should be used as they are. A test that only checks which internal method was called breaks on every refactor and proves little.

?> Why inject `TimeProvider` instead of reading `DateTime.UtcNow`?
- It is more precise
+ A test can fix the time and get the same result every run
- `DateTime.UtcNow` is deprecated
- It makes the code run faster
hint: What happens to a weekend check when the test runs on a Tuesday?
why: A replaceable clock makes time an input, so the behaviour for any moment can be tested deterministically.
