using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using CodeQuest.Core.Coding;

namespace CodeQuest.Runner.Wasm;

/// <summary>Runs the compiled program inside this runtime, as if it were its own process.</summary>
internal static partial class ProgramHost
{
    /// <summary>What a shell reports for an unhandled .NET exception on Linux (SIGABRT).</summary>
    private const int CrashExitCode = 134;

    private const string WorkFolder = "/tmp/codequest-run";

    /// <summary>Retaining more than this after a run means the next one needs a fresh runtime.</summary>
    private const long RecycleAfterBytes = 32 * 1024 * 1024;

    private static readonly Dictionary<string, string> BaseEnvironment = ReadEnvironment();
    private static long? baselineBytes;

    public static CompiledProgram? Current { get; set; }

    public static async Task<RunReply> RunAsync(string stdin)
    {
        var program = Current ?? throw new InvalidOperationException("Nothing has been compiled.");

        ResetProcess();
        foreach (var file in program.Data)
        {
            File.WriteAllText(Path.Combine(WorkFolder, file.Name), file.Content);
        }

        // Assemblies are never unloaded, so whatever their static fields hold stays allocated.
        baselineBytes ??= GC.GetTotalMemory(forceFullCollection: true);

        // Loading the bytes again gives a new assembly, so the program's static fields start over.
        var assembly = Assembly.Load(program.Assembly, program.Symbols);
        var stdout = new HostWriter(isError: false);
        var stderr = new HostWriter(isError: true);
        using var input = new StringReader(stdin);
#pragma warning disable CA1416 // only OpenStandardInput is missing in a browser; a StringReader works
        Console.SetIn(input);
#pragma warning restore CA1416
        Console.SetOut(stdout);
        Console.SetError(stderr);

        // Present only if the program uses a redirected Console member. Its standard streams must reach the
        // real output even after the program calls Console.SetOut.
        var shim = assembly.GetType(Compiler.ShimName);
        shim?.GetField("Output")!.SetValue(null, stdout);
        shim?.GetField("Errors")!.SetValue(null, stderr);
        Environment.ExitCode = 0;
        CultureInfo.DefaultThreadCurrentCulture = null;
        CultureInfo.DefaultThreadCurrentUICulture = null;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;

        var status = RunStatus.Success;
        var exitCode = 0;
        IReadOnlyList<CodeDiagnostic> diagnostics = [];
        try
        {
            var method = assembly.GetType(program.TypeName, throwOnError: true)!
                .GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                .Single(m => m.Name == program.MethodName && m.GetParameters().Length == program.ParameterCount && !m.IsGenericMethod);
            var returned = method.Invoke(null, BindingFlags.DoNotWrapExceptions, null, program.ParameterCount == 0 ? null : [Array.Empty<string>()], null);

            // Never block on the task: there is only one thread.
            if (returned is Task task) { await task; }

            exitCode = returned switch
            {
                int code => code,
                Task<int> result => await result,
                _ => Environment.ExitCode,
            };
            if (exitCode != 0) { status = RunStatus.RuntimeError; }
        }
        catch (Exception ex)
        {
            var trace = Describe(ex, assembly, program);
            Console.Error.Write("Unhandled exception. " + trace + "\n");
            if (ex is PlatformNotSupportedException || ex.InnerException is PlatformNotSupportedException)
            {
                Console.Error.Write("Note: this device runs C# on a single thread, so new Thread, .Wait() and .Result on unfinished tasks don't work here. Use await instead.\n");
            }

            status = ex is OutOfMemoryException ? RunStatus.MemoryLimit : RunStatus.RuntimeError;
            exitCode = CrashExitCode;
            diagnostics = ParseException(trace);
        }

        // Anything the program left running must not write into the next run.
        var dirty = Timer.ActiveCount > 0 || ThreadPool.PendingWorkItemCount > 0
            || status == RunStatus.MemoryLimit
            || GC.GetTotalMemory(forceFullCollection: true) - baselineBytes > RecycleAfterBytes;
        stdout.Close();
        stderr.Close();
        return new RunReply(status.ToString(), exitCode, diagnostics, dirty);
    }

    private static Dictionary<string, string> ReadEnvironment() =>
        Environment.GetEnvironmentVariables().Cast<System.Collections.DictionaryEntry>()
            .ToDictionary(e => (string)e.Key, e => (string?)e.Value ?? "", StringComparer.Ordinal);

    /// <summary>Gives the next program the environment variables and the empty folder a new process would have.</summary>
    private static void ResetProcess()
    {
        foreach (var name in ReadEnvironment().Keys.Where(n => !BaseEnvironment.ContainsKey(n)))
        {
            Environment.SetEnvironmentVariable(name, null);
        }

        foreach (var (name, value) in BaseEnvironment)
        {
            Environment.SetEnvironmentVariable(name, value);
        }

        var folder = Directory.CreateDirectory(WorkFolder);
        Directory.SetCurrentDirectory(WorkFolder);
        foreach (var entry in folder.EnumerateFileSystemInfos().ToList())
        {
            if (entry is DirectoryInfo directory) { directory.Delete(recursive: true); }
            else { entry.Delete(); }
        }
    }

    /// <summary>The exception as the desktop runtime prints it, with "Program.cs:line N" on the learner's frames.</summary>
    private static string Describe(Exception ex, Assembly assembly, CompiledProgram program)
    {
        // Leave out the frames that only say how this app called the program.
        var text = string.Join('\n', ex.ToString().Split('\n').Where(l =>
            !l.Contains("at System.Reflection.", StringComparison.Ordinal) && !l.Contains("at CodeQuest.Runner.", StringComparison.Ordinal)));
        if (LineRegex().IsMatch(text)) { return text; }

        var place = Symbols.FindLine(ex, assembly, program.Symbols);
        return place is not var (file, line) ? text : string.Create(CultureInfo.InvariantCulture, $"{text}\n   at Program in {file}:line {line}");
    }

    private static IReadOnlyList<CodeDiagnostic> ParseException(string trace)
    {
        var match = LineRegex().Match(trace);
        if (!match.Success) { return []; }

        var line = int.Parse(match.Groups["line"].Value, CultureInfo.InvariantCulture);
        var name = match.Groups["name"].Value;
        return [new CodeDiagnostic(DiagnosticSeverity.Error, trace.Split('\n')[0].Trim(), line, 1, File: name == "Program.cs" ? null : name)];
    }

    [GeneratedRegex(@"(?<name>[A-Za-z0-9_.-]+\.cs):line (?<line>\d+)")]
    private static partial Regex LineRegex();

    /// <summary>Hands every write to the page at once, so output survives the worker being stopped.</summary>
    private sealed class HostWriter(bool isError) : TextWriter
    {
        private bool closed;
        private char? held; // first half of a surrogate pair, waiting for the second

        public override Encoding Encoding => Encoding.UTF8;

        public override void Write(char value) => Send(value.ToString());

        public override void Write(string? value) => Send(value);

        public override void Write(char[] buffer, int index, int count) => Send(new string(buffer, index, count));

        public override void Write(ReadOnlySpan<char> buffer) => Send(new string(buffer));

        public override void WriteLine(string? value) => Send(value + NewLine);

        public override void Close()
        {
            if (held is { } half && !closed) { RunnerExports.Output(half.ToString(), isError); }
            held = null;
            closed = true;
        }

        private void Send(string? text)
        {
            if (closed || string.IsNullOrEmpty(text)) { return; }

            text = held + text;
            held = char.IsHighSurrogate(text[^1]) ? text[^1] : null;
            if (held is not null) { text = text[..^1]; }

            if (text.Length > 0) { RunnerExports.Output(text, isError); }
        }
    }
}
