using CodeQuest.Core.Progression;

namespace CodeQuest.Tests.Core;

public class StreakCalculatorTests
{
    private static readonly DateOnly Today = new(2026, 11, 28);

    [Fact]
    public void Active_today_is_safe()
    {
        var streak = StreakCalculator.Evaluate(5, 9, Today, Today);
        Assert.Equal(new StreakInfo(5, 9, StreakState.Safe), streak);
    }

    [Fact]
    public void Active_yesterday_is_at_risk_but_kept()
    {
        var streak = StreakCalculator.Evaluate(5, 9, Today.AddDays(-1), Today);
        Assert.Equal(new StreakInfo(5, 9, StreakState.AtRisk), streak);
    }

    [Fact]
    public void Missing_a_day_resets_the_streak_but_keeps_the_record()
    {
        var streak = StreakCalculator.Evaluate(5, 9, Today.AddDays(-2), Today);
        Assert.Equal(new StreakInfo(0, 9, StreakState.None), streak);
    }

    [Fact]
    public void Never_active_has_no_streak()
    {
        var streak = StreakCalculator.Evaluate(0, 0, null, Today);
        Assert.Equal(StreakState.None, streak.State);
        Assert.Equal(0, streak.Days);
    }
}
