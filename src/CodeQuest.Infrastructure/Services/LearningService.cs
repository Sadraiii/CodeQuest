using System.Net;
using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.Learning;
using CodeQuest.Infrastructure.Content.Exercises;
using CodeQuest.Infrastructure.Data;
using static CodeQuest.Core.Localization.Lang;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services;

public sealed class LearningService(
    IDbContextFactory<CodeQuestDbContext> dbFactory, IGameService game, ILessonContentProvider content, IChallengeService challenges, TimeProvider time) : ILearningService
{
    // ---------- Lesson player ----------

    public async Task<LessonPlayerView?> GetLessonAsync(string trackSlug, string lessonSlug, CancellationToken cancellationToken = default)
    {
        var trial = await game.GetLessonTrialAsync(trackSlug, lessonSlug, cancellationToken);
        if (trial is null)
        {
            return null;
        }

        var steps = content.Find(trackSlug, lessonSlug)?.Steps ?? [];
        var codeTask = trial.IsLocked ? null : await challenges.GetChallengeAsync(LessonExerciseCatalog.SlugFor(trackSlug, lessonSlug), cancellationToken);
        var view = new LessonPlayerView(trial, steps, 0, codeTask);

        // A cleared lesson reopens at the start, for revision. Otherwise pick up where the learner stopped.
        var resume = 0;
        if (!trial.IsCompleted && !trial.IsLocked)
        {
            await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
            var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
            var saved = await db.LessonProgress.AsNoTracking()
                .Where(p => p.LearnerId == learner.Id && p.LessonId == trial.Lesson.Id)
                .Select(p => (int?)p.Step)
                .SingleOrDefaultAsync(cancellationToken);
            resume = Math.Clamp(saved ?? 0, 0, view.TrialStep);
        }

        return view with { ResumeStep = resume };
    }

    public async Task SaveStepAsync(int lessonId, int stepIndex, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(stepIndex);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        if (!await db.Lessons.AnyAsync(l => l.Id == lessonId, cancellationToken))
        {
            throw new KeyNotFoundException($"Lesson {lessonId} does not exist.");
        }

        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var progress = await db.LessonProgress.SingleOrDefaultAsync(p => p.LearnerId == learner.Id && p.LessonId == lessonId, cancellationToken);
        if (progress is null)
        {
            progress = new LessonProgress { LearnerId = learner.Id, LessonId = lessonId };
            db.LessonProgress.Add(progress);
        }

        progress.Step = stepIndex;
        progress.UpdatedAtUtc = time.GetUtcNow().UtcDateTime;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task RecordQuickCheckAsync(int lessonId, int stepIndex, bool correct, int? choice = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(stepIndex);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var key = $"{await AttemptLog.LessonKeyAsync(db, lessonId, cancellationToken)}/{stepIndex}";
        AttemptLog.Add(db, learner.Id, AttemptKind.QuickCheck, key, correct, time, choice: choice);
        await db.SaveChangesAsync(cancellationToken);
    }

    // ---------- Spaced review ----------

    public async Task<ReviewSessionView> GetReviewAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var today = LearnerClock.Today(time);

        var cards = await db.ReviewCards.AsNoTracking()
            .Where(c => c.LearnerId == learner.Id)
            .Include(c => c.Question!).ThenInclude(q => q.Lesson!).ThenInclude(l => l.Track)
            .ToListAsync(cancellationToken);

        var due = cards
            .Where(c => c.DueOn <= today && c.LastReviewedOn != today)
            .OrderBy(c => c.DueOn).ThenBy(c => c.Box).ThenBy(c => c.Id)
            .Select(ToView)
            .ToList();
        var boxes = Enumerable.Range(1, ReviewRules.MaxBox).Select(b => cards.Count(c => c.Box == b)).ToList();
        var nextDue = cards.Where(c => c.DueOn > today).Select(c => (DateOnly?)c.DueOn).Min();

        var pace = ReviewRules.Pace(cards.Sum(c => c.TimesReviewed), cards.Sum(c => c.TimesCorrect));

        return new ReviewSessionView(due, cards.Count, boxes, nextDue, pace);
    }

    public async Task<ReviewAnswerResult> AnswerReviewAsync(int cardId, int choice, int previousMisses, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(previousMisses);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken);
        var card = await db.ReviewCards.Include(c => c.Question!).ThenInclude(q => q.Lesson)
            .SingleOrDefaultAsync(c => c.Id == cardId && c.LearnerId == learner.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Review card {cardId} does not exist.");
        var question = card.Question!;
        var today = LearnerClock.Today(time);
        var now = time.GetUtcNow().UtcDateTime;

        var correct = choice == question.CorrectIndex;
        var misses = correct ? previousMisses : previousMisses + 1;
        var outcome = new GameOutcome();
        var lessonKey = await AttemptLog.LessonKeyAsync(db, question.LessonId, cancellationToken);
        AttemptLog.Add(db, learner.Id, AttemptKind.Review, AttemptLog.TrialKey(lessonKey), correct, time, choice: choice);
        await db.SaveChangesAsync(cancellationToken);

        // The first answer to a due card decides where it goes next; anything after that is practice.
        var scheduled = card.DueOn <= today && card.LastReviewedOn != today;
        if (scheduled)
        {
            var totals = await db.ReviewCards.Where(c => c.LearnerId == learner.Id)
                .GroupBy(c => c.LearnerId)
                .Select(g => new { Reviewed = g.Sum(c => c.TimesReviewed), Right = g.Sum(c => c.TimesCorrect) })
                .SingleAsync(cancellationToken);
            (card.Box, card.DueOn) = ReviewRules.Next(card.Box, correct, today, ReviewRules.Pace(totals.Reviewed, totals.Right));
            card.LastReviewedOn = today;
            card.TimesReviewed++;
            if (correct)
            {
                card.TimesCorrect++;
                RewardEngine.Grant(db, learner, ReviewRules.XpPerCorrectReview, 0, RewardSource.Review, T("Reviewed {0}", T(question.Lesson!.Title)), now, outcome,
                    sourceKey: RewardKeys.Review(lessonKey, today));
            }

            RewardEngine.RecordActivity(learner, today, outcome);
            await RewardEngine.SaveAndAwardAchievementsAsync(db, learner, today, now, outcome, cancellationToken);
        }

        var revealed = correct || misses >= RewardRules.MissesBeforeReveal;
        return new ReviewAnswerResult(
            correct, misses,
            correct ? null : T(question.Hint),
            revealed ? question.CorrectIndex : null,
            revealed ? T(question.Explanation) : null,
            scheduled, card.Box, card.DueOn, outcome);
    }

    // ---------- Extra practice ----------

    public async Task<IReadOnlyList<PracticeItem>> GetPracticeAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var today = LearnerClock.Today(time);

        var cleared = db.LessonCompletions.Where(c => c.LearnerId == learner.Id).Select(c => c.LessonId);
        var lessons = await db.Lessons.AsNoTracking()
            .Where(l => cleared.Contains(l.Id))
            .Include(l => l.Track).Include(l => l.Question)
            .OrderBy(l => l.Track!.SortOrder).ThenBy(l => l.Order)
            .ToListAsync(cancellationToken);
        var due = (await db.ReviewCards.AsNoTracking()
            .Where(c => c.LearnerId == learner.Id && c.DueOn <= today && c.LastReviewedOn != today)
            .Select(c => c.QuestionId)
            .ToListAsync(cancellationToken)).ToHashSet();
        var history = (await db.Attempts.AsNoTracking()
            .Where(a => a.LearnerId == learner.Id && a.Kind != AttemptKind.CodeTask)
            .OrderBy(a => a.Id)
            .Select(a => new { a.ContentKey, a.Correct, a.AtUtc })
            .ToListAsync(cancellationToken)).ToLookup(a => a.ContentKey);

        var items = new List<PracticeItem>();
        foreach (var lesson in lessons)
        {
            var track = lesson.Track!;
            var key = $"{track.Slug}/{lesson.Slug}";
            var steps = content.Find(track.Slug, lesson.Slug)?.Steps ?? [];
            for (var i = 0; i < steps.Count; i++)
            {
                if (steps[i].Check is { } check) { items.Add(Item($"{key}/{i}", check, i)); }
            }

            if (lesson.Question is { } question && !due.Contains(question.Id))
            {
                items.Add(Item(AttemptLog.TrialKey(key), ToCheck(question), null));
            }

            PracticeItem Item(string contentKey, QuickCheck check, int? step)
            {
                var answers = history[contentKey].ToList();
                return new PracticeItem(contentKey, check, T(lesson.Title), T(track.Name), track.Slug, lesson.Slug,
                    step, PracticeRules.IsMissed(answers.Select(a => a.Correct)), answers.LastOrDefault()?.AtUtc);
            }
        }

        return items;
    }

    public async Task RecordPracticeAsync(string contentKey, bool correct, int? choice = null, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        AttemptLog.Add(db, learner.Id, AttemptKind.Practice, contentKey, correct, time, choice: choice);
        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>A trial question in the shape of a quick check, whose texts are HTML.</summary>
    internal static QuickCheck ToCheck(Question question)
    {
        var view = GameService.ToQuestionView(question);
        return new QuickCheck(
            Html(view.Prompt), [.. view.Options.Select(Html)], question.CorrectIndex, Html(T(question.Hint)), Html(T(question.Explanation)),
            view.Code is null ? null : $"<pre><code>{Html(view.Code)}</code></pre>");

        static string Html(string text) => WebUtility.HtmlEncode(text);
    }

    private static ReviewCardView ToView(ReviewCard card)
    {
        var lesson = card.Question!.Lesson!;
        var track = lesson.Track!;
        return new ReviewCardView(card.Id, GameService.ToQuestionView(card.Question), T(lesson.Title), T(track.Name), track.Slug, track.AccentColor, card.Box, lesson.Slug);
    }
}
