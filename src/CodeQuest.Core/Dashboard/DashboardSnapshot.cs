using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.Progression;
using CodeQuest.Core.World;

namespace CodeQuest.Core.Dashboard;

/// <summary>Everything the dashboard shows, read in one go.</summary>
public sealed record DashboardSnapshot(
    HeroView Hero,
    int LessonsCompleted,
    int XpEarnedToday,
    IReadOnlyList<QuestStatusView> DailyQuests,
    TrackProgressView? CurrentPath,
    IReadOnlyList<RecentLessonView> RecentLessons,
    IReadOnlyList<TrackProgressView> Tracks,
    LessonView? RecommendedNext,
    BossView? NextBoss,
    int ReviewsDue,
    LintFeeling Lint);

/// <summary>The hero as shown across the app: top bar, sidebar, dashboard and character sheet.</summary>
public sealed record HeroView(
    string Name,
    HeroClass Class,
    LevelInfo Level,
    int TotalXp,
    int Gold,
    StreakInfo Streak,
    string? Title,
    string? Frame,
    int Gems = 0,
    int StreakFreezes = 0,
    HeroLook? Look = null)
{
    public bool IsCreated => Class != HeroClass.None;
    public HeroClassInfo? ClassInfo => IsCreated ? HeroClasses.Get(Class) : null;
}

public sealed record QuestStatusView(
    int Id, string Title, string Description, string? Story, QuestKind Kind, string Icon,
    int XpReward, int GoldReward, int Progress, int Target, string? TrackName, bool IsClaimed)
{
    public bool IsComplete => Progress >= Target;
    public bool CanClaim => IsComplete && !IsClaimed;
    public double Fraction => Target == 0 ? 0 : Math.Min(1, (double)Progress / Target);
}

public sealed record RecentLessonView(
    string Title, string TrackName, string TrackSlug, string AccentColor, int XpEarned, DateTime CompletedAtUtc);

public sealed record LessonView(
    int Id, string Slug, string Title, string Summary, string TrackName, string TrackSlug,
    string AccentColor, string Icon, int XpReward, int EstimatedMinutes, Difficulty Difficulty, int Order);

public sealed record TrackProgressView(
    int Id, string Slug, string Name, string Tagline, string AccentColor, string Icon, string Region,
    int LessonsCompleted, int LessonCount, int XpEarned)
{
    public double Fraction => LessonCount == 0 ? 0 : (double)LessonsCompleted / LessonCount;
    public int Percent => (int)Math.Round(Fraction * 100);
}

public enum BossStatus
{
    Locked,
    Ready,
    Defeated,
}

public sealed record BossView(
    int Id, string Slug, string Name, string Epithet, string Lore,
    string TrackName, string TrackSlug, string Region, string AccentColor,
    int Hp, int UnlockAfterLessons, int LessonsCleared, int XpReward, int GoldReward,
    string? LootName, Rarity? LootRarity, BossStatus Status, int Victories, bool RematchPaidToday = false)
{
    /// <summary>What the next win pays, before any class bonus: rematches pay less than the first win.</summary>
    public int NextXpReward => RematchPaidToday ? 0 : Victories > 0 ? XpReward / RewardRules.RematchDivisor : XpReward;
    public int NextGoldReward => RematchPaidToday ? 0 : Victories > 0 ? GoldReward / RewardRules.RematchDivisor : GoldReward;

    /// <summary>The second boss of a region. The first one guards the region itself and its certificate.</summary>
    public bool IsDeep => WorldMap.IsDeepBoss(Slug);

    public double UnlockFraction => UnlockAfterLessons == 0 ? 1 : Math.Min(1, (double)LessonsCleared / UnlockAfterLessons);
}
