using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data;

internal static partial class GameContentSeed
{
    /// <summary>The second boss of each region: it takes more hits, and opens near the end of the track. Named in <c>WorldMap.Regions.cs</c>.</summary>
    private static IReadOnlyList<(string TrackSlug, string LootSlug, Boss Boss)> SecondBosses() =>
    [
        ("python", "toad-tamer", new Boss
        {
            Slug = "the-default-toad", Name = "The Default Toad", Epithet = "Squatter in the Deep Woods",
            Lore = "Whatever one caller puts in its belly, the next one finds. Answer correctly to empty it.",
            Hp = 6, UnlockAfterLessons = 16, XpReward = 300, GoldReward = 150,
        }),
        ("csharp", "key-holder", new Boss
        {
            Slug = "the-deadlock", Name = "The Deadlock", Epithet = "The one on the High Keep's stairs",
            Lore = "Two locks, each holding the other one's key. Answer correctly to make one of them go first.",
            Hp = 6, UnlockAfterLessons = 14, XpReward = 300, GoldReward = 150,
        }),
        ("blazor", "valve-turner", new Boss
        {
            Slug = "the-leaky-boiler", Name = "The Leaky Boiler", Epithet = "Under pressure in the Master Foundry",
            Lore = "It subscribes to everything and never unsubscribes. Answer correctly to let some steam out.",
            Hp = 6, UnlockAfterLessons = 10, XpReward = 300, GoldReward = 150,
        }),
        ("rest-apis", "page-turner", new Boss
        {
            Slug = "the-unpaged-centipede", Name = "The Unpaged Centipede", Epithet = "Longest thing on the Far Frontier",
            Lore = "You asked for the orders, so here are all 48,210 of them. Answer correctly to get one page.",
            Hp = 6, UnlockAfterLessons = 10, XpReward = 300, GoldReward = 150,
        }),
        ("cybersecurity", "parameter-binder", new Boss
        {
            Slug = "the-injection-mosquito", Name = "The Injection Mosquito", Epithet = "Guest in Lantern Keep's login form",
            Lore = "It goes in where you type your name. Answer correctly to keep it out of the query.",
            Hp = 6, UnlockAfterLessons = 13, XpReward = 300, GoldReward = 150,
        }),
        ("machine-learning", "exam-guard", new Boss
        {
            Slug = "the-peeking-octopus", Name = "The Peeking Octopus", Epithet = "Top of the class at the Oracle Observatory",
            Lore = "It knew every answer in the exam, because it had read the exam. Answer correctly to take the papers back.",
            Hp = 6, UnlockAfterLessons = 12, XpReward = 300, GoldReward = 150,
        }),
        ("algorithms", "note-taker", new Boss
        {
            Slug = "the-fibonacci-rabbits", Name = "The Fibonacci Rabbits", Epithet = "Family in the Clockwork Labyrinth",
            Lore = "Each of them calls two more, and none of them writes anything down. Answer correctly to stop counting.",
            Hp = 6, UnlockAfterLessons = 13, XpReward = 300, GoldReward = 150,
        }),
        ("networking", "loop-cutter", new Boss
        {
            Slug = "the-broadcast-storm", Name = "The Broadcast Storm", Epithet = "Weather over the Signal Isles",
            Lore = "Every switch passes it on, and the last one passes it back. Answer correctly to cut the loop.",
            Hp = 6, UnlockAfterLessons = 12, XpReward = 300, GoldReward = 150,
        }),
        ("git-docker-cloud", "gatekeeper-of-main", new Boss
        {
            Slug = "the-force-push-ram", Name = "The Force-Push Ram", Epithet = "Straight through Cloud Harbour's fences",
            Lore = "It lowers its head and pushes. Whatever you had on that branch isn't there anymore. Answer correctly to hold the gate.",
            Hp = 6, UnlockAfterLessons = 12, XpReward = 300, GoldReward = 150,
        }),
        ("architecture", "border-surveyor", new Boss
        {
            Slug = "the-distributed-monolith", Name = "The Distributed Monolith", Epithet = "Nine lodgers in the Keystone Halls",
            Lore = "It was cut into nine services, and none of them can move alone. Answer correctly to untie one.",
            Hp = 6, UnlockAfterLessons = 12, XpReward = 300, GoldReward = 150,
        }),
        ("sql", "moth-catcher", new Boss
        {
            Slug = "the-whereless-moth", Name = "The Whereless Moth", Epithet = "Hungry in the Ledger Vaults",
            Lore = "It was asked to remove one row, and nobody said which. Answer correctly to save the rest.",
            Hp = 6, UnlockAfterLessons = 12, XpReward = 300, GoldReward = 150,
        }),
        ("javascript", "third-line", new Boss
        {
            Slug = "the-loose-chameleon", Name = "The Loose Chameleon", Epithet = "Hard to tell apart in Sparkwire Bazaar",
            Lore = "It is equal to whatever you hold up against it, as long as you only use two lines. Answer correctly to draw the third.",
            Hp = 6, UnlockAfterLessons = 12, XpReward = 300, GoldReward = 150,
        }),
        ("html-css", "quiet-selector", new Boss
        {
            Slug = "the-important-peacock", Name = "The Important Peacock", Epithet = "Loudest in the Loomlight Gardens",
            Lore = "It can't win on its own selector, so it shouts !important. Answer correctly, and nobody has to shout.",
            Hp = 6, UnlockAfterLessons = 12, XpReward = 300, GoldReward = 150,
        }),
        ("react", "wall-saver", new Boss
        {
            Slug = "the-prop-driller", Name = "The Prop Driller", Epithet = "Through every wall in Mirrorpool Springs",
            Lore = "One message for the last room, and it drills through four others to deliver it. Answer correctly to save a wall.",
            Hp = 6, UnlockAfterLessons = 12, XpReward = 300, GoldReward = 150,
        }),
    ];

    private static IReadOnlyList<Item> SecondBossTitles() =>
    [
        Title("toad-tamer", "Toad Tamer", "Proof you gave every call its own list.", Rarity.Legendary, null),
        Title("key-holder", "Key Holder", "Proof you take your locks in the same order.", Rarity.Legendary, null),
        Title("valve-turner", "Valve Turner", "Proof you unsubscribe when you leave.", Rarity.Legendary, null),
        Title("page-turner", "Page Turner", "Proof you ask for one page at a time.", Rarity.Legendary, null),
        Title("parameter-binder", "Parameter Binder", "Proof you never glue text into a query.", Rarity.Legendary, null),
        Title("exam-guard", "Exam Guard", "Proof the test data stayed in its envelope.", Rarity.Legendary, null),
        Title("note-taker", "Note Taker", "Proof you wrote the answer down the first time.", Rarity.Legendary, null),
        Title("loop-cutter", "Loop Cutter", "Proof you found the cable that went in a circle.", Rarity.Legendary, null),
        Title("gatekeeper-of-main", "Gatekeeper of Main", "Proof you look at what is there before you push.", Rarity.Legendary, null),
        Title("border-surveyor", "Border Surveyor", "Proof you drew the borders before you cut.", Rarity.Legendary, null),
        Title("moth-catcher", "Moth Catcher", "Proof you write the WHERE before the DELETE.", Rarity.Legendary, null),
        Title("third-line", "Third Line", "Proof you compare with ===.", Rarity.Legendary, null),
        Title("quiet-selector", "Quiet Selector", "Proof you can win without !important.", Rarity.Legendary, null),
        Title("wall-saver", "Wall Saver", "Proof you don't send props through rooms that don't need them.", Rarity.Legendary, null),
    ];
}
