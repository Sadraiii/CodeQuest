using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Infrastructure.Content.Challenges;
using CodeQuest.Infrastructure.Content.Exercises;
using CodeQuest.Tests.TestSupport;

namespace CodeQuest.Tests.Sandbox;

public class ChallengeTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<TestDatabase> NewHeroAsync(HeroClass heroClass = HeroClass.SharpKnight)
    {
        var db = await TestDatabase.CreateAsync(demoProgress: false, new FixedTimeProvider(new DateTimeOffset(2026, 11, 28, 15, 0, 0, TimeSpan.Zero)));
        Assert.True((await db.Get<IHeroService>().CreateHeroAsync("Ada", heroClass, Ct)).Success);
        return db;
    }

    // The web languages run in a browser: tools/runner-tests/web checks those.
    public static TheoryData<string> AllChallenges() => [.. ChallengeCatalog.All.Where(c => !c.Language.IsWeb()).Select(c => c.Slug)];

    private static async Task RequireRuntimeAsync(TestDatabase db, CodeLanguage language)
    {
        var runtime = (await db.Get<ICodeRunner>().GetRuntimesAsync(Ct)).Single(r => r.Language == language);
        Assert.SkipUnless(runtime.Available, runtime.Description);
    }

    [Fact]
    public void Challenges_are_well_formed()
    {
        Assert.Equal(ChallengeCatalog.All.Count, ChallengeCatalog.All.Select(c => c.Slug).Distinct().Count());
        Assert.All(ChallengeCatalog.All, c =>
        {
            Assert.InRange(c.Tests.Count, 2, 8);
            Assert.Contains(c.Tests, t => !t.Hidden);
            Assert.Contains(c.Tests, t => t.Hidden);
            Assert.NotEmpty(c.Hints);
            Assert.Contains(c.TrackSlug, (string[])["python", "csharp", "algorithms", "architecture", "blazor", "rest-apis",
                "cybersecurity", "machine-learning", "networking", "sql", "javascript", "html-css", "react"]);
        });
    }

    [Fact]
    public void Every_region_with_code_tasks_has_at_least_two_bug_hunts()
    {
        var hunts = ChallengeCatalog.All.Where(c => c.Slug.StartsWith(ChallengeSummaryView.BugHuntPrefix, StringComparison.Ordinal))
            .CountBy(c => c.TrackSlug).ToDictionary();

        Assert.All(LessonExerciseCatalog.All.Select(c => c.TrackSlug).Distinct(), track =>
            Assert.True(hunts.GetValueOrDefault(track) >= 2, $"{track} has fewer than two bug hunts."));
    }

    [Theory]
    [MemberData(nameof(AllChallenges))]
    public async Task Every_solution_passes_and_every_starter_fails(string slug)
    {
        await using var db = await NewHeroAsync();
        var challenge = ChallengeCatalog.Find(slug)!;
        await RequireRuntimeAsync(db, challenge.Language);
        var service = db.Get<IChallengeService>();

        var starter = await service.SubmitAsync(slug, challenge.StarterCode, Ct);
        Assert.False(starter.Passed);

        var solution = await service.SubmitAsync(slug, challenge.Solutions, Ct);
        Assert.True(solution.Passed, string.Join("\n", solution.Tests.Select(t => $"{t.Number}: {t.Status} '{t.Actual}' {t.Stderr}")));
    }

    [Fact]
    public async Task Passing_a_challenge_pays_once_with_the_class_bonus_and_counts_for_the_quest()
    {
        await using var db = await NewHeroAsync(HeroClass.SharpKnight);
        var service = db.Get<IChallengeService>();
        var challenge = ChallengeCatalog.Find("citadel-gate")!;

        var first = await service.SubmitAsync(challenge.Slug, challenge.Solution, Ct);
        Assert.True(first.FirstClear);
        Assert.Contains(first.Outcome.Events, e => e is RewardGained { Xp: 33, Gold: 6 });

        var again = await service.SubmitAsync(challenge.Slug, challenge.Solution, Ct);
        Assert.True(again.Passed);
        Assert.False(again.FirstClear);
        Assert.Empty(again.Outcome.Events);

        Assert.True((await service.GetChallengesAsync(Ct)).Single(c => c.Slug == challenge.Slug).IsCompleted);
        var quest = (await db.Get<IGameService>().GetQuestBoardAsync(Ct)).Single(q => q.Title == "Apprentice smith");
        Assert.Equal(1, quest.Progress);
    }

    [Fact]
    public async Task Hidden_tests_never_reveal_their_input_or_expected_output()
    {
        await using var db = await NewHeroAsync();
        var view = await db.Get<IChallengeService>().GetChallengeAsync("count-the-gold", Ct);
        var result = await db.Get<IChallengeService>().SubmitAsync("count-the-gold", "Console.WriteLine(\"nope\");", Ct);

        Assert.NotNull(view);
        Assert.DoesNotContain(view.VisibleTests, t => t.Hidden);
        var hidden = Assert.Single(result.Tests, t => t.Hidden);
        Assert.Null(hidden.Input);
        Assert.Null(hidden.Expected);
        Assert.Equal("", hidden.Actual);
    }

    [Fact]
    public async Task Compile_errors_count_as_a_try_and_come_back_as_diagnostics()
    {
        await using var db = await NewHeroAsync();

        var result = await db.Get<IChallengeService>().SubmitAsync("quest-grade", "var x = ;", Ct);

        Assert.False(result.Passed);
        Assert.Equal(RunStatus.CompileError, result.Status);
        Assert.NotEmpty(result.Compilation);
        Assert.Equal(1, result.FailedSubmissions);
    }

    [Fact]
    public async Task A_stopped_submission_is_not_a_try()
    {
        await using var db = await NewHeroAsync();
        var service = db.Get<IChallengeService>();
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(Ct);
        stop.CancelAfter(TimeSpan.FromMilliseconds(500));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => service.SubmitAsync("quest-grade", "while (true) { }", stop.Token));

        var after = await service.SubmitAsync("quest-grade", "var x = ;", Ct);
        Assert.Equal(1, after.FailedSubmissions);
    }

    [Fact]
    public async Task Hints_come_one_at_a_time_and_the_solution_waits_for_real_tries()
    {
        await using var db = await NewHeroAsync();
        var service = db.Get<IChallengeService>();
        const string slug = "quest-grade";
        var challenge = ChallengeCatalog.Find(slug)!;

        Assert.Contains("switch expression", await service.RevealHintAsync(slug, Ct), StringComparison.Ordinal);
        Assert.Single((await service.GetChallengeAsync(slug, Ct))!.RevealedHints);

        Assert.False((await service.RevealSolutionAsync(slug, cancellationToken: Ct)).Success);
        await service.SubmitAsync(slug, challenge.StarterCode, Ct);
        await service.SubmitAsync(slug, challenge.StarterCode, Ct);
        Assert.True((await service.RevealSolutionAsync(slug, cancellationToken: Ct)).Success);
        Assert.Equal(challenge.Solution, (await service.GetChallengeAsync(slug, Ct))!.Solution);

        // Passing after seeing the solution counts as cleared, but pays nothing.
        var pass = await service.SubmitAsync(slug, challenge.Solutions, Ct);
        Assert.True(pass.FirstClear);
        Assert.DoesNotContain(pass.Outcome.Events, e => e is RewardGained);
    }

    [Theory]
    [InlineData("a\nb", "a\nb\n")]
    [InlineData("a\nb", "a  \r\nb\r\n\r\n")]
    public void Output_comparison_ignores_trailing_whitespace_and_line_endings(string expected, string actual) =>
        Assert.True(ChallengeRules.OutputMatches(expected, actual));

    [Theory]
    [InlineData("a\nb", "a\n b")]
    [InlineData("Total: 6", "total: 6")]
    public void Output_comparison_is_otherwise_exact(string expected, string actual) =>
        Assert.False(ChallengeRules.OutputMatches(expected, actual));
}
