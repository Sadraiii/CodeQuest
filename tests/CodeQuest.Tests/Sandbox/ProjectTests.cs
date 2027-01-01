using CodeQuest.Core.Coding;
using CodeQuest.Core.Game;
using CodeQuest.Infrastructure.Content.Challenges;
using CodeQuest.Infrastructure.Content.Exercises;
using CodeQuest.Sandbox;
using Microsoft.Extensions.Options;

namespace CodeQuest.Tests.Sandbox;

public class ProjectTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    // The web languages run in a browser: tools/runner-tests/web checks their steps.
    public static TheoryData<string> AllSteps() => [.. ProjectCatalog.All.SelectMany(p => p.Steps).Where(s => !s.Language.IsWeb()).Select(s => s.Slug)];

    [Fact]
    public void Every_region_that_runs_code_has_one_project_of_several_steps()
    {
        var regions = LessonExerciseCatalog.All.Select(c => c.TrackSlug).Distinct().Order();
        Assert.Equal(regions, ProjectCatalog.All.Select(p => p.TrackSlug).Order());
        Assert.All(ProjectCatalog.All, project =>
        {
            Assert.InRange(project.Steps.Count, 3, 6);
            Assert.All(project.Steps, step =>
            {
                Assert.Contains(step.Tests, t => !t.Hidden);
                Assert.Contains(step.Tests, t => t.Hidden);
                Assert.Same(step, ChallengeCatalog.Find(step.Slug));
            });
        });
    }

    [Fact]
    public async Task The_code_that_passed_a_step_is_where_the_next_one_starts()
    {
        await using var db = await TestSupport.TestDatabase.CreateAsync(demoProgress: false, TimeProvider.System);
        var service = db.Get<IChallengeService>();
        var steps = ProjectCatalog.Find("guild-ledger")!.Steps;
        Assert.Null(await service.GetChallengeAsync(steps[1].Slug, Ct));

        var mine = "# mine\n" + steps[0].Solution;
        var submitted = await service.SubmitAsync(steps[0].Slug, mine, Ct);

        Assert.True(submitted.Passed, submitted.Message);
        Assert.Equal(mine, (await service.GetChallengeAsync(steps[1].Slug, Ct))!.StarterCode);
    }


    [Fact]
    public async Task The_portfolio_holds_finished_projects_only_and_says_it_proves_nothing()
    {
        await using var db = await TestSupport.TestDatabase.CreateAsync(demoProgress: false, TimeProvider.System);
        var service = db.Get<IChallengeService>();
        var records = db.Get<IRecordsService>();
        var steps = ProjectCatalog.Find("guild-ledger")!.Steps;
        foreach (var step in steps.SkipLast(1)) { await service.SubmitAsync(step.Slug, step.Solution, Ct); }
        Assert.Null(await records.GetPortfolioAsync(Ct));

        await service.SubmitAsync(steps[^1].Slug, "# <mine>\n" + steps[^1].Solution, Ct);
        var page = System.Text.Encoding.UTF8.GetString((await records.GetPortfolioAsync(Ct))!);

        Assert.Contains("The guild ledger", page, StringComparison.Ordinal);
        Assert.Contains("# &lt;mine&gt;", page, StringComparison.Ordinal);
        Assert.Contains("not proof of who wrote the code", page, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(2027, 5, 5, true)]
    [InlineData(2027, 4, 5, false)]
    [InlineData(2026, 5, 5, false)]
    public void A_certificate_is_with_code_when_every_task_was_passed_and_it_is_new(int year, int passed, int lessons, bool expected) =>
        Assert.Equal(expected, CertificateRules.WithCode(new DateTime(year, 2, 1, 0, 0, 0, DateTimeKind.Utc), passed, lessons));

    // A later step starts from the solution before it, so this also checks that each step asks for something new.
    [Theory]
    [MemberData(nameof(AllSteps))]
    public async Task Every_steps_solution_passes_and_its_start_does_not(string slug)
    {
        var step = ChallengeCatalog.Find(slug)!;
        using var runner = new CodeRunner(Options.Create(new SandboxOptions()));
        var runtime = (await runner.GetRuntimesAsync(Ct)).Single(r => r.Language == step.Language);
        Assert.SkipUnless(runtime.Available, runtime.Description);

        Assert.True(await PassesAsync(runner, step, step.Solution), "The solution fails.");
        Assert.False(await PassesAsync(runner, step, step.StarterCode), "The starting code already passes.");
    }

    private static async Task<bool> PassesAsync(CodeRunner runner, Challenge step, string code)
    {
        var outcome = await runner.RunAsync(step.Language, step.Program(new Dictionary<string, string> { [step.FileName] = code }), [.. step.Tests.Select(t => t.Input)], Ct);
        return outcome.Runs.Count == step.Tests.Count
            && outcome.Runs.Zip(step.Tests).All(p => p.First.Succeeded && ChallengeRules.OutputMatches(p.Second.ExpectedOutput, p.First.Stdout));
    }
}
