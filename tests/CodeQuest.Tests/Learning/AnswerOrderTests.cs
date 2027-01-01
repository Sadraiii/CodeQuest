using CodeQuest.Core.Learning;
using CodeQuest.Infrastructure.Content;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Tests.Learning;

public class AnswerOrderTests
{
    [Fact]
    public void Moves_the_right_answer_and_keeps_the_others_in_order()
    {
        for (var i = 0; i < 50; i++)
        {
            var (options, correct) = AnswerOrder.Arrange($"key-{i}", ["a", "RIGHT", "b", "c"], 1);

            Assert.Equal("RIGHT", options[correct]);
            Assert.Equal(["a", "b", "c"], options.Where(o => o != "RIGHT"));
            Assert.Equal(correct, AnswerOrder.Arrange($"key-{i}", ["a", "RIGHT", "b", "c"], 1).CorrectIndex);
        }
    }

    [Fact]
    public void Quick_checks_cannot_be_passed_by_always_picking_the_same_letter()
    {
        var places = new EmbeddedLessonContentProvider().All.Values.SelectMany(l => l.Steps).Select(s => s.Check).OfType<QuickCheck>().Where(c => c.Pieces is null).Select(c => c.CorrectIndex).ToList();

        AssertSpread(places);
    }

    [Fact]
    public async Task Trials_cannot_be_passed_by_always_picking_the_same_letter()
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: false, new FixedTimeProvider(DateTimeOffset.UnixEpoch));
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(TestContext.Current.CancellationToken);

        AssertSpread(await context.Questions.Select(q => q.CorrectIndex).ToListAsync(TestContext.Current.CancellationToken));
    }

    private static void AssertSpread(List<int> places)
    {
        var shares = Enumerable.Range(0, 4).Select(i => places.Count(p => p == i) / (double)places.Count).ToList();
        Assert.All(shares, share => Assert.InRange(share, 0.12, 0.4));
    }
}
