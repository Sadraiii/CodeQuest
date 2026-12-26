using CodeQuest.Core.Game;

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
            return "The first example comes out right. Would it work for any other input? Press Submit to try every test.";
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
            return "What should your program print for the first example? Press Run and compare its output with the example, line by line.";
        }

        if (last.Passed)
        {
            return "Every test passes. Could you explain each line to a friend? If so, you've really learned it.";
        }

        if (last.Status == RunStatus.Unavailable)
        {
            return "Your code couldn't run on this machine, so I can't see what it does. Read it through: what would it print for the first example?";
        }

        if (last.Status == RunStatus.CompileError && last.Compilation.FirstOrDefault(d => d.Severity == DiagnosticSeverity.Error) is { } error)
        {
            return $"Line {error.Line} doesn't compile yet. {CompileQuestion(error)}";
        }

        if (last.Status == RunStatus.CompileError && last.Message is { } refusal)
        {
            return $"{refusal} Which parts does the task really need?";
        }

        var failing = last.Tests.Where(t => !t.Passed).ToList();
        var visible = failing.FirstOrDefault(t => !t.Hidden);
        var test = visible ?? failing.FirstOrDefault();
        if (test is null)
        {
            return "Something stopped the tests from finishing. Press Run on the first example and read what it prints.";
        }

        switch (test.Status)
        {
            case RunStatus.TimedOut:
                return "Your program ran out of time. Does every loop have a way to stop? Check what changes on each pass, and whether you read more input than there is.";
            case RunStatus.MemoryLimit:
                return "Your program used too much memory. Is a list growing forever inside a loop?";
            case RunStatus.OutputLimit:
                return $"Your program printed far too much. Is a `{print}` inside a loop that never ends?";
            case RunStatus.RuntimeError when !test.Hidden:
                return RuntimeQuestion(test.Stderr, language);
            case RunStatus.RuntimeError:
                return "A hidden test made your program crash. Which input could break it: an empty line, a zero, a negative number, a single item?";
        }

        if (visible is null)
        {
            return "The examples pass, but a hidden test doesn't. What inputs haven't you tried? Think about zero, empty input, negatives, one item, repeats and ties.";
        }

        return OutputQuestion(visible.Expected ?? "", visible.Actual, visible.Number, language);
    }

    private static string CompileQuestion(CodeDiagnostic error) => error.Code switch
    {
        "CS0103" => $"The compiler says: {error.Message}. Is the name spelled exactly the same, capitals included, where you declared it? Was it declared before this line?",
        "CS1002" => "A statement isn't finished. What does every C# statement end with?",
        "CS1513" or "CS1026" or "CS1003" => $"The compiler says: {error.Message}. Count your brackets: does every `(` and `{{` have its partner?",
        "CS0029" or "CS0266" => $"The compiler says: {error.Message}. What type do you have on the right, and what type does the left side need? How could you convert it?",
        "CS0161" => "Not every path through your method returns a value. Which case falls through to the end without a `return`?",
        "CS0165" => $"The compiler says: {error.Message}. Is there a path where the variable is used before anything is put in it?",
        "CS1061" => $"The compiler says: {error.Message}. Is that the right type, and is the member name spelled right?",
        _ => $"The compiler says: {error.Message}. What does it expect at that spot?",
    };

    private static string RuntimeQuestion(string stderr, CodeLanguage language)
    {
        string Has(string name) => stderr.Contains(name, StringComparison.Ordinal) ? name : "";

        var kind = (language == CodeLanguage.Python ? PythonErrors : CSharpErrors).Select(Has).FirstOrDefault(k => k.Length > 0);

        return kind switch
        {
            "NameError" => "Python doesn't know one of your names (NameError). Is it spelled the same everywhere, and is it defined before it's used?",
            "TypeError" => "Two values of different types met (TypeError). `input()` always gives you text: did you convert it before doing maths with it?",
            "ValueError" => "A conversion failed (ValueError). What exactly is in the text you're turning into a number? Spaces? Several numbers on one line?",
            "IndexError" => "You asked for a position that doesn't exist (IndexError). If a list has n items, what's the last valid index?",
            "KeyError" => "You looked up a key that isn't in the dictionary (KeyError). How could you check first, or give a default?",
            "ZeroDivisionError" => "Something was divided by zero. Which input makes that divisor zero, and what should happen then?",
            "IndentationError" or "SyntaxError" => "Python can't read part of your code. Look at the line in the error: is the indentation consistent, and does each `if`, `for` and `def` end with a colon?",
            "EOFError" => "Your program tried to read more input than there is (EOFError). How many lines does the example give, and how many times do you call `input()`?",
            "AttributeError" => "You used a method that this value doesn't have (AttributeError). What type is the value at that point?",
            "FormatException" => "A conversion failed (FormatException). What exactly is in the string you're parsing? Does it hold several numbers, or spaces?",
            "NullReferenceException" => "Something was null when you used it. `Console.ReadLine()` can return null: which value hasn't been set yet?",
            "IndexOutOfRangeException" or "ArgumentOutOfRangeException" => "You asked for a position that doesn't exist. If there are n items, what's the last valid index?",
            "KeyNotFoundException" => "You looked up a key that isn't in the dictionary. How could you check with `TryGetValue` or `ContainsKey` first?",
            "InvalidOperationException" => "An operation wasn't valid for the data. `First()`, `Single()` and `Max()` throw on an empty sequence: could yours be empty?",
            "DivideByZeroException" => "Something was divided by zero. Which input makes that divisor zero?",
            "OverflowException" => "A number got too big for its type. Would `long` or `checked` arithmetic help, or is a value wrong earlier?",
            _ => "Your program crashed on the first example. Read the last line of the error under the test: what does it say went wrong, and on which line?",
        };
    }

    private static string OutputQuestion(string expected, string actual, int number, CodeLanguage language)
    {
        var print = language == CodeLanguage.Python ? "print" : "Console.WriteLine";
        var want = Lines(expected);
        var got = Lines(actual);

        if (got.Count == 0)
        {
            return $"Test {number} printed nothing at all. Does your code reach a `{print}`? Is it inside an `if` that never runs?";
        }

        if (string.Equals(string.Join('\n', want), string.Join('\n', got), StringComparison.OrdinalIgnoreCase))
        {
            return "So close: only capital letters differ. Compare your output with the expected one letter by letter.";
        }

        if (Squash(want) == Squash(got))
        {
            return "The words are right but the spacing isn't. Look at spaces and line breaks: what does `print` or `Console.WriteLine` add between values?";
        }

        // input("Name? ") prints its question too, and lands in front of the first line of real output.
        if (want.Count > 0 && want[0].Length > 0 && got[0].EndsWith(want[0], StringComparison.Ordinal))
        {
            var before = got[0][..^want[0].Length];
            if (before.Any(char.IsLetter) && !char.IsLetterOrDigit(before[^1]))
            {
                var question = language == CodeLanguage.Python ? "input(\"...\")" : "Console.Write(\"...\")";
                return $"Your answer is there, but `{before.Trim()}` comes before it. Does your code print a question, like `{question}`? The tests read everything you print, so what should be left out?";
            }
        }

        if (want.Count == got.Count && want.Order(StringComparer.Ordinal).SequenceEqual(got.Order(StringComparer.Ordinal)))
        {
            return "Every line is right, but in the wrong order. What decides the order the task asks for?";
        }

        for (var i = 0; i < Math.Min(want.Count, got.Count); i++)
        {
            if (want[i] != got[i])
            {
                return $"In test {number}, line {i + 1} should be `{want[i]}`, but yours is `{got[i]}`. Which part of your code makes that line, and what does it do with this input?";
            }
        }

        return got.Count < want.Count
            ? $"Test {number} expects {want.Count} lines and you printed {got.Count}. The next one should be `{want[got.Count]}`. What's missing after your last `{print}`?"
            : $"Test {number} expects {want.Count} lines, but you printed {got.Count}. Where does the extra `{got[want.Count]}` come from?";
    }

    private static List<string> Lines(string text) =>
        [.. text.Replace("\r\n", "\n", StringComparison.Ordinal).TrimEnd('\n', ' ').Split('\n').Select(l => l.TrimEnd()).Where((l, i) => l.Length > 0 || i > 0)];

    private static string Squash(IEnumerable<string> lines) =>
        string.Concat(string.Join(' ', lines).Where(c => !char.IsWhiteSpace(c)));
}
