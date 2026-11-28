using CodeQuest.Core.Progression;

namespace CodeQuest.Tests.Core;

public class LevelCalculatorTests
{
    [Theory]
    [InlineData(1, 0)]
    [InlineData(2, 100)]
    [InlineData(3, 300)]
    [InlineData(4, 600)]
    [InlineData(5, 1000)]
    [InlineData(10, 4500)]
    public void TotalXpForLevel_follows_the_curve(int level, int expectedXp) =>
        Assert.Equal(expectedXp, LevelCalculator.TotalXpForLevel(level));

    [Theory]
    [InlineData(0, 1, 0, 100)]
    [InlineData(99, 1, 99, 100)]
    [InlineData(100, 2, 0, 200)]
    [InlineData(650, 4, 50, 400)]
    [InlineData(4500, 10, 0, 1000)]
    public void FromTotalXp_places_learner_on_the_curve(int xp, int level, int into, int forNext)
    {
        var info = LevelCalculator.FromTotalXp(xp);

        Assert.Equal(level, info.Level);
        Assert.Equal(into, info.XpIntoLevel);
        Assert.Equal(forNext, info.XpForNextLevel);
        Assert.Equal(forNext - into, info.XpToNextLevel);
    }

    [Fact]
    public void Progress_is_fraction_of_current_level()
    {
        Assert.Equal(0.125, LevelCalculator.FromTotalXp(650).Progress, precision: 6);
    }

    [Fact]
    public void Level_is_capped_at_max()
    {
        var info = LevelCalculator.FromTotalXp(int.MaxValue / 2);

        Assert.Equal(LevelCalculator.MaxLevel, info.Level);
        Assert.Equal(0, info.Progress);
    }

    [Fact]
    public void Negative_xp_is_rejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => LevelCalculator.FromTotalXp(-1));

    [Theory]
    [InlineData(1, "Novice")]
    [InlineData(3, "Apprentice")]
    [InlineData(9, "Adept")]
    [InlineData(10, "Journeyman")]
    [InlineData(99, "Grandmaster")]
    public void Titles_follow_rank_bands(int level, string title) =>
        Assert.Equal(title, LevelCalculator.TitleFor(level));
}
