using System.Collections.Immutable;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;
using CodeQuest.Core.Coding;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using static CodeQuest.Core.Localization.Lang;

namespace CodeQuest.Sandbox;

/// <summary>
/// Compiles C# with Roslyn (compiling only reads the code: nothing the learner wrote runs here), then
/// runs the resulting program in its own <c>dotnet</c> process inside the sandbox.
/// </summary>
internal sealed class CSharpRunner(SandboxOptions options, ProcessSandbox sandbox)
{
    private const string AssemblyName = "main";

    /// <summary>The same global usings as <c>dotnet new console</c>.</summary>
    private static readonly SyntaxTree GlobalUsings = CSharpSyntaxTree.ParseText(
        """
        global using System;
        global using System.Collections.Generic;
        global using System.IO;
        global using System.Linq;
        global using System.Net.Http;
        global using System.Threading;
        global using System.Threading.Tasks;
        """,
        ParseOptions,
        path: "GlobalUsings.g.cs",
        encoding: System.Text.Encoding.UTF8);

    private static CSharpParseOptions ParseOptions => new(LanguageVersion.Latest);

    /// <summary>Reference the base class library this app runs on (not ASP.NET Core or the app's own assemblies).</summary>
    private static readonly Lazy<ImmutableArray<MetadataReference>> References = new(() =>
    {
        var frameworkDir = RuntimeEnvironment.GetRuntimeDirectory();
        var trusted = ((string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") ?? "").Split(Path.PathSeparator);
        return [.. trusted
            .Where(p => p.StartsWith(frameworkDir, StringComparison.OrdinalIgnoreCase) && p.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
            .Select(p => (MetadataReference)MetadataReference.CreateFromFile(p))];
    });

    public RuntimeStatus GetStatus()
    {
        var dotnet = DotnetHost();
        return dotnet is null
            ? new RuntimeStatus(CodeLanguage.CSharp, false, T("The dotnet host wasn't found. Set Sandbox:DotnetPath."))
            : new RuntimeStatus(CodeLanguage.CSharp, true, T("C# {0} on .NET {1}", LanguageVersionFacts.ToDisplayString(LanguageVersion.Latest.MapSpecifiedToEffectiveVersion()), Environment.Version));
    }

    public async Task<RunOutcome> RunAsync(string code, IReadOnlyList<string> inputs, CancellationToken cancellationToken)
    {
        var dotnet = DotnetHost();
        if (dotnet is null)
        {
            return new RunOutcome(RunStatus.Unavailable, [], [], GetStatus().Description);
        }

        using var workspace = new ProcessSandbox.Workspace();
        var (diagnostics, compiled) = Compile(code, workspace.File(AssemblyName + ".dll"), cancellationToken);
        if (!compiled)
        {
            return new RunOutcome(RunStatus.CompileError, diagnostics, []);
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
            runs.Add(result with { Stderr = workspace.Hide(result.Stderr), Diagnostics = ParseException(result.Stderr) });
            // A program stuck in a loop would use up the whole time limit again on every input.
            if (result.Status is RunStatus.Unavailable or RunStatus.TimedOut) { break; }
        }

        return new RunOutcome(PythonRunner.Worst(runs), diagnostics, runs);
    }

    internal static (IReadOnlyList<CodeDiagnostic> Diagnostics, bool Success) Compile(string code, string outputPath, CancellationToken cancellationToken)
    {
        var tree = CSharpSyntaxTree.ParseText(code, ParseOptions, path: "Program.cs", encoding: System.Text.Encoding.UTF8, cancellationToken: cancellationToken);
        var compilation = CSharpCompilation.Create(
            AssemblyName,
            [GlobalUsings, tree],
            References.Value,
            new CSharpCompilationOptions(
                OutputKind.ConsoleApplication,
                nullableContextOptions: NullableContextOptions.Enable,
                optimizationLevel: OptimizationLevel.Debug,
                allowUnsafe: false));

        using var stream = File.Create(outputPath);
        var emit = compilation.Emit(stream, options: new Microsoft.CodeAnalysis.Emit.EmitOptions(debugInformationFormat: Microsoft.CodeAnalysis.Emit.DebugInformationFormat.Embedded), cancellationToken: cancellationToken);

        var diagnostics = emit.Diagnostics
            .Where(d => d.Severity is Microsoft.CodeAnalysis.DiagnosticSeverity.Error or Microsoft.CodeAnalysis.DiagnosticSeverity.Warning)
            .Where(d => d.Location.SourceTree == tree || d.Severity == Microsoft.CodeAnalysis.DiagnosticSeverity.Error)
            .Where(d => d.Id != "CS8019") // unnecessary using: noise for learners
            .OrderBy(d => d.Location.SourceSpan.Start)
            .Select(d =>
            {
                var span = d.Location.GetLineSpan();
                var inUserCode = d.Location.SourceTree == tree;
                return new CodeDiagnostic(
                    d.Severity == Microsoft.CodeAnalysis.DiagnosticSeverity.Error ? Core.Coding.DiagnosticSeverity.Error : Core.Coding.DiagnosticSeverity.Warning,
                    d.GetMessage(CultureInfo.InvariantCulture),
                    inUserCode ? span.StartLinePosition.Line + 1 : 1,
                    inUserCode ? span.StartLinePosition.Character + 1 : 1,
                    d.Id);
            })
            .Take(20)
            .ToList();

        return (diagnostics, emit.Success);
    }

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
        var match = System.Text.RegularExpressions.Regex.Match(stderr, @"Program\.cs:line (\d+)");
        if (!match.Success) { return []; }

        var line = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        return [new CodeDiagnostic(Core.Coding.DiagnosticSeverity.Error, first.Replace("Unhandled exception. ", "", StringComparison.Ordinal), line, 1)];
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
