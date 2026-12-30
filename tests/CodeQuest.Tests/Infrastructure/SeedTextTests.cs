using CodeQuest.Infrastructure.Data;
using CodeQuest.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Tests.Infrastructure;

public class SeedTextTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Seeding_again_restores_the_texts_and_leaves_progress_alone()
    {
        var clock = new FixedTimeProvider(new DateTimeOffset(2026, 12, 2, 15, 0, 0, TimeSpan.Zero));
        await using var database = await TestDatabase.CreateAsync(demoProgress: true, clock);
        await using var db = await database.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);

        var before = await SnapshotAsync(db);
        var quest = await db.Quests.SingleAsync(q => q.Title == "Warm-up", Ct);
        var boss = await db.Bosses.SingleAsync(b => b.Slug == "indentation-hydra", Ct);
        var item = await db.Items.SingleAsync(i => i.Slug == "code-legend", Ct);
        var achievement = await db.Achievements.SingleAsync(a => a.Slug == "first-steps", Ct);
        var track = await db.Tracks.SingleAsync(t => t.Slug == "python", Ct);
        string[] texts = [quest.Story!, boss.Lore, boss.Epithet, item.Description, achievement.Description, track.RegionLore, track.Tagline, track.Description];

        quest.Story = boss.Lore = boss.Epithet = item.Description = achievement.Description = "old";
        track.RegionLore = track.Tagline = track.Description = "old";
        await db.SaveChangesAsync(Ct);

        await DatabaseSeeder.SeedAsync(db, new SeedOptions { TimeProvider = clock }, Ct);
        db.ChangeTracker.Clear();

        quest = await db.Quests.SingleAsync(q => q.Title == "Warm-up", Ct);
        boss = await db.Bosses.SingleAsync(b => b.Slug == "indentation-hydra", Ct);
        item = await db.Items.SingleAsync(i => i.Slug == "code-legend", Ct);
        achievement = await db.Achievements.SingleAsync(a => a.Slug == "first-steps", Ct);
        track = await db.Tracks.SingleAsync(t => t.Slug == "python", Ct);
        Assert.Equal(texts, new[] { quest.Story!, boss.Lore, boss.Epithet, item.Description, achievement.Description, track.RegionLore, track.Tagline, track.Description });
        Assert.Equal(before, await SnapshotAsync(db));
    }

    private static async Task<(int Xp, int Gold, int Streak, int Lessons, int Claims, int Items, int Achievements)> SnapshotAsync(CodeQuestDbContext db)
    {
        var learner = await db.Learners.AsNoTracking().SingleAsync(Ct);
        return (learner.TotalXp, learner.Gold, learner.CurrentStreak, await db.LessonCompletions.CountAsync(Ct),
            await db.QuestClaims.CountAsync(Ct), await db.Inventory.CountAsync(Ct), await db.LearnerAchievements.CountAsync(Ct));
    }
}
