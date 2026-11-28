using CodeQuest.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Data;

/// <summary>
/// Fills an empty database with the curriculum and a learner profile. Runs from EF Core's
/// <c>UseSeeding</c>/<c>UseAsyncSeeding</c> hooks, so it happens whenever the database is migrated.
/// </summary>
public static class DatabaseSeeder
{
    /// <summary>
    /// Demo progress: (track slug, number of lessons completed). Only used when demo progress is
    /// switched on, so a real learner always starts from zero.
    /// </summary>
    private static readonly (string TrackSlug, int Lessons)[] DemoProgress =
    [
        ("csharp", 4),
        ("rest-apis", 2),
        ("python", 7),
    ];

    public static void Seed(DbContext context, SeedOptions options)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(options);

        var db = (CodeQuestDbContext)context;
        if (db.Tracks.Any())
        {
            return;
        }

        AddContent(db, options);
        db.SaveChanges();

        if (options.IncludeDemoProgress)
        {
            AddDemoProgress(db, options);
            db.SaveChanges();
        }
    }

    public static async Task SeedAsync(DbContext context, SeedOptions options, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(options);

        var db = (CodeQuestDbContext)context;
        if (await db.Tracks.AnyAsync(cancellationToken))
        {
            return;
        }

        AddContent(db, options);
        await db.SaveChangesAsync(cancellationToken);

        if (options.IncludeDemoProgress)
        {
            AddDemoProgress(db, options);
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private static void AddContent(CodeQuestDbContext db, SeedOptions options)
    {
        db.Tracks.AddRange(CurriculumSeed.CreateTracks());
        db.Quests.AddRange(CurriculumSeed.CreateQuests());
        db.Learners.Add(new Learner
        {
            DisplayName = options.LearnerName,
            CreatedAtUtc = options.TimeProvider.GetUtcNow().UtcDateTime,
        });
    }

    private static void AddDemoProgress(CodeQuestDbContext db, SeedOptions options)
    {
        var learner = db.Learners.Local.Single();
        var lessons = db.Lessons.Local.ToList();
        var tracks = db.Tracks.Local.ToDictionary(t => t.Id, t => t.Slug);

        var picked = DemoProgress
            .SelectMany(p => lessons
                .Where(l => tracks[l.TrackId] == p.TrackSlug)
                .OrderBy(l => l.Order)
                .Take(p.Lessons))
            .ToList();

        // Spread completions over the last week, oldest first, ending with one lesson today
        // so the dashboard shows a live 7-day streak and some daily quest progress.
        var now = options.TimeProvider.GetUtcNow().UtcDateTime;
        const int days = 7;
        for (var i = 0; i < picked.Count; i++)
        {
            var daysAgo = days - 1 - (i * days / picked.Count);
            var completedAt = now.AddDays(-daysAgo).AddMinutes(-(picked.Count - i) * 7);
            if (i == picked.Count - 1)
            {
                completedAt = now.AddMinutes(-20);
            }

            learner.Completions.Add(new LessonCompletion
            {
                LessonId = picked[i].Id,
                CompletedAtUtc = completedAt,
                XpEarned = picked[i].XpReward,
            });
        }

        learner.TotalXp = picked.Sum(l => l.XpReward);
        learner.CurrentStreak = days;
        learner.LongestStreak = 12;
        learner.LastActiveOn = DateOnly.FromDateTime(options.TimeProvider.GetLocalNow().DateTime);
    }
}

public sealed class SeedOptions
{
    public string LearnerName { get; init; } = "Adventurer";

    /// <summary>Adds a week of sample progress so the dashboard has something to show. Off by default.</summary>
    public bool IncludeDemoProgress { get; init; }

    public TimeProvider TimeProvider { get; init; } = TimeProvider.System;
}
