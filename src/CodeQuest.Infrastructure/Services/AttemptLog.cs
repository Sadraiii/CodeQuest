using CodeQuest.Core.Entities;
using CodeQuest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services;

/// <summary>Adds answers to the history. The caller saves.</summary>
internal static class AttemptLog
{
    /// <summary>Longer submissions are cut, so one pasted file can't swell the database.</summary>
    public const int MaxCodeLength = 20_000;

    public static void Add(
        CodeQuestDbContext db, int learnerId, AttemptKind kind, string contentKey, bool correct, TimeProvider time, string? code = null, int? choice = null) =>
        db.Attempts.Add(new AnswerAttempt
        {
            LearnerId = learnerId,
            Kind = kind,
            ContentKey = contentKey,
            Correct = correct,
            Choice = choice,
            Code = code is { Length: > MaxCodeLength } ? code[..MaxCodeLength] : code,
            AtUtc = time.GetUtcNow().UtcDateTime,
        });

    public static async Task<string> LessonKeyAsync(CodeQuestDbContext db, int lessonId, CancellationToken ct)
    {
        var lesson = await db.Lessons.Where(l => l.Id == lessonId).Select(l => new { Track = l.Track!.Slug, l.Slug }).SingleAsync(ct);
        return $"{lesson.Track}/{lesson.Slug}";
    }

    public static string TrialKey(string lessonKey) => lessonKey + "/trial";
}
