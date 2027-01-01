using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Infrastructure.Content;
using CodeQuest.Infrastructure.Content.Challenges;
using CodeQuest.Infrastructure.Content.Exercises;
using CodeQuest.Infrastructure.Content.World;
using CodeQuest.Infrastructure.Data;
using static CodeQuest.Core.Localization.Lang;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services;

public sealed class ChallengeService(IDbContextFactory<CodeQuestDbContext> dbFactory, ICodeRunner runner, TimeProvider time) : IChallengeService
{
    public async Task<IReadOnlyList<ChallengeSummaryView>> GetChallengesAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var tracks = await db.Tracks.AsNoTracking().ToDictionaryAsync(t => t.Slug, cancellationToken);
        var completed = (await db.ChallengeProgress.AsNoTracking()
            .Where(p => p.LearnerId == learner.Id && p.CompletedAtUtc != null)
            .Select(p => p.ChallengeSlug)
            .ToListAsync(cancellationToken)).ToHashSet();

        return [.. ChallengeCatalog.All.Select((c, i) => Summary(c, tracks[c.TrackSlug], completed.Contains(c.Slug), i))];
    }

    public async Task<IReadOnlyList<ProjectView>> GetProjectsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var tracks = await db.Tracks.AsNoTracking().ToDictionaryAsync(t => t.Slug, cancellationToken);
        var passed = (await db.ChallengeProgress.AsNoTracking()
            .Where(p => p.LearnerId == learner.Id && p.CompletedAtUtc != null && p.ChallengeSlug.StartsWith(CodeProject.Prefix))
            .Select(p => p.ChallengeSlug)
            .ToListAsync(cancellationToken)).ToHashSet();

        return [.. ProjectCatalog.All.Select(project =>
        {
            var text = TaskTranslations.Localize(project);
            var track = tracks[project.TrackSlug];
            return new ProjectView(project.Slug, text.Title, text.Description, project.Steps[0].Language, track.Slug, T(track.Name),
                [.. project.Steps.Select((step, i) => new ProjectStepView(i + 1, step.Slug, TaskTranslations.Localize(step).Title,
                    passed.Contains(step.Slug), i == 0 || passed.Contains(project.Steps[i - 1].Slug)))]);
        })];
    }

    /// <summary>The step before a project step, or null for a first step and for every other task.</summary>
    private static Challenge? StepBefore(Challenge challenge)
    {
        foreach (var project in ProjectCatalog.All)
        {
            for (var i = 1; i < project.Steps.Count; i++)
            {
                if (project.Steps[i].Slug == challenge.Slug) { return project.Steps[i - 1]; }
            }
        }

        return null;
    }

    public async Task<ChallengeView?> GetChallengeAsync(string slug, CancellationToken cancellationToken = default)
    {
        if (ChallengeCatalog.Find(slug) is not { } challenge) { return null; }

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        if (!await WorldService.IsOpenAsync(db, learner.Id, slug, cancellationToken)) { return null; }

        var track = await db.Tracks.AsNoTracking().SingleAsync(t => t.Slug == challenge.TrackSlug, cancellationToken);
        var progress = await FindProgressAsync(db, learner.Id, slug, cancellationToken);

        if (StepBefore(challenge) is { } before)
        {
            if ((await FindProgressAsync(db, learner.Id, before.Slug, cancellationToken))?.CompletedAtUtc is null) { return null; }

            // The code carries over: what last passed the step before, as the learner wrote it.
            var carried = await db.Attempts.AsNoTracking()
                .Where(a => a.LearnerId == learner.Id && a.Kind == AttemptKind.CodeTask && a.ContentKey == before.Slug && a.Correct && a.Code != null)
                .OrderByDescending(a => a.Id)
                .Select(a => a.Code)
                .FirstOrDefaultAsync(cancellationToken);
            if (carried is not null) { challenge = challenge with { StarterCode = carried }; }
        }

        return ToView(challenge, track, progress, HeroClasses.IsHomeTrack(learner.Class, challenge.TrackSlug));
    }

    public async Task<string?> RevealHintAsync(string slug, CancellationToken cancellationToken = default)
    {
        var challenge = ChallengeCatalog.Find(slug) ?? throw new KeyNotFoundException($"Challenge '{slug}' does not exist.");

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var progress = await GetOrAddProgressAsync(db, learner.Id, slug, cancellationToken);
        if (progress.HintsRevealed >= challenge.Hints.Count) { return null; }

        var hint = TaskTranslations.Localize(challenge).Hints[progress.HintsRevealed];
        progress.HintsRevealed++;
        await db.SaveChangesAsync(cancellationToken);
        return LessonContentParser.RenderInline(hint);
    }

    public async Task<GameResult> RevealSolutionAsync(string slug, bool spendGem = false, CancellationToken cancellationToken = default)
    {
        var challenge = ChallengeCatalog.Find(slug) ?? throw new KeyNotFoundException($"Challenge '{slug}' does not exist.");

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken);
        var progress = await GetOrAddProgressAsync(db, learner.Id, slug, cancellationToken);
        var outcome = new GameOutcome();
        // Once it's revealed, asking again (or a double click) mustn't cost another gem.
        if (!CanRevealSolution(progress) && !progress.SolutionRevealed)
        {
            if (!spendGem)
            {
                return GameResult.Fail(T("Give it {0} real tries first, and use the hints.", ChallengeRules.FailuresBeforeSolution));
            }

            if (learner.Gems < GemRules.SolutionPeekCost)
            {
                return GameResult.Fail(T("Peeking early costs {0} gem.", GemRules.SolutionPeekCost));
            }

            RewardEngine.Grant(db, learner, 0, 0, RewardSource.Shop, T("Peeked at: {0}", TaskTranslations.Localize(challenge).Title), time.GetUtcNow().UtcDateTime, outcome, -GemRules.SolutionPeekCost, RewardKeys.Peek(slug));
        }

        progress.SolutionRevealed = true;
        await db.SaveChangesAsync(cancellationToken);
        return GameResult.Ok(outcome);
    }

    public Task<SubmissionResult> SubmitAsync(string slug, string code, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(code);
        var challenge = ChallengeCatalog.Find(slug) ?? throw new KeyNotFoundException($"Challenge '{slug}' does not exist.");
        return SubmitAsync(slug, new Dictionary<string, string> { [challenge.FileName] = code }, cancellationToken);
    }

    public Task<RunOutcome> TryAsync(string slug, IReadOnlyDictionary<string, string> files, string input, CancellationToken cancellationToken = default)
    {
        var challenge = ChallengeCatalog.Find(slug) ?? throw new KeyNotFoundException($"Challenge '{slug}' does not exist.");
        return runner.RunAsync(challenge.Language, challenge.Program(files), [input], cancellationToken);
    }

    public async Task<SubmissionResult> SubmitAsync(string slug, IReadOnlyDictionary<string, string> files, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(files);
        var challenge = ChallengeCatalog.Find(slug) ?? throw new KeyNotFoundException($"Challenge '{slug}' does not exist.");
        var program = challenge.Program(files);
        var code = program[0].Content;

        await using (var check = await dbFactory.CreateDbContextAsync(cancellationToken))
        {
            var hero = await RewardEngine.LoadLearnerAsync(check, cancellationToken, tracking: false);
            if (!await WorldService.IsOpenAsync(check, hero.Id, slug, cancellationToken)) { throw new InvalidOperationException($"Task '{slug}' isn't open yet."); }
        }

        var outcome = await runner.RunAsync(challenge.Language, program, [.. challenge.Tests.Select(t => t.Input)], cancellationToken);
        // Stop ends the program, never the saving: once it has run, the result is kept whole.
        cancellationToken = CancellationToken.None;
        var tests = challenge.Tests.Select((test, i) =>
        {
            var run = i < outcome.Runs.Count ? outcome.Runs[i] : null;
            var actual = run?.Stdout ?? "";
            var passed = run is { Status: RunStatus.Success } && ChallengeRules.OutputMatches(test.ExpectedOutput, actual);
            return new TestResultView(
                i + 1, test.Hidden,
                test.Hidden ? null : test.Input,
                test.Hidden ? null : test.ExpectedOutput,
                test.Hidden && !passed ? "" : actual,
                passed,
                run?.Status ?? (outcome.Status == RunStatus.TimedOut ? RunStatus.NotRun : outcome.Status),
                run?.Stderr ?? "");
        }).ToList();
        var allPassed = outcome.Runs.Count == challenge.Tests.Count && tests.All(t => t.Passed);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken);
        var progress = await GetOrAddProgressAsync(db, learner.Id, slug, cancellationToken);
        var game = new GameOutcome();
        var firstClear = false;

        if (outcome.Status != RunStatus.Unavailable)
        {
            AttemptLog.Add(db, learner.Id, AttemptKind.CodeTask, slug, allPassed, time, code);
            await db.SaveChangesAsync(cancellationToken);
        }

        if (outcome.Status == RunStatus.Unavailable)
        {
            // Not the learner's fault: don't count it as a try.
        }
        else if (!allPassed)
        {
            // Tries are how hard the task was to pass; breaking it afterwards doesn't count.
            if (progress.CompletedAtUtc is null) { progress.FailedSubmissions++; }
            await db.SaveChangesAsync(cancellationToken);
        }
        else if (progress.CompletedAtUtc is null)
        {
            firstClear = true;
            var now = time.GetUtcNow().UtcDateTime;
            var today = LearnerClock.Today(time);
            var xp = progress.SolutionRevealed ? 0 : RewardRules.WithClassBonus(challenge.XpReward, HeroClasses.IsHomeTrack(learner.Class, challenge.TrackSlug));

            progress.CompletedAtUtc = now;
            progress.XpEarned = xp;
            RewardEngine.Grant(db, learner, xp, xp / 5, RewardSource.Challenge, T(slug.StartsWith(CodeProject.Prefix, StringComparison.Ordinal) ? "Project step: {0}" : WorldTasks.Find(slug) is not null ? "Quest: {0}" : LessonExerciseCatalog.Find(slug) is null ? "Challenge: {0}" : "Code task: {0}", TaskTranslations.Localize(challenge).Title), now, game,
                gems: progress.SolutionRevealed ? 0 : GemRules.CodeTaskGems, sourceKey: RewardKeys.Challenge(slug));
            RewardEngine.RecordActivity(learner, today, game);
            await RewardEngine.SaveAndAwardAchievementsAsync(db, learner, today, now, game, cancellationToken);
            await WorldService.AddDiscoveriesAsync(db, learner.Id, challenge.TrackSlug, now, game, cancellationToken);
        }

        return new SubmissionResult(
            allPassed, outcome.Status, outcome.Message, outcome.Compilation, tests,
            firstClear, progress.FailedSubmissions, CanRevealSolution(progress), game);
    }

    private static bool CanRevealSolution(ChallengeProgress? progress) =>
        progress is not null && (progress.FailedSubmissions >= ChallengeRules.FailuresBeforeSolution || progress.CompletedAtUtc is not null);

    private static Task<ChallengeProgress?> FindProgressAsync(CodeQuestDbContext db, int learnerId, string slug, CancellationToken ct) =>
        db.ChallengeProgress.AsNoTracking().SingleOrDefaultAsync(p => p.LearnerId == learnerId && p.ChallengeSlug == slug, ct);

    private static async Task<ChallengeProgress> GetOrAddProgressAsync(CodeQuestDbContext db, int learnerId, string slug, CancellationToken ct)
    {
        var progress = await db.ChallengeProgress.SingleOrDefaultAsync(p => p.LearnerId == learnerId && p.ChallengeSlug == slug, ct);
        if (progress is null)
        {
            progress = new ChallengeProgress { LearnerId = learnerId, ChallengeSlug = slug };
            db.ChallengeProgress.Add(progress);
        }

        return progress;
    }

    private static ChallengeSummaryView Summary(Challenge c, Track track, bool completed, int order) =>
        new(c.Slug, TaskTranslations.Localize(c).Title, c.Language, track.Slug, T(track.Name), track.AccentColor, c.Difficulty, c.XpReward, completed, order);

    private static int IndexOf(Challenge challenge)
    {
        for (var i = 0; i < ChallengeCatalog.All.Count; i++)
        {
            if (ChallengeCatalog.All[i] == challenge) { return i; }
        }

        return -1;
    }

    private static ChallengeView ToView(Challenge challenge, Track track, ChallengeProgress? progress, bool homeTrack)
    {
        var text = TaskTranslations.Localize(challenge);
        var showSolution = progress?.SolutionRevealed == true || progress?.CompletedAtUtc is not null;
        return new ChallengeView(
            Summary(challenge, track, progress?.CompletedAtUtc is not null, IndexOf(challenge)),
            LessonContentParser.RenderBlock(text.Description),
            challenge.StarterCode,
            [.. challenge.Tests.Where(t => !t.Hidden)],
            challenge.Tests.Count(t => t.Hidden),
            [.. text.Hints.Take(progress?.HintsRevealed ?? 0).Select(LessonContentParser.RenderInline)],
            challenge.Hints.Count,
            progress?.FailedSubmissions ?? 0,
            CanRevealSolution(progress),
            showSolution ? challenge.Solution : null,
            homeTrack,
            challenge.Pieces)
        {
            FileName = challenge.FileName,
            Files = [.. challenge.Files.Where(f => !f.Hidden).Select(f => showSolution ? f : f with { Solution = f.Solution is null ? null : "" })],
        };
    }
}
