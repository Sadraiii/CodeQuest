using CodeQuest.Core.Learning;
using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.Progression;
using CodeQuest.Core.World;
using CodeQuest.Infrastructure.Data;
using static CodeQuest.Core.Localization.Lang;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services;

public sealed class GameService(IDbContextFactory<CodeQuestDbContext> dbFactory, TimeProvider time) : IGameService
{
    // ---------- Lesson trials ----------

    public async Task<LessonTrialView?> GetLessonTrialAsync(string trackSlug, string lessonSlug, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var track = await db.Tracks.AsNoTracking()
            .Include(t => t.Lessons).ThenInclude(l => l.Question)
            .FirstOrDefaultAsync(t => t.Slug == trackSlug, cancellationToken);
        var lesson = track?.Lessons.FirstOrDefault(l => l.Slug == lessonSlug);
        if (track is null || lesson?.Question is null)
        {
            return null;
        }

        var completed = (await db.LessonCompletions.Where(c => c.LearnerId == learner.Id).Select(c => c.LessonId).ToListAsync(cancellationToken)).ToHashSet();
        var ordered = track.Lessons.OrderBy(l => l.Order).ToList();
        var next = ordered.FirstOrDefault(l => l.Order > lesson.Order);
        var misses = completed.Contains(lesson.Id) ? 0 : await TrialMissesAsync(db, learner.Id, lesson.Id, cancellationToken);

        return new LessonTrialView(
            DashboardService.ToLessonView(lesson, track),
            T(track.Region),
            ToQuestionView(lesson.Question),
            completed.Contains(lesson.Id),
            IsLocked(lesson, ordered, completed, (await Placements.StartOrdersAsync(db, learner.Id, cancellationToken)).GetValueOrDefault(track.Id)),
            next is null ? null : DashboardService.ToLessonView(next, track),
            HeroClasses.IsHomeTrack(learner.Class, track.Slug),
            misses);
    }

    private static Task<int> TrialMissesAsync(CodeQuestDbContext db, int learnerId, int lessonId, CancellationToken ct) =>
        db.LessonProgress.AsNoTracking().Where(p => p.LearnerId == learnerId && p.LessonId == lessonId).Select(p => p.TrialMisses).SingleOrDefaultAsync(ct);

    private async Task SaveTrialMissesAsync(CodeQuestDbContext db, int learnerId, int lessonId, int misses, CancellationToken ct)
    {
        var progress = await db.LessonProgress.SingleOrDefaultAsync(p => p.LearnerId == learnerId && p.LessonId == lessonId, ct);
        if (progress is null)
        {
            progress = new LessonProgress { LearnerId = learnerId, LessonId = lessonId };
            db.LessonProgress.Add(progress);
        }

        progress.TrialMisses = misses;
        progress.UpdatedAtUtc = time.GetUtcNow().UtcDateTime;
        await db.SaveChangesAsync(ct);
    }

    public async Task<AnswerResult> AnswerLessonAsync(int lessonId, int choice, int previousMisses, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(previousMisses);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var lesson = await db.Lessons.Include(l => l.Track).Include(l => l.Question)
            .SingleOrDefaultAsync(l => l.Id == lessonId, cancellationToken)
            ?? throw new KeyNotFoundException($"Lesson {lessonId} does not exist.");
        var question = lesson.Question ?? throw new InvalidOperationException($"Lesson {lessonId} has no trial.");

        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken);
        var alreadyDone = await db.LessonCompletions.AnyAsync(c => c.LearnerId == learner.Id && c.LessonId == lessonId, cancellationToken);
        if (!alreadyDone)
        {
            // Misses from an earlier visit still count: reloading the page mustn't bring back the full reward.
            previousMisses = Math.Max(previousMisses, await TrialMissesAsync(db, learner.Id, lessonId, cancellationToken));
        }

        var correct = choice == question.CorrectIndex;
        var misses = correct ? previousMisses : previousMisses + 1;
        var revealed = misses >= RewardRules.MissesBeforeReveal;
        AttemptLog.Add(db, learner.Id, AttemptKind.Trial, AttemptLog.TrialKey($"{lesson.Track!.Slug}/{lesson.Slug}"), correct, time, choice: choice);

        if (!correct)
        {
            if (!alreadyDone)
            {
                await SaveTrialMissesAsync(db, learner.Id, lessonId, misses, cancellationToken);
            }

            await db.SaveChangesAsync(cancellationToken);

            return new AnswerResult(
                false, misses, T(question.Hint),
                revealed ? question.CorrectIndex : null,
                revealed ? T(question.Explanation) : null,
                LessonCleared: false, GameOutcome.Empty);
        }

        var outcome = new GameOutcome();
        var siblings = await db.Lessons.Where(l => l.TrackId == lesson.TrackId).OrderBy(l => l.Order).ToListAsync(cancellationToken);
        var completedIds = (await db.LessonCompletions.Where(c => c.LearnerId == learner.Id).Select(c => c.LessonId).ToListAsync(cancellationToken)).ToHashSet();

        var startOrder = (await Placements.StartOrdersAsync(db, learner.Id, cancellationToken)).GetValueOrDefault(lesson.TrackId);

        // Replays and locked lessons are practice: you see the explanation but earn nothing.
        if (!alreadyDone && !IsLocked(lesson, siblings, completedIds, startOrder))
        {
            var now = time.GetUtcNow().UtcDateTime;
            var today = LearnerClock.Today(time);
            var reward = RewardRules.ForLesson(lesson.XpReward, misses, HeroClasses.IsHomeTrack(learner.Class, lesson.Track!.Slug));

            db.LessonCompletions.Add(new LessonCompletion
            {
                LearnerId = learner.Id, LessonId = lesson.Id, CompletedAtUtc = now, XpEarned = reward.Xp, FirstTry = misses == 0,
            });
            RewardEngine.Grant(db, learner, reward.Xp, reward.Gold, RewardSource.Lesson, T("Cleared {0}", T(lesson.Title)), now, outcome,
                sourceKey: RewardKeys.Lesson(lesson.Track.Slug, lesson.Slug));
            if (!await db.ReviewCards.AnyAsync(c => c.LearnerId == learner.Id && c.QuestionId == question.Id, cancellationToken))
            {
                db.ReviewCards.Add(new ReviewCard { LearnerId = learner.Id, QuestionId = question.Id, Box = 1, DueOn = ReviewRules.FirstDue(today) });
            }
            RewardEngine.RecordActivity(learner, today, outcome);
            await RewardEngine.SaveAndAwardAchievementsAsync(db, learner, today, now, outcome, cancellationToken);
            await CertificateIssuer.IssueMissingAsync(db, time, cancellationToken);
            await WorldService.AddDiscoveriesAsync(db, learner.Id, lesson.Track.Slug, now, outcome, cancellationToken);
            return new AnswerResult(true, misses, null, question.CorrectIndex, T(question.Explanation), LessonCleared: true, outcome);
        }

        await db.SaveChangesAsync(cancellationToken);
        return new AnswerResult(true, misses, null, question.CorrectIndex, T(question.Explanation), LessonCleared: false, outcome);
    }

    private static bool IsLocked(Lesson lesson, IEnumerable<Lesson> trackLessons, HashSet<int> completed, int startOrder) =>
        UnlockRules.IsLocked(lesson.Order, trackLessons.Select(l => (l.Order, completed.Contains(l.Id))), startOrder);

    // ---------- Boss battles ----------

    private const int DeepBossQuestions = 9;

    public async Task<IReadOnlyList<BossView>> GetBossesAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        return await LoadBossViewsAsync(db, learner.Id, time, cancellationToken);
    }

    internal static async Task<IReadOnlyList<BossView>> LoadBossViewsAsync(
        CodeQuestDbContext db, int learnerId, TimeProvider time, CancellationToken ct)
    {
        var bosses = (await db.Bosses.AsNoTracking().Include(b => b.Track).Include(b => b.LootItem).ToListAsync(ct))
            .OrderBy(b => b.Track!.SortOrder).ThenBy(b => WorldMap.IsDeepBoss(b.Slug)).ToList();
        var cleared = await db.LessonCompletions.AsNoTracking().Where(c => c.LearnerId == learnerId)
            .GroupBy(c => c.Lesson!.TrackId).Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(g => g.Key, g => g.Count, ct);
        var victories = (await db.BossVictories.AsNoTracking().Where(v => v.LearnerId == learnerId)
                .Select(v => new { v.BossId, v.DefeatedAtUtc }).ToListAsync(ct))
            .ToLookup(v => v.BossId, v => v.DefeatedAtUtc);
        var today = LearnerClock.Today(time);

        return bosses.Select(b =>
        {
            var lessons = cleared.GetValueOrDefault(b.TrackId);
            var wins = victories[b.Id].Count();
            // Every defeat after the first is a rematch, and only one of those pays each day.
            var paidToday = victories[b.Id].Order().Skip(1).Any(at => LearnerClock.DateOf(at, time) == today);
            var status = wins > 0 ? BossStatus.Defeated : lessons >= b.UnlockAfterLessons ? BossStatus.Ready : BossStatus.Locked;
            return new BossView(
                b.Id, b.Slug, T(b.Name), T(b.Epithet), T(b.Lore), T(b.Track!.Name), b.Track.Slug, T(b.Track.Region), b.Track.AccentColor,
                b.Hp, b.UnlockAfterLessons, lessons, b.XpReward, b.GoldReward, b.LootItem is null ? null : T(b.LootItem.Name), b.LootItem?.Rarity, status, wins, paidToday);
        }).ToList();
    }

    public async Task<BattleView?> StartBattleAsync(string bossSlug, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var boss = (await LoadBossViewsAsync(db, learner.Id, time, cancellationToken)).FirstOrDefault(b => b.Slug == bossSlug);
        if (boss is null || boss.Status == BossStatus.Locked)
        {
            return null;
        }

        // The boss fights with questions from lessons you've already cleared: a review, not a surprise.
        // The second boss of a region keeps to the latest of them.
        var pool = await db.LessonCompletions.AsNoTracking()
            .Where(c => c.LearnerId == learner.Id && c.Lesson!.Track!.Slug == boss.TrackSlug)
            .OrderByDescending(c => c.Lesson!.Order)
            .Take(boss.IsDeep ? DeepBossQuestions : int.MaxValue)
            .Select(c => c.Lesson!.Question!)
            .ToListAsync(cancellationToken);

        // Enough questions to finish the fight even if every heart is lost along the way.
        var needed = boss.Hp + BattleRules.HeroHearts - 1;
        var shuffled = pool.OrderBy(_ => Random.Shared.Next()).ToList();
        var questions = Enumerable.Range(0, needed).Select(i => ToQuestionView(shuffled[i % shuffled.Count])).ToList();
        return new BattleView(boss, questions);
    }

    public async Task<AnswerCheck> CheckAnswerAsync(int questionId, int choice, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var question = await db.Questions.AsNoTracking().SingleOrDefaultAsync(q => q.Id == questionId, cancellationToken)
            ?? throw new KeyNotFoundException($"Question {questionId} does not exist.");
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var key = AttemptLog.TrialKey(await AttemptLog.LessonKeyAsync(db, question.LessonId, cancellationToken));
        AttemptLog.Add(db, learner.Id, AttemptKind.Boss, key, choice == question.CorrectIndex, time, choice: choice);
        await db.SaveChangesAsync(cancellationToken);
        return new AnswerCheck(choice == question.CorrectIndex, question.CorrectIndex, T(question.Explanation));
    }

    public async Task<BattleOutcome> FinishBattleAsync(string bossSlug, IReadOnlyList<BattleAnswer> answers, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(answers);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken);
        var boss = await db.Bosses.Include(b => b.Track).Include(b => b.LootItem).SingleOrDefaultAsync(b => b.Slug == bossSlug, cancellationToken)
            ?? throw new KeyNotFoundException($"Boss '{bossSlug}' does not exist.");
        var view = (await LoadBossViewsAsync(db, learner.Id, time, cancellationToken)).Single(b => b.Id == boss.Id);
        if (view.Status == BossStatus.Locked)
        {
            return new BattleOutcome(BattleResult.Defeat, 0, 0, GameOutcome.Empty);
        }

        // Re-grade every answer on the server; only questions from this boss's track count.
        var ids = answers.Select(a => a.QuestionId).Distinct().ToList();
        var key = await db.Questions.AsNoTracking()
            .Where(q => ids.Contains(q.Id) && q.Lesson!.TrackId == boss.TrackId)
            .ToDictionaryAsync(q => q.Id, q => q.CorrectIndex, cancellationToken);
        var graded = answers.Select(a => key.TryGetValue(a.QuestionId, out var correct) && correct == a.Choice);
        var (result, hits, hearts) = BattleRules.Replay(graded, boss.Hp);

        var outcome = new GameOutcome();
        if (result == BattleResult.Victory)
        {
            var now = time.GetUtcNow().UtcDateTime;
            var today = LearnerClock.Today(time);
            var firstVictory = view.Victories == 0;
            var reward = view.RematchPaidToday
                ? default
                : RewardRules.ForBoss(boss, HeroClasses.IsHomeTrack(learner.Class, boss.Track!.Slug), firstVictory);

            db.BossVictories.Add(new BossVictory { LearnerId = learner.Id, BossId = boss.Id, DefeatedAtUtc = now, HeartsLeft = hearts });
            RewardEngine.Grant(db, learner, reward.Xp, reward.Gold, RewardSource.Boss, T("Defeated {0}", T(boss.Name)), now, outcome,
                gems: firstVictory ? GemRules.BossFirstWinGems : 0, sourceKey: RewardKeys.Boss(boss.Slug, firstVictory ? null : today));

            if (boss.LootItem is { } loot && !await db.Inventory.AnyAsync(i => i.LearnerId == learner.Id && i.ItemId == loot.Id, cancellationToken))
            {
                db.Inventory.Add(new InventoryItem { LearnerId = learner.Id, ItemId = loot.Id, AcquiredAtUtc = now });
                outcome.Add(new LootDropped(T(loot.Name), loot.Kind, loot.Rarity));
            }

            RewardEngine.RecordActivity(learner, today, outcome);
            await RewardEngine.SaveAndAwardAchievementsAsync(db, learner, today, now, outcome, cancellationToken);
            await CertificateIssuer.IssueMissingAsync(db, time, cancellationToken);
            await WorldService.AddDiscoveriesAsync(db, learner.Id, boss.Track!.Slug, now, outcome, cancellationToken);
        }

        return new BattleOutcome(result, hits, hearts, outcome);
    }

    // ---------- Quests ----------

    public async Task<IReadOnlyList<QuestStatusView>> GetQuestBoardAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        return await RewardEngine.GetQuestStatusesAsync(db, learner, time, kind: null, cancellationToken);
    }

    public async Task<GameResult> ClaimQuestAsync(int questId, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken);
        var status = (await RewardEngine.GetQuestStatusesAsync(db, learner, time, kind: null, cancellationToken)).FirstOrDefault(q => q.Id == questId);

        if (status is null) { return GameResult.Fail(T("That quest doesn't exist.")); }
        if (status.IsClaimed) { return GameResult.Fail(T("You've already claimed this reward.")); }
        if (!status.IsComplete) { return GameResult.Fail(T("Finish the quest before claiming its reward.")); }

        var now = time.GetUtcNow().UtcDateTime;
        var today = LearnerClock.Today(time);
        var outcome = new GameOutcome();
        var quest = await db.Quests.AsNoTracking().SingleAsync(q => q.Id == questId, cancellationToken);
        db.QuestClaims.Add(new QuestClaim { LearnerId = learner.Id, QuestId = questId, ClaimedOn = today, ClaimedAtUtc = now });
        RewardEngine.Grant(db, learner, status.XpReward, status.GoldReward, RewardSource.Quest, T("Quest: {0}", status.Title), now, outcome,
            // A quest that comes round again is named by its round, so the same week can't be counted twice.
            sourceKey: RewardKeys.Quest(quest.Slug!, QuestPeriods.Start(quest.Kind, today)));
        await RewardEngine.SaveAndAwardAchievementsAsync(db, learner, today, now, outcome, cancellationToken);
        return GameResult.Ok(outcome);
    }

    // ---------- Seasonal goals ----------

    public async Task<SeasonView> GetSeasonAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var today = LearnerClock.Today(time);
        var season = Seasons.For(today);
        var counts = await SeasonProgress.LoadAsync(db, learner.Id, time, cancellationToken);
        var done = counts.GetValueOrDefault((season.Id, season.Start(today)!.Value));
        return new SeasonView(season, Math.Min(done, Seasons.Target), Seasons.Target, SeasonProgress.IsEarned(counts, season.Id));
    }

    // ---------- Chests and supplies ----------

    public async Task<IReadOnlyList<ChestView>> GetChestsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        return await LoadChestsAsync(db, learner.Id, cancellationToken);
    }

    public async Task<GameResult> OpenChestAsync(string trackSlug, int chapter, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken);
        var chest = (await LoadChestsAsync(db, learner.Id, cancellationToken)).FirstOrDefault(c => c.TrackSlug == trackSlug && c.Chapter == chapter);

        if (chest is null) { return GameResult.Fail(T("That chest doesn't exist.")); }
        if (chest.Opened) { return GameResult.Fail(T("You've already opened this chest.")); }
        if (!chest.Ready) { return GameResult.Fail(T("Clear every lesson in this chapter to open its chest.")); }

        var now = time.GetUtcNow().UtcDateTime;
        var trackId = await db.Tracks.Where(t => t.Slug == trackSlug).Select(t => t.Id).SingleAsync(cancellationToken);
        var outcome = new GameOutcome();
        db.ChestClaims.Add(new ChestClaim { LearnerId = learner.Id, TrackId = trackId, Chapter = chapter, OpenedAtUtc = now });
        RewardEngine.Grant(db, learner, 0, GemRules.ChestGold, RewardSource.Chest, T("Chest: {0}, chapter {1}", chest.TrackName, chapter), now, outcome, GemRules.ChestGems, RewardKeys.Chest(trackSlug, chapter));
        await RewardEngine.SaveAndAwardAchievementsAsync(db, learner, LearnerClock.Today(time), now, outcome, cancellationToken);
        return GameResult.Ok(outcome);
    }

    public async Task<GameResult> BuyStreakFreezeAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken);

        if (learner.StreakFreezes >= GemRules.MaxStreakFreezes) { return GameResult.Fail(T("You can hold {0} streak freezes at most.", GemRules.MaxStreakFreezes)); }
        if (learner.Gems < GemRules.StreakFreezeCost) { return GameResult.Fail(T("A streak freeze costs {0} gems.", GemRules.StreakFreezeCost)); }

        // A freeze protects from now on. If the streak has already lapsed, it doesn't bring it back.
        var streak = StreakCalculator.Evaluate(learner.CurrentStreak, learner.LongestStreak, learner.LastActiveOn, LearnerClock.Today(time), learner.StreakFreezes);
        if (streak.State == StreakState.None) { learner.CurrentStreak = 0; }

        var outcome = new GameOutcome();
        learner.StreakFreezes++;
        RewardEngine.Grant(db, learner, 0, 0, RewardSource.Shop, T("Bought a streak freeze"), time.GetUtcNow().UtcDateTime, outcome, -GemRules.StreakFreezeCost);
        await db.SaveChangesAsync(cancellationToken);
        return GameResult.Ok(outcome);
    }

    private static async Task<IReadOnlyList<ChestView>> LoadChestsAsync(CodeQuestDbContext db, int learnerId, CancellationToken ct)
    {
        var tracks = await db.Tracks.AsNoTracking().Include(t => t.Lessons).OrderBy(t => t.SortOrder).ToListAsync(ct);
        var cleared = (await db.LessonCompletions.Where(c => c.LearnerId == learnerId).Select(c => c.LessonId).ToListAsync(ct)).ToHashSet();
        var opened = (await db.ChestClaims.Where(c => c.LearnerId == learnerId).Select(c => new { c.TrackId, c.Chapter }).ToListAsync(ct))
            .Select(c => (c.TrackId, c.Chapter)).ToHashSet();

        return [.. tracks.SelectMany(track => MapAreas.Chapters(track.Slug, [.. track.Lessons.OrderBy(l => l.Order)], l => l.Slug, GemRules.ChapterSize)
            .Select((lessons, i) => new ChestView(
                track.Slug, T(track.Name), track.AccentColor, i + 1,
                [.. lessons.Select(l => T(l.Title))],
                lessons.Count(l => cleared.Contains(l.Id)),
                opened.Contains((track.Id, i + 1)))))];
    }

    internal static QuestionView ToQuestionView(Question question) =>
        new(question.Id, T(question.Prompt), question.Code, [.. question.Options.Select(TAnswer)]);
}
