using System.Text.Json;
using CodeQuest.Core.Coding;
using Microsoft.JSInterop;
using static CodeQuest.Core.Localization.Lang;

namespace CodeQuest.Mobile.Services;

/// <summary>
/// Runs learner code in the web view: Pyodide for Python and the .NET WebAssembly runner for C#, each in a
/// web worker that its script (wwwroot/runner) stops when a limit is passed.
/// </summary>
public sealed class JsCodeRunner(IJSRuntime js) : ICodeRunner
{
    // The same limits as CodeQuest.Sandbox.SandboxOptions. Each script runs one program at a time.
    public const int TimeoutSeconds = 5;
    public const int MemoryLimitMb = 256;
    public const int MaxOutputChars = 20_000;
    public const int MaxCodeChars = 20_000;

    // Only for a script that stops answering: longer than the scripts' own limits for loading and compiling.
    private static readonly TimeSpan StartAllowance = TimeSpan.FromSeconds(180);

    private readonly Dictionary<CodeLanguage, Task<RuntimeStatus>> statuses = [];

    public async Task<RunOutcome> RunAsync(CodeLanguage language, IReadOnlyList<SourceFile> files, IReadOnlyList<string> inputs, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(files);
        ArgumentNullException.ThrowIfNull(inputs);

        if (!SourceFiles.AreValid(files))
        {
            return new RunOutcome(RunStatus.CompileError, [], [], T("Those files can't be run."));
        }

        if (files.Sum(f => (long)f.Content.Length) > MaxCodeChars)
        {
            return new RunOutcome(RunStatus.CompileError, [], [], T("That's a lot of code! The limit is {0:N0} characters.", MaxCodeChars));
        }

        string[] stdin = inputs.Count == 0 ? [""] : [.. inputs];
        var script = Script(language);
        var options = new Dictionary<string, object>
        {
            ["timeoutMs"] = TimeoutSeconds * 1000,
            ["maxOutputChars"] = MaxOutputChars,
            ["memoryLimitMb"] = MemoryLimitMb, // Python's name for it
            ["maxMemoryMb"] = MemoryLimitMb,   // C#'s
            ["assetBase"] = $"runner/{script}/",
        };

        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limit.CancelAfter(StartAllowance + TimeSpan.FromSeconds((TimeoutSeconds + 5) * stdin.Length));
        try
        {
            var reply = await js.InvokeAsync<JsonElement>($"codeQuestRunners.{script}.run", limit.Token, files, stdin, options);
            cancellationToken.ThrowIfCancellationRequested();
            using var parsed = reply.ValueKind == JsonValueKind.String ? JsonDocument.Parse(reply.GetString()!) : null;
            return Read(language, parsed?.RootElement ?? reply);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Giving up on the answer doesn't end the program: its script has to.
            await js.InvokeVoidAsync($"codeQuestRunners.{script}.stop", CancellationToken.None);
            throw;
        }
        catch (Exception error) when (IsRunnerFailure(error, cancellationToken))
        {
            return new RunOutcome(RunStatus.Unavailable, [], [], Failure(language, error.Message));
        }
    }

    public async Task<IReadOnlyList<RuntimeStatus>> GetRuntimesAsync(CancellationToken cancellationToken = default) =>
        await Task.WhenAll(StatusAsync(CodeLanguage.Python), StatusAsync(CodeLanguage.CSharp)).WaitAsync(cancellationToken);

    /// <summary>
    /// Asking starts the runtime, which lessons wait for, so callers share one question and a "yes" is kept
    /// until the app starts again. A failure is forgotten, so that the next caller asks again.
    /// A run tries to start its runtime whatever was answered here.
    /// </summary>
    private async Task<RuntimeStatus> StatusAsync(CodeLanguage language)
    {
        if (!statuses.TryGetValue(language, out var status))
        {
            status = statuses[language] = AskStatusAsync(language);
        }

        var available = false;
        try
        {
            var answer = await status;
            available = answer.Available;
            return answer;
        }
        finally
        {
            // Only this question: another caller may have asked a new one already.
            if (!available && statuses.TryGetValue(language, out var kept) && kept == status)
            {
                statuses.Remove(language);
            }
        }
    }

    private async Task<RuntimeStatus> AskStatusAsync(CodeLanguage language)
    {
        var script = Script(language);
        using var limit = new CancellationTokenSource(StartAllowance);
        try
        {
            var reply = await js.InvokeAsync<JsonElement>(
                $"codeQuestRunners.{script}.status", limit.Token, new Dictionary<string, object> { ["assetBase"] = $"runner/{script}/" });
            using var parsed = reply.ValueKind == JsonValueKind.String ? JsonDocument.Parse(reply.GetString()!) : null;
            var root = parsed?.RootElement ?? reply;
            var available = root.GetProperty("available").GetBoolean();
            var description = Text(root, "description") ?? "";
            return new RuntimeStatus(language, available, available ? description : Failure(language, description));
        }
        catch (Exception error) when (IsRunnerFailure(error, default))
        {
            return new RuntimeStatus(language, false, Failure(language, error.Message));
        }
    }

    private static bool IsRunnerFailure(Exception error, CancellationToken caller) => error switch
    {
        OperationCanceledException => !caller.IsCancellationRequested,
        JSException or JsonException or InvalidOperationException or KeyNotFoundException => true,
        _ => false,
    };

    private static string Script(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => "python",
        CodeLanguage.CSharp => "csharp",
        _ => throw new ArgumentOutOfRangeException(nameof(language)),
    };

    private static string Failure(CodeLanguage language, string detail)
    {
        var message = T("{0} couldn't be started. Close the app and open it again.", language == CodeLanguage.CSharp ? "C#" : "Python");
        return detail.Length == 0 ? message : $"{message} ({detail})";
    }

    private static RunOutcome Read(CodeLanguage language, JsonElement root)
    {
        var status = Status(root);
        var message = Text(root, "message");
        return new RunOutcome(
            status,
            Diagnostics(root, "compilation"),
            [.. Items(root, "runs").Select(run => new ExecutionResult(
                Status(run),
                Text(run, "stdout") ?? "",
                Text(run, "stderr") ?? "",
                run.TryGetProperty("exitCode", out var exit) && exit.ValueKind == JsonValueKind.Number ? exit.GetInt32() : null,
                TimeSpan.FromMilliseconds(Number(run, "durationMs")),
                Diagnostics(run, "diagnostics")))],
            status == RunStatus.Unavailable ? Failure(language, message ?? "") : message);
    }

    private static RunStatus Status(JsonElement element) =>
        Enum.TryParse<RunStatus>(Text(element, "status"), ignoreCase: true, out var status) && Enum.IsDefined(status)
            ? status
            : throw new JsonException("The runner sent an unknown status.");

    private static List<CodeDiagnostic> Diagnostics(JsonElement element, string name) =>
        [.. Items(element, name).Select(d => new CodeDiagnostic(
            string.Equals(Text(d, "severity"), nameof(DiagnosticSeverity.Warning), StringComparison.OrdinalIgnoreCase) ? DiagnosticSeverity.Warning : DiagnosticSeverity.Error,
            Text(d, "message") ?? "",
            (int)Number(d, "line"),
            (int)Number(d, "column"),
            Text(d, "code"),
            Text(d, "file")))];

    private static List<JsonElement> Items(JsonElement element, string name) =>
        element.TryGetProperty(name, out var list) && list.ValueKind == JsonValueKind.Array ? [.. list.EnumerateArray()] : [];

    private static string? Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static double Number(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number ? value.GetDouble() : 0;
}
