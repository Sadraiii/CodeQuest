namespace CodeQuest.Core.Game;

public enum BattleResult
{
    InProgress,
    Victory,
    Defeat,
}

/// <summary>
/// A boss battle, replayed from the answers given. Each correct answer is a hit on the boss; each
/// wrong answer costs the hero a heart. The server re-grades every answer, so the result can't be faked.
/// </summary>
public static class BattleRules
{
    public const int HeroHearts = 3;

    public static (BattleResult Result, int Hits, int HeartsLeft) Replay(IEnumerable<bool> answers, int bossHp)
    {
        ArgumentNullException.ThrowIfNull(answers);

        var hits = 0;
        var hearts = HeroHearts;
        foreach (var correct in answers)
        {
            if (correct) { hits++; } else { hearts--; }

            if (hits >= bossHp) { return (BattleResult.Victory, hits, hearts); }
            if (hearts <= 0) { return (BattleResult.Defeat, hits, 0); }
        }

        return (BattleResult.InProgress, hits, hearts);
    }
}
