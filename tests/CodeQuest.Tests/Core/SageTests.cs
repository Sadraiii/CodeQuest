using CodeQuest.Core.Coding;
using CodeQuest.Core.Game;

namespace CodeQuest.Tests.Core;

public class SageTests
{
    private static SubmissionResult Result(RunStatus status, params TestResultView[] tests) =>
        new(false, status, null, [], tests, false, 1, false, GameOutcome.Empty);

    private static TestResultView Visible(string expected, string actual, RunStatus status = RunStatus.Success, string stderr = "") =>
        new(1, false, "3\n", expected, actual, false, status, stderr);

    private static string Python(SubmissionResult? result) => Sage.Diagnose(result, CodeLanguage.Python);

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
        Assert.Contains("FormatException", Sage.Diagnose(Result(RunStatus.RuntimeError, Visible("3", "", RunStatus.RuntimeError, "Unhandled exception. System.FormatException: bad")), CodeLanguage.CSharp), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("CS1003", "Syntax error, ',' expected", "end with")]
    [InlineData("CS1003", "Syntax error, ']' expected", "brackets")]
    public void A_missing_semicolon_after_a_declaration_is_not_a_bracket_problem(string code, string message, string expected)
    {
        var compile = new SubmissionResult(false, RunStatus.CompileError, null,
            [new CodeDiagnostic(DiagnosticSeverity.Error, message, 1, 14, code)], [], false, 1, false, GameOutcome.Empty);

        Assert.Contains(expected, Sage.Diagnose(compile, CodeLanguage.CSharp), StringComparison.Ordinal);
    }

    [Fact]
    public void It_reads_compile_errors_and_time_outs()
    {
        var compile = new SubmissionResult(false, RunStatus.CompileError, null,
            [new CodeDiagnostic(DiagnosticSeverity.Error, "; expected", 4, 20, "CS1002")], [], false, 1, false, GameOutcome.Empty);

        Assert.Contains("Line 4", Sage.Diagnose(compile, CodeLanguage.CSharp), StringComparison.Ordinal);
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

        Assert.Contains("NameError", Sage.Diagnose(Run(RunStatus.RuntimeError, "", "NameError: name 'x' is not defined"), example, CodeLanguage.Python), StringComparison.Ordinal);
        Assert.Contains("capital letters", Sage.Diagnose(Run(RunStatus.Success, "welcome, ada!\n"), example, CodeLanguage.Python), StringComparison.Ordinal);
        Assert.Contains("Press Submit", Sage.Diagnose(Run(RunStatus.Success, "Welcome, Ada!\n"), example, CodeLanguage.Python), StringComparison.Ordinal);
    }

    [Fact]
    public void Code_that_was_refused_gets_the_reason()
    {
        var refused = new SubmissionResult(false, RunStatus.CompileError, "That's a lot of code!", [], [Visible("3", "", RunStatus.CompileError)], false, 1, false, GameOutcome.Empty);

        Assert.Contains("a lot of code", Python(refused), StringComparison.Ordinal);
    }
}
