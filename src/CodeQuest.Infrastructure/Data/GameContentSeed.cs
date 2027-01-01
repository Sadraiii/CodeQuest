using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;

namespace CodeQuest.Infrastructure.Data;

/// <summary>The RPG layer: story quests, region bosses, cosmetic loot and achievements.</summary>
internal static partial class GameContentSeed
{
    /// <summary>The track each region quest belongs to, by quest slug. Track row ids differ between databases.</summary>
    public static IReadOnlyDictionary<string, string> QuestTracks { get; } = new Dictionary<string, string>
    {
        ["into-the-serpent-woods"] = "python",
        ["storm-the-sharp-citadel"] = "csharp",
        ["light-the-ember-forge"] = "blazor",
        ["secure-the-gateway-plains"] = "rest-apis",
        ["hold-lantern-keep"] = "cybersecurity",
        ["read-the-stars"] = "machine-learning",
        ["question-the-oracle"] = "machine-learning",
        ["wind-the-clockwork"] = "algorithms",
        ["face-the-minotaur"] = "algorithms",
        ["raise-the-halls"] = "architecture",
        ["unmake-the-mud"] = "architecture",
        ["light-the-beacon"] = "networking",
        ["untangle-the-kraken"] = "networking",
        ["dock-at-cloud-harbour"] = "git-docker-cloud",
        ["untangle-the-crab"] = "git-docker-cloud",
        ["open-the-ledgers"] = "sql",
        ["fell-the-colossus"] = "sql",
        ["rewire-the-bazaar"] = "javascript",
        ["outwit-the-djinn"] = "javascript",
        ["replant-the-gardens"] = "html-css",
        ["contain-the-ooze"] = "html-css",
        ["still-the-springs"] = "react",
        ["cool-the-phoenix"] = "react",
        ["hydra-hunt"] = "python",
        ["banish-the-wraith"] = "csharp",
        ["break-the-golem"] = "blazor",
        ["slay-the-dragon"] = "rest-apis",
        ["unmask-the-phantom"] = "cybersecurity",
    };

    public static IReadOnlyList<Quest> CreateQuests() =>
    [
        new() { Slug = "warm-up", Title = "Warm-up", Description = "Clear 1 lesson today.", Story = "One lesson. Then you can say you did something.", Kind = QuestKind.Daily, Metric = QuestMetric.LessonsCompleted, Target = 1, XpReward = 20, GoldReward = 10, Icon = "bolt" },
        new() { Slug = "double-down", Title = "Double down", Description = "Clear 2 lessons today.", Story = "Two today. The guild master is counting.", Kind = QuestKind.Daily, Metric = QuestMetric.LessonsCompleted, Target = 2, XpReward = 40, GoldReward = 20, Icon = "layers" },
        new() { Slug = "xp-hunter", Title = "XP hunter", Description = "Earn 100 XP today.", Story = "Any 100 XP will do.", Kind = QuestKind.Daily, Metric = QuestMetric.XpEarned, Target = 100, XpReward = 30, GoldReward = 15, Icon = "star" },
        new() { Slug = "sharpen-the-blade", Title = "Sharpen the blade", Description = "Review 3 cards today.", Story = "You knew this last week. Check that you still do.", Kind = QuestKind.Daily, Metric = QuestMetric.CardsReviewed, Target = 3, XpReward = 25, GoldReward = 10, Icon = "refresh" },
        new() { Slug = "into-the-serpent-woods", Title = "Into the Serpent Woods", Description = "Clear every lesson in the Serpent Woods.", Story = "Check your indentation. The woods will.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 12, XpReward = 500, GoldReward = 200, Icon = "map" },
        new() { Slug = "storm-the-sharp-citadel", Title = "Storm the Sharp Citadel", Description = "Clear every lesson in the Sharp Citadel.", Story = "The gate checks your types before it opens.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 10, XpReward = 500, GoldReward = 200, Icon = "map" },
        new() { Slug = "light-the-ember-forge", Title = "Light the Ember Forge", Description = "Clear every lesson in the Ember Forge.", Story = "The forge is out. Finishing Blazor should relight it.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 7, XpReward = 400, GoldReward = 160, Icon = "map" },
        new() { Slug = "secure-the-gateway-plains", Title = "Secure the Gateway Plains", Description = "Clear every lesson in the Gateway Plains.", Story = "Somebody on the plains keeps returning 500. Find out who.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 7, XpReward = 400, GoldReward = 160, Icon = "map" },
        new() { Slug = "hold-lantern-keep", Title = "Hold Lantern Keep", Description = "Clear every lesson in Lantern Keep.", Story = "The keep assumes your input is hostile. It is often right.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 13, XpReward = 600, GoldReward = 240, Icon = "map" },
        new() { Slug = "read-the-stars", Title = "Read the Stars", Description = "Clear every Machine Learning lesson.", Story = "The observatory has plenty of data and no model yet.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 12, XpReward = 500, GoldReward = 200, Icon = "map" },
        new() { Slug = "question-the-oracle", Title = "Question the Oracle", Description = "Defeat the Overfit Oracle.", Story = "100% on the training data. Ask it about tomorrow.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords" },
        new() { Slug = "wind-the-clockwork", Title = "Wind the Clockwork", Description = "Clear every Algorithms lesson.", Story = "The labyrinth runs on gears, and each one turns a little faster than your first idea.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 13, XpReward = 600, GoldReward = 240, Icon = "map" },
        new() { Slug = "face-the-minotaur", Title = "Face the Minotaur", Description = "Defeat the Brute Force Minotaur.", Story = "It tries every path, one by one. You will have to be quicker than that.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords" },
        new() { Slug = "raise-the-halls", Title = "Raise the Halls", Description = "Clear every Architecture lesson.", Story = "Every room has one job, and the walls can still be moved.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 13, XpReward = 600, GoldReward = 240, Icon = "map" },
        new() { Slug = "unmake-the-mud", Title = "Unmake the Mud", Description = "Defeat the Big Ball of Mud.", Story = "Everything in it is stuck to everything else.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords" },
        new() { Slug = "light-the-beacon", Title = "Light the Beacon", Description = "Clear every Networking lesson.", Story = "The isles can only talk if someone knows how messages travel.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 13, XpReward = 600, GoldReward = 240, Icon = "map" },
        new() { Slug = "untangle-the-kraken", Title = "Untangle the Kraken", Description = "Defeat the Packet Kraken.", Story = "It has a tentacle on every cable, and it drops whatever it likes.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords" },
        new() { Slug = "dock-at-cloud-harbour", Title = "Dock at Cloud Harbour", Description = "Clear every Git, Docker and cloud lesson.", Story = "Ships come and go, and every crate has a history.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 13, XpReward = 600, GoldReward = 240, Icon = "map" },
        new() { Slug = "untangle-the-crab", Title = "Untangle the Crab", Description = "Defeat the Merge Conflict Crab.", Story = "Both claws are sure they are right.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords" },
        new() { Slug = "open-the-ledgers", Title = "Open the Ledgers", Description = "Clear every SQL lesson.", Story = "The vaults hold every record the guild ever wrote. Nobody has found one twice.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 13, XpReward = 600, GoldReward = 240, Icon = "map" },
        new() { Slug = "fell-the-colossus", Title = "Fell the Colossus", Description = "Defeat the Cartesian Colossus.", Story = "It grew out of one join without a condition.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords" },
        new() { Slug = "rewire-the-bazaar", Title = "Rewire the Bazaar", Description = "Clear every JavaScript lesson.", Story = "Half the lamps are out, and nobody knows what is connected to what.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 14, XpReward = 600, GoldReward = 240, Icon = "map" },
        new() { Slug = "outwit-the-djinn", Title = "Outwit the Djinn", Description = "Defeat the Undefined Djinn.", Story = "It grants every wish, and every wish comes out undefined.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords" },
        new() { Slug = "replant-the-gardens", Title = "Replant the Gardens", Description = "Clear every HTML and CSS lesson.", Story = "The beds have run into each other, and the paths lead nowhere.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 13, XpReward = 600, GoldReward = 240, Icon = "map" },
        new() { Slug = "contain-the-ooze", Title = "Contain the Ooze", Description = "Defeat the Overflow Ooze.", Story = "It spills out of every box you put it in.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords" },
        new() { Slug = "still-the-springs", Title = "Still the Springs", Description = "Clear every React lesson.", Story = "The pools redraw what they reflect, and some have stopped keeping up.", Kind = QuestKind.Main, Metric = QuestMetric.LessonsCompleted, Target = 13, XpReward = 600, GoldReward = 240, Icon = "map" },
        new() { Slug = "cool-the-phoenix", Title = "Cool the Phoenix", Description = "Defeat the Rerender Phoenix.", Story = "Every touch of its state and it is born again.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords" },
        new() { Slug = "hydra-hunt", Title = "Hydra hunt", Description = "Defeat the Indentation Hydra.", Story = "Fix one indent and two more break. Line up your blocks.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords" },
        new() { Slug = "banish-the-wraith", Title = "Banish the Wraith", Description = "Defeat the Null Reference Wraith.", Story = "You were sure that variable had a value.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords" },
        new() { Slug = "break-the-golem", Title = "Break the Golem", Description = "Defeat the Render Loop Golem.", Story = "It grows every time something calls StateHasChanged, which is often.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords" },
        new() { Slug = "slay-the-dragon", Title = "Slay the Dragon", Description = "Defeat the 500 Dragon.", Story = "It answers everything with Internal Server Error, including hello.", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords" },
        new() { Slug = "unmask-the-phantom", Title = "Unmask the Phantom", Description = "Defeat the Phantom Packet.", Story = "It says it is the admin. Did you check?", Kind = QuestKind.Boss, Metric = QuestMetric.BossesDefeated, Target = 1, XpReward = 100, GoldReward = 50, Icon = "swords" },
        new() { Slug = "week-warrior", Title = "Week warrior", Description = "Practise 7 days in a row.", Story = "Seven days straight. Your calendar has noticed.", Kind = QuestKind.Side, Metric = QuestMetric.DaysActive, Target = 7, XpReward = 150, GoldReward = 75, Icon = "flame" },
        new() { Slug = "apprentice-smith", Title = "Apprentice smith", Description = "Pass 3 coding challenges.", Story = "The forge master wants three passing programs before lending you a hammer.", Kind = QuestKind.Side, Metric = QuestMetric.ChallengesCompleted, Target = 3, XpReward = 150, GoldReward = 75, Icon = "code" },
        new() { Slug = "scholars-path", Title = "Scholar's path", Description = "Clear 20 lessons in any region.", Story = "The librarian is keeping a tally.", Kind = QuestKind.Side, Metric = QuestMetric.LessonsCompleted, Target = 20, XpReward = 200, GoldReward = 100, Icon = "book-open" },
        new() { Slug = "new-ground", Title = "New ground", Description = "Clear 5 new lessons this week.", Story = "Five rooms you haven't dug yet.", Kind = QuestKind.Weekly, Metric = QuestMetric.LessonsCompleted, Target = 5, XpReward = 80, GoldReward = 40, Icon = "map" },
        new() { Slug = "hands-on", Title = "Hands on", Description = "Pass 3 new code tasks this week.", Story = "Reading about loops only gets you so far.", Kind = QuestKind.Weekly, Metric = QuestMetric.ChallengesCompleted, Target = 3, XpReward = 90, GoldReward = 45, Icon = "code" },
        new() { Slug = "still-got-it", Title = "Still got it", Description = "Review 10 different cards this week.", Story = "Your memory has no unit tests. These are the next best thing.", Kind = QuestKind.Weekly, Metric = QuestMetric.CardsReviewed, Target = 10, XpReward = 60, GoldReward = 30, Icon = "refresh" },
        new() { Slug = "four-days", Title = "Four days", Description = "Practise on 4 days this week.", Story = "Four commits to yourself.", Kind = QuestKind.Weekly, Metric = QuestMetric.PracticeDays, Target = 4, XpReward = 70, GoldReward = 35, Icon = "flame" },
        new() { Slug = "month-of-lessons", Title = "A month of lessons", Description = "Clear 15 new lessons this month.", Story = "Fifteen, in any region. Order matters only inside one.", Kind = QuestKind.Monthly, Metric = QuestMetric.LessonsCompleted, Target = 15, XpReward = 250, GoldReward = 125, Icon = "book-open" },
        new() { Slug = "month-of-code", Title = "A month of code", Description = "Pass 10 new code tasks this month.", Story = "Ten programs that did what they were asked to.", Kind = QuestKind.Monthly, Metric = QuestMetric.ChallengesCompleted, Target = 10, XpReward = 250, GoldReward = 125, Icon = "code" },
        new() { Slug = "twelve-days", Title = "Twelve days", Description = "Practise on 12 days this month.", Story = "No need for them to be in a row.", Kind = QuestKind.Monthly, Metric = QuestMetric.PracticeDays, Target = 12, XpReward = 200, GoldReward = 100, Icon = "flame" },
    ];

    public static IReadOnlyList<Item> CreateItems() =>
    [
        Title("the-curious", "the Curious", "Asks why. Then asks again.", Rarity.Common, 50),
        Title("bug-hunter", "Bug Hunter", "Reads the stack trace all the way to the bottom.", Rarity.Rare, 150),
        Title("loop-whisperer", "Loop Whisperer", "Knows that range(3) stops at 2.", Rarity.Rare, 150),
        Title("code-legend", "Code Legend", "Costs 1,000 gold. Mostly tells people you had 1,000 gold.", Rarity.Legendary, 1000),
        Title("hydra-tamer", "Hydra Tamer", "Proof you lined up every block.", Rarity.Epic, null),
        Title("null-slayer", "Null Slayer", "Proof you checked for null.", Rarity.Epic, null),
        Title("forge-master", "Forge Master", "Proof you tamed the render loop.", Rarity.Epic, null),
        Title("gatekeeper", "Gatekeeper", "Proof you returned the right status.", Rarity.Epic, null),
        Title("gate-warden", "Gate Warden", "Proof you check before you trust.", Rarity.Epic, null),
        Title("star-reader", "Star Reader", "Proof you can tell learning from memorising.", Rarity.Epic, null),
        Title("shortcut-finder", "Shortcut Finder", "Proof you found a better way than trying everything.", Rarity.Epic, null),
        Title("mason-of-boundaries", "Mason of Boundaries", "Proof you can draw a line that holds.", Rarity.Epic, null),
        Title("signal-keeper", "Signal Keeper", "Proof your messages get through.", Rarity.Epic, null),
        Title("peacemaker", "Peacemaker", "Proof you removed every conflict marker.", Rarity.Epic, null),
        Title("row-tamer", "Row Tamer", "Proof you asked for the rows you meant.", Rarity.Epic, null),
        Title("wish-maker", "Wish Maker", "Proof you always know what a value holds.", Rarity.Epic, null),
        Title("box-keeper", "Box Keeper", "Proof everything stays where you put it.", Rarity.Epic, null),
        Title("still-water", "Still Water", "Proof you change state only when you mean to.", Rarity.Epic, null),
        .. SecondBossTitles(),
        Frame("copper-frame", "Copper Frame", "A sturdy frame for a new adventurer.", Rarity.Common, 40, "copper"),
        Frame("arcane-frame", "Arcane Frame", "Crackles faintly with violet light.", Rarity.Rare, 120, "arcane"),
        Frame("ember-frame", "Ember Frame", "Still warm from the forge.", Rarity.Epic, 300, "ember"),
        Frame("starlight-frame", "Starlight Frame", "The one with stars. Priced to match.", Rarity.Legendary, 800, "starlight"),
    ];

    /// <summary>Bosses, with the slug of the track they guard and the slug of the item they drop.</summary>
    public static IReadOnlyList<(string TrackSlug, string LootSlug, Boss Boss)> CreateBosses() =>
    [
        ("python", "hydra-tamer", new Boss
        {
            Slug = "indentation-hydra", Name = "The Indentation Hydra", Epithet = "Guardian of the Serpent Woods",
            Lore = "Its heads are all indented differently. Answer correctly to line them up.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        ("csharp", "null-slayer", new Boss
        {
            Slug = "null-reference-wraith", Name = "The Null Reference Wraith", Epithet = "Haunter of the Sharp Citadel",
            Lore = "It lives in the values you forgot to check. Answer correctly to hit it.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        ("blazor", "forge-master", new Boss
        {
            Slug = "render-loop-golem", Name = "The Render Loop Golem", Epithet = "Warden of the Ember Forge",
            Lore = "Its components have been re-rendering for some time. Answer correctly to stop it.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        ("rest-apis", "gatekeeper", new Boss
        {
            Slug = "the-500-dragon", Name = "The 500 Dragon", Epithet = "Terror of the Gateway Plains",
            Lore = "It has crashed every server on the plains. Answer correctly to send back a 200.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        ("cybersecurity", "gate-warden", new Boss
        {
            Slug = "the-phantom-packet", Name = "The Phantom Packet", Epithet = "Trickster of Lantern Keep",
            Lore = "It sends any user ID and any price it likes. Answer correctly to reject it.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        ("machine-learning", "star-reader", new Boss
        {
            Slug = "overfit-oracle", Name = "The Overfit Oracle", Epithet = "Seer of the Oracle Observatory",
            Lore = "It memorised every old star and gets each new one wrong. Answer correctly to beat it.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        ("algorithms", "shortcut-finder", new Boss
        {
            Slug = "brute-force-minotaur", Name = "The Brute Force Minotaur", Epithet = "Keeper of the Clockwork Labyrinth",
            Lore = "It tries every path and will still be trying next year. Answer correctly to take the short one.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        ("architecture", "mason-of-boundaries", new Boss
        {
            Slug = "big-ball-of-mud", Name = "The Big Ball of Mud", Epithet = "Squatter of the Keystone Halls",
            Lore = "Nothing in it can move without moving everything. Answer correctly to pull it apart.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        ("networking", "signal-keeper", new Boss
        {
            Slug = "packet-kraken", Name = "The Packet Kraken", Epithet = "Tangler of the Signal Isles",
            Lore = "It grabs messages off the cables and swallows them. Answer correctly to get them back.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        ("git-docker-cloud", "peacemaker", new Boss
        {
            Slug = "merge-conflict-crab", Name = "The Merge Conflict Crab", Epithet = "Pincher of Cloud Harbour",
            Lore = "Its two claws pull one crate both ways. Answer correctly to settle it.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        ("sql", "row-tamer", new Boss
        {
            Slug = "cartesian-colossus", Name = "The Cartesian Colossus", Epithet = "Giant of the Ledger Vaults",
            Lore = "Every row joined to every row, and it keeps growing. Answer correctly to cut it down.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        ("javascript", "wish-maker", new Boss
        {
            Slug = "undefined-djinn", Name = "The Undefined Djinn", Epithet = "Trickster of Sparkwire Bazaar",
            Lore = "It answers every wish with undefined. Answer correctly to pin down a value.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        ("html-css", "box-keeper", new Boss
        {
            Slug = "overflow-ooze", Name = "The Overflow Ooze", Epithet = "Spiller of Loomlight Gardens",
            Lore = "It spills out of every box you put it in. Answer correctly to hold it in.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        ("react", "still-water", new Boss
        {
            Slug = "rerender-phoenix", Name = "The Rerender Phoenix", Epithet = "Flame of Mirrorpool Springs",
            Lore = "It is reborn every time you touch its state. Answer correctly to let it rest.",
            Hp = 4, UnlockAfterLessons = 4, XpReward = 200, GoldReward = 100,
        }),
        .. SecondBosses(),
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
        A(AchievementRules.RegionSlug("python"), "No tabs were harmed", "Clear the Serpent Woods and beat its boss.", "map", Rarity.Epic, AchievementCriterion.RegionMastered, 1, 100, 50),
        A(AchievementRules.RegionSlug("csharp"), "Null and void", "Clear the Sharp Citadel and beat its boss.", "map", Rarity.Epic, AchievementCriterion.RegionMastered, 1, 100, 50),
        A(AchievementRules.RegionSlug("blazor"), "State of the art", "Clear the Ember Forge and beat its boss.", "map", Rarity.Epic, AchievementCriterion.RegionMastered, 1, 100, 50),
        A(AchievementRules.RegionSlug("rest-apis"), "200 OK", "Clear the Gateway Plains and beat its boss.", "map", Rarity.Epic, AchievementCriterion.RegionMastered, 1, 100, 50),
        A(AchievementRules.RegionSlug("cybersecurity"), "Trust nobody", "Clear Lantern Keep and beat its boss.", "map", Rarity.Epic, AchievementCriterion.RegionMastered, 1, 100, 50),
        A(AchievementRules.RegionSlug("machine-learning"), "It generalises", "Clear the Oracle Observatory and beat its boss.", "map", Rarity.Epic, AchievementCriterion.RegionMastered, 1, 100, 50),
        A(AchievementRules.RegionSlug("algorithms"), "Out in time", "Clear the Clockwork Labyrinth and beat its boss.", "map", Rarity.Epic, AchievementCriterion.RegionMastered, 1, 100, 50),
        A(AchievementRules.RegionSlug("architecture"), "Load-bearing", "Clear the Keystone Halls and beat its boss.", "map", Rarity.Epic, AchievementCriterion.RegionMastered, 1, 100, 50),
        A(AchievementRules.RegionSlug("networking"), "Message received", "Clear the Signal Isles and beat its boss.", "map", Rarity.Epic, AchievementCriterion.RegionMastered, 1, 100, 50),
        A(AchievementRules.RegionSlug("git-docker-cloud"), "Shipshape", "Clear Cloud Harbour and beat its boss.", "map", Rarity.Epic, AchievementCriterion.RegionMastered, 1, 100, 50),
        A(AchievementRules.RegionSlug("sql"), "No loose ends", "Clear the Ledger Vaults and beat its boss.", "map", Rarity.Epic, AchievementCriterion.RegionMastered, 1, 100, 50),
        A(AchievementRules.RegionSlug("javascript"), "Well defined", "Clear Sparkwire Bazaar and beat its boss.", "map", Rarity.Epic, AchievementCriterion.RegionMastered, 1, 100, 50),
        A(AchievementRules.RegionSlug("html-css"), "Pixel perfect", "Clear Loomlight Gardens and beat its boss.", "map", Rarity.Epic, AchievementCriterion.RegionMastered, 1, 100, 50),
        A(AchievementRules.RegionSlug("react"), "Back in sync", "Clear Mirrorpool Springs and beat its boss.", "map", Rarity.Epic, AchievementCriterion.RegionMastered, 1, 100, 50),
        A("deep-digger", "Deep digger", "Clear every lesson on one deeper map.", "layers", Rarity.Epic, AchievementCriterion.DeeperMapsCleared, 1, 150, 75),
        A("fifty-green", "Fifty green", "Pass 50 code tasks without the solution.", "code", Rarity.Epic, AchievementCriterion.CodeTasksPassed, 50, 200, 100),
        A("long-memory", "Long memory", "Get 20 review cards to Mastered.", "refresh", Rarity.Epic, AchievementCriterion.CardsMastered, 20, 150, 75),
        A("whole-month", "A whole month", "Reach a 30-day streak.", "flame", Rarity.Legendary, AchievementCriterion.StreakDays, 30, 300, 150),
        A("untouched", "Untouched", "Beat a boss without losing a heart.", "swords", Rarity.Rare, AchievementCriterion.FlawlessBosses, 1, 50, 25),
        A("stubborn", "Stubborn", "Pass a code task after 3 failed tries, without the solution.", "bolt", Rarity.Rare, AchievementCriterion.HardWonPasses, 1, 50, 25),
        A("first-go", "First go", "Pass 5 code tasks on the first submit.", "target", Rarity.Rare, AchievementCriterion.FirstGoPasses, 5, 75, 40),
        A("tourist", "Tourist", "Clear a lesson in six different regions.", "star", Rarity.Rare, AchievementCriterion.RegionsVisited, 6, 75, 40),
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
