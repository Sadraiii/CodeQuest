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
    ];
}
