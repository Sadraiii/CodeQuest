using CodeQuest.Core.Game;
using static CodeQuest.Core.Localization.Lang;

namespace CodeQuest.Core.Coding;

/// <summary>What the Sage says, and which rung of the ladder it came from.</summary>
/// <param name="Text">Plain text; spans in backticks are code.</param>
public sealed record SageAdvice(SageRung Rung, string Text);

public enum SageRung
{
    /// <summary>A question about what the last submission actually did.</summary>
    Diagnosis = 1,

    /// <summary>One of the task's written hints.</summary>
    Hint = 2,

    /// <summary>Nothing left but the solution.</summary>
    Solution = 3,
}

/// <summary>
/// The Sage reads the learner's last submission and answers with a question that points at the
/// problem, never the fix: which line differs, what an error means, which input might break the code.
/// It runs entirely on the learner's own results, so it needs no AI service and works offline.
/// </summary>
public static class Sage
{
    private static readonly string[] PythonErrors =
        ["NameError", "TypeError", "ValueError", "IndexError", "KeyError", "ZeroDivisionError", "IndentationError", "SyntaxError", "EOFError", "AttributeError"];

    private static readonly string[] CSharpErrors =
        ["FormatException", "NullReferenceException", "IndexOutOfRangeException", "ArgumentOutOfRangeException", "KeyNotFoundException", "InvalidOperationException", "DivideByZeroException", "OverflowException"];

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
        var print = language == CodeLanguage.Python ? "print" : "Console.WriteLine";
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
        _ => T("The compiler says: {0}. What does it expect at that spot?", error.Message),
    };

    private static string RuntimeQuestion(string stderr, CodeLanguage language)
    {
        string Has(string name) => stderr.Contains(name, StringComparison.Ordinal) ? name : "";

        var kind = (language == CodeLanguage.Python ? PythonErrors : CSharpErrors).Select(Has).FirstOrDefault(k => k.Length > 0);

        return kind switch
        {
            "NameError" => T("Python doesn't know one of your names (NameError). Is it spelled the same everywhere, and is it defined before it's used?"),
            "TypeError" => T("Two values of different types met (TypeError). `input()` always gives you text: did you convert it before doing maths with it?"),
            "ValueError" => T("A conversion failed (ValueError). What exactly is in the text you're turning into a number? Spaces? Several numbers on one line?"),
            "IndexError" => T("You asked for a position that doesn't exist (IndexError). If a list has n items, what's the last valid index?"),
            "KeyError" => T("You looked up a key that isn't in the dictionary (KeyError). How could you check first, or give a default?"),
            "ZeroDivisionError" => T("Something was divided by zero. Which input makes that divisor zero, and what should happen then?"),
            "IndentationError" or "SyntaxError" => T("Python can't read part of your code. Look at the line in the error: is the indentation consistent, and does each `if`, `for` and `def` end with a colon?"),
            "EOFError" => T("Your program tried to read more input than there is (EOFError). How many lines does the example give, and how many times do you call `input()`?"),
            "AttributeError" => T("You used a method that this value doesn't have (AttributeError). What type is the value at that point?"),
            "FormatException" => T("A conversion failed (FormatException). What exactly is in the string you're parsing? Does it hold several numbers, or spaces?"),
            "NullReferenceException" => T("Something was null when you used it. `Console.ReadLine()` can return null: which value hasn't been set yet?"),
            "IndexOutOfRangeException" or "ArgumentOutOfRangeException" => T("You asked for a position that doesn't exist. If there are n items, what's the last valid index?"),
            "KeyNotFoundException" => T("You looked up a key that isn't in the dictionary. How could you check with `TryGetValue` or `ContainsKey` first?"),
            "InvalidOperationException" => T("An operation wasn't valid for the data. `First()`, `Single()` and `Max()` throw on an empty sequence: could yours be empty?"),
            "DivideByZeroException" => T("Something was divided by zero. Which input makes that divisor zero?"),
            "OverflowException" => T("A number got too big for its type. Would `long` or `checked` arithmetic help, or is a value wrong earlier?"),
            _ => T("Your program crashed on the first example. Read the last line of the error under the test: what does it say went wrong, and on which line?"),
        };
    }

    private static string OutputQuestion(string expected, string actual, int number, CodeLanguage language)
    {
        var print = language == CodeLanguage.Python ? "print" : "Console.WriteLine";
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
                var question = language == CodeLanguage.Python ? "input(\"...\")" : "Console.Write(\"...\")";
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
                return T("In test {0}, line {1} should be `{2}`, but yours is `{3}`. Which part of your code makes that line, and what does it do with this input?", number, i + 1, want[i], got[i]);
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
