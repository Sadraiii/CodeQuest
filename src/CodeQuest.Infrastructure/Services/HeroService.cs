using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.World;
using CodeQuest.Infrastructure.Data;
using static CodeQuest.Core.Localization.Lang;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services;

public sealed class HeroService(IDbContextFactory<CodeQuestDbContext> dbFactory, TimeProvider time) : IHeroService
{
    public const int MaxNameLength = 24;

    public async Task<HeroView> GetHeroAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        return RewardEngine.ToHeroView(learner, LearnerClock.Today(time));
    }

    public async Task<GameResult> CreateHeroAsync(string name, HeroClass heroClass, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken);
        if (learner.Class != HeroClass.None)
        {
            return GameResult.Fail(T("Your hero already exists."));
        }

        return await SaveHeroAsync(db, learner, name, heroClass, cancellationToken);
    }

    public async Task<GameResult> UpdateHeroAsync(string name, HeroClass heroClass, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken);
        return await SaveHeroAsync(db, learner, name, heroClass, cancellationToken);
    }

    private static async Task<GameResult> SaveHeroAsync(
        CodeQuestDbContext db, Learner learner, string name, HeroClass heroClass, CancellationToken ct)
    {
        var trimmed = name?.Trim() ?? "";
        if (trimmed.Length is 0 or > MaxNameLength)
        {
            return GameResult.Fail(T("Your hero's name must be 1 to {0} characters.", MaxNameLength));
        }

        if (!HeroClasses.All.Any(c => c.Class == heroClass))
        {
            return GameResult.Fail(T("Choose a class for your hero."));
        }

        learner.DisplayName = trimmed;
        learner.Class = heroClass;
        await db.SaveChangesAsync(ct);
        return GameResult.Ok(GameOutcome.Empty);
    }

    public async Task<GameResult> ResetProgressAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken);
        var id = learner.Id;
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        learner.EquippedTitleId = null;
        learner.EquippedFrameId = null;
        learner.TotalXp = 0;
        learner.Gold = 0;
        learner.Gems = 0;
        learner.StreakFreezes = 0;
        learner.CurrentStreak = 0;
        learner.LongestStreak = 0;
        learner.LastActiveOn = null;
        learner.ResetAtUtc = time.GetUtcNow().UtcDateTime;
        await db.SaveChangesAsync(cancellationToken);

        await db.LessonCompletions.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.Rewards.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.BossVictories.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.Inventory.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.LearnerAchievements.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.QuestClaims.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.LessonProgress.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.ReviewCards.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.ChallengeProgress.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.ChestClaims.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.Attempts.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.SavedLessons.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return GameResult.Ok(GameOutcome.Empty);
    }

    public async Task<CharacterView> GetCharacterAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var today = LearnerClock.Today(time);
        var stats = await RewardEngine.GetStatsAsync(db, learner, today, cancellationToken);
        var tracks = await db.Tracks.AsNoTracking().OrderBy(t => t.SortOrder).ToListAsync(cancellationToken);
        var cleared = await db.LessonCompletions.AsNoTracking().Where(c => c.LearnerId == learner.Id)
            .GroupBy(c => c.Lesson!.TrackId).Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(g => g.Key, g => g.Count, cancellationToken);
        var beaten = (await db.BossVictories.AsNoTracking().Where(v => v.LearnerId == learner.Id).Select(v => new { v.Boss!.TrackId, v.Boss.Slug }).Distinct().ToListAsync(cancellationToken))
            .Where(v => !WorldMap.IsDeepBoss(v.Slug)).Select(v => v.TrackId).ToHashSet();

        var attributes = tracks.Select(t =>
        {
            var home = HeroClasses.IsHomeTrack(learner.Class, t.Slug);
            // Attributes grow with real learning: lessons cleared and the region's boss beaten.
            var value = 5 + (cleared.GetValueOrDefault(t.Id) * 2) + (beaten.Contains(t.Id) ? 8 : 0) + (home ? 3 : 0);
            return new AttributeView(HeroClasses.AttributeFor(t.Slug), T(t.Name), t.Slug, t.AccentColor, Math.Min(value, AttributeView.Max), home);
        }).ToList();

        var items = await GetArmoryAsync(db, learner, cancellationToken);
        var achievementCount = await db.Achievements.CountAsync(cancellationToken);
        var unlocked = await db.LearnerAchievements.CountAsync(a => a.LearnerId == learner.Id, cancellationToken);

        return new CharacterView(
            RewardEngine.ToHeroView(learner, today), attributes, stats, unlocked, achievementCount,
            items.FirstOrDefault(i => i.Equipped && i.Kind == ItemKind.Title),
            items.FirstOrDefault(i => i.Equipped && i.Kind == ItemKind.Frame));
    }

    public async Task<IReadOnlyList<ItemView>> GetArmoryAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        return await GetArmoryAsync(db, learner, cancellationToken);
    }

    private static async Task<IReadOnlyList<ItemView>> GetArmoryAsync(CodeQuestDbContext db, Learner learner, CancellationToken ct)
    {
        var items = await db.Items.AsNoTracking().OrderBy(i => i.Kind).ThenBy(i => i.Rarity).ThenBy(i => i.Price).ToListAsync(ct);
        var owned = (await db.Inventory.Where(i => i.LearnerId == learner.Id).Select(i => i.ItemId).ToListAsync(ct)).ToHashSet();
        var droppers = await db.Bosses.AsNoTracking().Where(b => b.LootItemId != null)
            .ToDictionaryAsync(b => b.LootItemId!.Value, b => b.Name, ct);

        return items.Select(i => new ItemView(
            i.Id, i.Slug, T(i.Name), T(i.Description), i.Kind, i.Rarity, i.Price, i.Kind == ItemKind.Title ? T(i.Value) : i.Value,
            owned.Contains(i.Id),
            i.Id == learner.EquippedTitleId || i.Id == learner.EquippedFrameId,
            droppers.TryGetValue(i.Id, out var dropper) ? T(dropper) : null))
            .ToList();
    }

    public async Task<GameResult> BuyItemAsync(int itemId, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken);
        var item = await db.Items.SingleOrDefaultAsync(i => i.Id == itemId, cancellationToken);

        if (item is null) { return GameResult.Fail(T("That item doesn't exist.")); }
        if (item.Price is not { } price) { return GameResult.Fail(T("{0} can't be bought. Defeat a boss to earn it.", T(item.Name))); }
        if (await db.Inventory.AnyAsync(i => i.LearnerId == learner.Id && i.ItemId == itemId, cancellationToken)) { return GameResult.Fail(T("You already own {0}.", T(item.Name))); }
        if (learner.Gold < price) { return GameResult.Fail(T("You need {0} more gold for {1}.", price - learner.Gold, T(item.Name))); }

        var now = time.GetUtcNow().UtcDateTime;
        var outcome = new GameOutcome();
        db.Inventory.Add(new InventoryItem { LearnerId = learner.Id, ItemId = item.Id, AcquiredAtUtc = now });
        RewardEngine.Grant(db, learner, 0, -price, RewardSource.Shop, T("Bought {0}", T(item.Name)), now, outcome, sourceKey: RewardKeys.Item(item.Slug));
        outcome.Add(new LootDropped(T(item.Name), item.Kind, item.Rarity));
        await RewardEngine.SaveAndAwardAchievementsAsync(db, learner, LearnerClock.Today(time), now, outcome, cancellationToken);
        return GameResult.Ok(outcome);
    }

    public async Task<GameResult> EquipItemAsync(int itemId, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken);
        var owned = await db.Inventory.Include(i => i.Item).SingleOrDefaultAsync(i => i.LearnerId == learner.Id && i.ItemId == itemId, cancellationToken);
        if (owned?.Item is null)
        {
            return GameResult.Fail(T("You can only equip items you own."));
        }

        if (owned.Item.Kind == ItemKind.Title) { learner.EquippedTitleId = itemId; } else { learner.EquippedFrameId = itemId; }
        await db.SaveChangesAsync(cancellationToken);
        return GameResult.Ok(GameOutcome.Empty);
    }

    public async Task<GameResult> UnequipAsync(ItemKind kind, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken);
        if (kind == ItemKind.Title) { learner.EquippedTitleId = null; } else { learner.EquippedFrameId = null; }
        await db.SaveChangesAsync(cancellationToken);
        return GameResult.Ok(GameOutcome.Empty);
    }

    public async Task<IReadOnlyList<AchievementView>> GetAchievementsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var stats = await RewardEngine.GetStatsAsync(db, learner, LearnerClock.Today(time), cancellationToken);
        var unlocked = await db.LearnerAchievements.AsNoTracking().Where(a => a.LearnerId == learner.Id)
            .ToDictionaryAsync(a => a.AchievementId, a => a.UnlockedAtUtc, cancellationToken);
        var all = await db.Achievements.AsNoTracking().OrderBy(a => a.Id).ToListAsync(cancellationToken);

        return all.Select(a =>
        {
            var done = unlocked.TryGetValue(a.Id, out var at);
            if (!done && AchievementRules.IsHidden(a.Criterion))
            {
                return new AchievementView(a.Id, T("Hidden achievement"), T("Keep playing. You'll know it when you get it."), "lock",
                    a.Rarity, a.XpReward, a.GoldReward, null, 0, 0, 1, Hidden: true);
            }

            return new AchievementView(
                a.Id, T(a.Name), T(a.Description), a.Icon, a.Rarity, a.XpReward, a.GoldReward,
                done ? at : null,
                done ? 1 : AchievementEvaluator.Progress(a, stats),
                Math.Min(stats.Get(a), a.Threshold), a.Threshold);
        }).ToList();
    }
}
