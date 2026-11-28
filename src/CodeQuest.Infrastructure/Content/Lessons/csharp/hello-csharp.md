## Your first program

Create a console app with the .NET CLI and run it:

```bash
dotnet new console -o HelloQuest
cd HelloQuest
dotnet run
```

The template's `Program.cs` holds a single line:

```csharp
Console.WriteLine("Hello, World!");
```

That's a complete program. C# supports **top-level statements**: the compiler wraps the code in `Program.cs` in a generated `Main` method for you, so you don't need a class and `Main` to get started. Only **one** file in a project can have top-level statements.

?> Where does a .NET console app start running when it uses top-level statements?
- At the first class in the project
+ At the first statement in the file with top-level statements
- At a method you must name `Start`
- In `appsettings.json`
hint: The compiler generates an entry point for you. What does it wrap?
why: The compiler turns the top-level statements into the body of a generated `Main` method, so execution starts at the first one.

## Writing output

`Console.WriteLine` prints a value and then a new line, while `Console.Write` doesn't add the new line. **String interpolation** (a `$` before the quote) puts expressions inside `{}`:

```csharp
var hero = "Ada";
var xp = 1250;
Console.WriteLine($"{hero} has {xp} XP");    // Ada has 1250 XP
Console.WriteLine($"{xp:N0} XP");            // 1,250 XP (in an English culture)
Console.Write("No new line ");
Console.Write("here");
```

Statements end with a **semicolon**, and C# is case-sensitive: `console.writeline` won't compile.

?> What does `Console.Write("A"); Console.WriteLine("B"); Console.Write("C");` print?
- `A`, `B` and `C` on three lines
+ `AB` on one line, then `C` on the next
- `ABC` on one line
- `A` on one line, then `BC`
hint: Only one of the two methods adds a line break, and it adds it after its own text.
why: `Write` prints `A` with no line break, `WriteLine` prints `B` and then a line break, so `C` starts a new line.

## How a .NET program runs

When you run `dotnet run`, the SDK **builds** your project first. The C# compiler turns your code into **IL** (intermediate language), stored in a `.dll`. Then the .NET runtime loads it, and its **JIT compiler** turns the IL into machine code as methods are first called.

```text
Program.cs --(compile)--> HelloQuest.dll (IL) --(runtime + JIT)--> machine code
```

Compile errors stop the build, so nothing runs. Read them in the output: they include the file, the line and column, and a code such as `CS0103` that you can search for on learn.microsoft.com.

?> You misspell `Console` as `Consle`. What happens when you `dotnet run`?
- The program starts and crashes when it reaches that line
+ The build fails with a compile error, and nothing runs
- .NET corrects the spelling automatically
- The line is skipped
hint: Which step comes first: compiling or running?
why: C# is compiled before it runs. An unknown name is a compile error (CS0103), so the build fails and the program never starts.
