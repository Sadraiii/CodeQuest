using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.World;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Tests.Infrastructure;

public class DeeperMapTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("cybersecurity", 13, "hashes-and-signatures")]
    [InlineData("machine-learning", 12, "cross-validation")]
    public async Task A_certificate_does_not_need_the_deeper_map_and_the_second_boss_asks_about_it(string track, int regionLessons, string firstDeeper)
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: false, new FixedTimeProvider(new(2027, 1, 5, 12, 0, 0, TimeSpan.Zero)));
        Assert.True((await db.Get<IHeroService>().CreateHeroAsync("Ada", HeroClass.CodeMage, Ct)).Success);
        var game = db.Get<IGameService>();
        var bosses = (await game.GetBossesAsync(Ct)).Where(b => b.TrackSlug == track).ToList();
        var guard = bosses.Single(b => !b.IsDeep);

        var lessons = await LessonsAsync(db, track);
        Assert.Equal(regionLessons + 5, lessons.Count);
        Assert.Equal(firstDeeper, lessons[regionLessons].Slug);

        await ClearAsync(db, lessons.Take(regionLessons));
        var battle = (await game.StartBattleAsync(guard.Slug, Ct))!;
        var answers = new List<BattleAnswer>();
        foreach (var question in battle.Questions.Take(guard.Hp))
        {
            answers.Add(new BattleAnswer(question.Id, (await game.CheckAnswerAsync(question.Id, 0, Ct)).CorrectIndex));
        }

        Assert.Equal(BattleResult.Victory, (await game.FinishBattleAsync(guard.Slug, answers, Ct)).Result);
        var certificate = (await db.Get<IRecordsService>().GetCertificatesAsync(Ct)).Single(c => c.TrackSlug == track);
        Assert.True(certificate.Earned);
        Assert.Equal(regionLessons, certificate.LessonsCleared);

        await ClearAsync(db, lessons.Skip(regionLessons));
        Assert.Equal(certificate, (await db.Get<IRecordsService>().GetCertificatesAsync(Ct)).Single(c => c.TrackSlug == track));

        var deep = (await game.StartBattleAsync(bosses.Single(b => b.IsDeep).Slug, Ct))!;
        var deeperQuestions = lessons.Skip(regionLessons).Select(l => l.Question!.Id).ToHashSet();
        Assert.Contains(deep.Questions, q => deeperQuestions.Contains(q.Id));
        Assert.True(WorldMap.IsDeepBoss(deep.Boss.Slug));
    }

    private static async Task<List<Lesson>> LessonsAsync(TestDatabase db, string track)
    {
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        return await context.Lessons.Include(l => l.Question).Where(l => l.Track!.Slug == track).OrderBy(l => l.Order).ToListAsync(Ct);
    }

    private static async Task ClearAsync(TestDatabase db, IEnumerable<Lesson> lessons)
    {
        foreach (var lesson in lessons)
        {
            Assert.True((await db.Get<IGameService>().AnswerLessonAsync(lesson.Id, lesson.Question!.CorrectIndex, 0, Ct)).Correct);
        }
    }
}
