using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

/// <summary>The RPG layer: story quests, region bosses, cosmetic loot and achievements.</summary>
internal static class GameContentSeed
{
    public static IReadOnlyList<Quest> CreateQuests() =>
    [
        new() { Title = "Warm-up", Description = "Clear 1 lesson today.", Story = "Every hero's day starts with a stretch.", Kind = QuestKind.Daily, Metric = QuestMetric.LessonsCompleted, Target = 1, XpReward = 20, GoldReward = 10, Icon = "bolt" },
        new() { Title = "Double down", Description = "Clear 2 lessons today.", Story = "The guild master wants to see real effort.", Kind = QuestKind.Daily, Metric = QuestMetric.LessonsCompleted, Target = 2, XpReward = 40, GoldReward = 20, Icon = "layers" },
        new() { Title = "XP hunter", Description = "Earn 100 XP today.", Story = "Bring back a full pouch of experience.", Kind = QuestKind.Daily, Metric = QuestMetric.XpEarned, Target = 100, XpReward = 30, GoldReward = 15, Icon = "star" },
        new() { Title = "Sharpen the blade", Description = "Review 3 cards today.", Story = "Old lessons go dull if you never touch them.", Kind = QuestKind.Daily, Metric = QuestMetric.CardsReviewed, Target = 3, XpReward = 25, GoldReward = 10, Icon = "refresh" },
        new() { Title = "Into the Serpent Woods", Description = "Clear every lesson in the Serpent Woods.", Story = "Whispers say the woods reward those who mind their indentation.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 12, XpReward = 500, GoldReward = 200, Icon = "map", TrackId = 1 },
        new() { Title = "Storm the Sharp Citadel", Description = "Clear every lesson in the Sharp Citadel.", Story = "The citadel's gates open only to those who respect their types.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 10, XpReward = 500, GoldReward = 200, Icon = "map", TrackId = 2 },
        new() { Title = "Light the Ember Forge", Description = "Clear every lesson in the Ember Forge.", Story = "The forge has gone cold. Only a component smith can relight it.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 7, XpReward = 400, GoldReward = 160, Icon = "map", TrackId = 3 },
        new() { Title = "Secure the Gateway Plains", Description = "Clear every lesson in the Gateway Plains.", Story = "Travellers vanish on the plains. Somebody is returning 500s.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 7, XpReward = 400, GoldReward = 160, Icon = "map", TrackId = 4 },
        new() { Title = "Hold Lantern Keep", Description = "Clear every lesson in Lantern Keep.", Story = "The keep only trusts what it has checked for itself.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 13, XpReward = 600, GoldReward = 240, Icon = "map", TrackId = 5 },
        new() { Title = "Read the Stars", Description = "Clear every Machine Learning lesson.", Story = "The observatory has many charts and nobody left who can read them.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 12, XpReward = 500, GoldReward = 200, Icon = "map", TrackId = 6 },
        new() { Title = "Question the Oracle", Description = "Defeat the Overfit Oracle.", Story = "It remembers every night it has seen and cannot foretell a single new one.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords", TrackId = 6 },
        new() { Title = "Hydra hunt", Description = "Defeat the Indentation Hydra.", Story = "Cut one head and two more appear, unless your blocks line up.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords", TrackId = 1 },
        new() { Title = "Banish the Wraith", Description = "Defeat the Null Reference Wraith.", Story = "It strikes wherever a value was assumed to exist.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords", TrackId = 2 },
        new() { Title = "Break the Golem", Description = "Defeat the Render Loop Golem.", Story = "It re-renders forever, growing stronger with every StateHasChanged.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords", TrackId = 3 },
        new() { Title = "Slay the Dragon", Description = "Defeat the 500 Dragon.", Story = "Its breath turns every response into an Internal Server Error.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords", TrackId = 4 },
        new() { Title = "Unmask the Phantom", Description = "Defeat the Phantom Packet.", Story = "It wears whatever name you are willing to believe.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords", TrackId = 5 },
        new() { Title = "Week warrior", Description = "Practise 7 days in a row.", Story = "Legends are built one day at a time.", Kind = QuestKind.Side, Metric = QuestMetric.DaysActive, Target = 7, XpReward = 150, GoldReward = 75, Icon = "flame" },
        new() { Title = "Apprentice smith", Description = "Pass 3 coding challenges.", Story = "The forge master won't hand you a hammer until you've struck something real.", Kind = QuestKind.Side, Metric = QuestMetric.ChallengesCompleted, Target = 3, XpReward = 150, GoldReward = 75, Icon = "code" },
        new() { Title = "Scholar's path", Description = "Clear 20 lessons in any region.", Story = "The library tower takes note of the diligent.", Kind = QuestKind.Side, Metric = QuestMetric.LessonsCompleted, Target = 20, XpReward = 200, GoldReward = 100, Icon = "book-open" },
    ];

    public static IReadOnlyList<Item> CreateItems() =>
    [
        Title("the-curious", "the Curious", "For those who always ask why.", Rarity.Common, 50),
        Title("bug-hunter", "Bug Hunter", "Tracks down defects by their footprints.", Rarity.Rare, 150),
        Title("loop-whisperer", "Loop Whisperer", "Never met an off-by-one they couldn't calm.", Rarity.Rare, 150),
        Title("code-legend", "Code Legend", "Spoken of in hushed tones across every region.", Rarity.Legendary, 1000),
        Title("hydra-tamer", "Hydra Tamer", "Proof you lined up every block.", Rarity.Epic, null),
        Title("null-slayer", "Null Slayer", "Proof you checked for null.", Rarity.Epic, null),
        Title("forge-master", "Forge Master", "Proof you tamed the render loop.", Rarity.Epic, null),
        Title("gatekeeper", "Gatekeeper", "Proof you returned the right status.", Rarity.Epic, null),
        Title("gate-warden", "Gate Warden", "Proof you check before you trust.", Rarity.Epic, null),
        Title("star-reader", "Star Reader", "Proof you can tell learning from memorising.", Rarity.Epic, null),
        Frame("copper-frame", "Copper Frame", "A sturdy frame for a new adventurer.", Rarity.Common, 40, "copper"),
        Frame("arcane-frame", "Arcane Frame", "Crackles faintly with violet light.", Rarity.Rare, 120, "arcane"),
        Frame("ember-frame", "Ember Frame", "Still warm from the forge.", Rarity.Epic, 300, "ember"),
        Frame("starlight-frame", "Starlight Frame", "Woven from the night sky above the Gateway Plains.", Rarity.Legendary, 800, "starlight"),
    ];

    /// <summary>Bosses, with the slug of the track they guard and the slug of the item they drop.</summary>
    public static IReadOnlyList<(string TrackSlug, string LootSlug, Boss Boss)> CreateBosses() =>
    [
        ("python", "hydra-tamer", new Boss
        {
            Slug = "indentation-hydra", Name = "The Indentation Hydra", Epithet = "Guardian of the Serpent Woods",
            Lore = "Each of its heads sits at a different indent. Answer cleanly and they fall into line.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        ("csharp", "null-slayer", new Boss
        {
            Slug = "null-reference-wraith", Name = "The Null Reference Wraith", Epithet = "Haunter of the Sharp Citadel",
            Lore = "It feeds on values that were never there. Only precise knowledge can pin it down.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        ("blazor", "forge-master", new Boss
        {
            Slug = "render-loop-golem", Name = "The Render Loop Golem", Epithet = "Warden of the Ember Forge",
            Lore = "Built from components that re-render forever. Break the loop with what you know.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        ("rest-apis", "gatekeeper", new Boss
        {
            Slug = "the-500-dragon", Name = "The 500 Dragon", Epithet = "Terror of the Gateway Plains",
            Lore = "Its roar crashes every server on the plains. Answer correctly to send back a 200.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        ("cybersecurity", "gate-warden", new Boss
        {
            Slug = "the-phantom-packet", Name = "The Phantom Packet", Epithet = "Trickster of Lantern Keep",
            Lore = "It claims to be anyone and says its price is whatever you will accept. Check every word.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        ("machine-learning", "star-reader", new Boss
        {
            Slug = "overfit-oracle", Name = "The Overfit Oracle", Epithet = "Seer of the Oracle Observatory",
            Lore = "It learned every past star by heart and is wrong about each new one. Show it what generalising means.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
    ];

    public static IReadOnlyList<Achievement> CreateAchievements() =>
    [
        A("first-steps", "First Steps", "Clear your first lesson.", "sparkles", Rarity.Common, AchievementCriterion.LessonsCompleted, 1, 20, 10),
        A("apprentice-scholar", "Apprentice Scholar", "Clear 10 lessons.", "book-open", Rarity.Rare, AchievementCriterion.LessonsCompleted, 10, 75, 40),
        A("sage", "Sage", "Clear 25 lessons.", "learn", Rarity.Epic, AchievementCriterion.LessonsCompleted, 25, 200, 100),
        A("kindled", "Kindled", "Reach a 3-day streak.", "flame", Rarity.Common, AchievementCriterion.StreakDays, 3, 30, 15),
        A("unbroken", "Unbroken", "Reach a 7-day streak.", "flame", Rarity.Rare, AchievementCriterion.StreakDays, 7, 100, 50),
        A("rising-hero", "Rising Hero", "Reach level 5.", "star", Rarity.Common, AchievementCriterion.LevelReached, 5, 50, 25),
        A("seasoned", "Seasoned", "Reach level 10.", "crown", Rarity.Epic, AchievementCriterion.LevelReached, 10, 150, 75),
        A("giant-slayer", "Giant Slayer", "Defeat your first boss.", "swords", Rarity.Rare, AchievementCriterion.BossesDefeated, 1, 75, 40),
        A("warlord", "Warlord", "Defeat four bosses.", "skull", Rarity.Legendary, AchievementCriterion.BossesDefeated, 4, 400, 200),
        A("pathfinder", "Pathfinder", "Clear every lesson in a region.", "map", Rarity.Epic, AchievementCriterion.TracksCompleted, 1, 150, 75),
        A("collector", "Collector", "Own 5 items.", "gem", Rarity.Rare, AchievementCriterion.ItemsOwned, 5, 75, 0),
        A("sharpshooter", "Sharpshooter", "Answer 10 lesson trials right on the first try.", "target", Rarity.Rare, AchievementCriterion.FirstTryAnswers, 10, 100, 50),
    ];

    private static Item Title(string slug, string name, string description, Rarity rarity, int? price) => new()
    {
        Slug = slug, Name = name, Description = description, Kind = ItemKind.Title, Rarity = rarity, Price = price, Value = name,
    };

    private static Item Frame(string slug, string name, string description, Rarity rarity, int? price, string style) => new()
    {
        Slug = slug, Name = name, Description = description, Kind = ItemKind.Frame, Rarity = rarity, Price = price, Value = style,
    };

    private static Achievement A(
        string slug, string name, string description, string icon, Rarity rarity,
        AchievementCriterion criterion, int threshold, int xp, int gold) => new()
    {
        Slug = slug, Name = name, Description = description, Icon = icon, Rarity = rarity,
        Criterion = criterion, Threshold = threshold, XpReward = xp, GoldReward = gold,
    };
}
