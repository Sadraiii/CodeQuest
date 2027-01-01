using System.Diagnostics;
using CodeQuest.Core.Coding;
using CodeQuest.Sandbox;
using Microsoft.Extensions.Options;

namespace CodeQuest.Tests.Sandbox;

/// <summary>
/// Runs real programs. Python tests are skipped on machines without Python 3; C# runs on the .NET
/// runtime that runs the tests, so it's always available.
/// </summary>
public sealed class CodeRunnerTests : IDisposable
{
    // Room for a busy machine, which can spend seconds just starting Python. Programs that are meant to run
    // out of time use the brief runner.
    private readonly CodeRunner runner = new(Options.Create(new SandboxOptions { TimeoutSeconds = 10, MemoryLimitMb = 200, MaxOutputChars = 2_000 }));
    private readonly CodeRunner brief = new(Options.Create(new SandboxOptions { TimeoutSeconds = 3, MemoryLimitMb = 200, MaxOutputChars = 2_000 }));

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public void Dispose()
    {
        runner.Dispose();
        brief.Dispose();
    }

    private async Task RequirePythonAsync()
    {
        var python = (await runner.GetRuntimesAsync(Ct)).Single(r => r.Language == CodeLanguage.Python);
        Assert.SkipUnless(python.Available, python.Description);
    }

    private async Task<ExecutionResult> RunOnceAsync(CodeLanguage language, string code, string input = "", CodeRunner? on = null)
    {
        var outcome = await (on ?? runner).RunAsync(language, code, [input], Ct);
        return Assert.Single(outcome.Runs);
    }

    [Fact]
    public async Task Python_programs_can_be_several_files()
    {
        await RequirePythonAsync();
        SourceFile[] files =
        [
            new("main.py", "import greeter\nprint(greeter.hi(open('name.txt').read()))"),
            new("greeter.py", "def hi(name):\n    return f'Hi {name}!'"),
            new("name.txt", "Ada"),
        ];

        var run = Assert.Single((await runner.RunAsync(CodeLanguage.Python, files, [""], Ct)).Runs);
        Assert.Equal("Hi Ada!", run.Stdout.Trim());

        files[1] = new("greeter.py", "def hi(name):\n    raise ValueError(name)");
        var failed = Assert.Single((await runner.RunAsync(CodeLanguage.Python, files, [""], Ct)).Runs);
        var error = Assert.Single(failed.Diagnostics);
        Assert.Equal(("greeter.py", 2), (error.File, error.Line));
    }

    [Fact]
    public async Task CSharp_programs_can_be_several_files()
    {
        SourceFile[] files =
        [
            new("Program.cs", "Console.WriteLine(Greeter.Hi(File.ReadAllText(\"name.txt\")));"),
            new("Greeter.cs", "static class Greeter { public static string Hi(string name) => $\"Hi {name}!\"; }"),
            new("name.txt", "Ada"),
        ];

        var run = Assert.Single((await runner.RunAsync(CodeLanguage.CSharp, files, [""], Ct)).Runs);
        Assert.Equal("Hi Ada!", run.Stdout.Trim());

        files[1] = new("Greeter.cs", "static class Greeter { public static string Hi(string name) => nmae; }");
        var broken = await runner.RunAsync(CodeLanguage.CSharp, files, [""], Ct);
        Assert.Equal(RunStatus.CompileError, broken.Status);
        Assert.Equal("Greeter.cs", Assert.Single(broken.Compilation).File);
    }

    [Theory]
    [InlineData("../escape.py")]
    [InlineData("folder/file.py")]
    [InlineData(".hidden")]
    [InlineData("MAIN.py")]
    public async Task File_names_that_could_leave_the_folder_or_clash_are_refused(string name)
    {
        var outcome = await runner.RunAsync(CodeLanguage.Python, [new("main.py", "print(1)"), new(name, "")], [""], Ct);

        Assert.Equal(RunStatus.CompileError, outcome.Status);
        Assert.Empty(outcome.Runs);
    }

    [Fact]
    public async Task The_size_limit_is_for_all_the_files_together()
    {
        var half = new string('#', 10_001);
        var outcome = await runner.RunAsync(CodeLanguage.Python, [new("main.py", half), new("other.py", half)], [""], Ct);

        Assert.Equal(RunStatus.CompileError, outcome.Status);
        Assert.Empty(outcome.Runs);
    }

    [Fact]
    public async Task Python_runs_and_reads_stdin()
    {
        await RequirePythonAsync();

        var run = await RunOnceAsync(CodeLanguage.Python, "name = input()\nprint(f\"Hello, {name}!\")", "Ada\n");

        Assert.Equal(RunStatus.Success, run.Status);
        Assert.Equal("Hello, Ada!\n", run.Stdout.ReplaceLineEndings("\n"));
        Assert.Equal(0, run.ExitCode);
    }

    [Fact]
    public async Task Python_reads_and_writes_Danish_letters_on_every_system()
    {
        await RequirePythonAsync();

        var run = await RunOnceAsync(CodeLanguage.Python, "import sys\nword = input()\nprint(word, len(word), sys.flags.utf8_mode)", "blåbærgrød\n");

        Assert.Equal("blåbærgrød 10 1", run.Stdout.Trim());
    }

    [Fact]
    public async Task Python_errors_point_at_the_learners_line()
    {
        await RequirePythonAsync();

        var run = await RunOnceAsync(CodeLanguage.Python, "print('one')\nprnt('two')");

        Assert.Equal(RunStatus.RuntimeError, run.Status);
        Assert.Equal("one\n", run.Stdout.ReplaceLineEndings("\n"));
        var error = Assert.Single(run.Diagnostics);
        Assert.Equal(2, error.Line);
        Assert.StartsWith("NameError", error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(CodeLanguage.Python, "while True:\n    pass")]
    [InlineData(CodeLanguage.CSharp, "while (true) { }")]
    public async Task A_stopped_program_has_no_result(CodeLanguage language, string loop)
    {
        if (language == CodeLanguage.Python) { await RequirePythonAsync(); }
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(Ct);
        stop.CancelAfter(TimeSpan.FromMilliseconds(500));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => runner.RunAsync(language, loop, [""], stop.Token));
    }

    [Fact]
    public async Task Python_infinite_loops_time_out()
    {
        await RequirePythonAsync();

        var run = await RunOnceAsync(CodeLanguage.Python, "while True:\n    pass", on: brief);

        Assert.Equal(RunStatus.TimedOut, run.Status);
        Assert.InRange(run.Duration, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task Python_memory_hogs_are_stopped()
    {
        await RequirePythonAsync();

        var run = await RunOnceAsync(CodeLanguage.Python, "data = []\nwhile True:\n    data.append('x' * 10_000_000)");

        Assert.Equal(RunStatus.MemoryLimit, run.Status);
    }

    [Fact]
    public async Task Floods_of_output_are_cut_off()
    {
        await RequirePythonAsync();

        var run = await RunOnceAsync(CodeLanguage.Python, "while True:\n    print('spam')");

        Assert.Equal(RunStatus.OutputLimit, run.Status);
        Assert.True(run.Stdout.Length <= 2_000);
    }

    [Fact]
    public async Task Programs_cannot_see_the_apps_environment_variables()
    {
        await RequirePythonAsync();
        Environment.SetEnvironmentVariable("CODEQUEST_TEST_SECRET", "hunter2");

        var run = await RunOnceAsync(CodeLanguage.Python, "import os\nprint(os.environ.get('CODEQUEST_TEST_SECRET', 'hidden'))");

        Assert.Equal("hidden", run.Stdout.Trim());
    }

    [Fact]
    public async Task CSharp_compiles_top_level_statements_and_runs_each_input()
    {
        var outcome = await runner.RunAsync(
            CodeLanguage.CSharp,
            "var n = int.Parse(Console.ReadLine()!);\nConsole.WriteLine(Enumerable.Range(1, n).Sum());",
            ["3\n", "10\n"],
            Ct);

        Assert.True(outcome.Status == RunStatus.Success, outcome.Runs.Count > 0 ? outcome.Runs[0].Stderr : outcome.Message);
        Assert.Equal(["6", "55"], outcome.Runs.Select(r => r.Stdout.Trim()));
    }

    [Fact]
    public async Task CSharp_compile_errors_come_back_with_their_line_and_nothing_runs()
    {
        var outcome = await runner.RunAsync(CodeLanguage.CSharp, "Console.WriteLine(\"ok\");\nConsle.WriteLine(\"typo\");", [""], Ct);

        Assert.Equal(RunStatus.CompileError, outcome.Status);
        Assert.Empty(outcome.Runs);
        var error = Assert.Single(outcome.Compilation, d => d.Severity == DiagnosticSeverity.Error);
        Assert.Equal("CS0103", error.Code);
        Assert.Equal(2, error.Line);
        Assert.Equal(1, error.Column);
    }

    [Fact]
    public async Task CSharp_exceptions_are_runtime_errors_pointing_at_the_line()
    {
        var run = await RunOnceAsync(CodeLanguage.CSharp, "int[] items = [1, 2];\nConsole.WriteLine(items[5]);");

        Assert.Equal(RunStatus.RuntimeError, run.Status);
        Assert.Contains("IndexOutOfRangeException", run.Stderr, StringComparison.Ordinal);
        Assert.Equal(2, Assert.Single(run.Diagnostics).Line);
    }

    [Fact]
    public async Task CSharp_infinite_loops_time_out()
    {
        var run = await RunOnceAsync(CodeLanguage.CSharp, "while (true) { }", on: brief);

        Assert.Equal(RunStatus.TimedOut, run.Status);
    }

    [Fact]
    public async Task CSharp_memory_hogs_are_stopped()
    {
        var run = await RunOnceAsync(CodeLanguage.CSharp, "var list = new List<byte[]>();\nwhile (true) { list.Add(new byte[10_000_000]); }");

        Assert.True(run.Status == RunStatus.MemoryLimit, run.Stderr);
    }

    [Fact]
    public async Task Oversized_code_is_refused()
    {
        var outcome = await runner.RunAsync(CodeLanguage.Python, new string('#', 50_000), [""], Ct);

        Assert.Equal(RunStatus.CompileError, outcome.Status);
        Assert.NotNull(outcome.Message);
    }

    [Fact]
    public async Task A_loop_that_never_ends_only_costs_one_time_limit()
    {
        await RequirePythonAsync();

        var outcome = await brief.RunAsync(CodeLanguage.Python, "while True:\n    pass", ["", "", ""], Ct);

        Assert.Equal(RunStatus.TimedOut, outcome.Status);
        Assert.Single(outcome.Runs);
    }

    [Fact]
    public async Task Tracebacks_name_the_file_without_the_temp_folder()
    {
        await RequirePythonAsync();

        var run = await RunOnceAsync(CodeLanguage.Python, "prnt('two')");

        Assert.Contains("File \"main.py\", line 1", run.Stderr, StringComparison.Ordinal);
    }

    /// <summary>A Python line that starts another Python, which shares the program's output pipes.</summary>
    private static string StartChild(string childCode, string options = "") =>
        $"import subprocess, sys\nsubprocess.Popen([sys.executable, '-c', {PythonString(childCode)}]{options})\n";

    private static string PythonString(string text) => System.Text.Json.JsonSerializer.Serialize(text);

    [Theory]
    [InlineData("")]
    [InlineData(", start_new_session=True")] // leaves the process group on Linux
    public async Task A_child_left_running_does_not_hold_up_the_run(string options)
    {
        await RequirePythonAsync();

        var run = await RunOnceAsync(CodeLanguage.Python, StartChild("import time; time.sleep(20)", options) + "print('done')")
            .WaitAsync(TimeSpan.FromSeconds(25), Ct);

        Assert.Equal(RunStatus.Success, run.Status);
        Assert.Equal("done", run.Stdout.Trim());
        Assert.InRange(run.Duration, TimeSpan.Zero, TimeSpan.FromSeconds(15)); // well before the child's 20 s
    }

    [Theory]
    [InlineData("print('done')", RunStatus.Success)]
    [InlineData("while True:\n    pass", RunStatus.TimedOut)]
    public async Task Children_are_ended_with_the_run(string rest, RunStatus expected)
    {
        Assert.SkipWhen(OperatingSystem.IsMacOS(), "macOS has no setsid, so a child outlives a program that exits.");
        await RequirePythonAsync();
        var marker = Path.Combine(Path.GetTempPath(), "codequest-child-" + Guid.NewGuid().ToString("N"));
        // The child adds to the file five times a second for 30 s, so one that is still running shows.
        var child = $"import time\nfor i in range(150):\n    with open({PythonString(marker)}, 'a') as f:\n        f.write('.')\n    time.sleep(0.2)";

        try
        {
            var on = expected == RunStatus.TimedOut ? brief : runner;
            var run = await RunOnceAsync(CodeLanguage.Python, StartChild(child) + rest, on: on).WaitAsync(TimeSpan.FromSeconds(25), Ct);
            await Task.Delay(TimeSpan.FromSeconds(1), Ct); // room for a kill that is still taking effect
            var written = Length();
            await Task.Delay(TimeSpan.FromSeconds(2), Ct);

            Assert.Equal(expected, run.Status);
            // A run that times out lasts long enough for the child to start; a program that exits at once may not.
            if (expected == RunStatus.TimedOut) { Assert.True(written > 0, "The child never started."); }
            Assert.True(Length() == written, "The child was still running after the run ended.");
        }
        finally
        {
            File.Delete(marker);
        }

        long Length() => File.Exists(marker) ? new FileInfo(marker).Length : 0;
    }

    // A slow machine can let the program start a child before the tree is put around it.
    [Theory]
    [InlineData("time.sleep(30)")] // the program is still running when the tree takes it over
    [InlineData("pass")] // it has already exited
    public async Task A_child_started_before_the_tree_is_ended_too(string rest)
    {
        Assert.SkipWhen(OperatingSystem.IsMacOS(), "macOS has no setsid, so a child outlives a program that exits.");
        var python = (await runner.GetRuntimesAsync(Ct)).Single(r => r.Language == CodeLanguage.Python);
        Assert.SkipUnless(python.Available, python.Description);
        var marker = Path.Combine(Path.GetTempPath(), "codequest-child-" + Guid.NewGuid().ToString("N"));
        var child = $"import time\nfor i in range(150):\n    with open({PythonString(marker)}, 'a') as f:\n        f.write('.')\n    time.sleep(0.2)";
        var start = new ProcessStartInfo(ProcessSandbox.FindOnPath(OperatingSystem.IsWindows() ? "python.exe" : "python3")!) { UseShellExecute = false };
        start.ArgumentList.Add("-c");
        start.ArgumentList.Add("import time\n" + StartChild(child) + rest);
        ProcessTree.Wrap(start);

        try
        {
            using var program = Process.Start(start)!;
            for (var i = 0; i < 100 && !File.Exists(marker); i++) { await Task.Delay(100, Ct); }
            Assert.True(File.Exists(marker), "The child never started.");
            if (rest == "pass") { await program.WaitForExitAsync(Ct); }

            using (var tree = new ProcessTree(program))
            {
                tree.Kill();
                await Task.Delay(TimeSpan.FromSeconds(1), Ct);
                var written = new FileInfo(marker).Length;
                await Task.Delay(TimeSpan.FromSeconds(2), Ct);

                Assert.True(new FileInfo(marker).Length == written, "The child was still running after the kill.");
            }
        }
        finally
        {
            try { File.Delete(marker); }
            catch (IOException) { } // A child that survived still has it open.
        }
    }

    /// <summary>A few lines that take practically forever to compile: two overloads tried at every depth.</summary>
    private static string SlowToCompile(int depth) =>
        string.Concat(Enumerable.Range(1, depth).Select(i => $"C.M(a{i} => "))
        + string.Join(" + ", Enumerable.Range(1, depth).Select(i => $"a{i}"))
        + new string(')', depth) + ";\n"
        + "class C { public static int M(Func<int, int> f) => 0; public static string M(Func<string, string> f) => \"\"; }";

    [Fact]
    public async Task CSharp_that_never_finishes_compiling_is_stopped_and_the_next_run_works()
    {
        using var impatient = new CodeRunner(Options.Create(new SandboxOptions { CompileTimeoutSeconds = 4, MaxConcurrentRuns = 1 }));

        var stuck = await impatient.RunAsync(CodeLanguage.CSharp, SlowToCompile(40), [""], Ct).WaitAsync(TimeSpan.FromSeconds(30), Ct);
        var next = await impatient.RunAsync(CodeLanguage.CSharp, "Console.WriteLine(1);", [""], Ct);

        Assert.Equal(RunStatus.CompileError, stuck.Status);
        Assert.Contains("4 seconds", stuck.Message, StringComparison.Ordinal);
        Assert.Equal(RunStatus.Success, next.Status);
    }
}
