using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.Learning;
using CodeQuest.Core.Tracks;
using CodeQuest.Infrastructure.Content.Challenges;
using CodeQuest.Infrastructure.Content.Exercises;
using CodeQuest.Tests.TestSupport;

namespace CodeQuest.Tests.Sandbox;

public class LessonExerciseTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    // The web languages run in a browser: tools/runner-tests/web checks their tasks.
    public static TheoryData<string> AllTasks() => [.. LessonExerciseCatalog.All.Where(c => !c.Language.IsWeb()).Select(c => c.Slug)];

    private static async Task<TestDatabase> NewHeroAsync()
    {
        var db = await TestDatabase.CreateAsync(demoProgress: false, new FixedTimeProvider(new DateTimeOffset(2026, 11, 30, 15, 0, 0, TimeSpan.Zero)));
        Assert.True((await db.Get<IHeroService>().CreateHeroAsync("Ada", HeroClass.SharpKnight, Ct)).Success);
        return db;
    }

    [Fact]
    public async Task Every_lesson_has_exactly_one_code_task()
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: false, TimeProvider.System);
        var lessons = (await db.Get<ITrackService>().GetTracksAsync(Ct))
            .Where(t => !TheoryRegions.Contains(t.Progress.Slug))
            .SelectMany(t => t.Lessons.Select(l => LessonExerciseCatalog.SlugFor(l.Lesson.TrackSlug, l.Lesson.Slug)))
            .Order()
            .ToList();

        Assert.Equal(lessons, LessonExerciseCatalog.All.Select(c => c.Slug).Order());
    }

    [Fact]
    public void Code_tasks_are_well_formed_and_never_clash_with_forge_challenges()
    {
        Assert.Equal(LessonExerciseCatalog.All.Count, LessonExerciseCatalog.All.Select(c => c.Slug).Distinct().Count());
        Assert.DoesNotContain(LessonExerciseCatalog.All, c => ChallengeCatalog.All.Any(f => f.Slug == c.Slug));
        Assert.All(LessonExerciseCatalog.All, c =>
        {
            Assert.InRange(c.Tests.Count, 1, 8);
            Assert.Contains(c.Tests, t => !t.Hidden);
            // A task that reads input needs a hidden test too, so hard-coding the visible answer fails.
            if (c.Tests.Any(t => t.Input.Length > 0)) { Assert.Contains(c.Tests, t => t.Hidden); }
            Assert.NotEmpty(c.Hints);
            var expected = c.TrackSlug switch
            {
                "python" or "machine-learning" or "cybersecurity" or "algorithms" or "architecture" or "networking" or "sql" => [CodeLanguage.Python],
                "javascript" => [CodeLanguage.JavaScript, CodeLanguage.TypeScript],
                "html-css" => [CodeLanguage.Html],
                "react" => [CodeLanguage.React],
                _ => new[] { CodeLanguage.CSharp },
            };
            Assert.Contains(c.Language, expected);
            Assert.Same(c, ChallengeCatalog.Find(c.Slug));
        });
    }

    [Fact]
    public void Every_beginner_task_can_be_built_from_pieces_with_some_left_over()
    {
        var tasks = LessonExerciseCatalog.All.Where(c => c.Difficulty == Difficulty.Beginner).ToList();
        Assert.All(tasks, c =>
        {
            Assert.Equal(c.Solution, c.Pieces!.Compose(c.Pieces.Answers));
            Assert.Equal(c.Pieces.Bank.Count, c.Pieces.Bank.Distinct().Count());
            Assert.True(c.Pieces.Bank.Count > c.Pieces.Answers.Count);
        });
    }

    [Theory]
    [MemberData(nameof(AllTasks))]
    public async Task Every_solution_passes_and_every_starter_fails(string slug)
    {
        await using var db = await NewHeroAsync();
        var task = LessonExerciseCatalog.Find(slug)!;
        var runtime = (await db.Get<ICodeRunner>().GetRuntimesAsync(Ct)).Single(r => r.Language == task.Language);
        Assert.SkipUnless(runtime.Available, runtime.Description);
        var service = db.Get<IChallengeService>();

        var starter = await service.SubmitAsync(slug, task.StarterCode, Ct);
        Assert.False(starter.Passed);

        var solution = await service.SubmitAsync(slug, task.Solutions, Ct);
        Assert.True(solution.Passed, string.Join("\n", solution.Tests.Select(t => $"{t.Number}: {t.Status} '{t.Actual}' {t.Stderr}")) + "\n" + string.Join("\n", solution.Compilation.Select(d => d.ToString())));
    }
}
