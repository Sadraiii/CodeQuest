namespace CodeQuest.Core.Coding;

public enum CodeLanguage
{
    Python = 1,
    CSharp = 2,
    JavaScript = 3,
    TypeScript = 4,

    /// <summary>A page of HTML with its CSS.</summary>
    Html = 5,
    React = 6,
}

public static class CodeLanguages
{
    /// <summary>Runs in the browser or the phone's web view, not as a process on the computer.</summary>
    public static bool IsWeb(this CodeLanguage language) => language >= CodeLanguage.JavaScript;

    public static string Label(this CodeLanguage language) => language switch
    {
        CodeLanguage.CSharp => "C#",
        CodeLanguage.Html => "HTML/CSS",
        _ => language.ToString(),
    };

    /// <summary>The editors' name for the language.</summary>
    public static string EditorMode(this CodeLanguage language) => language switch
    {
        CodeLanguage.CSharp => "csharp",
        CodeLanguage.JavaScript => "javascript",
        CodeLanguage.TypeScript => "typescript",
        CodeLanguage.Html => "html",
        CodeLanguage.React => "javascript",
        _ => "python",
    };

    /// <summary>How a program in this language prints a line.</summary>
    public static string PrintCall(this CodeLanguage language) => language switch
    {
        CodeLanguage.Python => "print",
        CodeLanguage.CSharp => "Console.WriteLine",
        _ => "console.log",
    };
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
/// <param name="File">The file it is in; null means the program's entry file.</param>
public sealed record CodeDiagnostic(DiagnosticSeverity Severity, string Message, int Line, int Column, string? Code = null, string? File = null);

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

/// <summary>One file of a program. Every file sits in the same folder.</summary>
public sealed record SourceFile(string Name, string Content);

public static class SourceFiles
{
    public const int MaxFiles = 10;

    /// <summary>Where a program starts: Python runs this file, C# gives it to a program of one file.</summary>
    public static string EntryName(CodeLanguage language) => language switch
    {
        CodeLanguage.CSharp => "Program.cs",
        CodeLanguage.JavaScript => "main.js",
        CodeLanguage.TypeScript => "main.ts",
        CodeLanguage.Html => "index.html",
        CodeLanguage.React => "App.jsx",
        _ => "main.py",
    };

    /// <summary>A plain file name: no folders, nothing a file system reads as anything else.</summary>
    public static bool IsPlainName(string name) =>
        name is { Length: > 0 and <= 60 } && name[0] != '.' && name.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' or '.');

    /// <summary>Whether a runner can take these files.</summary>
    public static bool AreValid(IReadOnlyList<SourceFile> files)
    {
        ArgumentNullException.ThrowIfNull(files);
        return files.Count is > 0 and <= MaxFiles
            && files.All(f => IsPlainName(f.Name) && f.Content is not null)
            // Windows and Apple file systems don't tell Hero.py from hero.py.
            && files.Select(f => f.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() == files.Count;
    }
}

public static class CodeRunnerExtensions
{
    /// <summary>Runs a program that is a single file.</summary>
    public static Task<RunOutcome> RunAsync(
        this ICodeRunner runner, CodeLanguage language, string code, IReadOnlyList<string> inputs, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(runner);
        ArgumentNullException.ThrowIfNull(code);
        return runner.RunAsync(language, [new SourceFile(SourceFiles.EntryName(language), code)], inputs, cancellationToken);
    }
}

/// <summary>
/// Runs learner code outside the web process, with time, memory and output limits.
/// </summary>
public interface ICodeRunner
{
    /// <param name="files">The program. Python needs a <c>main.py</c>; C# compiles every <c>.cs</c> file together.
    /// The size limit is for all of them together.</param>
    /// <param name="inputs">The stdin to feed each run. Pass one empty string for a single run.</param>
    Task<RunOutcome> RunAsync(CodeLanguage language, IReadOnlyList<SourceFile> files, IReadOnlyList<string> inputs, CancellationToken cancellationToken = default);

    /// <summary>Whether each language's runtime was found, with a version or a reason.</summary>
    Task<IReadOnlyList<RuntimeStatus>> GetRuntimesAsync(CancellationToken cancellationToken = default);
}

public sealed record RuntimeStatus(CodeLanguage Language, bool Available, string Description);
