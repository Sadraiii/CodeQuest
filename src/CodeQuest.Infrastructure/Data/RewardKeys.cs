using System.Globalization;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Data;

/// <summary>The source keys of ledger lines: what earned or cost each one, by slug.</summary>
internal static class RewardKeys
{
    public const string OpeningBalance = "opening-balance";

    public static string Lesson(string track, string lesson) => $"lesson:{track}/{lesson}";
    public static string Review(string lessonKey, DateOnly day) => $"review:{lessonKey}:{Day(day)}";
    public static string Challenge(string slug) => $"challenge:{slug}";
    public static string Peek(string slug) => $"peek:{slug}";
    public static string Item(string slug) => $"item:{slug}";
    /// <summary>A wardrobe part bought with gold. The ledger line is also the proof of owning it.</summary>
    public static string Look(HeroClass heroClass, EquipmentSlot slot, string id) => $"look:{heroClass}/{slot}/{id}";
    public static string Achievement(string slug) => $"achievement:{slug}";
    public static string Chest(string track, int chapter) => $"chest:{track}:{chapter}";

    /// <summary>A boss's first defeat has no date; each paid rematch does.</summary>
    public static string Boss(string slug, DateOnly? rematchOn = null) =>
        rematchOn is { } day ? $"boss:{slug}:{Day(day)}" : $"boss:{slug}";

    /// <summary>A quest that comes round again carries the first day of its round.</summary>
    public static string Quest(string slug, DateOnly? round) =>
        round is { } day ? $"quest:{slug}:{Day(day)}" : $"quest:{slug}";

    private static string Day(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>
    /// Names the lines written before keys existed, where the time they were written shows their cause:
    /// each was saved with the same instant as the lesson, victory, claim and so on that earned it.
    /// Reviews and purchases leave no such mark and stay unnamed.
    /// </summary>
    public static async Task FillMissingAsync(CodeQuestDbContext db, TimeProvider time, CancellationToken ct)
    {
        var unnamed = await db.Rewards
            .Where(r => r.SourceKey == null && r.Source != RewardSource.Review && r.Source != RewardSource.Shop)
            .ToListAsync(ct);
        if (unnamed.Count == 0) { return; }

        var lessons = (await db.LessonCompletions
                .Select(c => new { c.LearnerId, At = c.CompletedAtUtc, Track = c.Lesson!.Track!.Slug, c.Lesson.Slug })
                .ToListAsync(ct))
            .ToLookup(c => (c.LearnerId, c.At), c => Lesson(c.Track, c.Slug));
        var victories = await db.BossVictories.Select(v => new { v.LearnerId, v.BossId, At = v.DefeatedAtUtc, v.Boss!.Slug }).ToListAsync(ct);
        var firsts = victories.GroupBy(v => (v.LearnerId, v.BossId)).Select(g => g.MinBy(v => v.At)).ToHashSet();
        var bosses = victories.ToLookup(v => (v.LearnerId, v.At), v => Boss(v.Slug, firsts.Contains(v)
            ? null
            : DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(v.At, DateTimeKind.Utc), time.LocalTimeZone))));
        var quests = (await db.QuestClaims
                .Select(c => new { c.LearnerId, At = c.ClaimedAtUtc, c.ClaimedOn, c.Quest!.Slug, c.Quest.Kind })
                .ToListAsync(ct))
            .Where(c => c.Slug is not null)
            .ToLookup(c => (c.LearnerId, c.At), c => Quest(c.Slug!, QuestPeriods.Start(c.Kind, c.ClaimedOn)));
        var chests = (await db.ChestClaims.Select(c => new { c.LearnerId, At = c.OpenedAtUtc, c.Track!.Slug, c.Chapter }).ToListAsync(ct))
            .ToLookup(c => (c.LearnerId, c.At), c => Chest(c.Slug, c.Chapter));
        var challenges = (await db.ChallengeProgress.Where(p => p.CompletedAtUtc != null)
                .Select(p => new { p.LearnerId, At = p.CompletedAtUtc!.Value, p.ChallengeSlug })
                .ToListAsync(ct))
            .ToLookup(p => (p.LearnerId, p.At), p => Challenge(p.ChallengeSlug));
        // Several achievements can unlock at once; what each pays tells them apart.
        var achievements = (await db.LearnerAchievements
                .Select(a => new { a.LearnerId, At = a.UnlockedAtUtc, a.Achievement!.Slug, a.Achievement.XpReward, a.Achievement.GoldReward })
                .ToListAsync(ct))
            .ToLookup(a => (a.LearnerId, a.At, a.XpReward, a.GoldReward), a => Achievement(a.Slug));

        foreach (var entry in unnamed)
        {
            var at = (entry.LearnerId, entry.AtUtc);
            var found = entry.Source switch
            {
                RewardSource.Lesson => lessons[at],
                RewardSource.Boss => bosses[at],
                RewardSource.Quest => quests[at],
                RewardSource.Chest => chests[at],
                RewardSource.Challenge => challenges[at],
                RewardSource.Achievement => achievements[(entry.LearnerId, entry.AtUtc, entry.Xp, entry.Gold)],
                _ => [],
            };
            // Only a certain match counts.
            if (found.Take(2).ToList() is [var key]) { entry.SourceKey = key; }
        }

        await db.SaveChangesAsync(ct);
    }
}
