using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CodeQuest.Tests.Infrastructure;

public class WardrobeTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<(OldDatabase Old, IHeroService Heroes)> MageAsync(int gold = 0)
    {
        var old = new OldDatabase();
        await using var db = await old.AppContextAsync();
        await db.Database.MigrateAsync(Ct);
        var heroes = old.Services.GetRequiredService<IHeroService>();
        Assert.True((await heroes.CreateHeroAsync("Ada", HeroClass.CodeMage, Ct)).Success);
        await db.Learners.ExecuteUpdateAsync(s => s.SetProperty(l => l.Gold, gold), Ct);
        return (old, heroes);
    }

    [Fact]
    public async Task Title_and_frame_that_were_on_are_carried_over()
    {
        await using var old = new OldDatabase();
        await old.CreateAtAsync("CodeLibrary");
        await using (var before = OldDatabase.Plain(old.Path))
        {
            await OldDatabase.InsertAsync(before, "Items", new() { ["Id"] = 1, ["Slug"] = "the-curious", ["Name"] = "the Curious", ["Description"] = "x", ["Kind"] = 1, ["Rarity"] = 1, ["Value"] = "the Curious" });
            await OldDatabase.InsertAsync(before, "Items", new() { ["Id"] = 2, ["Slug"] = "arcane-frame", ["Name"] = "Arcane frame", ["Description"] = "x", ["Kind"] = 2, ["Rarity"] = 2, ["Value"] = "arcane" });
            await before.Database.ExecuteSqlRawAsync("""UPDATE "Learners" SET "Class" = 1, "EquippedTitleId" = 1, "EquippedFrameId" = 2""", Ct);
        }

        await using var db = await old.AppContextAsync();
        await db.Database.MigrateAsync(Ct);
        var hero = await old.Services.GetRequiredService<IHeroService>().GetHeroAsync(Ct);

        Assert.Equal("the Curious", hero.Title);
        Assert.Equal("arcane", hero.Frame);
        Assert.Equal(Wardrobe.Default(HeroClass.CodeMage), hero.Look); // looks as before
    }

    [Fact]
    public async Task Each_class_keeps_its_own_clothes_and_the_default_leaves_no_row()
    {
        var (old, heroes) = await MageAsync();
        await using var _ = old;

        Assert.True((await heroes.WearAsync(EquipmentSlot.Hair, "curls", Ct)).Success);
        Assert.True((await heroes.WearAsync(EquipmentSlot.Skin, "d", Ct)).Success);
        await heroes.UpdateHeroAsync("Ada", HeroClass.SharpKnight, Ct);
        var knight = (await heroes.GetHeroAsync(Ct)).Look!;
        Assert.Equal(("helmet", "d"), (knight.Hair, knight.Skin));

        await heroes.UpdateHeroAsync("Ada", HeroClass.CodeMage, Ct);
        Assert.Equal("curls", (await heroes.GetHeroAsync(Ct)).Look!.Hair);
        Assert.True((await heroes.WearAsync(EquipmentSlot.Hair, "hat", Ct)).Success);
        await using var db = await old.AppContextAsync();
        Assert.Equal(EquipmentSlot.Skin, Assert.Single(await db.Equipment.ToListAsync(Ct)).Slot);
    }

    [Fact]
    public async Task Locked_things_cannot_be_worn_and_gold_buys_clothes_once()
    {
        var (old, heroes) = await MageAsync(gold: 300);
        await using var _ = old;

        Assert.False((await heroes.WearAsync(EquipmentSlot.Armour, "scales", Ct)).Success);
        Assert.False((await heroes.WearAsync(EquipmentSlot.Clothes, "cloak", Ct)).Success);
        Assert.False((await heroes.BuyLookAsync(EquipmentSlot.Clothes, "coat", Ct)).Success); // too dear
        Assert.False((await heroes.BuyLookAsync(EquipmentSlot.Armour, "covers", Ct)).Success); // not for sale

        Assert.True((await heroes.BuyLookAsync(EquipmentSlot.Clothes, "cloak", Ct)).Success);
        Assert.False((await heroes.BuyLookAsync(EquipmentSlot.Clothes, "cloak", Ct)).Success);
        Assert.Equal(50, (await heroes.GetHeroAsync(Ct)).Gold);
        Assert.True((await heroes.WearAsync(EquipmentSlot.Clothes, "cloak", Ct)).Success);

        Assert.True((await heroes.ResetProgressAsync(Ct)).Success);
        Assert.Equal("robe", (await heroes.GetHeroAsync(Ct)).Look!.Clothes);
        Assert.False((await heroes.WearAsync(EquipmentSlot.Clothes, "cloak", Ct)).Success);
    }

    [Fact]
    public async Task A_beaten_boss_opens_its_armour()
    {
        var (old, heroes) = await MageAsync();
        await using var _ = old;
        await using var db = await old.AppContextAsync();
        var me = await db.Learners.SingleAsync(Ct);
        var hydra = await db.Bosses.SingleAsync(b => b.Slug == "indentation-hydra", Ct);
        db.BossVictories.Add(new BossVictory { LearnerId = me.Id, BossId = hydra.Id, DefeatedAtUtc = DateTime.UtcNow, HeartsLeft = 1 });
        await db.SaveChangesAsync(Ct);

        Assert.True((await heroes.WearAsync(EquipmentSlot.Armour, "scales", Ct)).Success);
    }

    [Fact]
    public void Every_unlock_names_something_that_exists()
    {
        var achievements = GameContentSeed.CreateAchievements().Select(a => a.Slug).ToHashSet();
        var bosses = GameContentSeed.CreateBosses().Select(b => b.Boss.Slug).ToHashSet();

        foreach (var heroClass in HeroClasses.All.Select(c => c.Class))
        {
            Assert.All(Wardrobe.For(heroClass), p => Assert.True(
                p.Unlock switch { Unlock.Achievement a => achievements.Contains(a.Slug), Unlock.Boss b => bosses.Contains(b.Slug), _ => true }, p.Name));
        }
    }
}
