using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.Progression;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Data;

/// <summary>
/// Keeps the database's built-in content (curriculum, questions, quests, bosses, loot, achievements)
/// in place and creates the learner. Runs from EF Core's <c>UseSeeding</c>/<c>UseAsyncSeeding</c>
/// hooks whenever the database is migrated. Each section only fills what's missing, so it is safe
/// to run on every start and it upgrades databases created by earlier versions.
/// </summary>
public static class DatabaseSeeder
{
    /// <summary>Demo progress: (track slug, lessons cleared). Only used when demo progress is switched on.</summary>
    private static readonly (string TrackSlug, int Lessons)[] DemoProgress =
    [
        ("csharp", 4),
        ("rest-apis", 2),
        ("python", 7),
    ];

    public static void Seed(DbContext context, SeedOptions options) =>
        SeedAsync(context, options, CancellationToken.None).GetAwaiter().GetResult();

    public static async Task SeedAsync(DbContext context, SeedOptions options, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(options);

        var db = (CodeQuestDbContext)context;
        var isNew = !await db.Learners.AnyAsync(cancellationToken);

        // Certificates earned before they were stored are written down first, while the database still holds
        // the lessons the learner earned them with.
        if (!isNew) { await CertificateIssuer.IssueMissingAsync(db, options.TimeProvider, cancellationToken); }

        await SeedCurriculumAsync(db, cancellationToken);
        await SeedGameContentAsync(db, cancellationToken);

        if (!isNew)
        {
            await CarryOverLegacyXpAsync(db, cancellationToken);
            await RewardKeys.FillMissingAsync(db, options.TimeProvider, cancellationToken);
            await AddMissingReviewCardsAsync(db, options.TimeProvider, cancellationToken);
        }
        else
        {
            db.Learners.Add(new Learner
            {
                DisplayName = options.LearnerName,
                CreatedAtUtc = options.TimeProvider.GetUtcNow().UtcDateTime,
            });
            await db.SaveChangesAsync(cancellationToken);

            if (options.IncludeDemoProgress)
            {
                await AddDemoProgressAsync(db, options, cancellationToken);
                await AddMissingReviewCardsAsync(db, options.TimeProvider, cancellationToken);
                await CertificateIssuer.IssueMissingAsync(db, options.TimeProvider, cancellationToken);
            }
        }
    }

    /// <summary>
    /// Phase 1 stored XP without a ledger. Record it as one opening entry so totals keep matching the ledger.
    /// </summary>
    private static async Task CarryOverLegacyXpAsync(CodeQuestDbContext db, CancellationToken ct)
    {
        foreach (var learner in await db.Learners.ToListAsync(ct))
        {
            var ledgerXp = await db.Rewards.Where(r => r.LearnerId == learner.Id).SumAsync(r => r.Xp, ct);
            if (ledgerXp == 0 && learner.TotalXp > 0)
            {
                db.Rewards.Add(Entry(learner, learner.TotalXp, 0, RewardSource.Lesson, "XP carried over from earlier progress", learner.CreatedAtUtc, RewardKeys.OpeningBalance));
            }
        }

        await db.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Every cleared lesson gets a review card, due the day after it was cleared. Lessons cleared
    /// before spaced review existed get their cards here, so they show up as due straight away.
    /// </summary>
    private static async Task AddMissingReviewCardsAsync(CodeQuestDbContext db, TimeProvider time, CancellationToken ct)
    {
        var missing = await db.LessonCompletions
            .Where(c => c.Lesson!.Question != null)
            .Where(c => !db.ReviewCards.Any(r => r.LearnerId == c.LearnerId && r.QuestionId == c.Lesson!.Question!.Id))
            .Select(c => new { c.LearnerId, QuestionId = c.Lesson!.Question!.Id, c.CompletedAtUtc })
            .ToListAsync(ct);

        foreach (var completion in missing)
        {
            var clearedOn = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(completion.CompletedAtUtc, time.LocalTimeZone));
            db.ReviewCards.Add(new ReviewCard
            {
                LearnerId = completion.LearnerId, QuestionId = completion.QuestionId, Box = 1, DueOn = ReviewRules.FirstDue(clearedOn),
            });
        }

        await db.SaveChangesAsync(ct);
    }

    private static async Task SeedCurriculumAsync(CodeQuestDbContext db, CancellationToken ct)
    {
        var seedTracks = CurriculumSeed.CreateTracks();
        var existing = await db.Tracks.Include(t => t.Lessons).ToListAsync(ct);

        // Add whatever this database doesn't have yet, so new tracks and lessons reach existing learners.
        foreach (var seed in seedTracks)
        {
            var track = existing.FirstOrDefault(t => t.Slug == seed.Slug);
            if (track is null)
            {
                db.Tracks.Add(seed);
                existing.Add(seed);
                continue;
            }

            var have = track.Lessons.Select(l => l.Slug).ToHashSet();
            foreach (var lesson in seed.Lessons.Where(l => !have.Contains(l.Slug)).ToList())
            {
                track.Lessons.Add(lesson);
            }
        }

        await db.SaveChangesAsync(ct);

        // Databases from Phase 1 have tracks without regions.
        foreach (var track in existing)
        {
            var seed = seedTracks.FirstOrDefault(t => t.Slug == track.Slug);
            if (seed is not null && string.IsNullOrEmpty(track.Region))
            {
                track.Region = seed.Region;
                track.RegionLore = seed.RegionLore;
            }

            // The colour is presentation, not progress: always use the current one.
            if (seed is not null) { track.AccentColor = seed.AccentColor; }
        }

        // So are the region and lesson texts.
        foreach (var track in existing)
        {
            var seed = seedTracks.FirstOrDefault(t => t.Slug == track.Slug);
            if (seed is null) { continue; }

            track.RegionLore = seed.RegionLore;
            track.Tagline = seed.Tagline;
            track.Description = seed.Description;

            var summaries = seed.Lessons.ToDictionary(l => l.Slug, l => l.Summary);
            foreach (var lesson in track.Lessons)
            {
                if (summaries.TryGetValue(lesson.Slug, out var summary)) { lesson.Summary = summary; }
            }
        }

        // Questions are app content, so existing databases get corrections too. The rows (and the review
        // cards that point at them) stay.
        var bank = QuestionBank.Create();
        var questions = await db.Questions.ToDictionaryAsync(q => q.LessonId, ct);
        foreach (var track in existing)
        {
            foreach (var lesson in track.Lessons)
            {
                if (!bank.TryGetValue($"{track.Slug}/{lesson.Slug}", out var question)) { continue; }

                if (questions.TryGetValue(lesson.Id, out var stored))
                {
                    stored.Prompt = question.Prompt;
                    stored.Code = question.Code;
                    stored.Options = question.Options;
                    stored.CorrectIndex = question.CorrectIndex;
                    stored.Hint = question.Hint;
                    stored.Explanation = question.Explanation;
                }
                else
                {
                    question.LessonId = lesson.Id;
                    db.Questions.Add(question);
                }
            }
        }

        await db.SaveChangesAsync(ct);
    }

    /// <summary>Quests are known by slug. Databases from before slugs are matched by their English title once.</summary>
    private static async Task SeedQuestsAsync(CodeQuestDbContext db, CancellationToken ct)
    {
        var seeds = GameContentSeed.CreateQuests();
        var existing = await db.Quests.ToListAsync(ct);
        foreach (var quest in existing.Where(q => q.Slug is null))
        {
            quest.Slug = seeds.FirstOrDefault(s => s.Title == quest.Title && existing.All(q => q.Slug != s.Slug))?.Slug;
        }

        var added = seeds.Where(s => existing.All(q => q.Slug != s.Slug)).ToList();
        db.Quests.AddRange(added);

        var tracks = await db.Tracks.ToDictionaryAsync(t => t.Slug, t => t.Id, ct);
        var bySlug = seeds.ToDictionary(s => s.Slug!);
        foreach (var quest in existing.Concat(added))
        {
            if (quest.Slug is null || !bySlug.TryGetValue(quest.Slug, out var seed)) { continue; }

            // Texts and the region are app content, so existing databases get corrections too.
            quest.Title = seed.Title;
            quest.Description = seed.Description;
            quest.Story = seed.Story;
            quest.TrackId = GameContentSeed.QuestTracks.TryGetValue(quest.Slug, out var track) ? tracks[track] : null;
        }

        await db.SaveChangesAsync(ct);
    }

    private static async Task SeedGameContentAsync(CodeQuestDbContext db, CancellationToken ct)
    {
        await SeedQuestsAsync(db, ct);

        var itemTexts = GameContentSeed.CreateItems().ToDictionary(i => i.Slug, i => i.Description);
        foreach (var item in await db.Items.ToListAsync(ct))
        {
            if (itemTexts.TryGetValue(item.Slug, out var text)) { item.Description = text; }
        }

        var achievementTexts = GameContentSeed.CreateAchievements().ToDictionary(a => a.Slug, a => a.Description);
        foreach (var achievement in await db.Achievements.ToListAsync(ct))
        {
            if (achievementTexts.TryGetValue(achievement.Slug, out var text)) { achievement.Description = text; }
        }

        var bossTexts = GameContentSeed.CreateBosses().ToDictionary(b => b.Boss.Slug, b => b.Boss);
        foreach (var boss in await db.Bosses.ToListAsync(ct))
        {
            if (!bossTexts.TryGetValue(boss.Slug, out var seed)) { continue; }

            boss.Epithet = seed.Epithet;
            boss.Lore = seed.Lore;
        }

        var itemSlugs = (await db.Items.Select(i => i.Slug).ToListAsync(ct)).ToHashSet();
        db.Items.AddRange(GameContentSeed.CreateItems().Where(i => !itemSlugs.Contains(i.Slug)));

        var achievementSlugs = (await db.Achievements.Select(a => a.Slug).ToListAsync(ct)).ToHashSet();
        db.Achievements.AddRange(GameContentSeed.CreateAchievements().Where(a => !achievementSlugs.Contains(a.Slug)));

        await db.SaveChangesAsync(ct);

        var bossSlugs = (await db.Bosses.Select(b => b.Slug).ToListAsync(ct)).ToHashSet();
        {
            var tracks = await db.Tracks.ToDictionaryAsync(t => t.Slug, t => t.Id, ct);
            var items = await db.Items.ToDictionaryAsync(i => i.Slug, i => i.Id, ct);
            foreach (var (trackSlug, lootSlug, boss) in GameContentSeed.CreateBosses().Where(b => !bossSlugs.Contains(b.Boss.Slug)))
            {
                boss.TrackId = tracks[trackSlug];
                boss.LootItemId = items[lootSlug];
                db.Bosses.Add(boss);
            }

            await db.SaveChangesAsync(ct);
        }
    }

    /// <summary>
    /// A week of believable play for screenshots and trying things out: a Code Mage with lessons
    /// cleared, the Hydra beaten, some loot and the achievements that follow from all that.
    /// </summary>
    private static async Task AddDemoProgressAsync(CodeQuestDbContext db, SeedOptions options, CancellationToken ct)
    {
        var learner = await db.Learners.SingleAsync(ct);
        var tracks = await db.Tracks.Include(t => t.Lessons).ToListAsync(ct);
        var now = options.TimeProvider.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(options.TimeProvider.GetLocalNow().DateTime);

        learner.Class = HeroClass.CodeMage;

        var picked = DemoProgress
            .SelectMany(p =>
            {
                var track = tracks.Single(t => t.Slug == p.TrackSlug);
                return track.Lessons.OrderBy(l => l.Order).Take(p.Lessons).Select(l => (Track: track, Lesson: l));
            })
            .ToList();

        // Spread lessons over the last week, oldest first, ending with one today.
        const int days = 7;
        for (var i = 0; i < picked.Count; i++)
        {
            var (track, lesson) = picked[i];
            var daysAgo = days - 1 - (i * days / picked.Count);
            var at = i == picked.Count - 1 ? now.AddMinutes(-20) : now.AddDays(-daysAgo).AddMinutes(-(picked.Count - i) * 7);
            var misses = i % 6 == 5 ? 1 : 0;
            var reward = RewardRules.ForLesson(lesson.XpReward, misses, HeroClasses.IsHomeTrack(learner.Class, track.Slug));

            db.LessonCompletions.Add(new LessonCompletion
            {
                LearnerId = learner.Id, LessonId = lesson.Id, CompletedAtUtc = at, XpEarned = reward.Xp, FirstTry = misses == 0,
            });
            db.Rewards.Add(Entry(learner, reward.Xp, reward.Gold, RewardSource.Lesson, $"Cleared {lesson.Title}", at, RewardKeys.Lesson(track.Slug, lesson.Slug)));
        }

        // Yesterday the hero beat the Indentation Hydra and took its title.
        var hydra = await db.Bosses.Include(b => b.LootItem).SingleAsync(b => b.Slug == "indentation-hydra", ct);
        var bossReward = RewardRules.ForBoss(hydra, homeTrack: true, firstVictory: true);
        var yesterday = now.AddDays(-1);
        db.BossVictories.Add(new BossVictory { LearnerId = learner.Id, BossId = hydra.Id, DefeatedAtUtc = yesterday, HeartsLeft = 2 });
        db.Rewards.Add(Entry(learner, bossReward.Xp, bossReward.Gold, RewardSource.Boss, $"Defeated {hydra.Name}", yesterday, RewardKeys.Boss(hydra.Slug)));
        db.Inventory.Add(new InventoryItem { LearnerId = learner.Id, ItemId = hydra.LootItemId!.Value, AcquiredAtUtc = yesterday });
        db.Equipment.Add(new Equipment { LearnerId = learner.Id, Slot = EquipmentSlot.Title, ItemId = hydra.LootItemId });

        var hunt = await db.Quests.SingleAsync(q => q.Slug == "hydra-hunt", ct);
        db.QuestClaims.Add(new QuestClaim { LearnerId = learner.Id, QuestId = hunt.Id, ClaimedOn = today.AddDays(-1), ClaimedAtUtc = yesterday });
        db.Rewards.Add(Entry(learner, hunt.XpReward, hunt.GoldReward, RewardSource.Quest, $"Quest: {hunt.Title}", yesterday, RewardKeys.Quest(hunt.Slug!, round: null)));

        // ...and spent some of the gold on a frame.
        var frame = await db.Items.SingleAsync(i => i.Slug == "arcane-frame", ct);
        db.Inventory.Add(new InventoryItem { LearnerId = learner.Id, ItemId = frame.Id, AcquiredAtUtc = yesterday.AddMinutes(5) });
        db.Rewards.Add(Entry(learner, 0, -frame.Price!.Value, RewardSource.Shop, $"Bought {frame.Name}", yesterday.AddMinutes(5), RewardKeys.Item(frame.Slug)));
        db.Equipment.Add(new Equipment { LearnerId = learner.Id, Slot = EquipmentSlot.Frame, ItemId = frame.Id });

        learner.CurrentStreak = days;
        learner.LongestStreak = 12;
        learner.LastActiveOn = today;
        await db.SaveChangesAsync(ct);

        // Achievements that all of the above has earned.
        var achievements = await db.Achievements.ToListAsync(ct);
        var unlocked = new HashSet<int>();
        while (true)
        {
            Recalculate(db, learner);
            var stats = new PlayerStats(
                LessonsCompleted: picked.Count, StreakDays: learner.CurrentStreak,
                Level: LevelCalculator.FromTotalXp(learner.TotalXp).Level, BossesDefeated: 1, TracksCompleted: 0,
                ItemsOwned: 2, FirstTryAnswers: picked.Count - picked.Count / 6);
            var earned = AchievementEvaluator.NewlyEarned(achievements, unlocked, stats);
            if (earned.Count == 0) { break; }

            foreach (var achievement in earned)
            {
                unlocked.Add(achievement.Id);
                db.LearnerAchievements.Add(new LearnerAchievement { LearnerId = learner.Id, AchievementId = achievement.Id, UnlockedAtUtc = yesterday });
                db.Rewards.Add(Entry(learner, achievement.XpReward, achievement.GoldReward, RewardSource.Achievement, $"Achievement: {achievement.Name}", yesterday, RewardKeys.Achievement(achievement.Slug)));
            }
        }

        await db.SaveChangesAsync(ct);
    }

    private static void Recalculate(CodeQuestDbContext db, Learner learner)
    {
        var entries = db.Rewards.Local.Where(r => r.LearnerId == learner.Id).ToList();
        learner.TotalXp = entries.Sum(r => r.Xp);
        learner.Gold = entries.Sum(r => r.Gold);
    }

    private static RewardEntry Entry(Learner learner, int xp, int gold, RewardSource source, string description, DateTime at, string sourceKey) => new()
    {
        LearnerId = learner.Id, Xp = xp, Gold = gold, Source = source, Description = description, AtUtc = at, SourceKey = sourceKey,
    };
}

public sealed class SeedOptions
{
    public string LearnerName { get; init; } = "Adventurer";

    /// <summary>Adds a week of sample progress to a new database so there's something to look at. Off by default.</summary>
    public bool IncludeDemoProgress { get; init; }

    public TimeProvider TimeProvider { get; init; } = TimeProvider.System;
}
