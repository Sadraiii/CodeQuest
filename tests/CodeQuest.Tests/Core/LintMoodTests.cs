using CodeQuest.Core.Game;
using CodeQuest.Core.Progression;

namespace CodeQuest.Tests.Core;

public class LintMoodTests
{
    private static readonly DateOnly Today = new(2026, 12, 31);

    [Theory]
    [InlineData(5, StreakState.Safe, 0, "lint-cheer")]
    [InlineData(1, StreakState.Safe, 0, "lint")]
    [InlineData(5, StreakState.AtRisk, 1, "lint-hint")]
    [InlineData(0, StreakState.None, 4, "lint-rest")]
    [InlineData(0, StreakState.None, 2, "lint")]
    public void Home_mood_follows_the_streak(int days, StreakState state, int away, string pose) =>
        Assert.Equal(pose, LintMood.AtHome(new StreakInfo(days, days, state), Today.AddDays(-away), Today).Pose);

    [Fact]
    public void A_new_hero_gets_a_quiet_Lint() =>
        Assert.Equal(new LintFeeling("lint"), LintMood.AtHome(new StreakInfo(0, 0, StreakState.None), null, Today));

    [Theory]
    [InlineData(true, true, 0, "First go")]
    [InlineData(true, true, 3, "fought back")]
    [InlineData(false, false, 3, "3 tries in")]
    public void It_remarks_on_a_task_that_went_well_or_badly(bool passed, bool first, int failed, string clue) =>
        Assert.Contains(clue, LintMood.AfterSubmit(passed, first, failed), StringComparison.Ordinal);

    [Theory]
    [InlineData(true, false, 0)]
    [InlineData(true, true, 1)]
    [InlineData(false, false, 2)]
    public void It_stays_quiet_otherwise(bool passed, bool first, int failed) =>
        Assert.Null(LintMood.AfterSubmit(passed, first, failed));
}
