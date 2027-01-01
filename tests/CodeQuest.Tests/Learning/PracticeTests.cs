using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.Learning;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Tests.Learning;

public class PracticeTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 31, 15, 0, 0, TimeSpan.Zero);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<TestDatabase> ClearedAsync(FixedTimeProvider clock, bool missFirst = false)
    {
        var db = await TestDatabase.CreateAsync(demoProgress: false, clock);
        Assert.True((await db.Get<IHeroService>().CreateHeroAsync("Ada", HeroClass.CodeMage, Ct)).Success);
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        var lesson = await context.Lessons.Include(l => l.Question).SingleAsync(l => l.Track!.Slug == "python" && l.Slug == "hello-python", Ct);
        var right = lesson.Question!.CorrectIndex;
        if (missFirst) { await db.Get<IGameService>().AnswerLessonAsync(lesson.Id, right == 0 ? 1 : 0, 0, Ct); }
        Assert.True((await db.Get<IGameService>().AnswerLessonAsync(lesson.Id, right, missFirst ? 1 : 0, Ct)).LessonCleared);
        return db;
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("R", false)]
    [InlineData("W", true)]
    [InlineData("WR", true)] // the hint had been read
    [InlineData("WRR", false)]
    [InlineData("WWRR", false)]
    [InlineData("RRW", true)]
    [InlineData("WRRWR", true)]
    public void A_question_is_missed_until_it_is_right_first_time(string answers, bool missed) =>
        Assert.Equal(missed, PracticeRules.IsMissed(answers.Select(a => a == 'R')));

    [Fact]
    public async Task Practice_asks_the_trial_and_the_quick_checks_of_cleared_lessons_only()
    {
        await using var db = await ClearedAsync(new FixedTimeProvider(Start));

        var items = await db.Get<ILearningService>().GetPracticeAsync(Ct);

        Assert.All(items, i => Assert.Equal(("python", "hello-python"), (i.TrackSlug, i.LessonSlug)));
        Assert.Contains(items, i => i.ContentKey == "python/hello-python/trial" && i.Step is null && i.LastAnsweredUtc is not null);
        Assert.Contains(items, i => i.Step is not null && i.ContentKey == $"python/hello-python/{i.Step}" && i.LastAnsweredUtc is null);
        Assert.All(items.Where(i => i.Check.Pieces is null), i => Assert.InRange(i.Check.CorrectIndex, 0, i.Check.Options.Count - 1));
        Assert.DoesNotContain(items, i => i.Missed);
    }

    [Fact]
    public async Task A_missed_question_leaves_the_list_once_it_is_right_first_time()
    {
        await using var db = await ClearedAsync(new FixedTimeProvider(Start), missFirst: true);
        var learning = db.Get<ILearningService>();
        const string key = "python/hello-python/trial";

        Assert.Equal(key, Assert.Single(await learning.GetPracticeAsync(Ct), i => i.Missed).ContentKey);

        await learning.RecordPracticeAsync(key, correct: true, null, Ct);

        Assert.DoesNotContain(await learning.GetPracticeAsync(Ct), i => i.Missed);
    }

    [Fact]
    public async Task Practice_earns_nothing_and_moves_no_card()
    {
        await using var db = await ClearedAsync(new FixedTimeProvider(Start));
        var learning = db.Get<ILearningService>();
        var hero = await db.Get<IHeroService>().GetHeroAsync(Ct);
        var before = await learning.GetReviewAsync(Ct);

        await learning.RecordPracticeAsync("python/hello-python/trial", correct: false, null, Ct);
        await learning.RecordPracticeAsync("python/hello-python/trial", correct: true, null, Ct);

        var after = await learning.GetReviewAsync(Ct);
        Assert.Equal(before.BoxCounts, after.BoxCounts);
        Assert.Equal(before.NextDueOn, after.NextDueOn);
        Assert.Equal(hero.Level, (await db.Get<IHeroService>().GetHeroAsync(Ct)).Level);
        Assert.Equal(hero.Gold, (await db.Get<IHeroService>().GetHeroAsync(Ct)).Gold);
    }

    [Fact]
    public async Task A_card_that_is_due_is_not_given_away_in_practice()
    {
        var clock = new FixedTimeProvider(Start);
        await using var db = await ClearedAsync(clock);
        var learning = db.Get<ILearningService>();
        clock.Now = Start.AddDays(1);

        Assert.Single((await learning.GetReviewAsync(Ct)).Due);
        Assert.DoesNotContain(await learning.GetPracticeAsync(Ct), i => i.Step is null);
    }

    [Fact]
    public void A_round_starts_with_the_questions_answered_longest_ago()
    {
        var check = new QuickCheck("?", ["a", "b"], 0, "", "");
        var items = Enumerable.Range(0, 30).Select(i => new PracticeItem(
            $"{i}", check, "", "", i % 2 == 0 ? "python" : "csharp", "", null, false, i < 5 ? null : Start.UtcDateTime.AddDays(i))).ToList();

        var round = PracticeRules.Pick(items, null, new Random(1));
        Assert.Equal(PracticeRules.RoundLength, round.Count);
        Assert.Equal(["0", "1", "2", "3", "4"], round.Take(5).Select(i => i.ContentKey).Order());
        Assert.Equal(["5", "6", "7", "8", "9"], round.Skip(5).Select(i => i.ContentKey));

        Assert.All(PracticeRules.Pick(items, "csharp", new Random(1)), i => Assert.Equal("csharp", i.TrackSlug));
    }
}
