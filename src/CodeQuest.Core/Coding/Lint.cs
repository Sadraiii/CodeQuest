using System.Text.RegularExpressions;
using CodeQuest.Core.Game;
using static CodeQuest.Core.Localization.Lang;

namespace CodeQuest.Core.Coding;

/// <summary>What Lint says, and which rung of the ladder it came from.</summary>
/// <param name="Text">Plain text; spans in backticks are code.</param>
public sealed record LintAdvice(LintRung Rung, string Text);

public enum LintRung
{
    /// <summary>A question about what the last submission actually did.</summary>
    Diagnosis = 1,

    /// <summary>One of the task's written hints.</summary>
    Hint = 2,

    /// <summary>Nothing left but the solution.</summary>
    Solution = 3,
}

/// <summary>
/// Lint reads the learner's last submission and answers with a question that points at the
/// problem, never the fix: which line differs, what an error means, which input might break the code.
/// It runs entirely on the learner's own results, so it needs no AI service and works offline.
/// </summary>
public static class Lint
{
    /// <summary>Reads a Run on the task's first example, by treating it as a submission with that one test.</summary>
    public static string Diagnose(RunOutcome run, ChallengeTest? example, CodeLanguage language)
    {
        ArgumentNullException.ThrowIfNull(run);

        var result = run.Runs.Count > 0 ? run.Runs[0] : null;
        var passed = result is { Status: RunStatus.Success } && example is not null && ChallengeRules.OutputMatches(example.ExpectedOutput, result.Stdout);
        if (passed)
        {
            return T("The first example comes out right. Would it work for any other input? Press Submit to try every test.");
        }

        IReadOnlyList<TestResultView> tests = result is null || example is null
            ? []
            : [new(1, false, example.Input, example.ExpectedOutput, result.Stdout, false, result.Status, result.Stderr)];
        return Diagnose(new SubmissionResult(false, run.Status, run.Message, run.Compilation, tests, false, 0, false, GameOutcome.Empty), language);
    }

    public static string Diagnose(SubmissionResult? last, CodeLanguage language)
    {
        var print = language.PrintCall();
        if (last is null)
        {
            return T("What should your program print for the first example? Press Run and compare its output with the example, line by line.");
        }

        if (last.Passed)
        {
            return T("Every test passes. Could you explain each line to a friend? If so, you've really learned it.");
        }

        if (last.Status == RunStatus.Unavailable)
        {
            return T("Your code couldn't run on this machine, so I can't see what it does. Read it through: what would it print for the first example?");
        }

        if (last.Status == RunStatus.CompileError && last.Compilation.FirstOrDefault(d => d.Severity == DiagnosticSeverity.Error) is { } error)
        {
            return T("Line {0} doesn't compile yet. {1}", error.Line, CompileQuestion(error));
        }

        if (last.Status == RunStatus.CompileError && last.Message is { } refusal)
        {
            return T("{0} Which parts does the task really need?", refusal);
        }

        var failing = last.Tests.Where(t => !t.Passed).ToList();
        var visible = failing.FirstOrDefault(t => !t.Hidden);
        var test = visible ?? failing.FirstOrDefault();
        if (test is null)
        {
            return T("Something stopped the tests from finishing. Press Run on the first example and read what it prints.");
        }

        switch (test.Status)
        {
            case RunStatus.TimedOut:
                return T("Your program ran out of time. Does every loop have a way to stop? Check what changes on each pass, and whether you read more input than there is.");
            case RunStatus.MemoryLimit:
                return T("Your program used too much memory. Is a list growing forever inside a loop?");
            case RunStatus.OutputLimit:
                return T("Your program printed far too much. Is a `{0}` inside a loop that never ends?", print);
            case RunStatus.RuntimeError when !test.Hidden:
                return RuntimeQuestion(test.Stderr, language);
            case RunStatus.RuntimeError:
                return T("A hidden test made your program crash. Which input could break it: an empty line, a zero, a negative number, a single item?");
        }

        if (visible is null)
        {
            return T("The examples pass, but a hidden test doesn't. What inputs haven't you tried? Think about zero, empty input, negatives, one item, repeats and ties.");
        }

        return OutputQuestion(visible.Expected ?? "", visible.Actual, visible.Number, language);
    }

    private static string CompileQuestion(CodeDiagnostic error) => error.Code switch
    {
        "CS0103" => T("The compiler says: {0}. Is the name spelled exactly the same, capitals included, where you declared it? Was it declared before this line?", error.Message),
        // After "var total = 0" without a semicolon the compiler expects a comma: another variable could follow.
        "CS1003" when error.Message.Contains("','", StringComparison.Ordinal) => T("A statement isn't finished. What does every C# statement end with?"),
        "CS1002" => T("A statement isn't finished. What does every C# statement end with?"),
        "CS1513" or "CS1026" or "CS1003" => T("The compiler says: {0}. Count your brackets: does every `(` and `{{` have its partner?", error.Message),
        "CS0029" or "CS0266" => T("The compiler says: {0}. What type do you have on the right, and what type does the left side need? How could you convert it?", error.Message),
        "CS0161" => T("Not every path through your method returns a value. Which case falls through to the end without a `return`?"),
        "CS0165" => T("The compiler says: {0}. Is there a path where the variable is used before anything is put in it?", error.Message),
        "CS1061" => T("The compiler says: {0}. Is that the right type, and is the member name spelled right?", error.Message),
        "CS0246" => T("The compiler says: {0}. Is the type name spelled right, capitals included? Is a `using` line missing at the top?", error.Message),
        "CS0019" => T("The compiler says: {0}. What type is on each side of the operator? Is one of them still a string?", error.Message),
        "CS1503" => T("The compiler says: {0}. What type does the method ask for, and what are you handing it?", error.Message),
        "CS7036" or "CS1501" => T("The compiler says: {0}. How many values does the method ask for, and how many do you pass?", error.Message),
        "CS0128" or "CS0136" => T("The compiler says: {0}. The name is already taken. Did you mean to change the old variable, or do you need a new name?", error.Message),
        "CS0841" => T("The compiler says: {0}. Which line declares it, and does that come before the line that uses it?", error.Message),
        "CS0120" => T("The compiler says: {0}. Does the member belong to the class itself or to an object? What would have to be `static`, or be created with `new`?", error.Message),
        "CS0117" => T("The compiler says: {0}. Is the member spelled right, capitals included, and does it belong to that type?", error.Message),
        "CS0200" => T("The compiler says: {0}. That property can only be read. Where could its value be set instead?", error.Message),
        "CS0131" => T("The compiler says: {0}. What is on the left of your `=`? Did you mean to compare with `==`?", error.Message),
        "CS0664" => T("The compiler says: {0}. A number with a decimal point is a `double`. Which suffix makes it the type you declared?", error.Message),
        "CS0127" or "CS0126" => T("The compiler says: {0}. What does the method's signature promise to return: a value, or nothing (`void`)?", error.Message),
        "CS0139" => T("The compiler says: {0}. Is that `break` or `continue` really inside the loop? Count your braces.", error.Message),
        "CS1010" or "CS1012" or "CS1039" => T("The compiler says: {0}. Check your quotes: `\"text\"` is a string, `'a'` is one character, and each needs a closing mark.", error.Message),
        _ => T("The compiler says: {0}. What does it expect at that spot?", error.Message),
    };

    private static string RuntimeQuestion(string stderr, CodeLanguage language) => language switch
    {
        CodeLanguage.Python => PythonQuestion(stderr),
        CodeLanguage.CSharp => CSharpQuestion(stderr),
        _ => ScriptQuestion(stderr),
    };

    private static readonly Regex ScriptError = new(@"^(?<kind>\w*Error): (?<message>.*?)\r?$", RegexOptions.Multiline | RegexOptions.ExplicitCapture);

    private static string ScriptQuestion(string stderr)
    {
        var error = ScriptError.Match(stderr);
        var message = error.Groups["message"].Value;
        bool Says(string part) => message.Contains(part, StringComparison.OrdinalIgnoreCase);

        return error.Groups["kind"].Value switch
        {
            "ReferenceError" => T("JavaScript doesn't know one of your names (ReferenceError). Is it spelled the same everywhere, capitals included, and declared before this line?"),
            "TypeError" when Says("undefined") || Says("null") => T("Something was `undefined` or `null` when you used it (TypeError). Which value was it, and where should it have been set?"),
            "TypeError" when Says("not a function") => T("You put `()` after something that isn't a function (TypeError). Is the method name right for that type of value?"),
            "TypeError" when Says("constant") => T("You assigned to a `const` a second time (TypeError). Should it be `let`, or do you need a new name?"),
            "SyntaxError" => T("JavaScript can't read part of your code (SyntaxError). Does every bracket and quote have its partner?"),
            "RangeError" when Says("call stack") => T("A function kept calling itself (RangeError). Which case should stop it, and does every call get closer to that case?"),
            _ => Unknown(),
        };
    }

    /// <summary>The last "SomethingError: message" line of a traceback is the error that ended the program.</summary>
    private static readonly Regex PythonError = new(@"^(?<kind>\w+(Error|Exception))(: (?<message>.*?))?\r?$", RegexOptions.Multiline | RegexOptions.ExplicitCapture);

    private static readonly Regex CSharpError = new(@"Unhandled exception\. (\w+\.)*(?<kind>\w+Exception)(: (?<message>.*?))?\r?$", RegexOptions.Multiline | RegexOptions.ExplicitCapture);

    private static string PythonQuestion(string stderr)
    {
        var error = PythonError.Matches(stderr).LastOrDefault();
        var message = error?.Groups["message"].Value ?? "";
        bool Says(string part) => message.Contains(part, StringComparison.Ordinal);

        return error?.Groups["kind"].Value switch
        {
            "UnboundLocalError" => T("A function uses a name before giving it a value (UnboundLocalError). Assigning to a name anywhere in a function makes it local. Should it be a parameter, or returned?"),
            "NameError" => T("Python doesn't know one of your names (NameError). Is it spelled the same everywhere, and is it defined before it's used?"),
            "TypeError" when Says("NoneType") => T("Something is `None` where you expected a value (TypeError). Which function did it come from, and does every path in it end with `return`?"),
            "TypeError" when Says("positional argument") || Says("keyword argument") => T("A function got the wrong number of values (TypeError). Compare its `def` line with the line that calls it."),
            "TypeError" when Says("not callable") => T("You put `()` after something that isn't a function (TypeError). Did a variable take a function's name, like `list` or `sum`?"),
            "TypeError" when Says("not subscriptable") || Says("not iterable") => T("You treated a single value like a list (TypeError). What type is it at that point?"),
            "TypeError" => T("Two values of different types met (TypeError). `input()` always gives you text: did you convert it before doing maths with it?"),
            "ValueError" when Says("unpack") => T("The number of names and the number of values don't match (ValueError). What does the line split into?"),
            "ValueError" => T("A conversion failed (ValueError). What exactly is in the text you're turning into a number? Spaces? Several numbers on one line?"),
            "IndexError" => T("You asked for a position that doesn't exist (IndexError). If a list has n items, what's the last valid index?"),
            "KeyError" => T("You looked up a key that isn't in the dictionary (KeyError). How could you check first, or give a default?"),
            "ZeroDivisionError" => T("Something was divided by zero. Which input makes that divisor zero, and what should happen then?"),
            "TabError" => T("Tabs and spaces are mixed in your indentation (TabError). Can you indent every line with spaces only?"),
            "IndentationError" => T("The indentation is off (IndentationError). Look at the line in the error: which block should it belong to?"),
            "SyntaxError" when Says("was never closed") || Says("unmatched") || Says("does not match") => T("A bracket has lost its partner (SyntaxError). Count the `(`, `[` and `{` around the line in the error."),
            "SyntaxError" when Says("unterminated") => T("A string never ends (SyntaxError). Does every opening quote have a matching one on the same line?"),
            "SyntaxError" when Says("expected ':'") => T("Python expected a colon (SyntaxError). Which lines open a block, and do they all end with one?"),
            "SyntaxError" when Says("'=='") || Says("cannot assign") => T("Python found `=` where it can't be (SyntaxError). Are you storing a value, or comparing two?"),
            "SyntaxError" => T("Python can't read part of your code. Look at the line in the error: is the indentation consistent, and does each `if`, `for` and `def` end with a colon?"),
            "EOFError" => T("Your program tried to read more input than there is (EOFError). How many lines does the example give, and how many times do you call `input()`?"),
            "AttributeError" when Says("'NoneType'") => T("You called a method on `None` (AttributeError). Methods like `sort()` and `append()` change the list and return nothing: did you assign their result?"),
            "AttributeError" => T("You used a method that this value doesn't have (AttributeError). What type is the value at that point?"),
            "RecursionError" => T("A function kept calling itself (RecursionError). Which case should stop it, and does every call get closer to that case?"),
            "ModuleNotFoundError" or "ImportError" => T("An `import` failed. Is the name spelled right? The tasks only need Python's own modules."),
            _ => Unknown(),
        };
    }

    private static string CSharpQuestion(string stderr)
    {
        // The runtime ends the process itself here, without the usual "Unhandled exception" line.
        if (stderr.Contains("Stack overflow", StringComparison.Ordinal))
        {
            return T("A method kept calling itself until the stack ran out. Which case should stop it, and does every call get closer to that case?");
        }

        var error = CSharpError.Match(stderr);
        var message = error.Groups["message"].Value;

        return error.Groups["kind"].Value switch
        {
            "FormatException" => T("A conversion failed (FormatException). What exactly is in the string you're parsing? Does it hold several numbers, or spaces?"),
            "NullReferenceException" or "ArgumentNullException" => T("Something was null when you used it. `Console.ReadLine()` can return null: which value hasn't been set yet?"),
            "IndexOutOfRangeException" or "ArgumentOutOfRangeException" => T("You asked for a position that doesn't exist. If there are n items, what's the last valid index?"),
            "KeyNotFoundException" => T("You looked up a key that isn't in the dictionary. How could you check with `TryGetValue` or `ContainsKey` first?"),
            "InvalidOperationException" when message.Contains("Collection was modified", StringComparison.Ordinal) => T("You changed a list while a `foreach` was walking it. Could you loop over a copy, or collect the changes first?"),
            "InvalidOperationException" => T("An operation wasn't valid for the data. `First()`, `Single()` and `Max()` throw on an empty sequence: could yours be empty?"),
            "DivideByZeroException" => T("Something was divided by zero. Which input makes that divisor zero?"),
            "OverflowException" => T("A number got too big for its type. Would `long` or `checked` arithmetic help, or is a value wrong earlier?"),
            "InvalidCastException" => T("A value couldn't be turned into the type you cast it to. What is it really at that point?"),
            "ArgumentException" when message.Contains("same key", StringComparison.Ordinal) => T("A dictionary already has that key. Did you mean to update it, or to check before adding?"),
            _ => Unknown(),
        };
    }

    private static string Unknown() =>
        T("Your program crashed on the first example. Read the last line of the error under the test: what does it say went wrong, and on which line?");

    private static string OutputQuestion(string expected, string actual, int number, CodeLanguage language)
    {
        var print = language.PrintCall();
        var want = Lines(expected);
        var got = Lines(actual);

        if (got.Count == 0)
        {
            return T("Test {0} printed nothing at all. Does your code reach a `{1}`? Is it inside an `if` that never runs?", number, print);
        }

        if (string.Equals(string.Join('\n', want), string.Join('\n', got), StringComparison.OrdinalIgnoreCase))
        {
            return T("So close: only capital letters differ. Compare your output with the expected one letter by letter.");
        }

        if (Squash(want) == Squash(got))
        {
            return T("The words are right but the spacing isn't. Look at spaces and line breaks: what does `print` or `Console.WriteLine` add between values?");
        }

        // input("Name? ") prints its question too, and lands in front of the first line of real output.
        if (want.Count > 0 && want[0].Length > 0 && got[0].EndsWith(want[0], StringComparison.Ordinal))
        {
            var before = got[0][..^want[0].Length];
            if (before.Any(char.IsLetter) && !char.IsLetterOrDigit(before[^1]))
            {
                var question = language == CodeLanguage.Python ? "input(\"...\")" : language == CodeLanguage.CSharp ? "Console.Write(\"...\")" : "console.log(\"...\")";
                return T("Your answer is there, but `{0}` comes before it. Does your code print a question, like `{1}`? The tests read everything you print, so what should be left out?", before.Trim(), question);
            }
        }

        if (want.Count == got.Count && want.Order(StringComparer.Ordinal).SequenceEqual(got.Order(StringComparer.Ordinal)))
        {
            return T("Every line is right, but in the wrong order. What decides the order the task asks for?");
        }

        for (var i = 0; i < Math.Min(want.Count, got.Count); i++)
        {
            if (want[i] != got[i])
            {
                return T("In test {0}, line {1} should be `{2}`, but yours is `{3}`. Which part of your code makes that line?", number, i + 1, want[i], got[i]);
            }
        }

        return got.Count < want.Count
            ? T("Test {0} expects {1} lines and you printed {2}. The next one should be `{3}`. What's missing after your last `{4}`?", number, want.Count, got.Count, want[got.Count], print)
            : T("Test {0} expects {1} lines, but you printed {2}. Where does the extra `{3}` come from?", number, want.Count, got.Count, got[want.Count]);
    }

    private static List<string> Lines(string text) =>
        [.. text.Replace("\r\n", "\n", StringComparison.Ordinal).TrimEnd('\n', ' ').Split('\n').Select(l => l.TrimEnd()).Where((l, i) => l.Length > 0 || i > 0)];

    private static string Squash(IEnumerable<string> lines) =>
        string.Concat(string.Join(' ', lines).Where(c => !char.IsWhiteSpace(c)));
}
