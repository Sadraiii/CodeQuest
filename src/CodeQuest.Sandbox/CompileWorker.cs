using System.Collections.Immutable;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using CodeQuest.Core.Coding;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CodeQuest.Sandbox;

internal sealed record CompileRequest(IReadOnlyList<SourceFile> Sources, string OutputPath);

internal sealed record CompileResponse(IReadOnlyList<CodeDiagnostic> Diagnostics, bool Success);

/// <summary>
/// The compiler process. It reads one request per line from stdin, compiles it with Roslyn (compiling
/// only reads the code: nothing the learner wrote runs here) and answers with one line on stdout. It
/// is a separate process because some programs take practically forever to compile, and a process can
/// be stopped. It exits when stdin closes.
/// </summary>
internal static class CompileWorker
{
    internal static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false);

    /// <summary>The same global usings as <c>dotnet new console</c>.</summary>
    private const string GlobalUsings =
        """
        global using System;
        global using System.Collections.Generic;
        global using System.IO;
        global using System.Linq;
        global using System.Net.Http;
        global using System.Threading;
        global using System.Threading.Tasks;
        """;

    public static int Main(string[] args)
    {
        if (args is not ["compile", var seconds] || !int.TryParse(seconds, CultureInfo.InvariantCulture, out var limit))
        {
            return 1;
        }

        using var input = new StreamReader(Console.OpenStandardInput(), Utf8);
        using var output = new StreamWriter(Console.OpenStandardOutput(), Utf8) { AutoFlush = true };

        // The app stops a compile that takes too long. This also ends it if the app is gone by then.
        using var watchdog = new Timer(_ => Environment.Exit(2));
        while (input.ReadLine() is { } line)
        {
            watchdog.Change(TimeSpan.FromSeconds(limit + 5), Timeout.InfiniteTimeSpan);
            var request = JsonSerializer.Deserialize<CompileRequest>(line)!;
            output.WriteLine(JsonSerializer.Serialize(Compile(request.Sources, request.OutputPath)));
            watchdog.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
        }

        return 0;
    }

    /// <summary>Reference the base class library this runs on (not ASP.NET Core or the app's own assemblies).</summary>
    private static readonly Lazy<ImmutableArray<MetadataReference>> References = new(() =>
    {
        var frameworkDir = RuntimeEnvironment.GetRuntimeDirectory();
        var trusted = ((string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") ?? "").Split(Path.PathSeparator);
        return [.. trusted
            .Where(p => p.StartsWith(frameworkDir, StringComparison.OrdinalIgnoreCase) && p.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
            .Select(p => (MetadataReference)MetadataReference.CreateFromFile(p))];
    });

    private static CompileResponse Compile(IReadOnlyList<SourceFile> sources, string outputPath)
    {
        var parseOptions = new CSharpParseOptions(LanguageVersion.Latest);
        var usings = CSharpSyntaxTree.ParseText(GlobalUsings, parseOptions, path: "GlobalUsings.g.cs", encoding: Encoding.UTF8);
        var trees = sources.Select(s => CSharpSyntaxTree.ParseText(s.Content, parseOptions, path: s.Name, encoding: Encoding.UTF8)).ToList();
        var compilation = CSharpCompilation.Create(
            "main",
            [usings, .. trees],
            References.Value,
            new CSharpCompilationOptions(
                OutputKind.ConsoleApplication,
                nullableContextOptions: NullableContextOptions.Enable,
                optimizationLevel: OptimizationLevel.Debug,
                allowUnsafe: false));

        using var stream = File.Create(outputPath);
        var emit = compilation.Emit(stream, options: new Microsoft.CodeAnalysis.Emit.EmitOptions(debugInformationFormat: Microsoft.CodeAnalysis.Emit.DebugInformationFormat.Embedded));

        var diagnostics = emit.Diagnostics
            .Where(d => d.Severity is Microsoft.CodeAnalysis.DiagnosticSeverity.Error or Microsoft.CodeAnalysis.DiagnosticSeverity.Warning)
            .Where(d => trees.Contains(d.Location.SourceTree!) || d.Severity == Microsoft.CodeAnalysis.DiagnosticSeverity.Error)
            .Where(d => d.Id != "CS8019") // unnecessary using: noise for learners
            .OrderBy(d => trees.IndexOf(d.Location.SourceTree!))
            .ThenBy(d => d.Location.SourceSpan.Start)
            .Select(d =>
            {
                var span = d.Location.GetLineSpan();
                var inUserCode = trees.Contains(d.Location.SourceTree!);
                var name = inUserCode ? d.Location.SourceTree!.FilePath : null;
                return new CodeDiagnostic(
                    d.Severity == Microsoft.CodeAnalysis.DiagnosticSeverity.Error ? Core.Coding.DiagnosticSeverity.Error : Core.Coding.DiagnosticSeverity.Warning,
                    d.GetMessage(CultureInfo.InvariantCulture),
                    inUserCode ? span.StartLinePosition.Line + 1 : 1,
                    inUserCode ? span.StartLinePosition.Character + 1 : 1,
                    d.Id,
                    name == "Program.cs" ? null : name);
            })
            .Take(20)
            .ToList();

        return new CompileResponse(diagnostics, emit.Success);
    }
}
