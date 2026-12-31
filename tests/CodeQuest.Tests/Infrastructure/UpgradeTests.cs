using CodeQuest.Core.Game;
using CodeQuest.Core.Learning;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CodeQuest.Tests.Infrastructure;

/// <summary>A database from any earlier version keeps everything it holds when the app upgrades it.</summary>
public sealed class UpgradeTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public static TheoryData<string> EarlierMigrations()
    {
        using var db = OldDatabase.Plain("unused.db");
        return [.. db.Database.GetMigrations().SkipLast(1)];
    }

    [Theory]
    [MemberData(nameof(EarlierMigrations))]
    public async Task Upgrading_keeps_xp_gold_lessons_and_certificates(string migration)
    {
        // Rows as today's seeder writes them, to fill the old schema with.
        await using var current = await TestDatabase.CreateAsync(demoProgress: false, TimeProvider.System);
        await using var seeded = await current.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        var python = await seeded.Tracks.Include(t => t.Lessons).SingleAsync(t => t.Slug == "python", Ct);
        var lessons = MapAreas.Split("python", [.. python.Lessons.OrderBy(l => l.Order)], l => l.Slug).Region;
        var boss = await seeded.Bosses.SingleAsync(b => b.Slug == "indentation-hydra", Ct);

        await using var old = new OldDatabase();
        await old.CreateAtAsync(migration);
        bool hasBosses;
        await using (var db = OldDatabase.Plain(old.Path))
        {
            await OldDatabase.InsertAsync(db, "Tracks", new()
            {
                ["Id"] = python.Id, ["Slug"] = python.Slug, ["Name"] = python.Name, ["Tagline"] = python.Tagline,
                ["Description"] = python.Description, ["AccentColor"] = python.AccentColor, ["Icon"] = python.Icon,
                ["Region"] = python.Region, ["RegionLore"] = python.RegionLore,
            });
            var hasLedger = await HasTableAsync(db, "Rewards");
            var minute = 0;
            foreach (var lesson in lessons)
            {
                var at = $"2026-11-29 10:{minute++:00}:00";
                await OldDatabase.InsertAsync(db, "Lessons", new()
                {
                    ["Id"] = lesson.Id, ["TrackId"] = python.Id, ["Slug"] = lesson.Slug, ["Title"] = lesson.Title,
                    ["Summary"] = lesson.Summary, ["Order"] = lesson.Order, ["XpReward"] = lesson.XpReward,
                });
                await OldDatabase.InsertAsync(db, "LessonCompletions", new()
                {
                    ["LearnerId"] = 1, ["LessonId"] = lesson.Id, ["CompletedAtUtc"] = at, ["XpEarned"] = 50,
                });
                if (hasLedger)
                {
                    await OldDatabase.InsertAsync(db, "Rewards", new()
                    {
                        ["LearnerId"] = 1, ["Xp"] = 50, ["Source"] = 1, ["Description"] = "Cleared", ["AtUtc"] = at,
                    });
                }
            }

            await db.Database.ExecuteSqlRawAsync("""UPDATE "Learners" SET "TotalXp" = 450""", Ct);
            var learnerColumns = await db.Database.SqlQueryRaw<string>("""SELECT "name" AS "Value" FROM pragma_table_info('Learners')""").ToListAsync(Ct);
            if (learnerColumns.Contains("Gold")) { await db.Database.ExecuteSqlRawAsync("""UPDATE "Learners" SET "Gold" = 120""", Ct); }

            if (await HasTableAsync(db, "Quests"))
            {
                // A quest from before slugs, pointing at another database's track id.
                await OldDatabase.InsertAsync(db, "Quests", new()
                {
                    ["Id"] = 1, ["Title"] = "Hydra hunt", ["Description"] = "Old text", ["Kind"] = 4, ["Metric"] = 4,
                    ["XpReward"] = 100, ["Target"] = 1, ["Icon"] = "swords",
                });
            }

            hasBosses = await HasTableAsync(db, "Bosses");
            if (hasBosses)
            {
                await OldDatabase.InsertAsync(db, "Bosses", new()
                {
                    ["Id"] = 1, ["Slug"] = boss.Slug, ["TrackId"] = python.Id, ["Name"] = boss.Name, ["Epithet"] = boss.Epithet,
                    ["Lore"] = boss.Lore, ["Hp"] = boss.Hp, ["UnlockAfterLessons"] = boss.UnlockAfterLessons,
                });
                await OldDatabase.InsertAsync(db, "BossVictories", new()
                {
                    ["LearnerId"] = 1, ["BossId"] = 1, ["DefeatedAtUtc"] = "2026-11-30 10:00:00", ["HeartsLeft"] = 2,
                });
            }
        }

        await using var upgraded = await old.AppContextAsync();
        await upgraded.MigrateWithBackupAsync(Ct);

        var learner = await upgraded.Learners.SingleAsync(Ct);
        Assert.Equal((450, await GoldBeforeAsync(old)), (learner.TotalXp, learner.Gold));
        Assert.Equal(
            lessons.Select(l => l.Slug).Order(),
            (await upgraded.LessonCompletions.Select(c => c.Lesson!.Slug).ToListAsync(Ct)).Order());

        var ledger = await upgraded.Rewards.ToListAsync(Ct);
        Assert.Equal(ledger.Count, ledger.Select(r => r.GlobalId).Distinct().Count());
        Assert.DoesNotContain(ledger, r => r.GlobalId == Guid.Empty);
        foreach (var lesson in lessons.Where(_ => ledger.Any(r => r.Description == "Cleared")))
        {
            Assert.Single(ledger, r => r.SourceKey == $"lesson:python/{lesson.Slug}");
        }

        var hunt = await upgraded.Quests.Include(q => q.Track).SingleAsync(q => q.Title == "Hydra hunt", Ct);
        Assert.Equal(("hydra-hunt", "python"), (hunt.Slug, hunt.Track?.Slug));
        Assert.All(await upgraded.Quests.ToListAsync(Ct), q => Assert.NotNull(q.Slug));

        await using var scope = old.Services.CreateAsyncScope();
        var certificate = (await scope.ServiceProvider.GetRequiredService<IRecordsService>().GetCertificatesAsync(Ct)).Single(c => c.TrackSlug == "python");
        Assert.Equal(hasBosses, certificate.Earned);
        if (hasBosses)
        {
            Assert.NotNull(certificate.CertificateId);
            Assert.Equal((lessons.Count, lessons.Count * 50), (certificate.LessonCount, certificate.XpEarned));
        }
    }

    private static async Task<bool> HasTableAsync(CodeQuestDbContext db, string table) =>
        await db.Database.SqlQuery<int>($"""SELECT COUNT(*) AS "Value" FROM sqlite_master WHERE type = 'table' AND name = {table}""").SingleAsync(Ct) > 0;

    /// <summary>The gold in the copy taken just before the upgrade.</summary>
    private static async Task<int> GoldBeforeAsync(OldDatabase old)
    {
        await using var copy = OldDatabase.Plain(Assert.Single(Directory.GetFiles(old.Backups)));
        var columns = await copy.Database.SqlQueryRaw<string>("""SELECT "name" AS "Value" FROM pragma_table_info('Learners')""").ToListAsync(Ct);
        return columns.Contains("Gold")
            ? await copy.Database.SqlQueryRaw<int>("""SELECT "Gold" AS "Value" FROM "Learners" """).SingleAsync(Ct)
            : 0;
    }
}
