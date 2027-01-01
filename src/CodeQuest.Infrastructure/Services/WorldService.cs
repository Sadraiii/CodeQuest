using CodeQuest.Core.Game;
using CodeQuest.Core.Learning;
using CodeQuest.Core.World;
using CodeQuest.Infrastructure.Content;
using CodeQuest.Infrastructure.Content.World;
using CodeQuest.Infrastructure.Data;
using static CodeQuest.Core.Localization.Lang;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services;

public sealed class WorldService(IDbContextFactory<CodeQuestDbContext> dbFactory) : IWorldService
{
    public async Task<IReadOnlyList<RegionWorldView>> GetRegionsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        return await LoadAsync(db, learner.Id, WorldMap.All, cancellationToken);
    }

    public async Task<RegionWorldView?> GetRegionAsync(string trackSlug, CancellationToken cancellationToken = default)
    {
        if (WorldMap.For(trackSlug) is not { } extras) { return null; }

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        return (await LoadAsync(db, learner.Id, [extras], cancellationToken)).SingleOrDefault();
    }

    /// <summary>
    /// Nothing here is stored: quests, finds and the secret room all follow from dated progress that already is.
    /// So somebody who was past a region before it had any of this finds everything they have earned.
    /// </summary>
    internal static async Task<IReadOnlyList<RegionWorldView>> LoadAsync(
        CodeQuestDbContext db, int learnerId, IReadOnlyList<RegionExtras> regions, CancellationToken ct)
    {
        var slugs = regions.Select(r => r.TrackSlug).ToList();
        var tracks = await db.Tracks.AsNoTracking().Include(t => t.Lessons).Where(t => slugs.Contains(t.Slug)).OrderBy(t => t.SortOrder).ToListAsync(ct);
        var cleared = await db.LessonCompletions.AsNoTracking().Where(c => c.LearnerId == learnerId)
            .ToDictionaryAsync(c => c.LessonId, c => c.CompletedAtUtc, ct);
        var passed = (await db.ChallengeProgress.AsNoTracking().Where(p => p.LearnerId == learnerId && p.CompletedAtUtc != null)
                .Select(p => new { p.ChallengeSlug, At = p.CompletedAtUtc!.Value, p.XpEarned }).ToListAsync(ct))
            .Select(p => (Slug: p.ChallengeSlug, Track: Content.Challenges.ChallengeCatalog.Find(p.ChallengeSlug)?.TrackSlug, p.At, p.XpEarned))
            .ToLookup(p => p.Track);
        var victories = await db.BossVictories.AsNoTracking().Where(v => v.LearnerId == learnerId)
            .Select(v => new { v.Boss!.TrackId, v.Boss.Slug, v.DefeatedAtUtc }).ToListAsync(ct);

        return [.. tracks.Select(track =>
        {
            var extras = regions.Single(r => r.TrackSlug == track.Slug);
            var lessons = track.Lessons.OrderBy(l => l.Order).ToList();
            var dates = lessons.Where(l => cleared.ContainsKey(l.Id)).Select(l => cleared[l.Id]).Order().ToList();
            var region = MapAreas.Split(track.Slug, lessons, l => l.Slug).Region;
            var mine = passed[track.Slug].ToList();
            DateTime? Passed(string quest) => At(mine.Where(p => p.Slug == WorldMap.TaskSlug(track.Slug, quest)).Select(p => p.At), 1);
            DateTime? Beaten(bool deep) => At(victories.Where(v => v.TrackId == track.Id && WorldMap.IsDeepBoss(v.Slug) == deep).Select(v => v.DefeatedAtUtc), 1);

            var secretDone = Passed(WorldMap.Secret);
            // A pass after the solution was shown earned no XP, and doesn't count here either.
            var secretFound = At(mine.Where(p => p.XpEarned > 0).Select(p => p.At), WorldMap.TasksFor(track.Slug));
            DateTime?[] found =
            [
                At(dates, 3),
                TheoryRegions.Contains(track.Slug) ? At(dates, 6) : At(mine.Select(p => p.At), 1),
                region.Count > 0 && region.All(l => cleared.ContainsKey(l.Id)) ? region.Max(l => cleared[l.Id]) : null,
                Beaten(deep: false),
                At(extras.Quests.Select(q => Passed(q.Slug)).OfType<DateTime>(), 1),
                At(new[] { secretDone, Beaten(deep: true) }.OfType<DateTime>(), 1),
            ];

            return new RegionWorldView(
                track.Slug, T(track.Name), T(track.Region), extras.Name, T(extras.Place), T(extras.Greeting),
                [.. extras.Quests.Select(q => new SideQuestView(
                    q.Slug, Title(track.Slug, q.Slug), T(q.Teaser), WorldMap.QuestXp,
                    Passed(q.Slug) is not null ? WorldTaskStatus.Done : dates.Count >= q.AfterLessons ? WorldTaskStatus.Open : WorldTaskStatus.Locked,
                    Math.Max(0, q.AfterLessons - dates.Count)))],
                [.. extras.Finds.Select((f, i) => new FindView(f.Slug, T(f.Name), T(f.Text), found[i]))],
                new SecretRoomView(Title(track.Slug, WorldMap.Secret), T(extras.SecretText), WorldMap.SecretXp, secretFound, secretDone is not null, extras.Jars, extras.Scrap));
        })];
    }

    /// <summary>Tells the learner what the action at <paramref name="nowUtc"/> turned up. Call it once the action is saved.</summary>
    internal static async Task AddDiscoveriesAsync(CodeQuestDbContext db, int learnerId, string trackSlug, DateTime nowUtc, GameOutcome outcome, CancellationToken ct)
    {
        if (WorldMap.For(trackSlug) is not { } extras) { return; }

        foreach (var region in await LoadAsync(db, learnerId, [extras], ct))
        {
            foreach (var find in region.Finds.Where(f => f.FoundAtUtc == nowUtc))
            {
                outcome.Add(new ThingFound(find.Name, find.Text, find.Slug));
            }

            if (region.Secret.FoundAtUtc == nowUtc) { outcome.Add(new SecretRoomFound(region.Region)); }
        }
    }

    /// <summary>Whether a task of the bigger world can be worked on yet. Every other task can.</summary>
    internal static async Task<bool> IsOpenAsync(CodeQuestDbContext db, int learnerId, string taskSlug, CancellationToken ct)
    {
        if (WorldMap.ForTask(taskSlug) is not { } extras) { return true; }

        var region = (await LoadAsync(db, learnerId, [extras], ct)).Single();
        return taskSlug == WorldMap.TaskSlug(extras.TrackSlug, WorldMap.Secret)
            ? region.Secret.IsFound || region.Secret.IsDone
            : region.Quests.Any(q => q.Status != WorldTaskStatus.Locked && WorldMap.TaskSlug(extras.TrackSlug, q.Slug) == taskSlug);
    }

    private static string Title(string trackSlug, string quest) => TaskTranslations.Localize(WorldTasks.Find(WorldMap.TaskSlug(trackSlug, quest))!).Title;

    /// <summary>When something had happened <paramref name="times"/> times, or null when it hasn't yet.</summary>
    private static DateTime? At(IEnumerable<DateTime> dates, int times) => dates.Order().Skip(times - 1).Select(d => (DateTime?)d).FirstOrDefault();
}
