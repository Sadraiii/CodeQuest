using CodeQuest.Infrastructure.Content.Challenges;
using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.Learning;
using CodeQuest.Core.Progression;
using CodeQuest.Core.World;
using CodeQuest.Infrastructure.Content.World;
using CodeQuest.Infrastructure.Data;
using static CodeQuest.Core.Localization.Lang;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services;

/// <summary>
/// The shared rules every game action goes through: paying out XP and gold (with level-ups), keeping
/// the streak, and unlocking achievements. Works on a tracked <see cref="Learner"/> in the given context.
/// </summary>
internal static class RewardEngine
{
    public static void Grant(
        CodeQuestDbContext db, Learner learner, int xp, int gold, RewardSource source, string reason, DateTime nowUtc, GameOutcome outcome,
        int gems = 0, string? sourceKey = null)
    {
        if (xp == 0 && gold == 0 && gems == 0) { return; }

        var before = LevelCalculator.FromTotalXp(learner.TotalXp);
        learner.TotalXp += xp;
        learner.Gold += gold;
        learner.Gems += gems;
        db.Rewards.Add(new RewardEntry
        {
            LearnerId = learner.Id, Xp = xp, Gold = gold, Gems = gems, Source = source, Description = reason, AtUtc = nowUtc, SourceKey = sourceKey,
        });

        // Spending isn't celebrated.
        if (gold >= 0 && gems >= 0)
        {
            outcome.Add(new RewardGained(xp, gold, reason, gems));
        }

        var after = LevelCalculator.FromTotalXp(learner.TotalXp);
        if (after.Level > before.Level)
        {
            outcome.Add(new LeveledUp(after.Level, after.Title));
        }
    }

    /// <summary>Counts today as a day of practice for the streak.</summary>
    public static void RecordActivity(Learner learner, DateOnly today, GameOutcome outcome)
    {
        var update = StreakRules.RecordActivity(learner.CurrentStreak, learner.LongestStreak, learner.LastActiveOn, today, learner.StreakFreezes);
        if (update.FreezesUsed > 0)
        {
            learner.StreakFreezes -= update.FreezesUsed;
            outcome.Add(new StreakSaved(update.FreezesUsed, learner.StreakFreezes));
        }

        learner.CurrentStreak = update.Current;
        learner.LongestStreak = update.Longest;
        learner.LastActiveOn = update.LastActiveOn;
        if (update.Extended && update.Current > 1)
        {
            outcome.Add(new StreakExtended(update.Current));
        }
    }

    /// <summary>Saves pending changes, then unlocks (and pays for) any achievements that are now earned.</summary>
    public static async Task SaveAndAwardAchievementsAsync(
        CodeQuestDbContext db, Learner learner, DateOnly today, DateTime nowUtc, GameOutcome outcome, CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);

        var all = await db.Achievements.AsNoTracking().ToListAsync(ct);
        // Unlocking one achievement can level the hero up, which can unlock another, so repeat until stable.
        for (var pass = 0; pass < 5; pass++)
        {
            var unlocked = (await db.LearnerAchievements.Where(a => a.LearnerId == learner.Id).Select(a => a.AchievementId).ToListAsync(ct)).ToHashSet();
            var stats = await GetStatsAsync(db, learner, today, ct);
            var earned = AchievementEvaluator.NewlyEarned(all, unlocked, stats);
            if (earned.Count == 0) { return; }

            foreach (var achievement in earned)
            {
                db.LearnerAchievements.Add(new LearnerAchievement { LearnerId = learner.Id, AchievementId = achievement.Id, UnlockedAtUtc = nowUtc });
                outcome.Add(new AchievementUnlocked(T(achievement.Name), T(achievement.Description), achievement.Icon, achievement.Rarity));
                Grant(db, learner, achievement.XpReward, achievement.GoldReward, RewardSource.Achievement, T("Achievement: {0}", T(achievement.Name)), nowUtc, outcome,
                    sourceKey: RewardKeys.Achievement(achievement.Slug));
            }

            await db.SaveChangesAsync(ct);
        }
    }

    public static async Task<PlayerStats> GetStatsAsync(CodeQuestDbContext db, Learner learner, DateOnly today, CancellationToken ct)
    {
        var completions = await db.LessonCompletions.Where(c => c.LearnerId == learner.Id)
            .Select(c => new { c.FirstTry, c.LessonId })
            .ToListAsync(ct);
        var lessons = await db.Lessons.OrderBy(l => l.Order)
            .Select(l => new { l.Id, l.Slug, TrackSlug = l.Track!.Slug })
            .ToListAsync(ct);
        var cleared = completions.Select(c => c.LessonId).ToHashSet();
        // A region is its own lessons; the deeper map is extra, as it is for certificates.
        var tracksCompleted = lessons.GroupBy(l => l.TrackSlug).Count(t =>
        {
            var region = MapAreas.Split(t.Key, [.. t], l => l.Slug).Region;
            return region.Count > 0 && region.All(l => cleared.Contains(l.Id));
        });
        var victories = await db.BossVictories.Where(v => v.LearnerId == learner.Id)
            .Select(v => new { v.BossId, v.HeartsLeft, v.Boss!.Slug, TrackSlug = v.Boss.Track!.Slug })
            .ToListAsync(ct);
        var bosses = victories.Select(v => v.BossId).Distinct().Count();
        var beaten = victories.Where(v => !WorldMap.IsDeepBoss(v.Slug)).Select(v => v.TrackSlug).ToHashSet();
        var maps = lessons.GroupBy(l => l.TrackSlug)
            .Select(t => (Track: t.Key, Split: MapAreas.Split(t.Key, [.. t], l => l.Slug)))
            .ToList();
        // A pass after the solution was shown earns no XP, and counts for nothing here.
        var passes = await db.ChallengeProgress.Where(p => p.LearnerId == learner.Id && p.CompletedAtUtc != null && p.XpEarned > 0)
            .Select(p => p.FailedSubmissions)
            .ToListAsync(ct);
        var mastered = await db.ReviewCards.CountAsync(c => c.LearnerId == learner.Id && c.Box >= ReviewRules.MaxBox, ct);
        var items = await db.Inventory.CountAsync(i => i.LearnerId == learner.Id, ct);
        var streak = StreakCalculator.Evaluate(learner.CurrentStreak, learner.LongestStreak, learner.LastActiveOn, today, learner.StreakFreezes);

        return new PlayerStats(
            completions.Count, streak.Days, LevelCalculator.FromTotalXp(learner.TotalXp).Level,
            bosses, tracksCompleted, items, completions.Count(c => c.FirstTry))
        {
            MasteredRegions = maps.Where(m => beaten.Contains(m.Track) && m.Split.Region.Count > 0 && m.Split.Region.All(l => cleared.Contains(l.Id)))
                .Select(m => m.Track).ToHashSet(),
            DeeperMapsCleared = maps.Count(m => m.Split.Deeper.Count > 0 && m.Split.Deeper.All(l => cleared.Contains(l.Id))),
            CodeTasksPassed = passes.Count,
            CardsMastered = mastered,
            FlawlessBosses = victories.Count(v => v.HeartsLeft >= BattleRules.HeroHearts),
            HardWonPasses = passes.Count(failed => failed >= LintMood.StuckAfter),
            FirstGoPasses = passes.Count(failed => failed == 0),
            RegionsVisited = lessons.Where(l => cleared.Contains(l.Id)).Select(l => l.TrackSlug).Distinct().Count(),
        };
    }

    public static HeroView ToHeroView(Learner learner, DateOnly today) => new(
        learner.DisplayName,
        learner.Class,
        LevelCalculator.FromTotalXp(learner.TotalXp),
        learner.TotalXp,
        learner.Gold,
        StreakCalculator.Evaluate(learner.CurrentStreak, learner.LongestStreak, learner.LastActiveOn, today, learner.StreakFreezes),
        Worn(learner, EquipmentSlot.Title) is { } title ? T(title.Value) : null,
        Worn(learner, EquipmentSlot.Frame)?.Value,
        learner.Gems,
        learner.StreakFreezes,
        Wardrobe.Look(learner.Class, learner.Equipment));

    /// <summary>The item in a slot, on a learner from <see cref="LoadLearnerAsync"/>.</summary>
    public static Item? Worn(Learner learner, EquipmentSlot slot) =>
        learner.Equipment.FirstOrDefault(e => e.Slot == slot)?.Item;

    public static Task<Learner> LoadLearnerAsync(CodeQuestDbContext db, CancellationToken ct, bool tracking = true)
    {
        var query = db.Learners.Include(l => l.Equipment).ThenInclude(e => e.Item).OrderBy(l => l.Id);
        return (tracking ? query : query.AsNoTracking()).FirstAsync(ct);
    }

    /// <summary>Everything quest progress is measured against, for one learner.</summary>
    public static async Task<QuestContext> GetQuestContextAsync(
        CodeQuestDbContext db, Learner learner, TimeProvider time, CancellationToken ct)
    {
        var startOfToday = LearnerClock.StartOfTodayUtc(time);
        var completions = await db.LessonCompletions.AsNoTracking().Where(c => c.LearnerId == learner.Id)
            .Select(c => new { c.CompletedAtUtc, c.Lesson!.TrackId })
            .ToListAsync(ct);
        var xpToday = await db.Rewards.Where(r => r.LearnerId == learner.Id && r.AtUtc >= startOfToday).SumAsync(r => r.Xp, ct);
        var bosses = await db.BossVictories.AsNoTracking().Where(v => v.LearnerId == learner.Id)
            .Select(v => new { v.BossId, v.Boss!.TrackId, v.Boss.Slug })
            .Distinct()
            .ToListAsync(ct);
        var today = LearnerClock.Today(time);
        var streak = StreakCalculator.Evaluate(learner.CurrentStreak, learner.LongestStreak, learner.LastActiveOn, today, learner.StreakFreezes);
        var reviewedToday = await db.ReviewCards.CountAsync(c => c.LearnerId == learner.Id && c.LastReviewedOn == today, ct);
        var challenges = await db.ChallengeProgress.CountAsync(c => c.LearnerId == learner.Id && c.CompletedAtUtc != null, ct);

        return new QuestContext(
            completions.Count(c => c.CompletedAtUtc >= startOfToday),
            xpToday,
            streak.Days,
            completions.GroupBy(c => c.TrackId).ToDictionary(g => g.Key, g => g.Count()),
            // A region's quest is about the boss that guards it, not the second one.
            bosses.Where(b => !WorldMap.IsDeepBoss(b.Slug)).GroupBy(b => b.TrackId).ToDictionary(g => g.Key, g => g.Count()),
            reviewedToday,
            challenges,
            learner.LongestStreak)
        {
            Week = await GetActivityAsync(db, learner.Id, QuestPeriods.WeekStart(today), time, ct),
            Month = await GetActivityAsync(db, learner.Id, QuestPeriods.MonthStart(today), time, ct),
        };
    }

    private static async Task<PeriodActivity> GetActivityAsync(
        CodeQuestDbContext db, int learnerId, DateOnly start, TimeProvider time, CancellationToken ct)
    {
        var from = LearnerClock.StartOfUtc(start, time);
        var lessons = await db.LessonCompletions.CountAsync(c => c.LearnerId == learnerId && c.CompletedAtUtc >= from, ct);
        var tasks = await db.ChallengeProgress.CountAsync(c => c.LearnerId == learnerId && c.CompletedAtUtc >= from && c.XpEarned > 0, ct);
        // Only a due review moves a card's date, so this counts different cards that were due.
        var cards = await db.ReviewCards.CountAsync(c => c.LearnerId == learnerId && c.LastReviewedOn >= start, ct);
        var practised = await db.Rewards
            .Where(r => r.LearnerId == learnerId && r.AtUtc >= from && (r.Source == RewardSource.Lesson
                || r.Source == RewardSource.Review || r.Source == RewardSource.Boss || r.Source == RewardSource.Challenge))
            .Select(r => r.AtUtc)
            .ToListAsync(ct);
        return new PeriodActivity(lessons, tasks, cards, practised.Select(at => LearnerClock.DateOf(at, time)).Distinct().Count());
    }

    public static async Task<IReadOnlyList<QuestStatusView>> GetQuestStatusesAsync(
        CodeQuestDbContext db, Learner learner, TimeProvider time, QuestKind? kind, CancellationToken ct)
    {
        var context = await GetQuestContextAsync(db, learner, time, ct);
        var today = LearnerClock.Today(time);
        var quests = await db.Quests.AsNoTracking().Include(q => q.Track)
            .Where(q => kind == null || q.Kind == kind)
            .OrderBy(q => q.Kind).ThenBy(q => q.Id)
            .ToListAsync(ct);
        var claims = await db.QuestClaims.AsNoTracking().Where(c => c.LearnerId == learner.Id).ToListAsync(ct);

        // Weekly and monthly quests that too little new content is left to finish stay off the board.
        var lessonsLeft = await db.Lessons.CountAsync(ct) - context.TotalLessons;
        var tasksLeft = ChallengeCatalog.All.Count + WorldTasks.All.Count - context.ChallengesCompleted;
        bool CanFinish(Quest q) => q.Kind is not (QuestKind.Weekly or QuestKind.Monthly) || q.Metric switch
        {
            QuestMetric.LessonsCompleted => QuestEvaluator.Progress(q, context) + lessonsLeft >= q.Target,
            QuestMetric.ChallengesCompleted => QuestEvaluator.Progress(q, context) + tasksLeft >= q.Target,
            _ => true,
        };

        return quests.Where(q => CanFinish(q) || QuestPeriods.IsClaimed(q, claims, today)).Select(q => new QuestStatusView(
            q.Id, T(q.Title), T(q.Description), q.Story is null ? null : T(q.Story), q.Kind, q.Icon, q.XpReward, q.GoldReward,
            QuestEvaluator.Progress(q, context), q.Target, q.Track is null ? null : T(q.Track.Name),
            QuestPeriods.IsClaimed(q, claims, today)))
            .ToList();
    }
}
