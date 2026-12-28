using System.Diagnostics;

namespace CodeQuest.Tests.Mobile;

/// <summary>The scripts the TestFlight workflow runs. They only run on a Mac runner, so not on Windows.</summary>
public sealed class TestFlightToolsTests
{
    private static readonly string Tools = Path.Combine(RepositoryRoot(), "tools", "mobile");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("UPLOAD SUCCEEDED with no errors", 0)]
    [InlineData("No errors uploading 'CodeQuest.ipa'", 0)]
    [InlineData("ERROR: [altool.1234] Failed to upload package.", 1)]
    [InlineData("UPLOAD SUCCEEDED\nERROR ITMS-90189: Redundant Binary Upload.", 1)]
    [InlineData("UPLOAD FAILED with 1 error", 1)]
    [InlineData("", 1)]
    public async Task Only_a_reported_success_without_errors_passes(string log, int expected)
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Needs bash.");
        var path = Path.GetTempFileName();
        try
        {
            await File.WriteAllTextAsync(path, log + "\n", Ct);
            Assert.Equal(expected, await RunAsync("bash", Path.Combine(Tools, "check-upload.sh"), path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task Signing_masks_the_identity_and_deletes_the_key_files()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Needs python3.");
        Assert.Equal(0, await RunAsync("python3", "-I", Path.Combine(Tools, "test_asc_signing.py")));
    }

    private static async Task<int> RunAsync(string program, params string[] arguments)
    {
        using var process = Process.Start(new ProcessStartInfo(program, arguments) { RedirectStandardOutput = true, RedirectStandardError = true })!;
        var output = process.StandardOutput.ReadToEndAsync(Ct);
        var errors = process.StandardError.ReadToEndAsync(Ct);
        await process.WaitForExitAsync(Ct);
        TestContext.Current.TestOutputHelper?.WriteLine(await output + await errors);
        return process.ExitCode;
    }

    private static string RepositoryRoot()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "CodeQuest.slnx")))
        {
            folder = folder.Parent;
        }

        return folder?.FullName ?? throw new DirectoryNotFoundException("CodeQuest.slnx was not found above the tests.");
    }
}
