using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Tests.Infrastructure;

public class SeasonTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(2026, 12, 1, "winter", 2026)]
    [InlineData(2026, 12, 31, "winter", 2026)]
    [InlineData(2027, 1, 1, "winter", 2026)]
    [InlineData(2028, 2, 29, "winter", 2027)]
    [InlineData(2027, 3, 1, "spring", 2027)]
    [InlineData(2027, 8, 31, "summer", 2027)]
    [InlineData(2027, 11, 30, "autumn", 2027)]
    public void Every_day_belongs_to_one_season_and_winter_spans_the_new_year(int year, int month, int day, string id, int startYear)
    {
        var date = new DateOnly(year, month, day);
        var season = Seasons.For(date);

        Assert.Equal((id, startYear), (season.Id, season.Start(date)!.Value.Year));
        Assert.Single(Seasons.All, s => s.Start(date) is not null);
    }

    [Fact]
    public async Task Work_on_both_sides_of_new_year_counts_and_the_look_stays()
    {
        var clock = new FixedTimeProvider(new(2026, 12, 31, 12, 0, 0, TimeSpan.Zero));
        await using var db = await TestDatabase.CreateAsync(demoProgress: false, clock);
        var heroes = db.Get<IHeroService>();
        Assert.True((await heroes.CreateHeroAsync("Ada", HeroClass.CodeMage, Ct)).Success);
        var game = db.Get<IGameService>();

        await ClearAsync(db, 0, 12);
        Assert.Equal((12, false), await GoalAsync(game));
        Assert.False((await heroes.WearAsync(EquipmentSlot.LintHead, Wardrobe.Bobble, Ct)).Success);

        clock.Now = new(2027, 1, 1, 12, 0, 0, TimeSpan.Zero);
        await ClearAsync(db, 12, Seasons.Target - 13);
        await ClearAsync(db, 0, 12); // Replays count for nothing.
        Assert.Equal((Seasons.Target - 1, false), await GoalAsync(game));
        await ClearAsync(db, Seasons.Target - 1, 1);
        Assert.Equal((Seasons.Target, true), await GoalAsync(game));
        Assert.True((await heroes.WearAsync(EquipmentSlot.LintHead, Wardrobe.Bobble, Ct)).Success);

        // Next winter starts from nothing, and the look is still there.
        clock.Now = new(2027, 12, 5, 12, 0, 0, TimeSpan.Zero);
        Assert.Equal((0, true), await GoalAsync(game));
        clock.Now = new(2027, 3, 1, 12, 0, 0, TimeSpan.Zero);
        Assert.Equal("spring", (await game.GetSeasonAsync(Ct)).Season.Id);
        Assert.Equal((0, false), await GoalAsync(game));
        Assert.Equal(Wardrobe.Bobble, (await heroes.GetHeroAsync(Ct)).Look!.LintHead);
    }

    [Fact]
    public void Each_season_gives_a_look_the_wardrobe_has()
    {
        var parts = Wardrobe.For(HeroClass.CodeMage);
        Assert.All(Seasons.All, s => Assert.Contains(parts, p => p.Slot == s.Slot && p.Id == s.Look && p.Unlock == new Unlock.Season(s.Id)));
    }

    private static async Task<(int, bool)> GoalAsync(IGameService game)
    {
        var view = await game.GetSeasonAsync(Ct);
        return (view.Progress, view.Earned);
    }

    private static async Task ClearAsync(TestDatabase db, int skip, int take)
    {
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        var lessons = await context.Lessons.Include(l => l.Question).Where(l => l.Track!.Slug == "python" || l.Track.Slug == "csharp")
            .OrderBy(l => l.Track!.SortOrder).ThenBy(l => l.Order).Skip(skip).Take(take).ToListAsync(Ct);
        foreach (var lesson in lessons)
        {
            await db.Get<IGameService>().AnswerLessonAsync(lesson.Id, lesson.Question!.CorrectIndex, 0, Ct);
        }
    }
}
