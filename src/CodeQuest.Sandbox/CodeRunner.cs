using CodeQuest.Core.Coding;
using static CodeQuest.Core.Localization.Lang;
using Microsoft.Extensions.Options;

namespace CodeQuest.Sandbox;

/// <summary>Picks the runner for the language, enforces the code-size limit and how many programs run at once.</summary>
public sealed class CodeRunner : ICodeRunner, IDisposable
{
    private readonly SandboxOptions options;
    private readonly PythonRunner python;
    private readonly CSharpRunner csharp;
    private readonly SemaphoreSlim slots;

    public CodeRunner(IOptions<SandboxOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        this.options = options.Value;
        var sandbox = new ProcessSandbox(this.options);
        python = new PythonRunner(this.options, sandbox);
        csharp = new CSharpRunner(this.options, sandbox);
        slots = new SemaphoreSlim(Math.Max(1, this.options.MaxConcurrentRuns));
    }

    public async Task<RunOutcome> RunAsync(CodeLanguage language, IReadOnlyList<SourceFile> files, IReadOnlyList<string> inputs, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(files);
        ArgumentNullException.ThrowIfNull(inputs);

        if (!SourceFiles.AreValid(files))
        {
            return new RunOutcome(RunStatus.CompileError, [], [], T("Those files can't be run."));
        }

        if (files.Sum(f => (long)f.Content.Length) > options.MaxCodeChars)
        {
            return new RunOutcome(RunStatus.CompileError, [], [], T("That's a lot of code! The limit is {0:N0} characters.", options.MaxCodeChars));
        }

        if (inputs.Count == 0)
        {
            inputs = [""];
        }

        await slots.WaitAsync(cancellationToken);
        try
        {
            var outcome = language switch
            {
                CodeLanguage.Python => await python.RunAsync(files, inputs, cancellationToken),
                CodeLanguage.CSharp => await csharp.RunAsync(files, inputs, cancellationToken),
                _ => throw new ArgumentOutOfRangeException(nameof(language)),
            };
            // A program the caller stopped looks like a crash, which a submission would count as a failed try.
            cancellationToken.ThrowIfCancellationRequested();
            return outcome;
        }
        finally
        {
            slots.Release();
        }
    }

    public async Task<IReadOnlyList<RuntimeStatus>> GetRuntimesAsync(CancellationToken cancellationToken = default) =>
        [await python.GetStatusAsync(), csharp.GetStatus()];

    public void Dispose()
    {
        csharp.Dispose();
        slots.Dispose();
    }
}
