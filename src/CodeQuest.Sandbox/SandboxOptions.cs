namespace CodeQuest.Sandbox;

/// <summary>Limits and tool paths for running learner code. Bound from the "Sandbox" configuration section.</summary>
public sealed class SandboxOptions
{
    public const string Section = "Sandbox";

    /// <summary>Wall-clock limit for one run of the program.</summary>
    public int TimeoutSeconds { get; set; } = 5;

    /// <summary>Wall-clock limit for compiling C#, including starting the compiler the first time.</summary>
    public int CompileTimeoutSeconds { get; set; } = 20;

    /// <summary>Memory limit for the program's process, in megabytes.</summary>
    public int MemoryLimitMb { get; set; } = 256;

    /// <summary>Stdout and stderr together are cut off (and the program stopped) past this many characters.</summary>
    public int MaxOutputChars { get; set; } = 20_000;

    /// <summary>Longest program accepted, in characters.</summary>
    public int MaxCodeChars { get; set; } = 20_000;

    /// <summary>How many programs may run at once. Others wait their turn.</summary>
    public int MaxConcurrentRuns { get; set; } = 2;

    /// <summary>
    /// The Python 3 interpreter. Leave empty to look for <c>python3</c>, then <c>python</c>, then
    /// <c>py</c> (the Windows launcher) on the PATH.
    /// </summary>
    public string? PythonPath { get; set; }

    /// <summary>The <c>dotnet</c> host used to run compiled C#. Leave empty to use the one running this app.</summary>
    public string? DotnetPath { get; set; }
}
