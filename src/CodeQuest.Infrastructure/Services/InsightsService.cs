using CodeQuest.Core.Entities;
using CodeQuest.Core.Learning;
using CodeQuest.Infrastructure.Content.Exercises;
using CodeQuest.Infrastructure.Data;
using static CodeQuest.Core.Localization.Lang;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services;

public sealed class InsightsService(IDbContextFactory<CodeQuestDbContext> dbFactory, ILessonContentProvider content, TimeProvider time) : IInsightsService
{
    private const int WeakCount = 3;
    private const int MistakeCount = 5;

    public async Task<LearningInsights> GetAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var today = LearnerClock.Today(time);

        var tracks = await db.Tracks.AsNoTracking().Include(t => t.Lessons).ThenInclude(l => l.Question)
            .OrderBy(t => t.SortOrder).ToListAsync(cancellationToken);
        var cleared = (await db.LessonCompletions.Where(c => c.LearnerId == learner.Id).Select(c => c.LessonId)
            .ToListAsync(cancellationToken)).ToHashSet();
        var due = (await db.ReviewCards.Where(c => c.LearnerId == learner.Id && c.DueOn <= today && c.LastReviewedOn != today)
            .Select(c => c.QuestionId).ToListAsync(cancellationToken)).ToHashSet();
        var passed = (await db.ChallengeProgress.Where(p => p.LearnerId == learner.Id && p.CompletedAtUtc != null)
            .Select(p => p.ChallengeSlug).ToListAsync(cancellationToken)).ToHashSet();
        // Code task submissions are left out: whether the task passed is what counts.
        var answers = await db.Attempts.AsNoTracking()
            .Where(a => a.LearnerId == learner.Id && a.Kind != AttemptKind.CodeTask)
            .OrderBy(a => a.Id)
            .Select(a => new Answer(a.Kind, a.ContentKey, a.Correct, a.Choice, a.AtUtc))
            .ToListAsync(cancellationToken);
        var byLesson = answers.ToLookup(a => LessonOf(a.Key));

        var regions = new List<RegionInsight>();
        foreach (var track in tracks)
        {
            var lessons = new List<LessonInsight>();
            foreach (var lesson in track.Lessons.OrderBy(l => l.Order))
            {
                var mine = byLesson[$"{track.Slug}/{lesson.Slug}"].ToList();
                var done = cleared.Contains(lesson.Id);
                if (!done && mine.Count == 0) { continue; }

                var task = LessonExerciseCatalog.For(track.Slug, lesson.Slug);
                bool? codePassed = task is null ? null : passed.Contains(task.Slug);
                int? daysSince = mine.Count == 0 ? null : today.DayNumber - LearnerClock.DateOf(mine[^1].AtUtc, time).DayNumber;
                var mastery = MasteryRules.For(
                    [.. mine.Select(a => a.Correct)], codePassed, daysSince, lesson.Question is { } q && due.Contains(q.Id));
                lessons.Add(new LessonInsight(
                    track.Slug, T(track.Name), lesson.Slug, T(lesson.Title), mastery, codePassed == true, daysSince, done));
            }

            var scores = lessons.Where(l => l.Mastery.Score is not null).Select(l => l.Mastery.Score!.Value).ToList();
            regions.Add(new RegionInsight(
                track.Slug, T(track.Name), track.Lessons.Count(l => cleared.Contains(l.Id)), track.Lessons.Count,
                scores.Count == 0 ? null : scores.Average(), lessons));
        }

        var weak = regions.SelectMany(r => r.Lessons).Where(l => l.Mastery.Level == Mastery.Shaky && l.Mastery.Wrong > 0)
            .OrderBy(l => l.Mastery.Score).Take(WeakCount).ToList();

        DateOnly? since = answers.Count == 0 ? null : LearnerClock.DateOf(answers[0].AtUtc, time);
        var retention = RetentionRules.Build(
            since,
            answers.Where(a => a.Kind is AttemptKind.Review or AttemptKind.Practice or AttemptKind.Boss)
                .Select(a => (LearnerClock.DateOf(a.AtUtc, time), a.Correct)),
            today);

        return new LearningInsights(since, regions, weak, Mistakes(tracks, answers, cleared, due), retention);
    }

    /// <summary>The latest wrong answer to each question, newest first.</summary>
    private List<Mistake> Mistakes(List<Track> tracks, List<Answer> answers, HashSet<int> cleared, HashSet<int> due)
    {
        var lessons = tracks.SelectMany(t => t.Lessons.Select(l => (Key: $"{t.Slug}/{l.Slug}", Track: t, Lesson: l)))
            .ToDictionary(x => x.Key);
        var rightLater = new HashSet<string>();
        var seen = new HashSet<string>();
        var mistakes = new List<Mistake>();

        for (var i = answers.Count - 1; i >= 0 && mistakes.Count < MistakeCount; i--)
        {
            var answer = answers[i];
            if (answer.Correct)
            {
                rightLater.Add(answer.Key);
                continue;
            }

            if (!seen.Add(answer.Key) || !lessons.TryGetValue(LessonOf(answer.Key), out var at)) { continue; }

            // Showing the right answer mustn't give away a question that still has to be answered.
            var done = cleared.Contains(at.Lesson.Id);
            var part = answer.Key[(answer.Key.LastIndexOf('/') + 1)..];
            QuickCheck check;
            int? step = null;
            if (part == "trial")
            {
                if (!done || at.Lesson.Question is not { } question || due.Contains(question.Id)) { continue; }
                check = LearningService.ToCheck(question);
            }
            else
            {
                var steps = content.Find(at.Track.Slug, at.Lesson.Slug)?.Steps ?? [];
                if (!int.TryParse(part, out var number) || number >= steps.Count || steps[number].Check is not { } quick) { continue; }
                if (!done && !rightLater.Contains(answer.Key)) { continue; }
                (check, step) = (quick, number);
            }

            mistakes.Add(new Mistake(
                at.Track.Slug, T(at.Track.Name), at.Lesson.Slug, T(at.Lesson.Title), check.Prompt, check.CodeHtml,
                answer.Choice is { } choice && choice >= 0 && choice < check.Options.Count ? check.Options[choice] : null,
                check.Pieces is { } pieces
                    ? $"<code class=\"mistake-program\">{System.Net.WebUtility.HtmlEncode(pieces.Compose(pieces.Answers))}</code>"
                    : check.Options[check.CorrectIndex], step, answer.AtUtc));
        }

        return mistakes;
    }

    /// <summary>"track/lesson/part" without the part.</summary>
    private static string LessonOf(string key) => key[..Math.Max(0, key.LastIndexOf('/'))];

    public async Task<LevelCheckView?> GetLevelCheckAsync(string trackSlug, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var track = await db.Tracks.AsNoTracking().Include(t => t.Lessons).ThenInclude(l => l.Question)
            .SingleOrDefaultAsync(t => t.Slug == trackSlug, cancellationToken);
        if (track is null) { return null; }

        var cleared = (await db.LessonCompletions.Where(c => c.LearnerId == learner.Id).Select(c => c.LessonId)
            .ToListAsync(cancellationToken)).ToHashSet();
        var left = track.Lessons.OrderBy(l => l.Order).Where(l => !cleared.Contains(l.Id) && l.Question is not null).ToList();
        if (left.Count < 2) { return null; }

        return new LevelCheckView(
            track.Slug, T(track.Name), [.. left.Select(l => (l.Slug, T(l.Title)))],
            [.. left.Take(LevelCheckRules.MaxQuestions).Select(l => new LevelCheckQuestion(LearningService.ToCheck(l.Question!), l.Slug, T(l.Title)))]);
    }

    public async Task OpenUpToAsync(string trackSlug, string lessonSlug, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var lesson = await db.Lessons.Where(l => l.Track!.Slug == trackSlug && l.Slug == lessonSlug)
            .Select(l => new { l.TrackId, l.Order }).SingleOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException($"Lesson {trackSlug}/{lessonSlug} does not exist.");

        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        // A retake with a worse result mustn't lock lessons that an earlier one opened.
        if ((await Placements.StartOrdersAsync(db, learner.Id, cancellationToken)).GetValueOrDefault(lesson.TrackId) >= lesson.Order) { return; }

        var placement = await db.Placements.SingleOrDefaultAsync(p => p.LearnerId == learner.Id && p.TrackSlug == trackSlug, cancellationToken);
        if (placement is null)
        {
            placement = new Placement { LearnerId = learner.Id, TrackSlug = trackSlug, LessonSlug = lessonSlug };
            db.Placements.Add(placement);
        }

        placement.LessonSlug = lessonSlug;
        placement.TakenAtUtc = time.GetUtcNow().UtcDateTime;
        await db.SaveChangesAsync(cancellationToken);
    }

    private sealed record Answer(AttemptKind Kind, string Key, bool Correct, int? Choice, DateTime AtUtc);
}
