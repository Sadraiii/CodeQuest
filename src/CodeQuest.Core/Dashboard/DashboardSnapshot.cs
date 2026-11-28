using CodeQuest.Core.Entities;
using CodeQuest.Core.Progression;

namespace CodeQuest.Core.Dashboard;

/// <summary>Everything the dashboard shows, read in one go.</summary>
public sealed record DashboardSnapshot(
    string DisplayName,
    int TotalXp,
    LevelInfo Level,
    StreakInfo Streak,
    int LessonsCompleted,
    int XpEarnedToday,
    IReadOnlyList<DailyQuestView> DailyQuests,
    TrackProgressView? CurrentPath,
    IReadOnlyList<RecentLessonView> RecentLessons,
    IReadOnlyList<TrackProgressView> Tracks,
    LessonView? RecommendedNext);

public sealed record DailyQuestView(
    int QuestId, string Title, string Description, string Icon, int XpReward, int Progress, int Target)
{
    public bool IsComplete => Progress >= Target;
    public double Fraction => Target == 0 ? 0 : Math.Min(1, (double)Progress / Target);
}

public sealed record RecentLessonView(
    string Title, string TrackName, string TrackSlug, string AccentColor, int XpEarned, DateTime CompletedAtUtc);

public sealed record LessonView(
    int Id, string Slug, string Title, string Summary, string TrackName, string TrackSlug,
    string AccentColor, string Icon, int XpReward, int EstimatedMinutes, Difficulty Difficulty, int Order);

public sealed record TrackProgressView(
    int Id, string Slug, string Name, string Tagline, string AccentColor, string Icon,
    int LessonsCompleted, int LessonCount, int XpEarned)
{
    public double Fraction => LessonCount == 0 ? 0 : (double)LessonsCompleted / LessonCount;
    public int Percent => (int)Math.Round(Fraction * 100);
}
