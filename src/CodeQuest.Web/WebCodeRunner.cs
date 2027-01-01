using CodeQuest.Core.Coding;
using CodeQuest.Sandbox;
using CodeQuest.Web.Game;

namespace CodeQuest.Web;

/// <summary>Python and C# run as processes on this computer; the web languages run in the learner's browser.</summary>
internal sealed class WebCodeRunner(CodeRunner sandbox, WebLanguageRunner browser) : ICodeRunner
{
    public Task<RunOutcome> RunAsync(CodeLanguage language, IReadOnlyList<SourceFile> files, IReadOnlyList<string> inputs, CancellationToken cancellationToken = default) =>
        language.IsWeb()
            ? browser.RunAsync(language, files, inputs, cancellationToken)
            : sandbox.RunAsync(language, files, inputs, cancellationToken);

    public async Task<IReadOnlyList<RuntimeStatus>> GetRuntimesAsync(CancellationToken cancellationToken = default) =>
        [.. await sandbox.GetRuntimesAsync(cancellationToken), .. WebLanguageRunner.Runtimes];
}
