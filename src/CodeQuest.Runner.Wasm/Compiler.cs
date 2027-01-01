using System.Collections.Immutable;
using System.Globalization;
using Basic.Reference.Assemblies;
using CodeQuest.Core.Coding;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Emit;
using DiagnosticSeverity = Microsoft.CodeAnalysis.DiagnosticSeverity;

namespace CodeQuest.Runner.Wasm;

/// <param name="Data">The files that aren't code, for the program to read.</param>
/// <param name="TypeName">Metadata name of the type holding the learner's Main.</param>
/// <param name="MethodName">The learner's own method, not the compiler's blocking wrapper around an async Main.</param>
internal sealed record CompiledProgram(byte[] Assembly, byte[] Symbols, string TypeName, string MethodName, int ParameterCount)
{
    public IReadOnlyList<SourceFile> Data { get; init; } = [];
}

/// <summary>Compiles like CodeQuest.Sandbox's CSharpRunner. Keep the two in step.</summary>
internal static class Compiler
{
    private const string AssemblyName = "main";
    internal const string ShimName = "__CodeQuestConsole";

    private static readonly CSharpParseOptions ParseOptions = new(LanguageVersion.Latest);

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
        path: "",
        encoding: System.Text.Encoding.UTF8);

    /// <summary>
    /// Console members that throw PlatformNotSupportedException in a browser but do nothing visible when a
    /// desktop program's output is redirected. Calls to them are pointed here instead.
    /// </summary>
    private static readonly SyntaxTree ConsoleShim = CSharpSyntaxTree.ParseText(
        """
        #nullable enable
        internal static class __CodeQuestConsole
        {
            public static global::System.IO.TextWriter Output = global::System.IO.TextWriter.Null;
            public static global::System.IO.TextWriter Errors = global::System.IO.TextWriter.Null;

            public static global::System.IO.Stream OpenStandardOutput() => new __CodeQuestStream(Output);
            public static global::System.IO.Stream OpenStandardOutput(int bufferSize) => OpenStandardOutput();
            public static global::System.IO.Stream OpenStandardError() => new __CodeQuestStream(Errors);
            public static global::System.IO.Stream OpenStandardError(int bufferSize) => OpenStandardError();

            public static global::System.ConsoleColor ForegroundColor { get; set; } = global::System.ConsoleColor.Gray;
            public static global::System.ConsoleColor BackgroundColor { get; set; }
            public static string Title { get; set; } = "";
            public static bool CursorVisible { get; set; } = true;
            public static int CursorLeft { get; set; }
            public static int CursorTop { get; set; }
            public static int WindowWidth { get; set; } = 80;
            public static int WindowHeight { get; set; } = 24;
            public static int BufferWidth { get; set; } = 80;
            public static int BufferHeight { get; set; } = 300;
            public static bool TreatControlCAsInput { get; set; }
            public static void ResetColor() { ForegroundColor = global::System.ConsoleColor.Gray; BackgroundColor = default; }
            public static void Clear() { }
            public static void Beep() { }
            public static void Beep(int frequency, int duration) { }
            public static void SetCursorPosition(int left, int top) { CursorLeft = left; CursorTop = top; }
            public static (int Left, int Top) GetCursorPosition() => (CursorLeft, CursorTop);
        }

        /// <summary>A standard stream: UTF-8 bytes in, text out to the page.</summary>
        internal sealed class __CodeQuestStream(global::System.IO.TextWriter target) : global::System.IO.Stream
        {
            private readonly global::System.Text.Decoder decoder = global::System.Text.Encoding.UTF8.GetDecoder();

            public override bool CanRead => false;
            public override bool CanSeek => false;
            public override bool CanWrite => true;
            public override long Length => throw new global::System.NotSupportedException();
            public override long Position
            {
                get => throw new global::System.NotSupportedException();
                set => throw new global::System.NotSupportedException();
            }

            public override void Write(byte[] buffer, int offset, int count)
            {
                var chars = new char[global::System.Text.Encoding.UTF8.GetMaxCharCount(count)];
                target.Write(chars, 0, decoder.GetChars(buffer, offset, count, chars, 0));
            }

            public override void Flush() { }
            public override int Read(byte[] buffer, int offset, int count) => throw new global::System.NotSupportedException();
            public override long Seek(long offset, global::System.IO.SeekOrigin origin) => throw new global::System.NotSupportedException();
            public override void SetLength(long value) => throw new global::System.NotSupportedException();
        }
        """,
        ParseOptions,
        path: "",
        encoding: System.Text.Encoding.UTF8);

    /// <summary>
    /// The learner's trees have no path and take their file names from this line instead. For a tree with a path,
    /// Roslyn hashes the source on a thread-pool task and then blocks on it, which a browser can't do.
    /// </summary>
    private static string Named(SourceFile file) => $"#line 1 \"{file.Name}\"\n{file.Content}";

    private static readonly HashSet<string> Shimmed =
    [
        // Only the console class's own members: the stream class's Write mustn't capture Console.Write.
        .. ConsoleShim.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>().First().Members.Select(n => n switch
        {
            PropertyDeclarationSyntax p => p.Identifier.Text,
            MethodDeclarationSyntax m => m.Identifier.Text,
            _ => "",
        }).Where(n => n.Length > 0),
    ];

    private static readonly Lazy<ImmutableArray<MetadataReference>> References =
        new(() => [.. Net100.References.All]);

    public static string Describe() => string.Create(
        CultureInfo.InvariantCulture,
        $"C# {LanguageVersionFacts.ToDisplayString(LanguageVersion.Latest.MapSpecifiedToEffectiveVersion())} on .NET {Environment.Version} (WebAssembly)");

    public static (IReadOnlyList<CodeDiagnostic> Diagnostics, CompiledProgram? Program) Compile(IReadOnlyList<SourceFile> files)
    {
        if (!SourceFiles.AreValid(files)) { throw new ArgumentException("Those files can't be compiled.", nameof(files)); }

        var trees = files
            .Where(f => f.Name.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
            .Select(f => CSharpSyntaxTree.ParseText(Named(f), ParseOptions, encoding: System.Text.Encoding.UTF8))
            .ToList();
        var names = files.Where(f => f.Name.EndsWith(".cs", StringComparison.OrdinalIgnoreCase)).Select(f => f.Name).ToList();
        List<SourceFile> data = [.. files.Where(f => !f.Name.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))];
        var compilation = CSharpCompilation.Create(
            AssemblyName,
            [GlobalUsings, .. trees],
            References.Value,
            new CSharpCompilationOptions(
                OutputKind.ConsoleApplication,
                nullableContextOptions: NullableContextOptions.Enable,
                optimizationLevel: OptimizationLevel.Debug,
                allowUnsafe: false,
                concurrentBuild: false));

        using var assembly = new MemoryStream();
        using var symbols = new MemoryStream();
        var emit = Emit(compilation, assembly, symbols);

        var diagnostics = emit.Diagnostics
            .Where(d => d.Severity is DiagnosticSeverity.Error or DiagnosticSeverity.Warning)
            .Where(d => trees.Contains(d.Location.SourceTree!) || d.Severity == DiagnosticSeverity.Error)
            .Where(d => d.Id != "CS8019") // unnecessary using: noise for learners
            .OrderBy(d => trees.IndexOf(d.Location.SourceTree!))
            .ThenBy(d => d.Location.SourceSpan.Start)
            .Select(d =>
            {
                var span = d.Location.GetLineSpan();
                var tree = trees.IndexOf(d.Location.SourceTree!);
                var inUserCode = tree >= 0;
                var name = inUserCode ? names[tree] : null;
                return new CodeDiagnostic(
                    d.Severity == DiagnosticSeverity.Error ? Core.Coding.DiagnosticSeverity.Error : Core.Coding.DiagnosticSeverity.Warning,
                    d.GetMessage(CultureInfo.InvariantCulture),
                    inUserCode ? Math.Max(1, span.StartLinePosition.Line) : 1, // line 0 is the directive
                    inUserCode ? span.StartLinePosition.Character + 1 : 1,
                    d.Id,
                    name == "Program.cs" ? null : name);
            })
            .Take(20)
            .ToList();

        if (!emit.Success || compilation.GetEntryPoint(default) is not { } entry)
        {
            return (diagnostics, null);
        }

        var typeName = entry.ContainingType.MetadataName;
        for (var outer = entry.ContainingType.ContainingType; outer is not null; outer = outer.ContainingType)
        {
            typeName = outer.MetadataName + "+" + typeName;
        }

        if (entry.ContainingNamespace is { IsGlobalNamespace: false } ns)
        {
            typeName = ns.ToDisplayString() + "." + typeName;
        }

        // Only now, with the diagnostics taken from the learner's own text, redirect unsupported Console calls.
        if (RedirectConsole(compilation, trees) is { } redirected)
        {
            using var newAssembly = new MemoryStream();
            using var newSymbols = new MemoryStream();
            if (Emit(redirected, newAssembly, newSymbols).Success)
            {
                return (diagnostics, new CompiledProgram(newAssembly.ToArray(), newSymbols.ToArray(), typeName, entry.MetadataName, entry.Parameters.Length) { Data = data });
            }
        }

        return (diagnostics, new CompiledProgram(assembly.ToArray(), symbols.ToArray(), typeName, entry.MetadataName, entry.Parameters.Length) { Data = data });
    }

    private static EmitResult Emit(CSharpCompilation compilation, Stream assembly, Stream symbols) =>
        compilation.Emit(assembly, symbols, options: new EmitOptions(debugInformationFormat: DebugInformationFormat.PortablePdb));

    /// <summary>Swaps e.g. <c>Console.Clear</c> for the shim. Lines don't move, so stack traces stay right.</summary>
    private static CSharpCompilation? RedirectConsole(CSharpCompilation compilation, IReadOnlyList<SyntaxTree> trees)
    {
        var console = compilation.GetTypeByMetadataName("System.Console");
        CSharpCompilation? redirected = null;
        foreach (var tree in trees)
        {
            var model = compilation.GetSemanticModel(tree);
            var root = tree.GetRoot();
            var targets = root.DescendantNodes()
                .OfType<SimpleNameSyntax>()
                .Where(name => Shimmed.Contains(name.Identifier.Text))
                .Where(name =>
                {
                    var info = model.GetSymbolInfo(name);
                    var symbol = info.Symbol ?? info.CandidateSymbols.FirstOrDefault();
                    return symbol is not null && SymbolEqualityComparer.Default.Equals(symbol.ContainingType, console);
                })
                .Select(name => name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? (ExpressionSyntax)access : name)
                .ToList();

            if (targets.Count == 0) { continue; }

            var newRoot = root.ReplaceNodes(targets, (original, _) =>
            {
                var member = original is MemberAccessExpressionSyntax access ? access.Name.Identifier.Text : ((SimpleNameSyntax)original).Identifier.Text;
                return SyntaxFactory.ParseExpression($"global::{ShimName}.{member}").WithTriviaFrom(original);
            });

            redirected = (redirected ?? compilation).ReplaceSyntaxTree(tree, tree.WithRootAndOptions(newRoot, ParseOptions));
        }

        return redirected?.AddSyntaxTrees(ConsoleShim);
    }
}
