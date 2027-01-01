using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Entities;

namespace CodeQuest.Core.Game;

/// <summary>A question as the player sees it: never includes the answer.</summary>
public sealed record QuestionView(int Id, string Prompt, string? Code, IReadOnlyList<string> Options);

/// <param name="Misses">Wrong answers from earlier visits to a trial that isn't cleared yet.</param>
public sealed record LessonTrialView(
    LessonView Lesson, string Region, QuestionView Question, bool IsCompleted, bool IsLocked,
    LessonView? NextLesson, bool HomeTrack, int Misses = 0);

/// <param name="Misses">Wrong answers so far, including this one.</param>
/// <param name="CorrectIndex">Only revealed once the answer is right or the learner has missed enough times.</param>
public sealed record AnswerResult(
    bool Correct, int Misses, string? Hint, int? CorrectIndex, string? Explanation, bool LessonCleared, GameOutcome Outcome);

public sealed record BattleView(BossView Boss, IReadOnlyList<QuestionView> Questions);

public sealed record AnswerCheck(bool Correct, int CorrectIndex, string Explanation);

public sealed record BattleAnswer(int QuestionId, int Choice);

public sealed record BattleOutcome(BattleResult Result, int Hits, int HeartsLeft, GameOutcome Outcome);

/// <summary>The result of an action that can be refused, such as buying an item without enough gold.</summary>
public sealed record GameResult(bool Success, string? Error, GameOutcome Outcome)
{
    public static GameResult Ok(GameOutcome outcome) => new(true, null, outcome);
    public static GameResult Fail(string error) => new(false, error, GameOutcome.Empty);
}

/// <summary>Playing the game: lesson trials, boss battles and quest rewards.</summary>
public interface IGameService
{
    Task<LessonTrialView?> GetLessonTrialAsync(string trackSlug, string lessonSlug, CancellationToken cancellationToken = default);
    Task<AnswerResult> AnswerLessonAsync(int lessonId, int choice, int previousMisses, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BossView>> GetBossesAsync(CancellationToken cancellationToken = default);
    Task<BattleView?> StartBattleAsync(string bossSlug, CancellationToken cancellationToken = default);
    Task<AnswerCheck> CheckAnswerAsync(int questionId, int choice, CancellationToken cancellationToken = default);
    Task<BattleOutcome> FinishBattleAsync(string bossSlug, IReadOnlyList<BattleAnswer> answers, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<QuestStatusView>> GetQuestBoardAsync(CancellationToken cancellationToken = default);
    Task<GameResult> ClaimQuestAsync(int questId, CancellationToken cancellationToken = default);

    /// <summary>The goal of the season that today's local date is in.</summary>
    Task<SeasonView> GetSeasonAsync(CancellationToken cancellationToken = default);

    /// <summary>Every chapter chest in every region, in track and chapter order.</summary>
    Task<IReadOnlyList<ChestView>> GetChestsAsync(CancellationToken cancellationToken = default);

    /// <summary>Opens a chest whose lessons are all cleared. Each chest opens once.</summary>
    Task<GameResult> OpenChestAsync(string trackSlug, int chapter, CancellationToken cancellationToken = default);

    /// <summary>Buys one streak freeze for gems, up to <see cref="GemRules.MaxStreakFreezes"/>.</summary>
    Task<GameResult> BuyStreakFreezeAsync(CancellationToken cancellationToken = default);
}

/// <param name="Chapter">1-based chapter within the track.</param>
/// <param name="Cleared">Lessons of this chapter the learner has cleared.</param>
public sealed record ChestView(
    string TrackSlug, string TrackName, string AccentColor, int Chapter,
    IReadOnlyList<string> LessonTitles, int Cleared, bool Opened)
{
    public bool Ready => !Opened && Cleared >= LessonTitles.Count;
}

public sealed record AttributeView(string Name, string TrackName, string TrackSlug, string AccentColor, int Value, bool Home)
{
    public const int Max = 50;
}

public sealed record CharacterView(
    HeroView Hero, IReadOnlyList<AttributeView> Attributes, PlayerStats Stats,
    int AchievementsUnlocked, int AchievementCount, ItemView? EquippedTitle, ItemView? EquippedFrame);

public sealed record ItemView(
    int Id, string Slug, string Name, string Description, ItemKind Kind, Rarity Rarity, int? Price, string Value,
    bool Owned, bool Equipped, string? DroppedBy);

public sealed record AchievementView(
    int Id, string Name, string Description, string Icon, Rarity Rarity, int XpReward, int GoldReward,
    DateTime? UnlockedAtUtc, double Progress, int Current, int Target, bool Hidden = false)
{
    public bool IsUnlocked => UnlockedAtUtc is not null;
}

/// <param name="Unlocked">The learner may wear it.</param>
/// <param name="Requirement">What it takes, for one that isn't unlocked.</param>
/// <param name="Price">Set for things bought with gold.</param>
public sealed record WardrobeOption(
    EquipmentSlot Slot, string Id, string Name, bool Unlocked, bool Wearing, string? Requirement, int? Price);

public sealed record WardrobeView(HeroLook Look, IReadOnlyList<WardrobeOption> Options);

/// <summary>The hero: creation, character sheet, gear, achievements and settings.</summary>
public interface IHeroService
{
    Task<HeroView> GetHeroAsync(CancellationToken cancellationToken = default);
    Task<GameResult> CreateHeroAsync(string name, HeroClass heroClass, CancellationToken cancellationToken = default);
    Task<GameResult> UpdateHeroAsync(string name, HeroClass heroClass, CancellationToken cancellationToken = default);
    Task<GameResult> ResetProgressAsync(CancellationToken cancellationToken = default);

    Task<CharacterView> GetCharacterAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ItemView>> GetArmoryAsync(CancellationToken cancellationToken = default);
    Task<GameResult> BuyItemAsync(int itemId, CancellationToken cancellationToken = default);
    Task<GameResult> EquipItemAsync(int itemId, CancellationToken cancellationToken = default);
    Task<GameResult> UnequipAsync(ItemKind kind, CancellationToken cancellationToken = default);
    Task<WardrobeView> GetWardrobeAsync(CancellationToken cancellationToken = default);

    /// <summary>Puts something unlocked in a slot. The class's own default takes the slot back to how it began.</summary>
    Task<GameResult> WearAsync(EquipmentSlot slot, string id, CancellationToken cancellationToken = default);

    Task<GameResult> BuyLookAsync(EquipmentSlot slot, string id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AchievementView>> GetAchievementsAsync(CancellationToken cancellationToken = default);
}
