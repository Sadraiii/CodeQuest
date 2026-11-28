using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.Progression;

namespace CodeQuest.Tests.Core;

public class RewardRulesTests
{
    [Theory]
    [InlineData(50, 0, false, 50, 15)]   // first try: full XP, XP/5 gold + 5 bonus
    [InlineData(50, 1, false, 50, 10)]   // one miss: full XP, no bonus
    [InlineData(50, 2, false, 25, 5)]    // answer revealed: half XP
    [InlineData(50, 0, true, 55, 16)]    // home track: +10% XP
    [InlineData(75, 0, true, 83, 21)]    // 75 * 1.1 = 82.5, rounded away from zero
    public void Lesson_rewards_track_understanding(int baseXp, int misses, bool home, int xp, int gold) =>
        Assert.Equal(new Reward(xp, gold), RewardRules.ForLesson(baseXp, misses, home));

    [Fact]
    public void Boss_rematches_pay_a_quarter()
    {
        var boss = new Boss { Slug = "b", Name = "B", Epithet = "", Lore = "", XpReward = 200, GoldReward = 100 };

        Assert.Equal(new Reward(200, 100), RewardRules.ForBoss(boss, homeTrack: false, firstVictory: true));
        Assert.Equal(new Reward(220, 100), RewardRules.ForBoss(boss, homeTrack: true, firstVictory: true));
        Assert.Equal(new Reward(50, 25), RewardRules.ForBoss(boss, homeTrack: false, firstVictory: false));
    }
}

public class StreakRulesTests
{
    private static readonly DateOnly Today = new(2026, 11, 28);

    [Fact]
    public void First_ever_activity_starts_a_streak() =>
        Assert.Equal(new StreakUpdate(1, 1, Today, true), StreakRules.RecordActivity(0, 0, null, Today));

    [Fact]
    public void Practising_the_day_after_extends_the_streak() =>
        Assert.Equal(new StreakUpdate(6, 9, Today, true), StreakRules.RecordActivity(5, 9, Today.AddDays(-1), Today));

    [Fact]
    public void Beating_the_record_raises_longest() =>
        Assert.Equal(new StreakUpdate(10, 10, Today, true), StreakRules.RecordActivity(9, 9, Today.AddDays(-1), Today));

    [Fact]
    public void Second_activity_on_the_same_day_changes_nothing() =>
        Assert.Equal(new StreakUpdate(5, 9, Today, false), StreakRules.RecordActivity(5, 9, Today, Today));

    [Fact]
    public void A_gap_restarts_at_one() =>
        Assert.Equal(new StreakUpdate(1, 9, Today, true), StreakRules.RecordActivity(5, 9, Today.AddDays(-3), Today));
}

public class AchievementEvaluatorTests
{
    private static readonly Achievement[] All =
    [
        new() { Id = 1, Slug = "a", Name = "First", Description = "", Icon = "", Criterion = AchievementCriterion.LessonsCompleted, Threshold = 1 },
        new() { Id = 2, Slug = "b", Name = "Ten", Description = "", Icon = "", Criterion = AchievementCriterion.LessonsCompleted, Threshold = 10 },
        new() { Id = 3, Slug = "c", Name = "Boss", Description = "", Icon = "", Criterion = AchievementCriterion.BossesDefeated, Threshold = 1 },
    ];

    private static PlayerStats Stats(int lessons = 0, int bosses = 0) => new(lessons, 0, 1, bosses, 0, 0, 0);

    [Fact]
    public void Unlocks_only_met_thresholds() =>
        Assert.Equal([1], AchievementEvaluator.NewlyEarned(All, new HashSet<int>(), Stats(lessons: 3)).Select(a => a.Id));

    [Fact]
    public void Skips_already_unlocked() =>
        Assert.Equal([2, 3], AchievementEvaluator.NewlyEarned(All, new HashSet<int> { 1 }, Stats(lessons: 10, bosses: 1)).Select(a => a.Id));

    [Fact]
    public void Progress_is_capped_at_one()
    {
        Assert.Equal(0.3, AchievementEvaluator.Progress(All[1], Stats(lessons: 3)), precision: 6);
        Assert.Equal(1, AchievementEvaluator.Progress(All[1], Stats(lessons: 30)));
    }
}

public class QuestEvaluatorTests
{
    private static readonly QuestContext Context = new(
        LessonsToday: 1, XpToday: 80, StreakDays: 4,
        LessonsByTrack: new Dictionary<int, int> { [1] = 7, [2] = 4 },
        BossesByTrack: new Dictionary<int, int> { [1] = 1 });

    private static Quest Quest(QuestKind kind, QuestMetric metric, int target, int? track = null) =>
        new() { Title = "q", Description = "", Icon = "", Kind = kind, Metric = metric, Target = target, TrackId = track };

    [Theory]
    [InlineData(QuestKind.Daily, QuestMetric.LessonsCompleted, 2, null, 1)]
    [InlineData(QuestKind.Daily, QuestMetric.XpEarned, 100, null, 80)]
    [InlineData(QuestKind.Main, QuestMetric.LessonsCompleted, 12, 1, 7)]
    [InlineData(QuestKind.Side, QuestMetric.LessonsCompleted, 20, null, 11)]
    [InlineData(QuestKind.Side, QuestMetric.DaysActive, 7, null, 4)]
    [InlineData(QuestKind.Boss, QuestMetric.BossesDefeated, 1, 1, 1)]
    [InlineData(QuestKind.Boss, QuestMetric.BossesDefeated, 1, 2, 0)]
    [InlineData(QuestKind.Daily, QuestMetric.XpEarned, 50, null, 50)] // capped at target
    public void Measures_the_right_thing(QuestKind kind, QuestMetric metric, int target, int? track, int expected) =>
        Assert.Equal(expected, QuestEvaluator.Progress(Quest(kind, metric, target, track), Context));
}

public class BattleRulesTests
{
    [Fact]
    public void Enough_hits_wins_with_hearts_left() =>
        Assert.Equal((BattleResult.Victory, 4, 2), BattleRules.Replay([true, false, true, true, true], bossHp: 4));

    [Fact]
    public void Losing_every_heart_is_defeat() =>
        Assert.Equal((BattleResult.Defeat, 1, 0), BattleRules.Replay([false, true, false, false], bossHp: 4));

    [Fact]
    public void Answers_after_the_end_are_ignored() =>
        Assert.Equal(BattleResult.Victory, BattleRules.Replay([true, true, true, true, false, false, false], bossHp: 4).Result);

    [Fact]
    public void Too_few_answers_is_unfinished() =>
        Assert.Equal(BattleResult.InProgress, BattleRules.Replay([true, true], bossHp: 4).Result);
}

public class HeroClassesTests
{
    [Fact]
    public void Each_track_has_exactly_one_class()
    {
        Assert.Equal(4, HeroClasses.All.Select(c => c.HomeTrackSlug).Distinct().Count());
        Assert.True(HeroClasses.IsHomeTrack(HeroClass.SharpKnight, "csharp"));
        Assert.False(HeroClasses.IsHomeTrack(HeroClass.SharpKnight, "python"));
        Assert.False(HeroClasses.IsHomeTrack(HeroClass.None, "python"));
    }
}
