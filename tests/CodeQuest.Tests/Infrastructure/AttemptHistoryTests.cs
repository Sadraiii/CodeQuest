using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.Learning;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Tests.Infrastructure;

public sealed class AttemptHistoryTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 2, 15, 0, 0, TimeSpan.Zero);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<List<AnswerAttempt>> HistoryAsync(TestDatabase db)
    {
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        return await context.Attempts.OrderBy(a => a.Id).ToListAsync(Ct);
    }

    [Fact]
    public async Task Every_kind_of_answer_is_kept_by_slug_and_a_reset_deletes_it()
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: false, new FixedTimeProvider(Now));
        var game = db.Get<IGameService>();
        var learning = db.Get<ILearningService>();
        int right;
        string first;
        LessonTrialView trial;
        await using (var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct))
        {
            first = (await context.Lessons.Where(l => l.Track!.Slug == "python").OrderBy(l => l.Order).FirstAsync(Ct)).Slug;
            trial = (await game.GetLessonTrialAsync("python", first, Ct))!;
            right = (await context.Questions.SingleAsync(q => q.LessonId == trial.Lesson.Id, Ct)).CorrectIndex;
        }

        var wrong = right == 0 ? 1 : 0;
        await learning.RecordQuickCheckAsync(trial.Lesson.Id, 1, correct: false, null, Ct);
        await game.AnswerLessonAsync(trial.Lesson.Id, wrong, 0, Ct);
        await game.AnswerLessonAsync(trial.Lesson.Id, right, 1, Ct);
        await game.CheckAnswerAsync(trial.Question.Id, right, Ct);
        var card = Assert.Single((await TomorrowsReviewAsync(db)).Due);
        await learning.AnswerReviewAsync(card.CardId, wrong, 0, Ct);
        var task = db.Get<IChallengeService>();
        var slug = (await task.GetChallengesAsync(Ct))[0].Slug;
        await task.SubmitAsync(slug, "print('not it')", Ct);

        var history = await HistoryAsync(db);
        var key = $"python/{first}";
        Assert.Equal(
            [
                (AttemptKind.QuickCheck, key + "/1", false),
                (AttemptKind.Trial, key + "/trial", false),
                (AttemptKind.Trial, key + "/trial", true),
                (AttemptKind.Boss, key + "/trial", true),
                (AttemptKind.Review, key + "/trial", false),
                (AttemptKind.CodeTask, slug, false),
            ],
            history.Select(a => (a.Kind, a.ContentKey, a.Correct)));
        Assert.Equal("print('not it')", history[^1].Code);
        Assert.All(history.SkipLast(1), a => Assert.Null(a.Code));

        Assert.True((await db.Get<IHeroService>().ResetProgressAsync(Ct)).Success);
        Assert.Empty(await HistoryAsync(db));
    }

    private static async Task<ReviewSessionView> TomorrowsReviewAsync(TestDatabase db)
    {
        ((FixedTimeProvider)db.Get<TimeProvider>()).Now = Now.AddDays(1);
        return await db.Get<ILearningService>().GetReviewAsync(Ct);
    }
}
