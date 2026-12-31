using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using CodeQuest.Core.Coding;
using static CodeQuest.Core.Localization.Lang;

namespace CodeQuest.Sandbox;

/// <summary>What to start, and the limits to start it with.</summary>
internal sealed record SandboxProcess(string FileName, IReadOnlyList<string> Arguments, string WorkingDirectory, string Stdin)
{
    public IReadOnlyDictionary<string, string> Environment { get; init; } = new Dictionary<string, string>();

    /// <summary>
    /// Cap the address space and file sizes with <c>prlimit</c> (Linux). Off for .NET: its garbage
    /// collector reserves far more address space than it uses and the runtime maps executable memory
    /// through a file, so it gets a heap limit in its runtime config instead.
    /// </summary>
    public bool LimitAddressSpace { get; init; } = true;
}

/// <summary>
/// Runs a program in its own OS process, never in the web process, and stops it when it breaks a limit:
/// <list type="bullet">
/// <item>Time: the whole process tree is killed after the timeout.</item>
/// <item>Leftovers: whatever the program started is ended when it exits, and waiting for its output
/// has a limit, so a run always finishes. See <see cref="ProcessTree"/>.</item>
/// <item>Memory: on Linux the address space is capped with <c>prlimit</c> when available; on every OS
/// the working set is also watched and the process killed if it goes over.</item>
/// <item>Output: stdout and stderr are capped, and the process is killed once the cap is reached.</item>
/// <item>Environment: the child gets a minimal set of variables and a fresh, empty working folder that
/// is deleted afterwards.</item>
/// </list>
/// This keeps runaway or careless code from hurting your machine or the app. It is not a security
/// boundary against deliberately malicious code: the program runs as your user and can reach the
/// network and the file system. That's fine for learning on your own machine; don't expose the
/// playground to other people.
/// </summary>
internal sealed class ProcessSandbox(SandboxOptions options)
{
    private static readonly string[] OutOfMemoryMarkers = ["MemoryError", "OutOfMemoryException", "Out of memory."];

    /// <summary>How long to wait for the last output once the program and its children are gone.</summary>
    private static readonly TimeSpan OutputGrace = TimeSpan.FromSeconds(2);

    private static readonly Lazy<string?> Prlimit = new(() => OperatingSystem.IsLinux() ? FindOnPath("prlimit") : null);

    public async Task<ExecutionResult> RunAsync(SandboxProcess process, CancellationToken cancellationToken)
    {
        var limitBytes = (long)options.MemoryLimitMb * 1024 * 1024;
        var start = BuildStartInfo(process, limitBytes);
        var stopwatch = Stopwatch.StartNew();

        using var child = new Process { StartInfo = start };
        try
        {
            if (!child.Start())
            {
                return Unavailable(T("Couldn't start {0}.", Path.GetFileName(process.FileName)));
            }
        }
        catch (Win32Exception ex)
        {
            return Unavailable(T("Couldn't start {0}: {1}", Path.GetFileName(process.FileName), ex.Message));
        }

        using var tree = new ProcessTree(child);
        var output = new OutputCollector(options.MaxOutputChars);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(options.TimeoutSeconds));
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(timeout.Token, cancellationToken);
        var stop = RunStatus.Success;

        void Kill(RunStatus reason)
        {
            if (stop == RunStatus.Success) { stop = reason; }
            tree.Kill();
        }

        var stdoutTask = PumpAsync(child.StandardOutput, output, isError: false, () => Kill(RunStatus.OutputLimit));
        var stderrTask = PumpAsync(child.StandardError, output, isError: true, () => Kill(RunStatus.OutputLimit));

        // Not awaited here: writing can block for as long as something holds the pipe without reading.
        var stdinTask = WriteInputAsync(child.StandardInput, process.Stdin, linked.Token);

        var watcher = WatchMemoryAsync(child, limitBytes, () => Kill(RunStatus.MemoryLimit), linked.Token);

        try
        {
            await child.WaitForExitAsync(linked.Token);
        }
        catch (OperationCanceledException)
        {
            Kill(cancellationToken.IsCancellationRequested ? RunStatus.RuntimeError : RunStatus.TimedOut);
            await child.WaitForExitAsync(CancellationToken.None);
        }

        await linked.CancelAsync();
        await watcher;

        // End whatever the program started and left behind; it would otherwise keep the pipes open.
        tree.Kill();
        try
        {
            await Task.WhenAll(stdinTask, stdoutTask, stderrTask).WaitAsync(OutputGrace, CancellationToken.None);
        }
        catch (TimeoutException)
        {
            // Something got out of the process tree and still holds a pipe. Stop waiting for it;
            // disposing the process closes our end.
        }

        stopwatch.Stop();

        var exitCode = child.ExitCode;
        var stderr = output.Stderr;

        // Hitting a memory cap makes Python raise MemoryError, and .NET throw OutOfMemoryException or
        // fail fast with "Out of memory." when its heap limit is reached.
        if (stop == RunStatus.Success && exitCode != 0 && OutOfMemoryMarkers.Any(m => stderr.Contains(m, StringComparison.Ordinal)))
        {
            stop = RunStatus.MemoryLimit;
        }

        var status = stop != RunStatus.Success ? stop : exitCode == 0 ? RunStatus.Success : RunStatus.RuntimeError;
        return new ExecutionResult(status, output.Stdout, stderr, stop is RunStatus.TimedOut or RunStatus.MemoryLimit or RunStatus.OutputLimit ? null : exitCode, stopwatch.Elapsed, []);
    }

    private ProcessStartInfo BuildStartInfo(SandboxProcess process, long limitBytes)
    {
        var start = new ProcessStartInfo
        {
            WorkingDirectory = process.WorkingDirectory,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
            StandardInputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
        };

        if (Prlimit.Value is { } prlimit)
        {
            // Cap the address space, CPU seconds and the size of any file the program writes.
            start.FileName = prlimit;
            start.ArgumentList.Add($"--cpu={options.TimeoutSeconds + 1}");
            if (process.LimitAddressSpace)
            {
                start.ArgumentList.Add($"--as={limitBytes}");
                start.ArgumentList.Add("--fsize=1048576");
            }

            start.ArgumentList.Add("--");
            start.ArgumentList.Add(process.FileName);
        }
        else
        {
            start.FileName = process.FileName;
        }

        foreach (var argument in process.Arguments)
        {
            start.ArgumentList.Add(argument);
        }

        ProcessTree.Wrap(start);

        // Start from an almost empty environment so the program can't see the app's settings or secrets.
        var inherited = new Dictionary<string, string?>(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        foreach (var (name, value) in start.Environment)
        {
            inherited[name] = value;
        }

        start.Environment.Clear();
        foreach (var name in (string[])["PATH", "SYSTEMROOT", "WINDIR", "COMSPEC", "PATHEXT", "LANG", "LC_ALL"])
        {
            if (inherited.TryGetValue(name, out var value) && value is not null)
            {
                start.Environment[name] = value;
            }
        }

        start.Environment["HOME"] = process.WorkingDirectory;
        start.Environment["USERPROFILE"] = process.WorkingDirectory;
        start.Environment["TMP"] = process.WorkingDirectory;
        start.Environment["TEMP"] = process.WorkingDirectory;
        start.Environment["TMPDIR"] = process.WorkingDirectory;
        foreach (var (name, value) in process.Environment)
        {
            start.Environment[name] = value;
        }

        return start;
    }

    private static async Task WriteInputAsync(StreamWriter writer, string input, CancellationToken token)
    {
        try
        {
            await writer.WriteAsync(input.AsMemory(), token);
            writer.Close();
        }
        catch (IOException)
        {
            // The program exited without reading its input. That's allowed.
        }
        catch (OperationCanceledException)
        {
        }
    }

    private static async Task PumpAsync(StreamReader reader, OutputCollector output, bool isError, Action overflow)
    {
        var buffer = new char[4096];
        int read;
        while ((read = await reader.ReadAsync(buffer.AsMemory())) > 0)
        {
            if (!output.Append(buffer.AsSpan(0, read), isError))
            {
                overflow();
                // Keep draining so the process isn't blocked on a full pipe while it dies.
            }
        }
    }

    private static async Task WatchMemoryAsync(Process child, long limitBytes, Action exceeded, CancellationToken token)
    {
        try
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(50));
            while (await timer.WaitForNextTickAsync(token))
            {
                child.Refresh();
                if (child.HasExited) { return; }
                if (child.WorkingSet64 > limitBytes)
                {
                    exceeded();
                    return;
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (InvalidOperationException)
        {
            // The process exited between checks.
        }
    }

    private static ExecutionResult Unavailable(string message) =>
        new(RunStatus.Unavailable, "", message, null, TimeSpan.Zero, []);

    internal static string? FindOnPath(string name)
    {
        var path = System.Environment.GetEnvironmentVariable("PATH") ?? "";
        var extensions = OperatingSystem.IsWindows()
            ? (System.Environment.GetEnvironmentVariable("PATHEXT") ?? ".EXE").Split(';', StringSplitOptions.RemoveEmptyEntries)
            : [""];

        foreach (var dir in path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            foreach (var extension in extensions)
            {
                var candidate = Path.Combine(dir, name + extension);
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }
        }

        return null;
    }

    /// <summary>A fresh, empty folder for one run. Deleted on dispose.</summary>
    internal sealed class Workspace : IDisposable
    {
        public Workspace()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "codequest-run-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public string File(string name) => System.IO.Path.Combine(Path, name);

        /// <summary>Shortens paths in this folder to plain file names: "main.py", not a random temp folder.</summary>
        public string Hide(string text) => text.Replace(Path + System.IO.Path.DirectorySeparatorChar, "", StringComparison.Ordinal);

        public void Dispose()
        {
            try { Directory.Delete(Path, recursive: true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    /// <summary>Collects stdout and stderr up to a shared character limit.</summary>
    private sealed class OutputCollector(int limit)
    {
        private readonly StringBuilder stdout = new();
        private readonly StringBuilder stderr = new();
        private readonly Lock gate = new();

        public string Stdout { get { lock (gate) { return stdout.ToString(); } } }
        public string Stderr { get { lock (gate) { return stderr.ToString(); } } }

        /// <returns>False once the limit is reached.</returns>
        public bool Append(ReadOnlySpan<char> text, bool isError)
        {
            lock (gate)
            {
                var room = limit - stdout.Length - stderr.Length;
                if (room <= 0) { return false; }

                var target = isError ? stderr : stdout;
                target.Append(text[..Math.Min(room, text.Length)]);
                return text.Length <= room;
            }
        }
    }
}
