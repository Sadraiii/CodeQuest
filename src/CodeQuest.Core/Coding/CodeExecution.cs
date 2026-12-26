namespace CodeQuest.Core.Coding;

public enum CodeLanguage
{
    Python = 1,
    CSharp = 2,
}

public enum RunStatus
{
    /// <summary>The program ran and exited with code 0.</summary>
    Success = 1,

    /// <summary>C# only: the code didn't compile, so nothing ran.</summary>
    CompileError = 2,

    /// <summary>The program crashed or exited with a non-zero code.</summary>
    RuntimeError = 3,

    /// <summary>The program ran longer than the time limit and was stopped.</summary>
    TimedOut = 4,

    /// <summary>The program used more memory than allowed and was stopped.</summary>
    MemoryLimit = 5,

    /// <summary>The program printed more output than allowed and was stopped.</summary>
    OutputLimit = 6,

    /// <summary>The language's runtime isn't installed or couldn't be started.</summary>
    Unavailable = 7,

    /// <summary>Skipped, because an earlier run already hit the time limit.</summary>
    NotRun = 8,
}

public enum DiagnosticSeverity
{
    Error = 1,
    Warning = 2,
}

/// <summary>A compile or runtime error pinned to a place in the learner's code (1-based line and column).</summary>
public sealed record CodeDiagnostic(DiagnosticSeverity Severity, string Message, int Line, int Column, string? Code = null);

/// <summary>One run of the program with one stdin input.</summary>
public sealed record ExecutionResult(
    RunStatus Status, string Stdout, string Stderr, int? ExitCode, TimeSpan Duration, IReadOnlyList<CodeDiagnostic> Diagnostics)
{
    public bool Succeeded => Status == RunStatus.Success;
}

/// <summary>The outcome of running code against one or more inputs. C# is compiled once and run per input.</summary>
/// <param name="Compilation">Compile errors and warnings (C#). Empty for Python.</param>
/// <param name="Runs">One result per input, in order. Empty when compilation failed or the runtime is unavailable.</param>
public sealed record RunOutcome(
    RunStatus Status, IReadOnlyList<CodeDiagnostic> Compilation, IReadOnlyList<ExecutionResult> Runs, string? Message = null);

/// <summary>
/// Runs learner code outside the web process, with time, memory and output limits.
/// </summary>
public interface ICodeRunner
{
    /// <param name="inputs">The stdin to feed each run. Pass one empty string for a single run.</param>
    Task<RunOutcome> RunAsync(CodeLanguage language, string code, IReadOnlyList<string> inputs, CancellationToken cancellationToken = default);

    /// <summary>Whether each language's runtime was found, with a version or a reason.</summary>
    Task<IReadOnlyList<RuntimeStatus>> GetRuntimesAsync(CancellationToken cancellationToken = default);
}

public sealed record RuntimeStatus(CodeLanguage Language, bool Available, string Description);
