using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.Learning;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Tests.TestSupport;
using CodeQuest.Infrastructure.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CodeQuest.Tests.Learning;

public class LearningServiceTests
{
    private static readonly DateTimeOffset Start = new(2026, 11, 28, 15, 0, 0, TimeSpan.Zero);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<TestDatabase> NewHeroAsync(FixedTimeProvider clock)
    {
        var db = await TestDatabase.CreateAsync(demoProgress: false, clock);
        Assert.True((await db.Get<IHeroService>().CreateHeroAsync("Ada", HeroClass.CodeMage, Ct)).Success);
        return db;
    }

    private static async Task<Lesson> LessonAsync(TestDatabase db, string track, string slug)
    {
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        return await context.Lessons.Include(l => l.Question).SingleAsync(l => l.Track!.Slug == track && l.Slug == slug, Ct);
    }

    private static async Task ClearAsync(TestDatabase db, string track, string slug)
    {
        var lesson = await LessonAsync(db, track, slug);
        Assert.True((await db.Get<IGameService>().AnswerLessonAsync(lesson.Id, lesson.Question!.CorrectIndex, 0, Ct)).LessonCleared);
    }

    [Fact]
    public async Task A_lesson_with_notes_opens_on_its_first_step_and_resumes_where_the_learner_stopped()
    {
        await using var db = await NewHeroAsync(new FixedTimeProvider(Start));
        var learning = db.Get<ILearningService>();

        var view = await learning.GetLessonAsync("python", "hello-python", Ct);
        Assert.NotNull(view);
        Assert.True(view.Steps.Count >= 2);
        Assert.Equal(0, view.ResumeStep);
        Assert.Equal("python.hello-python", view.CodeTask?.Summary.Slug);
        Assert.Equal(view.Steps.Count, view.CodeStep);
        Assert.Equal(view.Steps.Count + 1, view.TrialStep);

        await learning.SaveStepAsync(view.Trial.Lesson.Id, 2, Ct);
        await learning.SaveStepAsync(view.Trial.Lesson.Id, 1, Ct);

        Assert.Equal(1, (await learning.GetLessonAsync("python", "hello-python", Ct))!.ResumeStep);
    }

    [Fact]
    public async Task A_lesson_without_notes_goes_straight_to_its_trial()
    {
        // Every lesson ships with notes now, so stand in a provider that has none for this one.
        await using var db = await TestDatabase.CreateAsync(demoProgress: false, new FixedTimeProvider(Start),
            services => services.AddSingleton<ILessonContentProvider>(new WithoutNotes("python", "testing-with-pytest")));
        Assert.True((await db.Get<IHeroService>().CreateHeroAsync("Ada", HeroClass.CodeMage, Ct)).Success);

        var view = await db.Get<ILearningService>().GetLessonAsync("python", "testing-with-pytest", Ct);

        Assert.NotNull(view);
        Assert.Empty(view.Steps);
        Assert.True(view.Trial.IsLocked);
        Assert.Null(view.CodeTask); // a sealed lesson hides its code task too
        Assert.Equal(0, view.TrialStep);
    }

    [Fact]
    public async Task A_cleared_lesson_reopens_at_the_start_for_revision()
    {
        await using var db = await NewHeroAsync(new FixedTimeProvider(Start));
        var learning = db.Get<ILearningService>();
        var lesson = await LessonAsync(db, "python", "hello-python");
        await learning.SaveStepAsync(lesson.Id, 3, Ct);
        await ClearAsync(db, "python", "hello-python");

        var view = await learning.GetLessonAsync("python", "hello-python", Ct);

        Assert.True(view!.Trial.IsCompleted);
        Assert.Equal(0, view.ResumeStep);
    }

    [Fact]
    public async Task Unknown_lessons_return_nothing()
    {
        await using var db = await NewHeroAsync(new FixedTimeProvider(Start));

        Assert.Null(await db.Get<ILearningService>().GetLessonAsync("python", "no-such-lesson", Ct));
    }

    [Fact]
    public async Task Clearing_a_lesson_adds_a_review_card_due_tomorrow()
    {
        var clock = new FixedTimeProvider(Start);
        await using var db = await NewHeroAsync(clock);
        var learning = db.Get<ILearningService>();
        await ClearAsync(db, "python", "hello-python");

        var today = await learning.GetReviewAsync(Ct);
        Assert.Equal(1, today.TotalCards);
        Assert.Empty(today.Due);
        Assert.Equal(new DateOnly(2026, 11, 29), today.NextDueOn);
        Assert.Equal([1, 0, 0, 0, 0], today.BoxCounts);

        clock.Now = Start.AddDays(1);
        var tomorrow = await learning.GetReviewAsync(Ct);
        var card = Assert.Single(tomorrow.Due);
        Assert.Equal("Hello, Python", card.LessonTitle);
    }

    [Fact]
    public async Task A_right_review_moves_the_card_up_and_pays_a_little_xp_once()
    {
        var clock = new FixedTimeProvider(Start);
        await using var db = await NewHeroAsync(clock);
        var learning = db.Get<ILearningService>();
        await ClearAsync(db, "python", "hello-python");
        var correct = (await LessonAsync(db, "python", "hello-python")).Question!.CorrectIndex;
        var xpBefore = (await db.Get<IHeroService>().GetHeroAsync(Ct)).TotalXp;

        clock.Now = Start.AddDays(1);
        var card = Assert.Single((await learning.GetReviewAsync(Ct)).Due);
        var first = await learning.AnswerReviewAsync(card.CardId, correct, 0, Ct);

        Assert.True(first.Correct);
        Assert.True(first.Scheduled);
        Assert.Equal(2, first.Box);
        Assert.Equal(new DateOnly(2026, 11, 29).AddDays(3), first.DueOn);
        Assert.Contains(first.Outcome.Events, e => e is RewardGained { Xp: ReviewRules.XpPerCorrectReview });

        // Answering again the same day is practice: no XP, no change to the schedule.
        var again = await learning.AnswerReviewAsync(card.CardId, correct, 0, Ct);
        Assert.False(again.Scheduled);
        Assert.Equal(2, again.Box);
        Assert.Empty(again.Outcome.Events);

        Assert.Equal(xpBefore + ReviewRules.XpPerCorrectReview, (await db.Get<IHeroService>().GetHeroAsync(Ct)).TotalXp);
        Assert.Empty((await learning.GetReviewAsync(Ct)).Due);
    }

    [Fact]
    public async Task A_missed_review_gives_a_hint_then_the_answer_and_resets_the_card()
    {
        var clock = new FixedTimeProvider(Start);
        await using var db = await NewHeroAsync(clock);
        var learning = db.Get<ILearningService>();
        await ClearAsync(db, "python", "hello-python");
        var correct = (await LessonAsync(db, "python", "hello-python")).Question!.CorrectIndex;
        var wrong = (correct + 1) % 4;
        var otherWrong = (correct + 2) % 4;

        clock.Now = Start.AddDays(1);
        var card = Assert.Single((await learning.GetReviewAsync(Ct)).Due);

        var miss = await learning.AnswerReviewAsync(card.CardId, wrong, 0, Ct);
        Assert.False(miss.Correct);
        Assert.True(miss.Scheduled);
        Assert.NotNull(miss.Hint);
        Assert.Null(miss.CorrectIndex);
        Assert.Equal(1, miss.Box);
        Assert.Equal(new DateOnly(2026, 11, 30), miss.DueOn);

        var reveal = await learning.AnswerReviewAsync(card.CardId, otherWrong, miss.Misses, Ct);
        Assert.Equal(correct, reveal.CorrectIndex);
        Assert.False(reveal.Scheduled);

        var late = await learning.AnswerReviewAsync(card.CardId, correct, reveal.Misses, Ct);
        Assert.True(late.Correct);
        Assert.Empty(late.Outcome.Events);
    }

    [Fact]
    public async Task Reviews_count_toward_the_daily_review_quest_and_show_on_the_dashboard()
    {
        var clock = new FixedTimeProvider(Start);
        await using var db = await NewHeroAsync(clock);
        var learning = db.Get<ILearningService>();
        await ClearAsync(db, "python", "hello-python");
        await ClearAsync(db, "python", "variables-and-types");

        clock.Now = Start.AddDays(1);
        Assert.Equal(2, (await db.Get<IDashboardService>().GetSnapshotAsync(Ct)).ReviewsDue);

        foreach (var card in (await learning.GetReviewAsync(Ct)).Due)
        {
            await learning.AnswerReviewAsync(card.CardId, 0, 0, Ct);
        }

        var snapshot = await db.Get<IDashboardService>().GetSnapshotAsync(Ct);
        Assert.Equal(0, snapshot.ReviewsDue);
        Assert.Equal(2, snapshot.DailyQuests.Single(q => q.Title == "Sharpen the blade").Progress);
    }

    [Fact]
    public async Task The_demo_hero_has_review_cards_for_cleared_lessons()
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: true, new FixedTimeProvider(Start));

        var review = await db.Get<ILearningService>().GetReviewAsync(Ct);

        Assert.Equal(13, review.TotalCards);
        Assert.NotEmpty(review.Due);
    }

    [Fact]
    public async Task Resetting_progress_clears_review_cards_and_saved_steps()
    {
        var clock = new FixedTimeProvider(Start);
        await using var db = await NewHeroAsync(clock);
        var learning = db.Get<ILearningService>();
        await learning.SaveStepAsync((await LessonAsync(db, "python", "variables-and-types")).Id, 2, Ct);
        await ClearAsync(db, "python", "hello-python");

        Assert.True((await db.Get<IHeroService>().ResetProgressAsync(Ct)).Success);

        Assert.Equal(0, (await learning.GetReviewAsync(Ct)).TotalCards);
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        Assert.False(await context.LessonProgress.AnyAsync(Ct));
    }

    private sealed class WithoutNotes(string track, string lesson) : ILessonContentProvider
    {
        private readonly EmbeddedLessonContentProvider inner = new();

        public LessonContent? Find(string trackSlug, string lessonSlug) =>
            trackSlug == track && lessonSlug == lesson ? null : inner.Find(trackSlug, lessonSlug);
    }
}
