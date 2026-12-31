using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Tests.Infrastructure;

public sealed class StableNameTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 2, 15, 0, 0, TimeSpan.Zero);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Rewards_say_what_earned_them_and_changed_rows_say_when()
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: false, new FixedTimeProvider(Now));
        var factory = db.Get<IDbContextFactory<CodeQuestDbContext>>();
        Assert.True((await db.Get<IHeroService>().CreateHeroAsync("Ada", HeroClass.CodeMage, Ct)).Success);

        await using var context = await factory.CreateDbContextAsync(Ct);
        var lesson = await context.Lessons.Include(l => l.Question).Where(l => l.Track!.Slug == "python").OrderBy(l => l.Order).FirstAsync(Ct);
        await db.Get<IGameService>().AnswerLessonAsync(lesson.Id, lesson.Question!.CorrectIndex, 0, Ct);
        var warmUp = await context.Quests.SingleAsync(q => q.Slug == "warm-up", Ct);
        Assert.True((await db.Get<IGameService>().ClaimQuestAsync(warmUp.Id, Ct)).Success);

        var keys = await context.Rewards.Where(r => r.Source != RewardSource.Achievement).Select(r => r.SourceKey).ToListAsync(Ct);
        Assert.Equal([$"lesson:python/{lesson.Slug}", "quest:warm-up:2026-12-02"], keys.Order());
        Assert.All(
            await context.Rewards.Where(r => r.Source == RewardSource.Achievement).ToListAsync(Ct),
            r => Assert.StartsWith("achievement:", r.SourceKey));
        Assert.Equal(Now.UtcDateTime, (await context.Learners.AsNoTracking().SingleAsync(Ct)).UpdatedAtUtc);
        Assert.Equal(Now.UtcDateTime, (await context.ReviewCards.SingleAsync(Ct)).UpdatedAtUtc);

        Assert.True((await db.Get<IHeroService>().ResetProgressAsync(Ct)).Success);
        Assert.Equal(Now.UtcDateTime, (await context.Learners.AsNoTracking().SingleAsync(Ct)).ResetAtUtc);
    }
}
