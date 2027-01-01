using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Core.Backup;

/// <summary>
/// Everything that belongs to the learner, as it is written to a backup file. Content is named by slug, never
/// by database id, because ids differ between devices. Fields can be added within a version when they have a
/// default; anything an older app would misread needs a new <see cref="CurrentVersion"/>.
/// </summary>
public sealed record BackupFile(
    string Format,
    int Version,
    DateTime SavedAtUtc,
    string Language,
    BackupHero Hero,
    IReadOnlyList<BackupLesson> Lessons,
    IReadOnlyList<BackupLessonStep> LessonSteps,
    IReadOnlyList<BackupSavedLesson> SavedLessons,
    IReadOnlyList<BackupCard> ReviewCards,
    IReadOnlyList<BackupCodeTask> CodeTasks,
    IReadOnlyList<BackupBoss> Bosses,
    IReadOnlyList<BackupOwned> Items,
    IReadOnlyList<BackupOwned> Achievements,
    IReadOnlyList<BackupQuest> Quests,
    IReadOnlyList<BackupChest> Chests,
    IReadOnlyList<BackupReward> Rewards,
    IReadOnlyList<BackupCertificate> Certificates,
    IReadOnlyList<BackupAnswer> Answers,
    IReadOnlyList<BackupDraft> Drafts,
    IReadOnlyList<BackupSnippet> Snippets,
    BrowserState Browser,
    IReadOnlyList<BackupLook>? Looks = null,
    IReadOnlyList<BackupPlacement>? Placements = null)
{
    public const string FormatName = "codequest-backup";
    public const int CurrentVersion = 1;

    /// <summary>The largest file that is opened. Years of answers with code stay well below it.</summary>
    public const int MaxBytes = 50 * 1024 * 1024;
}

public sealed record BackupHero(
    string Name, HeroClass Class, int Xp, int Gold, int Gems, int StreakFreezes, int CurrentStreak, int LongestStreak,
    DateOnly? LastActiveOn, DateTime CreatedAtUtc, DateTime? ResetAtUtc, string? Title, string? Frame);

public sealed record BackupLesson(string Track, string Lesson, DateTime CompletedAtUtc, int Xp, bool FirstTry);

public sealed record BackupLessonStep(string Track, string Lesson, int Step, int TrialMisses, DateTime UpdatedAtUtc);

public sealed record BackupSavedLesson(string Track, string Lesson, DateTime SavedAtUtc);

public sealed record BackupCard(
    string Track, string Lesson, int Box, DateOnly DueOn, DateOnly? LastReviewedOn, int TimesReviewed, int TimesCorrect);

public sealed record BackupCodeTask(
    string Slug, int FailedSubmissions, int HintsRevealed, bool SolutionRevealed, DateTime? CompletedAtUtc, int Xp);

/// <summary>A drawn part put on the hero or on Lint. Title and frame are on <see cref="BackupHero"/>.</summary>
public sealed record BackupLook(HeroClass Class, EquipmentSlot Slot, string Id);

public sealed record BackupBoss(string Slug, DateTime DefeatedAtUtc, int HeartsLeft);

/// <summary>A piece of loot or an achievement, and when the learner got it.</summary>
public sealed record BackupOwned(string Slug, DateTime AtUtc);

public sealed record BackupQuest(string Slug, DateOnly ClaimedOn, DateTime ClaimedAtUtc);

public sealed record BackupChest(string Track, int Chapter, DateTime OpenedAtUtc);

public sealed record BackupReward(
    Guid Id, RewardSource Source, string? SourceKey, string Description, int Xp, int Gold, int Gems, DateTime AtUtc);

public sealed record BackupCertificate(
    string Id, string Track, string LearnerName, DateOnly EarnedOn, DateTime IssuedAtUtc, IReadOnlyList<string> Lessons,
    int CodeTasksPassed, string Boss, int Xp);

public sealed record BackupAnswer(AttemptKind Kind, string Key, bool Correct, string? Code, DateTime AtUtc, int? Choice = null);

public sealed record BackupPlacement(string Track, string Lesson, DateTime TakenAtUtc);

/// <summary>Unfinished code. The time decides between this and the copy the browser keeps.</summary>
public sealed record BackupDraft(string Key, string Content, DateTime? UpdatedAtUtc);

public sealed record BackupSnippet(string Name, CodeLanguage Language, string Code);

/// <summary>What the browser keeps rather than the database. Made and used by <c>js/backup.js</c>.</summary>
/// <param name="Drafts">The browser's own copies of unfinished code and when they were written, by the name they are stored under.</param>
public sealed record BrowserState(string Theme, IReadOnlyDictionary<string, string> Drafts)
{
    public static BrowserState Empty { get; } = new("auto", new Dictionary<string, string>());
}
