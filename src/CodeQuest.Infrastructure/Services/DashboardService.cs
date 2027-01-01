using CodeQuest.Core.Progression;
using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Infrastructure.Data;
using static CodeQuest.Core.Localization.Lang;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services;

public sealed class DashboardService(IDbContextFactory<CodeQuestDbContext> dbFactory, TimeProvider time) : IDashboardService
{
    private const int RecentLessonCount = 5;

    public async Task<DashboardSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var tracks = await db.Tracks.AsNoTracking()
            .Include(t => t.Lessons)
            .OrderBy(t => t.SortOrder)
            .ToListAsync(cancellationToken);
        var completions = await db.LessonCompletions.AsNoTracking()
            .Where(c => c.LearnerId == learner.Id)
            .ToListAsync(cancellationToken);

        var lessonsById = tracks.SelectMany(t => t.Lessons).ToDictionary(l => l.Id);
        var tracksById = tracks.ToDictionary(t => t.Id);
        var completedIds = completions.Select(c => c.LessonId).ToHashSet();

        var startOfToday = LearnerClock.StartOfTodayUtc(time);
        var xpToday = await db.Rewards.Where(r => r.LearnerId == learner.Id && r.AtUtc >= startOfToday).SumAsync(r => r.Xp, cancellationToken);

        var trackViews = tracks.Select(t => ToProgressView(t, completions, lessonsById)).ToList();

        var latest = completions.OrderByDescending(c => c.CompletedAtUtc).FirstOrDefault();
        var homeTrack = learner.Class == HeroClass.None ? null : tracks.FirstOrDefault(t => t.Slug == HeroClasses.Get(learner.Class).HomeTrackSlug);
        var currentTrack = latest is null ? homeTrack ?? tracks.FirstOrDefault() : tracksById[lessonsById[latest.LessonId].TrackId];

        var recent = completions
            .OrderByDescending(c => c.CompletedAtUtc)
            .Take(RecentLessonCount)
            .Select(c =>
            {
                var lesson = lessonsById[c.LessonId];
                var track = tracksById[lesson.TrackId];
                return new RecentLessonView(T(lesson.Title), T(track.Name), track.Slug, track.AccentColor, c.XpEarned, c.CompletedAtUtc);
            })
            .ToList();

        var dailyQuests = await RewardEngine.GetQuestStatusesAsync(db, learner, time, QuestKind.Daily, cancellationToken);
        var bosses = await GameService.LoadBossViewsAsync(db, learner.Id, time, cancellationToken);
        var nextBoss = bosses.FirstOrDefault(b => b.Status == BossStatus.Ready && b.TrackSlug == currentTrack?.Slug)
            ?? bosses.FirstOrDefault(b => b.Status == BossStatus.Ready)
            ?? bosses.Where(b => b.Status == BossStatus.Locked).OrderByDescending(b => b.UnlockFraction).ThenByDescending(b => b.TrackSlug == currentTrack?.Slug).FirstOrDefault();

        var today = LearnerClock.Today(time);
        var reviewsDue = await db.ReviewCards.CountAsync(c => c.LearnerId == learner.Id && c.DueOn <= today && c.LastReviewedOn != today, cancellationToken);

        return new DashboardSnapshot(
            RewardEngine.ToHeroView(learner, LearnerClock.Today(time)),
            completions.Count,
            xpToday,
            dailyQuests,
            currentTrack is null ? null : trackViews.Single(v => v.Id == currentTrack.Id),
            recent,
            trackViews,
            RecommendNext(currentTrack, tracks, completedIds, await Placements.StartOrdersAsync(db, learner.Id, cancellationToken)),
            nextBoss,
            reviewsDue,
            LintMood.AtHome(
                StreakCalculator.Evaluate(learner.CurrentStreak, learner.LongestStreak, learner.LastActiveOn, today, learner.StreakFreezes),
                learner.LastActiveOn, today));
    }

    /// <summary>
    /// The next lesson to take: the first unfinished lesson on the current path, or failing that,
    /// the first unfinished lesson in any track.
    /// </summary>
    internal static LessonView? RecommendNext(Track? currentTrack, IEnumerable<Track> tracks, IReadOnlySet<int> completedIds, IReadOnlyDictionary<int, int> starts)
    {
        var candidates = currentTrack is null ? tracks : tracks.OrderBy(t => t.Id == currentTrack.Id ? 0 : 1).ThenBy(t => t.SortOrder);
        foreach (var track in candidates)
        {
            var next = NextIn([.. track.Lessons.OrderBy(l => l.Order)], completedIds, starts.GetValueOrDefault(track.Id));
            if (next is not null)
            {
                return ToLessonView(next, track);
            }
        }

        return null;
    }

    /// <summary>The first unfinished lesson from where the level check started, or else the first one left.</summary>
    internal static Lesson? NextIn(IReadOnlyList<Lesson> ordered, IReadOnlySet<int> completedIds, int startOrder) =>
        ordered.FirstOrDefault(l => l.Order >= startOrder && !completedIds.Contains(l.Id))
        ?? ordered.FirstOrDefault(l => !completedIds.Contains(l.Id));

    internal static LessonView ToLessonView(Lesson lesson, Track track) => new(
        lesson.Id, lesson.Slug, T(lesson.Title), T(lesson.Summary), T(track.Name), track.Slug, track.AccentColor, track.Icon,
        lesson.XpReward, lesson.EstimatedMinutes, lesson.Difficulty, lesson.Order);

    internal static TrackProgressView ToProgressView(Track track, IEnumerable<LessonCompletion> completions, IReadOnlyDictionary<int, Lesson> lessonsById)
    {
        var mine = completions.Where(c => lessonsById[c.LessonId].TrackId == track.Id).ToList();
        return new TrackProgressView(
            track.Id, track.Slug, T(track.Name), T(track.Tagline), track.AccentColor, track.Icon, T(track.Region),
            mine.Count, track.Lessons.Count, mine.Sum(c => c.XpEarned));
    }
}
