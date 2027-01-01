using CodeQuest.Core.Coding;
using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.Learning;
using CodeQuest.Core.Localization;
using CodeQuest.Core.World;
using CodeQuest.Infrastructure.Content.Challenges;
using CodeQuest.Infrastructure.Content.Exercises;
using CodeQuest.Infrastructure.Content.World;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Tests.Infrastructure;

/// <summary>The bigger world: characters with side quests, finds, secret rooms and the second bosses.</summary>
public class WorldTests
{
    private static readonly DateTimeOffset Start = new(2026, 11, 30, 15, 0, 0, TimeSpan.Zero);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    // The web languages run in a browser: tools/runner-tests/web checks their tasks.
    public static TheoryData<string> AllTasks() => [.. WorldTasks.All.Where(c => !c.Language.IsWeb()).Select(c => c.Slug)];

    public static TheoryData<string> AllRegions() => [.. WorldMap.All.Select(r => r.TrackSlug)];

    private static async Task<TestDatabase> NewHeroAsync()
    {
        var db = await TestDatabase.CreateAsync(demoProgress: false, new FixedTimeProvider(Start));
        Assert.True((await db.Get<IHeroService>().CreateHeroAsync("Ada", HeroClass.SharpKnight, Ct)).Success);
        return db;
    }

    /// <summary>Writes progress from before today straight into the database, one minute apart.</summary>
    private static async Task PastAsync(TestDatabase db, string track, int lessons = 0, int tasks = 0, string[]? beaten = null, int xp = 10)
    {
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        var learner = await context.Learners.SingleAsync(Ct);
        var at = Start.UtcDateTime.AddDays(-1);
        foreach (var lesson in await context.Lessons.Where(l => l.Track!.Slug == track).OrderBy(l => l.Order).Take(lessons).ToListAsync(Ct))
        {
            context.LessonCompletions.Add(new LessonCompletion { LearnerId = learner.Id, LessonId = lesson.Id, CompletedAtUtc = at = at.AddMinutes(1), XpEarned = 1 });
        }

        // A theory region has no code tasks but the character's.
        var solved = TheoryRegions.Contains(track) ? WorldTasks.All : LessonExerciseCatalog.All;
        foreach (var task in solved.Where(c => c.TrackSlug == track).Take(Math.Min(tasks, WorldMap.TasksFor(track))))
        {
            context.ChallengeProgress.Add(new ChallengeProgress { LearnerId = learner.Id, ChallengeSlug = task.Slug, CompletedAtUtc = at = at.AddMinutes(1), XpEarned = xp });
        }

        foreach (var slug in beaten ?? [])
        {
            context.BossVictories.Add(new BossVictory { LearnerId = learner.Id, BossId = (await context.Bosses.SingleAsync(b => b.Slug == slug, Ct)).Id, DefeatedAtUtc = at = at.AddMinutes(1), HeartsLeft = 1 });
        }

        await context.SaveChangesAsync(Ct);
    }

    private static async Task<RegionWorldView> RegionAsync(TestDatabase db, string track) => (await db.Get<IWorldService>().GetRegionAsync(track, Ct))!;

    [Fact]
    public void Every_region_is_complete_and_translated()
    {
        var bosses = GameContentSeed.CreateBosses();
        Assert.All(WorldMap.All, region =>
        {
            Assert.Equal(region.Quests.Select(q => WorldMap.TaskSlug(region.TrackSlug, q.Slug)).Append(WorldMap.TaskSlug(region.TrackSlug, WorldMap.Secret)),
                WorldTasks.All.Where(t => t.TrackSlug == region.TrackSlug).Select(t => t.Slug));
            Assert.Equal(6, region.Finds.Count);
            Assert.Equal(4, region.Jars.Count);
            Assert.Equal(2, region.Scrap.Count);
            var lessons = CurriculumSeed.CreateTracks().Single(t => t.Slug == region.TrackSlug).Lessons.Count;
            Assert.All(region.Quests, q => Assert.InRange(q.AfterLessons, 1, lessons));
            Assert.True((TheoryRegions.Contains(region.TrackSlug) ? region.Quests.Count : LessonExerciseCatalog.All.Count(c => c.TrackSlug == region.TrackSlug)) > WorldMap.TasksFor(region.TrackSlug));

            var second = bosses.Single(b => b.Boss.Slug == region.DeepBossSlug);
            Assert.Equal(region.TrackSlug, second.TrackSlug);
            Assert.InRange(second.Boss.UnlockAfterLessons, MapAreas.Split(region.TrackSlug, [.. Enumerable.Range(0, lessons)], i => $"{i}").Region.Count / 2, lessons);

            string[] texts = [region.Place, region.Greeting, region.SecretText, .. region.Quests.Select(q => q.Teaser), .. region.Finds.SelectMany(f => new[] { f.Name, f.Text })];
            Assert.All(texts, text => Assert.True(Danish.Find(text) is not null, $"Add to Danish.World.cs: {text}"));
        });
        // One boss guards each region; any other must be a second one, or certificates could ask for the wrong boss.
        Assert.All(bosses.Where(b => !WorldMap.IsDeepBoss(b.Boss.Slug)).GroupBy(b => b.TrackSlug), g => Assert.Single(g));
    }

    [Fact]
    public void Tasks_are_well_formed()
    {
        Assert.Equal(WorldTasks.All.Count, WorldTasks.All.Select(c => c.Slug).Distinct().Count());
        Assert.All(WorldTasks.All, c =>
        {
            Assert.InRange(c.Tests.Count, 3, 8);
            Assert.Contains(c.Tests, t => !t.Hidden);
            Assert.Contains(c.Tests, t => t.Hidden);
            Assert.InRange(c.Hints.Count, 2, 3);
            Assert.Same(c, ChallengeCatalog.Find(c.Slug));
        });
    }

    [Theory]
    [InlineData("python", "one-egg", "lists-and-tuples")]
    [InlineData("python", "two-names", "lists-and-tuples")]
    [InlineData("python", "left-open", "context-managers-and-files")]
    [InlineData("csharp", "ask-later", "linq")]
    [InlineData("csharp", "first-or-nothing", "linq")]
    [InlineData("csharp", "group-photo", "linq")]
    [InlineData("blazor", "who-moved", "component-communication")]
    [InlineData("rest-apis", "page-two", "pagination-and-versioning")]
    [InlineData("cybersecurity", "pinch-of-salt", "authentication")]
    [InlineData("machine-learning", "one-lap", "gradient-descent")]
    [InlineData("machine-learning", "stop-in-time", "overfitting")]
    [InlineData("networking", "round-and-round", "routing")]
    [InlineData("networking", "yesterdays-page", "dns")]
    [InlineData("git-docker-cloud", "both-changed", "merging-and-conflicts")]
    [InlineData("git-docker-cloud", "start-from-where", "dockerfiles")]
    [InlineData("architecture", "leaning-rooms", "coupling-and-cohesion")]
    [InlineData("architecture", "wrong-way-up", "layers")]
    [InlineData("architecture", "when-one-falls", "designing-for-failure")]
    [InlineData("sql", "at-least-at-most", "aggregates")]
    [InlineData("sql", "who-walked-friday", "outer-joins")]
    [InlineData("sql", "below-zero", "window-functions")]
    [InlineData("javascript", "take-a-number", "arrays")]
    [InlineData("javascript", "torn-receipts", "errors-and-json")]
    [InlineData("javascript", "ask-them-all", "promises-and-async")]
    [InlineData("html-css", "made-of-spaces", "lists-and-tables")]
    [InlineData("html-css", "three-beds", "flexbox")]
    [InlineData("html-css", "read-it-aloud", "accessibility")]
    [InlineData("react", "high-water", "state")]
    [InlineData("react", "ten-litres", "sharing-state")]
    [InlineData("react", "take-it-back", "reducers")]
    [InlineData("algorithms", "left-or-right", "searching")]
    [InlineData("algorithms", "write-it-down", "recursion")]
    public void A_side_quest_waits_for_the_lesson_that_teaches_it(string track, string quest, string lesson)
    {
        var lessons = CurriculumSeed.CreateTracks().Single(t => t.Slug == track).Lessons.OrderBy(l => l.Order).Select(l => l.Slug).ToList();
        var after = WorldMap.For(track)!.Quests.Single(q => q.Slug == quest).AfterLessons;

        Assert.Contains(lesson, lessons.Take(after));
    }

    [Theory]
    [MemberData(nameof(AllTasks))]
    public async Task Every_solution_passes_and_every_starter_fails(string slug)
    {
        await using var db = await NewHeroAsync();
        var task = WorldTasks.Find(slug)!;
        var runtime = (await db.Get<ICodeRunner>().GetRuntimesAsync(Ct)).Single(r => r.Language == task.Language);
        Assert.SkipUnless(runtime.Available, runtime.Description);
        await PastAsync(db, task.TrackSlug, lessons: 99, tasks: slug.EndsWith(WorldMap.Secret, StringComparison.Ordinal) ? WorldMap.TasksForSecret : 0);
        var service = db.Get<IChallengeService>();

        Assert.False((await service.SubmitAsync(slug, task.StarterCode, Ct)).Passed);

        var solution = await service.SubmitAsync(slug, task.Solution, Ct);
        Assert.True(solution.Passed, string.Join("\n", solution.Tests.Select(t => $"{t.Number}: {t.Status} '{t.Actual}' {t.Stderr}")) + "\n" + string.Join("\n", solution.Compilation.Select(d => d.ToString())));
        Assert.Contains(solution.Outcome.Events, e => e is ThingFound);
    }

    [Theory]
    [MemberData(nameof(AllRegions))]
    public async Task A_new_learner_finds_nothing_and_a_finished_one_finds_everything_once(string track)
    {
        await using var db = await NewHeroAsync();
        var before = await RegionAsync(db, track);
        Assert.Equal(0, before.FindsFound);
        Assert.False(before.Secret.IsFound);
        Assert.All(before.Quests, q => Assert.Equal(WorldTaskStatus.Locked, q.Status));

        var bosses = (await db.Get<IGameService>().GetBossesAsync(Ct)).Where(b => b.TrackSlug == track).Select(b => b.Slug).ToArray();
        Assert.Equal(2, bosses.Length);
        await PastAsync(db, track, lessons: 99, tasks: 5, beaten: bosses);

        var after = await RegionAsync(db, track);
        var theory = TheoryRegions.Contains(track); // its code tasks are side quests, and the fifth find needs one
        Assert.Equal([true, true, true, true, theory, true], after.Finds.Select(f => f.IsFound));
        Assert.True(after.Secret.IsFound);
        Assert.Equal(theory ? 1 : 3, after.Quests.Count(q => q.Status == WorldTaskStatus.Open));
    }

    [Fact]
    public async Task Closed_tasks_stay_closed_and_shown_solutions_do_not_open_the_secret_room()
    {
        await using var db = await NewHeroAsync();
        var service = db.Get<IChallengeService>();
        await PastAsync(db, "python", lessons: 2, tasks: WorldMap.TasksForSecret, xp: 0);

        foreach (var slug in new[] { "world.python.one-egg", "world.python.secret" })
        {
            Assert.Null(await service.GetChallengeAsync(slug, Ct));
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.SubmitAsync(slug, "print(1)", Ct));
        }
    }

    [Fact]
    public async Task The_third_lesson_turns_up_the_first_find_and_opens_the_first_quest()
    {
        await using var db = await NewHeroAsync();
        await PastAsync(db, "algorithms", lessons: 2);
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        var third = await context.Lessons.Include(l => l.Question).Where(l => l.Track!.Slug == "algorithms").OrderBy(l => l.Order).Skip(2).FirstAsync(Ct);

        var result = await db.Get<IGameService>().AnswerLessonAsync(third.Id, third.Question!.CorrectIndex, 0, Ct);

        Assert.Equal(WorldMap.For("algorithms")!.Finds[0].Slug, Assert.Single(result.Outcome.Events.OfType<ThingFound>()).Thing);
        Assert.NotNull(await db.Get<IChallengeService>().GetChallengeAsync("world.algorithms.left-or-right", Ct));
        Assert.Equal(1, (await RegionAsync(db, "algorithms")).QuestsOpen);
    }

    [Fact]
    public async Task The_second_boss_does_not_count_as_the_one_guarding_the_region()
    {
        await using var db = await NewHeroAsync();
        await PastAsync(db, "python", lessons: 99, beaten: ["the-default-toad"]);

        var certificate = (await db.Get<IRecordsService>().GetCertificatesAsync(Ct)).Single(c => c.TrackSlug == "python");
        Assert.False(certificate.BossDefeated);
        Assert.Null(certificate.EarnedOn);
        var quest = (await db.Get<IGameService>().GetQuestBoardAsync(Ct)).Single(q => q.Title == "Hydra hunt");
        Assert.False(quest.IsComplete);

        var battle = await db.Get<IGameService>().StartBattleAsync("the-default-toad", Ct);
        Assert.True(battle!.Boss.IsDeep);
        Assert.Equal(BossStatus.Defeated, battle.Boss.Status);
    }
}
