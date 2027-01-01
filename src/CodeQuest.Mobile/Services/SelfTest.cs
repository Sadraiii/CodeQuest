using CodeQuest.Core.Backup;
using CodeQuest.Core.Coding;
using CodeQuest.Core.Tracks;

namespace CodeQuest.Mobile.Services;

/// <summary>
/// For CI on the simulator: with CODEQUEST_SELFTEST=1 the app checks the database and both runners once its UI
/// is up. Every line starts with "SELFTEST " and goes to the console and to selftest.log in the app's data folder;
/// the last one is "SELFTEST DONE ok" or "SELFTEST DONE fail".
/// </summary>
public sealed class SelfTest(string logPath)
{
    public static bool Requested => Environment.GetEnvironmentVariable("CODEQUEST_SELFTEST") == "1";

    private bool failed;

    public void Start() => File.WriteAllText(logPath, "");

    public async Task RunAsync(ICodeRunner runner, ITrackService tracks, IBackupService backups, PhoneSync sync, IPhoneSystem phone)
    {
        await CheckAsync("database", async () =>
        {
            var found = await tracks.GetTracksAsync();
            return (found.Count > 0, $"tracks={found.Count}");
        });
        await CheckAsync("backup", async () =>
        {
            var file = BackupFormat.Write(await backups.CreateAsync(BrowserState.Empty));
            await backups.RestoreAsync(BackupFormat.Read(file), BrowserState.Empty);
            return (true, $"bytes={file.Length}");
        });
        await CheckRunAsync("python-hello", runner, CodeLanguage.Python, "print(\"hello selftest\")", RunStatus.Success, "hello selftest");
        await CheckRunAsync("csharp-hello", runner, CodeLanguage.CSharp, "Console.WriteLine(\"hello selftest\");", RunStatus.Success, "hello selftest");
        await CheckRunAsync("javascript-hello", runner, CodeLanguage.JavaScript, "console.log(\"hello selftest\")", RunStatus.Success, "hello selftest");
        await CheckRunAsync("typescript-hello", runner, CodeLanguage.TypeScript, "const word: string = \"selftest\";\nconsole.log(`hello ${word}`);", RunStatus.Success, "hello selftest");
        await CheckRunAsync("javascript-timeout", runner, CodeLanguage.JavaScript, "while (true) { }", RunStatus.TimedOut, "");
        await CheckRunAsync("python-timeout", runner, CodeLanguage.Python, "while True:\n    pass", RunStatus.TimedOut, "");
        await CheckRunAsync("csharp-timeout", runner, CodeLanguage.CSharp, "while (true) { }", RunStatus.TimedOut, "");
        // The lesson shortcut reads what the widgets read, so publish it first.
        // Each step is announced, so that a crash or a hang shows where it happened.
        await CheckAsync("sync", async () =>
        {
            Write("sync start");
            var finished = sync.SyncAsync();
            var done = await Task.WhenAny(finished, Task.Delay(TimeSpan.FromSeconds(60))) == finished;
            return (done, done ? "" : "no answer within 60 s");
        });
        await CheckShortcutAsync("shortcut-review", phone, "review", "/review");
        await CheckShortcutAsync("shortcut-lesson", phone, "lesson", "/learn/");
        Done();
    }

    private Task CheckShortcutAsync(string name, IPhoneSystem phone, string shortcut, string expected) =>
        CheckAsync(name, async () =>
        {
            Write($"{name} start");
            phone.RunShortcut(shortcut);
            for (var i = 0; i < 50 && AppLinks.Last?.StartsWith(expected, StringComparison.Ordinal) != true; i++)
            {
                await Task.Delay(100);
            }

            return (AppLinks.Last?.StartsWith(expected, StringComparison.Ordinal) == true, $"route={AppLinks.Last}");
        });

    /// <summary>Also used when the app couldn't get as far as the checks.</summary>
    public void Fail(string name, string detail)
    {
        failed = true;
        Write($"{name} fail {detail}");
    }

    public void Done() => Write(failed ? "DONE fail" : "DONE ok");

    private Task CheckRunAsync(string name, ICodeRunner runner, CodeLanguage language, string code, RunStatus expected, string output) =>
        CheckAsync(name, async () =>
        {
            var outcome = await runner.RunAsync(language, code, [""]);
            var stdout = outcome.Runs.Count > 0 ? outcome.Runs[0].Stdout.Trim() : "";
            return (outcome.Status == expected && stdout == output, $"status={outcome.Status} stdout={stdout} {outcome.Message}");
        });

    private async Task CheckAsync(string name, Func<Task<(bool Passed, string Detail)>> check)
    {
        try
        {
            var (passed, detail) = await check();
            if (passed) { Write($"{name} ok {detail}"); } else { Fail(name, detail); }
        }
#pragma warning disable CA1031 // whatever goes wrong is what the test has to report
        catch (Exception error)
#pragma warning restore CA1031
        {
            Fail(name, $"{error.GetType().Name}: {error.Message}");
        }
    }

    private void Write(string text)
    {
        var line = "SELFTEST " + string.Join(' ', text.Split((char[])['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)).TrimEnd();
        Console.WriteLine(line);
        File.AppendAllText(logPath, line + "\n");
    }
}
