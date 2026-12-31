using CodeQuest.Core.Coding;
using CodeQuest.Core.Game;

namespace CodeQuest.Tests.Core;

public class LintTests
{
    private static SubmissionResult Result(RunStatus status, params TestResultView[] tests) =>
        new(false, status, null, [], tests, false, 1, false, GameOutcome.Empty);

    private static TestResultView Visible(string expected, string actual, RunStatus status = RunStatus.Success, string stderr = "") =>
        new(1, false, "3\n", expected, actual, false, status, stderr);

    private static string Python(SubmissionResult? result) => Lint.Diagnose(result, CodeLanguage.Python);

    [Fact]
    public void Before_any_attempt_it_suggests_comparing_with_the_first_example() =>
        Assert.Contains("first example", Python(null), StringComparison.Ordinal);

    [Fact]
    public void It_points_at_the_first_line_that_differs_without_giving_the_fix()
    {
        var advice = Python(Result(RunStatus.Success, Visible("3\n2\n1\nLiftoff!", "0\n1\n2\nLiftoff!")));

        Assert.Contains("line 1 should be `3`, but yours is `0`", advice, StringComparison.Ordinal);
        Assert.EndsWith("?", advice, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Unique: 3\nada", "unique: 3\nada", "capital letters")]
    [InlineData("a b", "ab", "spacing")]
    [InlineData("a\nb", "b\na", "wrong order")]
    [InlineData("a\nb\nc", "a\nb", "expects 3 lines and you printed 2")]
    [InlineData("a", "a\nb", "extra `b`")]
    [InlineData("a", "", "printed nothing")]
    public void It_names_the_kind_of_output_mistake(string expected, string actual, string clue) =>
        Assert.Contains(clue, Python(Result(RunStatus.Success, Visible(expected, actual))), StringComparison.Ordinal);

    [Fact]
    public void It_explains_runtime_errors_as_questions()
    {
        var crash = Visible("3", "", RunStatus.RuntimeError, "Traceback (most recent call last):\nTypeError: can only concatenate str (not \"int\") to str");

        Assert.Contains("`input()` always gives you text", Python(Result(RunStatus.RuntimeError, crash)), StringComparison.Ordinal);
        Assert.Contains("FormatException", Lint.Diagnose(Result(RunStatus.RuntimeError, Visible("3", "", RunStatus.RuntimeError, "Unhandled exception. System.FormatException: bad")), CodeLanguage.CSharp), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("CS1003", "Syntax error, ',' expected", "end with")]
    [InlineData("CS1003", "Syntax error, ']' expected", "brackets")]
    public void A_missing_semicolon_after_a_declaration_is_not_a_bracket_problem(string code, string message, string expected)
    {
        var compile = new SubmissionResult(false, RunStatus.CompileError, null,
            [new CodeDiagnostic(DiagnosticSeverity.Error, message, 1, 14, code)], [], false, 1, false, GameOutcome.Empty);

        Assert.Contains(expected, Lint.Diagnose(compile, CodeLanguage.CSharp), StringComparison.Ordinal);
    }

    [Fact]
    public void It_reads_compile_errors_and_time_outs()
    {
        var compile = new SubmissionResult(false, RunStatus.CompileError, null,
            [new CodeDiagnostic(DiagnosticSeverity.Error, "; expected", 4, 20, "CS1002")], [], false, 1, false, GameOutcome.Empty);

        Assert.Contains("Line 4", Lint.Diagnose(compile, CodeLanguage.CSharp), StringComparison.Ordinal);
        Assert.Contains("loop", Python(Result(RunStatus.Success, Visible("1", "", RunStatus.TimedOut))), StringComparison.Ordinal);
    }

    [Fact]
    public void When_only_a_hidden_test_fails_it_asks_about_edge_cases_and_reveals_nothing()
    {
        var hidden = new TestResultView(2, true, null, null, "", false, RunStatus.Success, "");
        var passing = new TestResultView(1, false, "3", "3", "3", true, RunStatus.Success, "");

        var advice = Python(Result(RunStatus.Success, passing, hidden));

        Assert.Contains("hidden test", advice, StringComparison.Ordinal);
        Assert.Contains("zero", advice, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Welcome, Ada!", "Name? Welcome, Ada!", true)]
    [InlineData("7", "17", false)]
    [InlineData("5", "-5", false)]
    public void It_spots_a_question_printed_in_front_of_the_answer(string expected, string actual, bool spotted) =>
        Assert.Equal(spotted, Python(Result(RunStatus.Success, Visible(expected, actual))).Contains("print a question", StringComparison.Ordinal));

    [Fact]
    public void It_reads_a_Run_as_well_as_a_Submit()
    {
        var example = new ChallengeTest("Ada\n", "Welcome, Ada!");
        static RunOutcome Run(RunStatus status, string stdout, string stderr = "") =>
            new(status, [], [new ExecutionResult(status, stdout, stderr, 0, TimeSpan.Zero, [])]);

        Assert.Contains("NameError", Lint.Diagnose(Run(RunStatus.RuntimeError, "", "NameError: name 'x' is not defined"), example, CodeLanguage.Python), StringComparison.Ordinal);
        Assert.Contains("capital letters", Lint.Diagnose(Run(RunStatus.Success, "welcome, ada!\n"), example, CodeLanguage.Python), StringComparison.Ordinal);
        Assert.Contains("Press Submit", Lint.Diagnose(Run(RunStatus.Success, "Welcome, Ada!\n"), example, CodeLanguage.Python), StringComparison.Ordinal);
    }

    [Fact]
    public void Code_that_was_refused_gets_the_reason()
    {
        var refused = new SubmissionResult(false, RunStatus.CompileError, "That's a lot of code!", [], [Visible("3", "", RunStatus.CompileError)], false, 1, false, GameOutcome.Empty);

        Assert.Contains("a lot of code", Python(refused), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("UnboundLocalError: cannot access local variable 'x' where it is not associated with a value", "UnboundLocalError")]
    [InlineData("TypeError: unsupported operand type(s) for +: 'NoneType' and 'int'", "end with `return`")]
    [InlineData("TypeError: f() missing 1 required positional argument: 'a'", "wrong number of values")]
    [InlineData("TypeError: 'int' object is not callable", "isn't a function")]
    [InlineData("TypeError: 'int' object is not subscriptable", "like a list")]
    [InlineData("TypeError: 'int' object is not iterable", "like a list")]
    [InlineData("TypeError: can only concatenate str (not \"int\") to str", "`input()` always gives you text")]
    [InlineData("ValueError: not enough values to unpack (expected 2, got 1)", "names and the number of values")]
    [InlineData("ValueError: invalid literal for int() with base 10: 'a'", "A conversion failed")]
    [InlineData("IndexError: list index out of range", "IndexError")]
    [InlineData("KeyError: 'ada'", "KeyError")]
    [InlineData("ZeroDivisionError: division by zero", "divided by zero")]
    [InlineData("TabError: inconsistent use of tabs and spaces in indentation", "TabError")]
    [InlineData("IndentationError: expected an indented block after 'if' statement on line 1", "IndentationError")]
    [InlineData("SyntaxError: '(' was never closed", "lost its partner")]
    [InlineData("SyntaxError: unmatched ')'", "lost its partner")]
    [InlineData("SyntaxError: unterminated string literal (detected at line 1)", "string never ends")]
    [InlineData("SyntaxError: expected ':'", "expected a colon")]
    [InlineData("SyntaxError: invalid syntax. Maybe you meant '==' or ':=' instead of '='?", "`=` where it can't be")]
    [InlineData("SyntaxError: invalid syntax", "can't read part")]
    [InlineData("EOFError: EOF when reading a line", "EOFError")]
    [InlineData("AttributeError: 'NoneType' object has no attribute 'pop'", "method on `None`")]
    [InlineData("AttributeError: 'str' object has no attribute 'push'", "value doesn't have")]
    [InlineData("RecursionError: maximum recursion depth exceeded", "kept calling itself")]
    [InlineData("ModuleNotFoundError: No module named 'nothing'", "`import` failed")]
    [InlineData("SomethingOdd: ?", "Read the last line")]
    public void It_asks_about_common_Python_errors(string line, string clue)
    {
        var crash = Visible("3", "", RunStatus.RuntimeError, $"Traceback (most recent call last):\n  File \"main.py\", line 1\n{line}\n");

        var advice = Python(Result(RunStatus.RuntimeError, crash));
        Assert.Contains(clue, advice, StringComparison.Ordinal);
        // A text without values isn't run through string.Format, so doubled braces would show as two.
        Assert.DoesNotContain("{{", advice, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Unhandled exception. System.FormatException: bad", "FormatException")]
    [InlineData("Unhandled exception. System.NullReferenceException: Object reference not set", "was null")]
    [InlineData("Unhandled exception. System.ArgumentNullException: Value cannot be null.", "was null")]
    [InlineData("Unhandled exception. System.IndexOutOfRangeException: Index was outside the bounds", "position that doesn't exist")]
    [InlineData("Unhandled exception. System.ArgumentOutOfRangeException: Index was out of range.", "position that doesn't exist")]
    [InlineData("Unhandled exception. System.Collections.Generic.KeyNotFoundException: The given key was not present", "TryGetValue")]
    [InlineData("Unhandled exception. System.InvalidOperationException: Collection was modified; enumeration operation may not execute.", "while a `foreach`")]
    [InlineData("Unhandled exception. System.InvalidOperationException: Sequence contains no elements", "empty sequence")]
    [InlineData("Unhandled exception. System.DivideByZeroException: Attempted to divide by zero.", "divided by zero")]
    [InlineData("Unhandled exception. System.OverflowException: Value was either too large", "too big")]
    [InlineData("Unhandled exception. System.InvalidCastException: Unable to cast", "cast it to")]
    [InlineData("Unhandled exception. System.ArgumentException: An item with the same key has already been added.", "already has that key")]
    [InlineData("Stack overflow.\nRepeat 100 times:", "until the stack ran out")]
    [InlineData("Unhandled exception. System.Exception: boom", "Read the last line")]
    public void It_asks_about_common_CSharp_errors(string stderr, string clue)
    {
        var crash = Visible("3", "", RunStatus.RuntimeError, stderr + "\n   at Program.Main()");

        Assert.Contains(clue, Lint.Diagnose(Result(RunStatus.RuntimeError, crash), CodeLanguage.CSharp), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("CS0246", "type name")]
    [InlineData("CS0019", "each side")]
    [InlineData("CS1503", "handing it")]
    [InlineData("CS7036", "how many do you pass")]
    [InlineData("CS1501", "how many do you pass")]
    [InlineData("CS0128", "already taken")]
    [InlineData("CS0136", "already taken")]
    [InlineData("CS0841", "declares it")]
    [InlineData("CS0120", "the class itself")]
    [InlineData("CS0117", "spelled right")]
    [InlineData("CS0200", "only be read")]
    [InlineData("CS0131", "left of your")]
    [InlineData("CS0664", "decimal point")]
    [InlineData("CS0127", "signature")]
    [InlineData("CS0126", "signature")]
    [InlineData("CS0139", "inside the loop")]
    [InlineData("CS1010", "quotes")]
    [InlineData("CS1012", "quotes")]
    [InlineData("CS1039", "quotes")]
    public void It_asks_about_common_compile_errors(string code, string clue)
    {
        var compile = new SubmissionResult(false, RunStatus.CompileError, null,
            [new CodeDiagnostic(DiagnosticSeverity.Error, "message", 1, 1, code)], [], false, 1, false, GameOutcome.Empty);

        Assert.Contains(clue, Lint.Diagnose(compile, CodeLanguage.CSharp), StringComparison.Ordinal);
    }
}
