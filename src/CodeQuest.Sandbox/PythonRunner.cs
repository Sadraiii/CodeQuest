using System.Text.RegularExpressions;
using CodeQuest.Core.Coding;
using static CodeQuest.Core.Localization.Lang;

namespace CodeQuest.Sandbox;

/// <summary>Runs Python 3 with the interpreter installed on this machine.</summary>
internal sealed partial class PythonRunner(SandboxOptions options, ProcessSandbox sandbox)
{
    private const string FileName = "main.py";
    private static readonly string[] InterpreterNames = ["python3", "python", "py"];

    private readonly Lazy<Task<(string? Command, string Description)>> interpreter = new(() => FindInterpreterAsync(options));

    public async Task<RuntimeStatus> GetStatusAsync()
    {
        var (command, description) = await interpreter.Value;
        return new RuntimeStatus(CodeLanguage.Python, command is not null, T(description));
    }

    public async Task<RunOutcome> RunAsync(string code, IReadOnlyList<string> inputs, CancellationToken cancellationToken)
    {
        var (command, description) = await interpreter.Value;
        if (command is null)
        {
            return new RunOutcome(RunStatus.Unavailable, [], [], T(description));
        }

        using var workspace = new ProcessSandbox.Workspace();
        await File.WriteAllTextAsync(workspace.File(FileName), code, cancellationToken);

        var runs = new List<ExecutionResult>();
        foreach (var input in inputs)
        {
            // -I: isolated mode (ignores PYTHON* variables and user site-packages); -B: no .pyc files.
            // -X utf8: æ, ø and å on Windows, where -I makes Python ignore PYTHONUTF8.
            var result = await sandbox.RunAsync(
                new SandboxProcess(command, ["-I", "-B", "-X", "utf8", FileName], workspace.Path, input)
                {
                    Environment = new Dictionary<string, string> { ["PYTHONIOENCODING"] = "utf-8", ["PYTHONUTF8"] = "1" },
                },
                cancellationToken);
            runs.Add(result with { Stderr = workspace.Hide(result.Stderr), Diagnostics = ParseTraceback(result.Stderr) });
            // A program stuck in a loop would use up the whole time limit again on every input.
            if (result.Status is RunStatus.Unavailable or RunStatus.TimedOut) { break; }
        }

        return new RunOutcome(Worst(runs), [], runs);
    }

    internal static RunStatus Worst(IReadOnlyList<ExecutionResult> runs) =>
        runs.FirstOrDefault(r => r.Status != RunStatus.Success)?.Status ?? RunStatus.Success;

    /// <summary>Finds the line of the learner's file the error points at, from the last traceback frame in main.py.</summary>
    internal static IReadOnlyList<CodeDiagnostic> ParseTraceback(string stderr)
    {
        if (string.IsNullOrWhiteSpace(stderr)) { return []; }

        var frames = FrameRegex().Matches(stderr);
        if (frames.Count == 0) { return []; }

        var line = int.Parse(frames[^1].Groups["line"].Value, System.Globalization.CultureInfo.InvariantCulture);
        var message = stderr.TrimEnd().Split('\n')[^1].Trim();
        return [new CodeDiagnostic(DiagnosticSeverity.Error, message, line, 1)];
    }

    [GeneratedRegex("""File "(?:.*[\\/])?main\.py", line (?<line>\d+)""")]
    private static partial Regex FrameRegex();

    private static async Task<(string?, string)> FindInterpreterAsync(SandboxOptions options)
    {
        var candidates = string.IsNullOrWhiteSpace(options.PythonPath)
            ? InterpreterNames.Select(ProcessSandbox.FindOnPath).OfType<string>().ToList()
            : [options.PythonPath];

        foreach (var candidate in candidates)
        {
            var version = await ProbeAsync(candidate);
            if (version is not null && version.StartsWith("Python 3", StringComparison.Ordinal))
            {
                return (candidate, version);
            }
        }

        // Cached for every language, so it is translated where it is shown.
        return (null, "Python 3 wasn't found. Install it from python.org (tick \"Add to PATH\" on Windows), or set Sandbox:PythonPath.");
    }

    private static async Task<string?> ProbeAsync(string command)
    {
        try
        {
            using var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(command, "--version")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            });
            if (process is null) { return null; }

            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var output = await process.StandardOutput.ReadToEndAsync(timeout.Token) + await process.StandardError.ReadToEndAsync(timeout.Token);
            await process.WaitForExitAsync(timeout.Token);
            return process.ExitCode == 0 ? output.Trim() : null;
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or OperationCanceledException or InvalidOperationException)
        {
            // Not installed, or the Windows Store "python" alias that only opens the Store.
            return null;
        }
    }
}
