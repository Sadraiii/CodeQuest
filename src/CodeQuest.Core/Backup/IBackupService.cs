namespace CodeQuest.Core.Backup;

/// <summary>The figures that tell two copies of someone's progress apart.</summary>
/// <param name="Unknown">Lessons, tasks, loot and so on that this version of CodeQuest doesn't have.</param>
public sealed record BackupSummary(
    string HeroName, DateTime SavedAtUtc, int Level, int Xp, int Lessons, int CodeTasks, int Certificates, int LongestStreak, int Unknown);

/// <summary>A file that can't be used, with a message for the learner.</summary>
public sealed class BackupException : Exception
{
    public BackupException() { }
    public BackupException(string message) : base(message) { }
    public BackupException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>Writes the learner's progress to a file and puts it back, on this device or another.</summary>
public interface IBackupService
{
    /// <summary>Everything the learner has here now.</summary>
    Task<BackupFile> CreateAsync(BrowserState browser, CancellationToken cancellationToken = default);

    Task<BackupSummary> SummariseAsync(BackupFile file, CancellationToken cancellationToken = default);

    /// <summary>
    /// Replaces the learner's progress with the file's, all of it or nothing. What was here is kept first, see
    /// <see cref="GetReplacedAsync"/>.
    /// </summary>
    /// <param name="browser">What this browser holds now, to keep with the progress that is replaced.</param>
    Task RestoreAsync(BackupFile file, BrowserState browser, CancellationToken cancellationToken = default);

    /// <summary>The progress the last restore replaced, or null when there is none.</summary>
    Task<BackupFile?> GetReplacedAsync(CancellationToken cancellationToken = default);
}
