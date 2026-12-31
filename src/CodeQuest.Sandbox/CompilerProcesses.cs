using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.Json;

namespace CodeQuest.Sandbox;

/// <summary>
/// Keeps compiler processes (see <see cref="CompileWorker"/>) running between compiles, because starting
/// one and warming up Roslyn takes far longer than a compile. One that runs too long is killed, and the
/// next compile starts a fresh one. There are never more than the number of programs allowed at once.
/// </summary>
internal sealed class CompilerProcesses(SandboxOptions options) : IDisposable
{
    private readonly ConcurrentBag<Process> idle = [];
    private volatile bool disposed;

    /// <returns>Null when the compiler had to be stopped, or ran out of memory.</returns>
    public async Task<CompileResponse?> CompileAsync(string dotnet, CompileRequest request, CancellationToken cancellationToken)
    {
        if (!idle.TryTake(out var worker) || worker.HasExited)
        {
            worker?.Dispose();
            worker = Start(dotnet);
        }

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(options.CompileTimeoutSeconds));
        var reusable = false;
        try
        {
            await worker.StandardInput.WriteLineAsync(JsonSerializer.Serialize(request).AsMemory(), timeout.Token);
            await worker.StandardInput.FlushAsync(timeout.Token);
            // WaitAsync as well: on Windows a read from a pipe can't be cancelled, only abandoned.
            var line = await worker.StandardOutput.ReadLineAsync(timeout.Token).AsTask().WaitAsync(timeout.Token);
            reusable = line is not null;
            return line is null ? null : JsonSerializer.Deserialize<CompileResponse>(line);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return null;
        }
        catch (IOException)
        {
            // The compiler died while being written to.
            return null;
        }
        finally
        {
            if (reusable && !disposed) { idle.Add(worker); }
            else { Stop(worker); }
        }
    }

    public void Dispose()
    {
        disposed = true;
        while (idle.TryTake(out var worker)) { Stop(worker); }
    }

    private Process Start(string dotnet)
    {
        var start = new ProcessStartInfo(dotnet)
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardInputEncoding = CompileWorker.Utf8,
            StandardOutputEncoding = CompileWorker.Utf8,
        };
        start.ArgumentList.Add("exec");
        start.ArgumentList.Add(typeof(CompileWorker).Assembly.Location);
        start.ArgumentList.Add("compile");
        start.ArgumentList.Add(options.CompileTimeoutSeconds.ToString(System.Globalization.CultureInfo.InvariantCulture));
        // A ceiling on the compiler's memory (hexadecimal: 1 GB).
        start.Environment["DOTNET_GCHeapHardLimit"] = "0x40000000";
        return Process.Start(start) ?? throw new InvalidOperationException("The C# compiler didn't start.");
    }

    private static void Stop(Process worker)
    {
        try { worker.Kill(); }
        catch (InvalidOperationException) { }
        catch (System.ComponentModel.Win32Exception) { }

        worker.Dispose();
    }
}
