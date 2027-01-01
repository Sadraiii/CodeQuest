using System.Text.Json;
using CodeQuest.Core.Coding;
using Microsoft.JSInterop;

namespace CodeQuest.Web.Game;

/// <summary>Reads what a runner written in JavaScript sends back.</summary>
public static class BrowserReply
{
    public static bool IsRunnerFailure(Exception error, CancellationToken caller) => error switch
    {
        OperationCanceledException => !caller.IsCancellationRequested,
        JSException or JsonException or InvalidOperationException or KeyNotFoundException => true,
        _ => false,
    };

    /// <param name="unavailable">Words the runner's own reason for the learner.</param>
    public static RunOutcome Read(JsonElement root, Func<string, string> unavailable)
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
            status == RunStatus.Unavailable ? unavailable(message ?? "") : message);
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

    public static string? Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static double Number(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number ? value.GetDouble() : 0;
}
