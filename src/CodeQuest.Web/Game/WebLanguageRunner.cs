using System.Text.Json;
using CodeQuest.Core.Coding;
using Microsoft.JSInterop;
using static CodeQuest.Core.Localization.Lang;

namespace CodeQuest.Web.Game;

/// <summary>
/// Runs JavaScript, TypeScript, HTML with CSS and React in the learner's browser, or the phone's web view,
/// with wwwroot/runner/web. The code stays in a sandboxed frame with no network and no access to the app.
/// </summary>
public sealed class WebLanguageRunner(IJSRuntime js)
{
    // The same limits as the other runners.
    private const int TimeoutMs = 5000;
    private const int MaxOutputChars = 20_000;
    private const int MaxCodeChars = 20_000;

    public static IReadOnlyList<RuntimeStatus> Runtimes =>
    [
        new(CodeLanguage.JavaScript, true, T("JavaScript runs in your browser")),
        new(CodeLanguage.TypeScript, true, T("TypeScript {0}", "6.0")),
        new(CodeLanguage.Html, true, T("HTML and CSS run in your browser")),
        new(CodeLanguage.React, true, T("React {0}", "19")),
    ];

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

        // Longer than the script's own limits for loading, compiling and each run: only for one that stops answering.
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limit.CancelAfter(TimeSpan.FromSeconds(180 + 70 * Math.Max(1, inputs.Count)));
        try
        {
            var reply = await js.InvokeAsync<JsonElement>("codeQuestRunners.web.run", limit.Token, language.ToString(), files, inputs,
                new { timeoutMs = TimeoutMs, maxOutputChars = MaxOutputChars, assetBase = "runner/web/" });
            cancellationToken.ThrowIfCancellationRequested();
            return BrowserReply.Read(reply, Unavailable);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Giving up on the answer doesn't end the program: the script has to.
            await js.InvokeVoidAsync("codeQuestRunners.web.stop", CancellationToken.None);
            throw;
        }
        catch (Exception error) when (BrowserReply.IsRunnerFailure(error, cancellationToken))
        {
            return new RunOutcome(RunStatus.Unavailable, [], [], Unavailable(error.Message));
        }
    }

    private static string Unavailable(string detail)
    {
        var message = T("The code couldn't be started. Reload the page and try again.");
        return detail.Length == 0 ? message : $"{message} ({detail})";
    }
}
