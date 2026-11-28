using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Entities;

namespace CodeQuest.Core.Game;

/// <summary>A question as the player sees it: never includes the answer.</summary>
public sealed record QuestionView(int Id, string Prompt, string? Code, IReadOnlyList<string> Options);

public sealed record LessonTrialView(
    LessonView Lesson, string Region, QuestionView Question, bool IsCompleted, bool IsLocked,
    LessonView? NextLesson, bool HomeTrack);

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
    DateTime? UnlockedAtUtc, double Progress)
{
    public bool IsUnlocked => UnlockedAtUtc is not null;
}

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
    Task<IReadOnlyList<AchievementView>> GetAchievementsAsync(CancellationToken cancellationToken = default);
}
