using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace CodeQuest.Sandbox;

/// <summary>
/// A program and everything it starts, so all of it can be ended together. Killing by parent and child
/// links isn't enough: once a program exits, what it left running is no longer linked to it. So on
/// Windows the program is put in a Job Object, and on Linux it starts as the leader of its own process
/// group (through <c>setsid</c>). Where neither exists, only the tree that is still linked is killed.
/// </summary>
internal sealed partial class ProcessTree : IDisposable
{
    private static readonly Lazy<string?> SetsidPath = new(() => OperatingSystem.IsLinux() ? ProcessSandbox.FindOnPath("setsid") : null);

    private readonly Process process;
    private readonly SafeFileHandle? job;
    private readonly int processGroup;

    /// <summary>Wraps a program that was just started with the command from <see cref="Wrap"/>.</summary>
    public ProcessTree(Process process)
    {
        this.process = process;
        if (OperatingSystem.IsWindows())
        {
            job = CreateKillOnCloseJob(process);
        }
        else if (SetsidPath.Value is not null)
        {
            processGroup = process.Id;
        }
    }

    /// <summary>The command to start, so that the program leads its own process group on Linux.</summary>
    public static void Wrap(ProcessStartInfo start)
    {
        if (SetsidPath.Value is not { } setsid) { return; }

        start.ArgumentList.Insert(0, start.FileName);
        start.FileName = setsid;
    }

    public void Kill()
    {
        if (job is not null)
        {
            TerminateJobObject(job, 1);
        }

        if (processGroup > 0)
        {
            // A negative id means the whole group. Fails harmlessly when nothing is left in it.
            _ = SendSignal(-processGroup, 9);
        }

        try { process.Kill(entireProcessTree: true); }
        catch (InvalidOperationException) { }
        catch (Win32Exception) { }
        // Some of the tree couldn't be killed: on Windows, a child that is already on its way out.
        catch (AggregateException e) when (e.InnerExceptions.All(inner => inner is Win32Exception)) { }
    }

    public void Dispose() => job?.Dispose();

    private static SafeFileHandle? CreateKillOnCloseJob(Process process)
    {
        const int extendedLimitInformation = 9;
        const uint killOnJobClose = 0x2000;

        var handle = CreateJobObject(IntPtr.Zero, null);
        var limits = new ExtendedLimits { Basic = new BasicLimits { LimitFlags = killOnJobClose } };
        try
        {
            if (!handle.IsInvalid
                && SetInformationJobObject(handle, extendedLimitInformation, ref limits, Marshal.SizeOf<ExtendedLimits>())
                && AssignProcessToJobObject(handle, process.SafeHandle))
            {
                return handle;
            }
        }
        catch (InvalidOperationException)
        {
            // The program already exited.
        }

        handle.Dispose();
        return null;
    }

    [DllImport("libc", EntryPoint = "kill")]
    private static extern int SendSignal(int processId, int signal);

    [DllImport("kernel32.dll", EntryPoint = "CreateJobObjectW", CharSet = CharSet.Unicode)]
    private static extern SafeFileHandle CreateJobObject(IntPtr attributes, string? name);

    [DllImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetInformationJobObject(SafeFileHandle job, int infoClass, ref ExtendedLimits info, int length);

    [DllImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool AssignProcessToJobObject(SafeFileHandle job, SafeProcessHandle process);

    [DllImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool TerminateJobObject(SafeFileHandle job, uint exitCode);

    [StructLayout(LayoutKind.Sequential)]
    private struct BasicLimits
    {
        public long PerProcessUserTimeLimit;
        public long PerJobUserTimeLimit;
        public uint LimitFlags;
        public UIntPtr MinimumWorkingSetSize;
        public UIntPtr MaximumWorkingSetSize;
        public uint ActiveProcessLimit;
        public UIntPtr Affinity;
        public uint PriorityClass;
        public uint SchedulingClass;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct IoCounters
    {
        public ulong ReadOperations, WriteOperations, OtherOperations, ReadBytes, WriteBytes, OtherBytes;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ExtendedLimits
    {
        public BasicLimits Basic;
        public IoCounters Io;
        public UIntPtr ProcessMemoryLimit;
        public UIntPtr JobMemoryLimit;
        public UIntPtr PeakProcessMemoryUsed;
        public UIntPtr PeakJobMemoryUsed;
    }
}
