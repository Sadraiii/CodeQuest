using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Progression;
using CodeQuest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services;

public sealed class DashboardService(IDbContextFactory<CodeQuestDbContext> dbFactory, TimeProvider time) : IDashboardService
{
    private const int RecentLessonCount = 5;

    public async Task<DashboardSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        var learner = await db.Learners.AsNoTracking().OrderBy(l => l.Id).FirstAsync(cancellationToken);
        var tracks = await db.Tracks.AsNoTracking()
            .Include(t => t.Lessons)
            .OrderBy(t => t.SortOrder)
            .ToListAsync(cancellationToken);
        var completions = await db.LessonCompletions.AsNoTracking()
            .Where(c => c.LearnerId == learner.Id)
            .ToListAsync(cancellationToken);
        var dailyQuests = await db.Quests.AsNoTracking()
            .Where(q => q.Kind == QuestKind.Daily)
            .OrderBy(q => q.Id)
            .ToListAsync(cancellationToken);

        var lessonsById = tracks.SelectMany(t => t.Lessons).ToDictionary(l => l.Id);
        var tracksById = tracks.ToDictionary(t => t.Id);
        var completedIds = completions.Select(c => c.LessonId).ToHashSet();

        var startOfToday = LearnerClock.StartOfTodayUtc(time);
        var today = completions.Where(c => c.CompletedAtUtc >= startOfToday).ToList();
        var xpToday = today.Sum(c => c.XpEarned);

        var trackViews = tracks.Select(t => ToProgressView(t, completions, lessonsById)).ToList();

        var latest = completions.OrderByDescending(c => c.CompletedAtUtc).FirstOrDefault();
        var currentTrack = latest is null ? tracks.FirstOrDefault() : tracksById[lessonsById[latest.LessonId].TrackId];

        var recent = completions
            .OrderByDescending(c => c.CompletedAtUtc)
            .Take(RecentLessonCount)
            .Select(c =>
            {
                var lesson = lessonsById[c.LessonId];
                var track = tracksById[lesson.TrackId];
                return new RecentLessonView(lesson.Title, track.Name, track.Slug, track.AccentColor, c.XpEarned, c.CompletedAtUtc);
            })
            .ToList();

        var streak = StreakCalculator.Evaluate(learner.CurrentStreak, learner.LongestStreak, learner.LastActiveOn, LearnerClock.Today(time));

        return new DashboardSnapshot(
            learner.DisplayName,
            learner.TotalXp,
            LevelCalculator.FromTotalXp(learner.TotalXp),
            streak,
            completions.Count,
            xpToday,
            dailyQuests.Select(q => ToDailyQuestView(q, today.Count, xpToday, streak)).ToList(),
            currentTrack is null ? null : trackViews.Single(v => v.Id == currentTrack.Id),
            recent,
            trackViews,
            RecommendNext(currentTrack, tracks, completedIds));
    }

    /// <summary>
    /// The next lesson to take: the first unfinished lesson on the current path, or failing that,
    /// the first unfinished lesson in any track.
    /// </summary>
    internal static LessonView? RecommendNext(Track? currentTrack, IEnumerable<Track> tracks, IReadOnlySet<int> completedIds)
    {
        var candidates = currentTrack is null ? tracks : tracks.OrderBy(t => t.Id == currentTrack.Id ? 0 : 1).ThenBy(t => t.SortOrder);
        foreach (var track in candidates)
        {
            var next = track.Lessons.OrderBy(l => l.Order).FirstOrDefault(l => !completedIds.Contains(l.Id));
            if (next is not null)
            {
                return ToLessonView(next, track);
            }
        }

        return null;
    }

    internal static LessonView ToLessonView(Lesson lesson, Track track) => new(
        lesson.Id, lesson.Slug, lesson.Title, lesson.Summary, track.Name, track.Slug, track.AccentColor, track.Icon,
        lesson.XpReward, lesson.EstimatedMinutes, lesson.Difficulty, lesson.Order);

    internal static TrackProgressView ToProgressView(Track track, IEnumerable<LessonCompletion> completions, IReadOnlyDictionary<int, Lesson> lessonsById)
    {
        var mine = completions.Where(c => lessonsById[c.LessonId].TrackId == track.Id).ToList();
        return new TrackProgressView(
            track.Id, track.Slug, track.Name, track.Tagline, track.AccentColor, track.Icon,
            mine.Count, track.Lessons.Count, mine.Sum(c => c.XpEarned));
    }

    private static DailyQuestView ToDailyQuestView(Quest quest, int lessonsToday, int xpToday, StreakInfo streak)
    {
        var progress = quest.Metric switch
        {
            QuestMetric.LessonsCompleted => lessonsToday,
            QuestMetric.XpEarned => xpToday,
            QuestMetric.DaysActive => streak.State == StreakState.Safe ? 1 : 0,
            _ => 0,
        };

        return new DailyQuestView(quest.Id, quest.Title, quest.Description, quest.Icon, quest.XpReward, Math.Min(progress, quest.Target), quest.Target);
    }
}
