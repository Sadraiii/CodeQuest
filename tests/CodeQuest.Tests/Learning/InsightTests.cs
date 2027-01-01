using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.Learning;
using CodeQuest.Core.Tracks;
using CodeQuest.Tests.TestSupport;

namespace CodeQuest.Tests.Learning;

public class InsightTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly FixedTimeProvider time = new(new DateTimeOffset(2026, 12, 31, 12, 0, 0, TimeSpan.Zero));

    [Fact]
    public void Mastery_needs_a_few_answers_and_weighs_the_latest_most()
    {
        Assert.Null(MasteryRules.For([false, false], null, 0, false).Score);

        var learnt = MasteryRules.For([false, false, false, true, true, true], null, 0, false);
        var forgotten = MasteryRules.For([true, true, true, false, false, false], null, 0, false);
        Assert.True(learnt.Score > forgotten.Score);
        Assert.Equal(3, learnt.Wrong);
    }

    [Fact]
    public void Time_away_makes_a_lesson_due_but_never_lowers_it()
    {
        var fresh = MasteryRules.For([true, true, true], true, 0, false);
        var old = MasteryRules.For([true, true, true], true, 400, false);

        Assert.Equal(fresh.Score, old.Score);
        Assert.False(fresh.Due);
        Assert.True(old.Due);
        Assert.Equal(Mastery.Strong, old.Level);
    }

    [Fact]
    public void An_unpassed_code_task_counts_against_the_score()
    {
        Assert.Equal(0.75, MasteryRules.For([true, true, true], false, 0, false).Score!.Value, 3);
        Assert.Equal(1, MasteryRules.For([true, true, true], true, 0, false).Score!.Value, 3);
    }

    [Fact]
    public void Retention_waits_for_four_weeks_of_answers()
    {
        var today = new DateOnly(2027, 2, 1);
        Assert.Empty(RetentionRules.Build(today.AddDays(-27), [(today, true)], today));

        var weeks = RetentionRules.Build(today.AddDays(-28), [(today, true), (today, false)], today);
        Assert.Equal(5, weeks.Count);
        Assert.Equal(50, weeks[^1].Percent);
    }

    [Fact]
    public void Spacing_follows_the_hit_rate_once_there_is_enough_to_go_on()
    {
        Assert.Equal(1, ReviewRules.Pace(9, 0));
        Assert.Equal(1.3, ReviewRules.Pace(10, 9));
        Assert.Equal(1, ReviewRules.Pace(10, 8));
        Assert.Equal(0.7, ReviewRules.Pace(10, 6));
        Assert.Equal(1, ReviewRules.Days(1, 1.3));
        Assert.Equal(39, ReviewRules.Days(5, 1.3));
        Assert.Equal(2, ReviewRules.Days(2, 0.7));
    }

    [Fact]
    public void The_level_check_stops_at_two_misses_and_starts_at_the_first()
    {
        Assert.False(LevelCheckRules.IsOver([true, false, true], 10));
        Assert.True(LevelCheckRules.IsOver([true, false, false], 10));
        Assert.Equal(1, LevelCheckRules.StartAt([true, false, false], 12));
        Assert.Equal(10, LevelCheckRules.StartAt([.. Enumerable.Repeat(true, 10)], 12));
        Assert.Equal(2, LevelCheckRules.StartAt([true, true, true], 3));
    }

    [Fact]
    public async Task A_wrong_answer_shows_up_as_a_weak_lesson_and_a_mistake()
    {
        await using var app = await TestDatabase.CreateAsync(demoProgress: false, time);
        var learning = app.Get<ILearningService>();
        var lesson = (await learning.GetLessonAsync("python", "hello-python", Ct))!;
        var step = lesson.Steps.ToList().FindIndex(s => s.Check is not null);
        var check = lesson.Steps[step].Check!;
        var wrong = check.CorrectIndex == 0 ? 1 : 0;

        for (var i = 0; i < 3; i++) { await learning.RecordQuickCheckAsync(lesson.Trial.Lesson.Id, step, false, wrong, Ct); }

        var insights = app.Get<IInsightsService>();
        var before = await insights.GetAsync(Ct);
        Assert.Equal("hello-python", Assert.Single(before.Weak).LessonSlug);
        Assert.Empty(before.Mistakes); // the question isn't answered yet, so its answer isn't given away

        await learning.RecordQuickCheckAsync(lesson.Trial.Lesson.Id, step, true, check.CorrectIndex, Ct);
        var mistake = Assert.Single((await insights.GetAsync(Ct)).Mistakes);
        Assert.Equal(check.Options[wrong], mistake.Given);
        Assert.Equal(check.Options[check.CorrectIndex], mistake.Right);
        Assert.Equal(step, mistake.Step);
    }

    [Fact]
    public async Task A_level_check_opens_lessons_and_pays_nothing()
    {
        await using var app = await TestDatabase.CreateAsync(demoProgress: false, time);
        var insights = app.Get<IInsightsService>();
        var check = (await insights.GetLevelCheckAsync("python", Ct))!;
        var third = check.Lessons[2].Slug;
        var tracks = app.Get<ITrackService>();
        var game = app.Get<IGameService>();
        var xp = (await app.Get<CodeQuest.Core.Dashboard.IDashboardService>().GetSnapshotAsync(Ct)).Hero.TotalXp;

        await insights.OpenUpToAsync("python", third, Ct);

        var lessons = (await tracks.GetTracksAsync(Ct)).Single(t => t.Progress.Slug == "python").Lessons;
        Assert.Equal([true, true, true, false], lessons.Take(4).Select(l => l.IsOpen));
        Assert.True(lessons[2].IsNext);
        Assert.DoesNotContain(lessons, l => l.IsCompleted);
        Assert.False((await game.GetLessonTrialAsync("python", third, Ct))!.IsLocked);
        Assert.True((await game.GetLessonTrialAsync("python", check.Lessons[3].Slug, Ct))!.IsLocked);
        var snapshot = await app.Get<CodeQuest.Core.Dashboard.IDashboardService>().GetSnapshotAsync(Ct);
        Assert.Equal(xp, snapshot.Hero.TotalXp);
    }

    [Fact]
    public async Task A_worse_retake_locks_nothing_and_a_better_one_opens_more()
    {
        await using var app = await TestDatabase.CreateAsync(demoProgress: false, time);
        var insights = app.Get<IInsightsService>();
        var lessons = (await insights.GetLevelCheckAsync("python", Ct))!.Lessons;

        async Task<int> OpenAfterAsync(int index)
        {
            await insights.OpenUpToAsync("python", lessons[index].Slug, Ct);
            return (await app.Get<ITrackService>().GetTracksAsync(Ct)).Single(t => t.Progress.Slug == "python").Lessons.Count(l => l.IsOpen);
        }

        Assert.Equal(4, await OpenAfterAsync(3));
        Assert.Equal(4, await OpenAfterAsync(1));
        Assert.Equal(6, await OpenAfterAsync(5));
    }
}
