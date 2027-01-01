using CodeQuest.Core.Backup;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Progression;
using CodeQuest.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using static CodeQuest.Core.Localization.Lang;

namespace CodeQuest.Infrastructure.Services;

public sealed class BackupService(IDbContextFactory<CodeQuestDbContext> dbFactory, TimeProvider time) : IBackupService
{
    public async Task<BackupFile> CreateAsync(BrowserState browser, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        // One transaction, so that nothing earned in between is in one list and missing from another.
        await using var snapshot = await db.Database.BeginTransactionAsync(cancellationToken);
        return await CreateAsync(db, browser, cancellationToken);
    }

    private async Task<BackupFile> CreateAsync(CodeQuestDbContext db, BrowserState browser, CancellationToken ct)
    {
        var me = await RewardEngine.LoadLearnerAsync(db, ct, tracking: false);
        var id = me.Id;

        return new BackupFile(
            BackupFile.FormatName, BackupFile.CurrentVersion, time.GetUtcNow().UtcDateTime, Current,
            new BackupHero(
                me.DisplayName, me.Class, me.TotalXp, me.Gold, me.Gems, me.StreakFreezes, me.CurrentStreak, me.LongestStreak,
                me.LastActiveOn, me.CreatedAtUtc, me.ResetAtUtc, RewardEngine.Worn(me, EquipmentSlot.Title)?.Slug, RewardEngine.Worn(me, EquipmentSlot.Frame)?.Slug),
            await db.LessonCompletions.Where(x => x.LearnerId == id).OrderBy(x => x.Id)
                .Select(x => new BackupLesson(x.Lesson!.Track!.Slug, x.Lesson.Slug, x.CompletedAtUtc, x.XpEarned, x.FirstTry)).ToListAsync(ct),
            await db.LessonProgress.Where(x => x.LearnerId == id).OrderBy(x => x.Id)
                .Select(x => new BackupLessonStep(x.Lesson!.Track!.Slug, x.Lesson.Slug, x.Step, x.TrialMisses, x.UpdatedAtUtc)).ToListAsync(ct),
            await db.SavedLessons.Where(x => x.LearnerId == id).OrderBy(x => x.Id)
                .Select(x => new BackupSavedLesson(x.TrackSlug, x.LessonSlug, x.SavedAtUtc)).ToListAsync(ct),
            await db.ReviewCards.Where(x => x.LearnerId == id).OrderBy(x => x.Id)
                .Select(x => new BackupCard(
                    x.Question!.Lesson!.Track!.Slug, x.Question.Lesson.Slug, x.Box, x.DueOn, x.LastReviewedOn, x.TimesReviewed, x.TimesCorrect)).ToListAsync(ct),
            await db.ChallengeProgress.Where(x => x.LearnerId == id).OrderBy(x => x.Id)
                .Select(x => new BackupCodeTask(
                    x.ChallengeSlug, x.FailedSubmissions, x.HintsRevealed, x.SolutionRevealed, x.CompletedAtUtc, x.XpEarned)).ToListAsync(ct),
            await db.BossVictories.Where(x => x.LearnerId == id).OrderBy(x => x.Id)
                .Select(x => new BackupBoss(x.Boss!.Slug, x.DefeatedAtUtc, x.HeartsLeft)).ToListAsync(ct),
            await db.Inventory.Where(x => x.LearnerId == id).OrderBy(x => x.Id)
                .Select(x => new BackupOwned(x.Item!.Slug, x.AcquiredAtUtc)).ToListAsync(ct),
            await db.LearnerAchievements.Where(x => x.LearnerId == id).OrderBy(x => x.Id)
                .Select(x => new BackupOwned(x.Achievement!.Slug, x.UnlockedAtUtc)).ToListAsync(ct),
            await db.QuestClaims.Where(x => x.LearnerId == id && x.Quest!.Slug != null).OrderBy(x => x.Id)
                .Select(x => new BackupQuest(x.Quest!.Slug!, x.ClaimedOn, x.ClaimedAtUtc)).ToListAsync(ct),
            await db.ChestClaims.Where(x => x.LearnerId == id).OrderBy(x => x.Id)
                .Select(x => new BackupChest(x.Track!.Slug, x.Chapter, x.OpenedAtUtc)).ToListAsync(ct),
            await db.Rewards.Where(x => x.LearnerId == id).OrderBy(x => x.Id)
                .Select(x => new BackupReward(x.GlobalId, x.Source, x.SourceKey, x.Description, x.Xp, x.Gold, x.Gems, x.AtUtc)).ToListAsync(ct),
            await db.Certificates.Where(x => x.LearnerId == id).OrderBy(x => x.Id)
                .Select(x => new BackupCertificate(
                    x.CertificateId, x.TrackSlug, x.LearnerName, x.EarnedOn, x.IssuedAtUtc, x.LessonSlugs, x.CodeTasksPassed, x.BossSlug, x.XpEarned)).ToListAsync(ct),
            await db.Attempts.Where(x => x.LearnerId == id).OrderBy(x => x.Id)
                .Select(x => new BackupAnswer(x.Kind, x.ContentKey, x.Correct, x.Code, x.AtUtc, x.Choice)).ToListAsync(ct),
            await db.CodeDrafts.Where(x => x.LearnerId == id).OrderBy(x => x.Id)
                .Select(x => new BackupDraft(x.Key, x.Content, x.UpdatedAtUtc)).ToListAsync(ct),
            await db.CodeSnippets.Where(x => x.LearnerId == id).OrderBy(x => x.Id)
                .Select(x => new BackupSnippet(x.Name, x.Language, x.Code)).ToListAsync(ct),
            browser,
            await db.Equipment.Where(x => x.LearnerId == id && x.Key != null).OrderBy(x => x.HeroClass).ThenBy(x => x.Slot)
                .Select(x => new BackupLook(x.HeroClass, x.Slot, x.Key!)).ToListAsync(ct),
            await db.Placements.Where(x => x.LearnerId == id).OrderBy(x => x.Id)
                .Select(x => new BackupPlacement(x.TrackSlug, x.LessonSlug, x.TakenAtUtc)).ToListAsync(ct));
    }

    public async Task<BackupSummary> SummariseAsync(BackupFile file, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(file);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var content = await Content.LoadAsync(db, cancellationToken);
        return new BackupSummary(
            file.Hero.Name, file.SavedAtUtc, LevelCalculator.FromTotalXp(file.Hero.Xp).Level, file.Hero.Xp,
            file.Lessons.Count, file.CodeTasks.Count(t => t.CompletedAtUtc is not null), file.Certificates.Count, file.Hero.LongestStreak,
            content.CountUnknown(file));
    }

    public async Task RestoreAsync(BackupFile file, BrowserState browser, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(file);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var content = await Content.LoadAsync(db, cancellationToken);
        await KeepReplacedAsync(db, await CreateAsync(db, browser, cancellationToken), cancellationToken);

        var me = await RewardEngine.LoadLearnerAsync(db, cancellationToken);
        var id = me.Id;
        await db.LessonCompletions.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.LessonProgress.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.SavedLessons.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.ReviewCards.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.ChallengeProgress.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.BossVictories.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.Inventory.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.LearnerAchievements.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.QuestClaims.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.ChestClaims.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.Rewards.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.Certificates.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.Placements.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.Attempts.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.CodeDrafts.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.CodeSnippets.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);
        await db.Equipment.Where(x => x.LearnerId == id).ExecuteDeleteAsync(cancellationToken);

        var hero = file.Hero;
        me.DisplayName = hero.Name;
        me.Class = hero.Class;
        me.TotalXp = hero.Xp;
        me.Gold = hero.Gold;
        me.Gems = hero.Gems;
        me.StreakFreezes = hero.StreakFreezes;
        me.CurrentStreak = hero.CurrentStreak;
        me.LongestStreak = hero.LongestStreak;
        me.LastActiveOn = hero.LastActiveOn;
        me.CreatedAtUtc = hero.CreatedAtUtc;
        me.ResetAtUtc = hero.ResetAtUtc;
        // The rows were just deleted; forget the loaded copies so that new ones can take their places.
        foreach (var worn in me.Equipment.ToList()) { db.Entry(worn).State = EntityState.Detached; }
        me.Equipment.Clear();
        me.EquippedTitleId = null;
        me.EquippedFrameId = null;
        Put(EquipmentSlot.Title, Equipped(hero.Title, ItemKind.Title));
        Put(EquipmentSlot.Frame, Equipped(hero.Frame, ItemKind.Frame));
        db.Equipment.AddRange((file.Looks ?? []).DistinctBy(x => (x.Class, x.Slot))
            .Where(x => x.Slot is not (EquipmentSlot.Title or EquipmentSlot.Frame))
            .Select(x => new Equipment { LearnerId = id, HeroClass = x.Class, Slot = x.Slot, Key = x.Id }));

        // DistinctBy: the database takes each of these once, and a file that was edited by hand can repeat them.
        foreach (var x in file.Lessons.DistinctBy(x => (x.Track, x.Lesson)))
        {
            if (content.Lessons.TryGetValue((x.Track, x.Lesson), out var lesson))
            {
                db.LessonCompletions.Add(new LessonCompletion { LearnerId = id, LessonId = lesson, CompletedAtUtc = x.CompletedAtUtc, XpEarned = x.Xp, FirstTry = x.FirstTry });
            }
        }

        foreach (var x in file.LessonSteps.DistinctBy(x => (x.Track, x.Lesson)))
        {
            if (content.Lessons.TryGetValue((x.Track, x.Lesson), out var lesson))
            {
                db.LessonProgress.Add(new LessonProgress { LearnerId = id, LessonId = lesson, Step = x.Step, TrialMisses = x.TrialMisses, UpdatedAtUtc = x.UpdatedAtUtc });
            }
        }

        foreach (var x in file.ReviewCards.DistinctBy(x => (x.Track, x.Lesson)))
        {
            if (content.Questions.TryGetValue((x.Track, x.Lesson), out var question))
            {
                db.ReviewCards.Add(new ReviewCard
                {
                    LearnerId = id, QuestionId = question, Box = x.Box, DueOn = x.DueOn, LastReviewedOn = x.LastReviewedOn,
                    TimesReviewed = x.TimesReviewed, TimesCorrect = x.TimesCorrect,
                });
            }
        }

        foreach (var x in file.Bosses)
        {
            if (content.Bosses.TryGetValue(x.Slug, out var boss))
            {
                db.BossVictories.Add(new BossVictory { LearnerId = id, BossId = boss, DefeatedAtUtc = x.DefeatedAtUtc, HeartsLeft = x.HeartsLeft });
            }
        }

        foreach (var x in file.Items.DistinctBy(x => x.Slug))
        {
            if (content.Items.TryGetValue(x.Slug, out var item))
            {
                db.Inventory.Add(new InventoryItem { LearnerId = id, ItemId = item.Id, AcquiredAtUtc = x.AtUtc });
            }
        }

        foreach (var x in file.Achievements.DistinctBy(x => x.Slug))
        {
            if (content.Achievements.TryGetValue(x.Slug, out var achievement))
            {
                db.LearnerAchievements.Add(new LearnerAchievement { LearnerId = id, AchievementId = achievement, UnlockedAtUtc = x.AtUtc });
            }
        }

        foreach (var x in file.Quests.DistinctBy(x => (x.Slug, x.ClaimedOn)))
        {
            if (content.Quests.TryGetValue(x.Slug, out var quest))
            {
                db.QuestClaims.Add(new QuestClaim { LearnerId = id, QuestId = quest, ClaimedOn = x.ClaimedOn, ClaimedAtUtc = x.ClaimedAtUtc });
            }
        }

        foreach (var x in file.Chests.DistinctBy(x => (x.Track, x.Chapter)))
        {
            if (content.Tracks.TryGetValue(x.Track, out var track))
            {
                db.ChestClaims.Add(new ChestClaim { LearnerId = id, TrackId = track, Chapter = x.Chapter, OpenedAtUtc = x.OpenedAtUtc });
            }
        }

        // These name their content by slug in the database too, so they are kept even when it isn't here.
        db.SavedLessons.AddRange(file.SavedLessons.DistinctBy(x => (x.Track, x.Lesson))
            .Select(x => new SavedLesson { LearnerId = id, TrackSlug = x.Track, LessonSlug = x.Lesson, SavedAtUtc = x.SavedAtUtc }));
        db.ChallengeProgress.AddRange(file.CodeTasks.DistinctBy(x => x.Slug).Select(x => new ChallengeProgress
        {
            LearnerId = id, ChallengeSlug = x.Slug, FailedSubmissions = x.FailedSubmissions, HintsRevealed = x.HintsRevealed,
            SolutionRevealed = x.SolutionRevealed, CompletedAtUtc = x.CompletedAtUtc, XpEarned = x.Xp,
        }));
        db.Rewards.AddRange(file.Rewards.DistinctBy(x => x.Id).Select(x => new RewardEntry
        {
            LearnerId = id, GlobalId = x.Id, Source = x.Source, SourceKey = x.SourceKey, Description = x.Description,
            Xp = x.Xp, Gold = x.Gold, Gems = x.Gems, AtUtc = x.AtUtc,
        }));
        db.Certificates.AddRange(file.Certificates.DistinctBy(x => x.Id).DistinctBy(x => x.Track).Select(x => new IssuedCertificate
        {
            LearnerId = id, CertificateId = x.Id, TrackSlug = x.Track, LearnerName = x.LearnerName, EarnedOn = x.EarnedOn, IssuedAtUtc = x.IssuedAtUtc,
            LessonSlugs = [.. x.Lessons], CodeTasksPassed = x.CodeTasksPassed, BossSlug = x.Boss, XpEarned = x.Xp,
        }));
        db.Attempts.AddRange(file.Answers.Select(x => new AnswerAttempt
        {
            LearnerId = id, Kind = x.Kind, ContentKey = x.Key, Correct = x.Correct, Choice = x.Choice, Code = x.Code, AtUtc = x.AtUtc,
        }));

        db.Placements.AddRange((file.Placements ?? []).DistinctBy(x => x.Track)
            .Select(x => new Placement { LearnerId = id, TrackSlug = x.Track, LessonSlug = x.Lesson, TakenAtUtc = x.TakenAtUtc }));

        var drafts = file.Drafts.DistinctBy(x => x.Key).ToList();
        db.CodeDrafts.AddRange(drafts.Select(x => new CodeDraft { LearnerId = id, Key = x.Key, Content = x.Content }));
        db.CodeSnippets.AddRange(file.Snippets.DistinctBy(x => (x.Language, x.Name))
            .Select(x => new CodeSnippet { LearnerId = id, Name = x.Name, Language = x.Language, Code = x.Code }));

        await db.SaveChangesAsync(cancellationToken);
        foreach (var x in drafts)
        {
            // Saving stamps the time of now, but the editor compares this one with the browser's copy.
            await db.CodeDrafts.Where(d => d.LearnerId == id && d.Key == x.Key)
                .ExecuteUpdateAsync(set => set.SetProperty(d => d.UpdatedAtUtc, x.UpdatedAtUtc), cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);

        void Put(EquipmentSlot slot, int? item)
        {
            if (item is not null) { db.Equipment.Add(new Equipment { LearnerId = id, Slot = slot, ItemId = item }); }
        }

        // Only what is owned can be worn.
        int? Equipped(string? slug, ItemKind kind) =>
            slug is not null && file.Items.Any(i => i.Slug == slug) && content.Items.TryGetValue(slug, out var item) && item.Kind == kind ? item.Id : null;
    }

    // ---------- What a restore replaced ----------

    public async Task<BackupFile?> GetReplacedAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        if (ReplacedPath(db) is not { } path || !File.Exists(path)) { return null; }

        try
        {
            return BackupFormat.Read(await File.ReadAllBytesAsync(path, cancellationToken));
        }
        catch (Exception error) when (error is BackupException or IOException or UnauthorizedAccessException)
        {
            return null; // an extra safety net: without it, Settings still has to open
        }
    }

    /// <summary>Written before anything is deleted. If it can't be, the restore stops there.</summary>
    private static async Task KeepReplacedAsync(CodeQuestDbContext db, BackupFile current, CancellationToken ct)
    {
        // A device where no hero was made yet has nothing to go back to.
        if (current.Hero.Class == HeroClass.None || ReplacedPath(db) is not { } path) { return; }

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllBytesAsync(path + ".partial", BackupFormat.Write(current), ct);
            File.Move(path + ".partial", path, overwrite: true);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            throw new BackupException(T("CodeQuest couldn't keep a copy of the progress on this device, so nothing was changed. Reason: {0}", error.Message), error);
        }
    }

    /// <summary>In the "backups" folder beside the database, or null for a database in memory.</summary>
    private static string? ReplacedPath(CodeQuestDbContext db)
    {
        var source = new SqliteConnectionStringBuilder(db.Database.GetConnectionString());
        var path = source.DataSource;
        if (source.Mode == SqliteOpenMode.Memory || path == ":memory:" || path.Contains("mode=memory", StringComparison.Ordinal)) { return null; }

        return Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path))!, "backups", $"{Path.GetFileNameWithoutExtension(path)}.before-restore.json");
    }

    /// <summary>This database's ids for the names a file uses.</summary>
    private sealed record Content(
        Dictionary<string, int> Tracks,
        Dictionary<(string Track, string Lesson), int> Lessons,
        Dictionary<(string Track, string Lesson), int> Questions,
        Dictionary<string, int> Bosses,
        Dictionary<string, (int Id, ItemKind Kind)> Items,
        Dictionary<string, int> Achievements,
        Dictionary<string, int> Quests)
    {
        public static async Task<Content> LoadAsync(CodeQuestDbContext db, CancellationToken ct)
        {
            var lessons = await db.Lessons.Select(l => new { l.Id, l.Slug, Track = l.Track!.Slug, QuestionId = (int?)l.Question!.Id }).ToListAsync(ct);
            return new Content(
                await db.Tracks.ToDictionaryAsync(t => t.Slug, t => t.Id, ct),
                lessons.ToDictionary(l => (l.Track, l.Slug), l => l.Id),
                lessons.Where(l => l.QuestionId is not null).ToDictionary(l => (l.Track, l.Slug), l => l.QuestionId!.Value),
                await db.Bosses.ToDictionaryAsync(b => b.Slug, b => b.Id, ct),
                (await db.Items.Select(i => new { i.Slug, i.Id, i.Kind }).ToListAsync(ct)).ToDictionary(i => i.Slug, i => (i.Id, i.Kind)),
                await db.Achievements.ToDictionaryAsync(a => a.Slug, a => a.Id, ct),
                await db.Quests.Where(q => q.Slug != null).ToDictionaryAsync(q => q.Slug!, q => q.Id, ct));
        }

        public int CountUnknown(BackupFile file) =>
            file.Lessons.Count(x => !Lessons.ContainsKey((x.Track, x.Lesson)))
            + file.Bosses.Select(x => x.Slug).Distinct().Count(x => !Bosses.ContainsKey(x))
            + file.Items.Count(x => !Items.ContainsKey(x.Slug))
            + file.Achievements.Count(x => !Achievements.ContainsKey(x.Slug))
            + file.Quests.Select(x => x.Slug).Distinct().Count(x => !Quests.ContainsKey(x))
            + file.Chests.Count(x => !Tracks.ContainsKey(x.Track));
    }
}
