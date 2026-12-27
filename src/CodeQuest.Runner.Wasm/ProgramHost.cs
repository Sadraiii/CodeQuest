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

    public static CompiledProgram? Current { get; set; }

    public static async Task<RunReply> RunAsync(string stdin)
    {
        var program = Current ?? throw new InvalidOperationException("Nothing has been compiled.");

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
        var dirty = Timer.ActiveCount > 0 || ThreadPool.PendingWorkItemCount > 0;
        stdout.Close();
        stderr.Close();
        return new RunReply(status.ToString(), exitCode, diagnostics, dirty);
    }

    /// <summary>The exception as the desktop runtime prints it, with "Program.cs:line N" on the learner's frames.</summary>
    private static string Describe(Exception ex, Assembly assembly, CompiledProgram program)
    {
        // Leave out the frames that only say how this app called the program.
        var text = string.Join('\n', ex.ToString().Split('\n').Where(l =>
            !l.Contains("at System.Reflection.", StringComparison.Ordinal) && !l.Contains("at CodeQuest.Runner.", StringComparison.Ordinal)));
        if (text.Contains("Program.cs:line ", StringComparison.Ordinal)) { return text; }

        var line = Symbols.FindLine(ex, assembly, program.Symbols);
        return line is null ? text : string.Create(CultureInfo.InvariantCulture, $"{text}\n   at Program in Program.cs:line {line}");
    }

    private static IReadOnlyList<CodeDiagnostic> ParseException(string trace)
    {
        var match = LineRegex().Match(trace);
        if (!match.Success) { return []; }

        var line = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        return [new CodeDiagnostic(DiagnosticSeverity.Error, trace.Split('\n')[0].Trim(), line, 1)];
    }

    [GeneratedRegex(@"Program\.cs:line (\d+)")]
    private static partial Regex LineRegex();

    /// <summary>Hands every write to the page at once, so output survives the worker being stopped.</summary>
    private sealed class HostWriter(bool isError) : TextWriter
    {
        private bool closed;

        public override Encoding Encoding => Encoding.UTF8;

        public override void Write(char value) => Send(value.ToString());

        public override void Write(string? value) => Send(value);

        public override void Write(char[] buffer, int index, int count) => Send(new string(buffer, index, count));

        public override void Write(ReadOnlySpan<char> buffer) => Send(new string(buffer));

        public override void WriteLine(string? value) => Send(value + NewLine);

        public override void Close() => closed = true;

        private void Send(string? text)
        {
            if (!closed && !string.IsNullOrEmpty(text)) { RunnerExports.Output(text, isError); }
        }
    }
}
