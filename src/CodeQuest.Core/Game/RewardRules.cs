using CodeQuest.Core.Entities;

namespace CodeQuest.Core.Game;

public readonly record struct Reward(int Xp, int Gold);

/// <summary>How much XP and gold each activity is worth. Kept in one place so the economy is easy to tune.</summary>
public static class RewardRules
{
    /// <summary>Gold for a correct first try, on top of the normal lesson gold.</summary>
    public const int FirstTryGoldBonus = 5;

    /// <summary>Wrong answers allowed before the correct answer is revealed.</summary>
    public const int MissesBeforeReveal = 2;

    /// <summary>Rematches against a beaten boss pay this fraction of the reward: one part in four.</summary>
    public const int RematchDivisor = 4;

    /// <summary>
    /// Clearing a lesson. Getting it right first time pays a gold bonus; needing the answer revealed
    /// halves the XP, so the reward always tracks real understanding.
    /// </summary>
    public static Reward ForLesson(int baseXp, int misses, bool homeTrack)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(baseXp);
        ArgumentOutOfRangeException.ThrowIfNegative(misses);

        var xp = misses >= MissesBeforeReveal ? baseXp / 2 : baseXp;
        xp = WithClassBonus(xp, homeTrack);
        var gold = (xp / 5) + (misses == 0 ? FirstTryGoldBonus : 0);
        return new Reward(xp, gold);
    }

    public static Reward ForBoss(Boss boss, bool homeTrack, bool firstVictory)
    {
        ArgumentNullException.ThrowIfNull(boss);

        // Re-fighting a beaten boss is good review, so it still pays, just less, and only once a day.
        var xp = WithClassBonus(firstVictory ? boss.XpReward : boss.XpReward / RematchDivisor, homeTrack);
        var gold = firstVictory ? boss.GoldReward : boss.GoldReward / RematchDivisor;
        return new Reward(xp, gold);
    }

    public static int WithClassBonus(int xp, bool homeTrack) =>
        homeTrack ? xp + (int)Math.Round(xp * HeroClasses.HomeTrackBonus, MidpointRounding.AwayFromZero) : xp;
}
