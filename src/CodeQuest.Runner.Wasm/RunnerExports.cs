using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using System.Text.Json;
using System.Text.Json.Serialization;
using CodeQuest.Core.Coding;

[assembly: SupportedOSPlatform("browser")]

namespace CodeQuest.Runner.Wasm;

/// <summary>What the worker calls.</summary>
public static partial class RunnerExports
{
    /// <summary>Compiles the program's files (JSON, as <see cref="SourceFile"/>s) and keeps it for <see cref="Run"/>.</summary>
    [JSExport]
    public static string Compile(string files)
    {
        var (diagnostics, program) = Compiler.Compile(JsonSerializer.Deserialize(files, RunnerJson.Default.ListSourceFile)!);
        ProgramHost.Current = program;
        return JsonSerializer.Serialize(new CompileReply(program is not null, diagnostics), RunnerJson.Default.CompileReply);
    }

    /// <summary>Runs the compiled program once. Its output arrives through <see cref="Output"/> as it's written.</summary>
    [JSExport]
    public static async Task<string> Run(string stdin)
    {
        var reply = await ProgramHost.RunAsync(stdin);
        return JsonSerializer.Serialize(reply, RunnerJson.Default.RunReply);
    }

    [JSExport]
    public static string Describe() => Compiler.Describe();

    [JSImport("output", "codequest")]
    internal static partial void Output(string text, bool isError);

    /// <summary>Tells the page to stop this worker now: the program broke a limit.</summary>
    [JSImport("abort", "codequest")]
    internal static partial void Abort(string status);
}

internal sealed record CompileReply(bool Success, IReadOnlyList<CodeDiagnostic> Diagnostics);

/// <param name="Dirty">The program left work behind (timers, queued tasks), so this runtime shouldn't be reused.</param>
internal sealed record RunReply(string Status, int ExitCode, IReadOnlyList<CodeDiagnostic> Diagnostics, bool Dirty);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true)]
[JsonSerializable(typeof(CompileReply))]
[JsonSerializable(typeof(List<SourceFile>))]
[JsonSerializable(typeof(RunReply))]
internal sealed partial class RunnerJson : JsonSerializerContext;
