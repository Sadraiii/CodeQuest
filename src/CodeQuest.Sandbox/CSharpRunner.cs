using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;
using CodeQuest.Core.Coding;
using Microsoft.CodeAnalysis.CSharp;
using static CodeQuest.Core.Localization.Lang;

namespace CodeQuest.Sandbox;

/// <summary>
/// Compiles C# with Roslyn in a separate compiler process (see <see cref="CompileWorker"/>), then
/// runs the resulting program in its own <c>dotnet</c> process inside the sandbox.
/// </summary>
internal sealed class CSharpRunner(SandboxOptions options, ProcessSandbox sandbox) : IDisposable
{
    private const string AssemblyName = "main";

    private readonly CompilerProcesses compiler = new(options);

    public void Dispose() => compiler.Dispose();

    public RuntimeStatus GetStatus()
    {
        var dotnet = DotnetHost();
        return dotnet is null
            ? new RuntimeStatus(CodeLanguage.CSharp, false, T("The dotnet host wasn't found. Set Sandbox:DotnetPath."))
            : new RuntimeStatus(CodeLanguage.CSharp, true, T("C# {0} on .NET {1}", LanguageVersionFacts.ToDisplayString(LanguageVersion.Latest.MapSpecifiedToEffectiveVersion()), Environment.Version));
    }

    public async Task<RunOutcome> RunAsync(IReadOnlyList<SourceFile> files, IReadOnlyList<string> inputs, CancellationToken cancellationToken)
    {
        var dotnet = DotnetHost();
        if (dotnet is null)
        {
            return new RunOutcome(RunStatus.Unavailable, [], [], GetStatus().Description);
        }

        using var workspace = new ProcessSandbox.Workspace();
        var compiled = await compiler.CompileAsync(dotnet, new CompileRequest([.. files.Where(IsSource)], workspace.File(AssemblyName + ".dll")), cancellationToken);
        if (compiled is null)
        {
            return new RunOutcome(RunStatus.CompileError, [], [], T("Compiling took more than {0} seconds or too much memory, so it was stopped. Try breaking long expressions into smaller steps.", options.CompileTimeoutSeconds));
        }

        var diagnostics = compiled.Diagnostics;
        if (!compiled.Success)
        {
            return new RunOutcome(RunStatus.CompileError, diagnostics, []);
        }

        // Files that aren't code are for the program to read.
        foreach (var file in files.Where(f => !IsSource(f)))
        {
            await File.WriteAllTextAsync(workspace.File(file.Name), file.Content, cancellationToken);
        }

        await File.WriteAllTextAsync(workspace.File(AssemblyName + ".runtimeconfig.json"), RuntimeConfig(), cancellationToken);

        var runs = new List<ExecutionResult>();
        foreach (var input in inputs)
        {
            var result = await sandbox.RunAsync(
                new SandboxProcess(dotnet, ["exec", AssemblyName + ".dll"], workspace.Path, input)
                {
                    LimitAddressSpace = false,
                    Environment = new Dictionary<string, string>
                    {
                        ["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1",
                        ["DOTNET_NOLOGO"] = "1",
                        ["DOTNET_gcServer"] = "0",
                    },
                },
                cancellationToken);
            runs.Add(result with { Stderr = workspace.Hide(result.Stderr), Diagnostics = ParseException(workspace.Hide(result.Stderr)) });
            // A program stuck in a loop would use up the whole time limit again on every input.
            if (result.Status is RunStatus.Unavailable or RunStatus.TimedOut) { break; }
        }

        return new RunOutcome(PythonRunner.Worst(runs), diagnostics, runs);
    }

    private static bool IsSource(SourceFile file) => file.Name.EndsWith(".cs", StringComparison.OrdinalIgnoreCase);

    /// <summary>Run on the same .NET runtime as this app, with a hard cap on the GC heap.</summary>
    private string RuntimeConfig() => JsonSerializer.Serialize(new
    {
        runtimeOptions = new
        {
            tfm = $"net{Environment.Version.Major}.{Environment.Version.Minor}",
            framework = new { name = "Microsoft.NETCore.App", version = Environment.Version.ToString() },
            configProperties = new Dictionary<string, object>
            {
                ["System.GC.HeapHardLimit"] = (long)options.MemoryLimitMb * 1024 * 1024,
                ["System.GC.Concurrent"] = false,
                ["System.Globalization.Invariant"] = true,
                ["System.Runtime.TieredPGO"] = false,
            },
        },
    });

    /// <summary>Points the learner at their own line when an exception's stack trace names one.</summary>
    internal static IReadOnlyList<CodeDiagnostic> ParseException(string stderr)
    {
        if (string.IsNullOrWhiteSpace(stderr)) { return []; }

        var first = stderr.TrimStart().Split('\n')[0].Trim();
        var match = System.Text.RegularExpressions.Regex.Match(stderr, @"(?<name>[A-Za-z0-9_.-]+\.cs):line (?<line>\d+)");
        if (!match.Success) { return []; }

        var line = int.Parse(match.Groups["line"].Value, CultureInfo.InvariantCulture);
        var name = match.Groups["name"].Value;
        return [new CodeDiagnostic(Core.Coding.DiagnosticSeverity.Error, first.Replace("Unhandled exception. ", "", StringComparison.Ordinal), line, 1, File: name == "Program.cs" ? null : name)];
    }

    /// <summary>The <c>dotnet</c> muxer: configured, or found next to the runtime this app runs on.</summary>
    private string? DotnetHost()
    {
        if (!string.IsNullOrWhiteSpace(options.DotnetPath)) { return options.DotnetPath; }

        // <root>/shared/Microsoft.NETCore.App/<version>/ -> <root>/dotnet
        var runtimeDir = new DirectoryInfo(RuntimeEnvironment.GetRuntimeDirectory());
        var root = runtimeDir.Parent?.Parent?.Parent;
        var name = OperatingSystem.IsWindows() ? "dotnet.exe" : "dotnet";
        var candidate = root is null ? null : Path.Combine(root.FullName, name);
        return candidate is not null && File.Exists(candidate) ? candidate : ProcessSandbox.FindOnPath("dotnet");
    }
}
