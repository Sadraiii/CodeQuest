using CodeQuest.Infrastructure.Content;
using CodeQuest.Tests.TestSupport;

namespace CodeQuest.Tests.Localization;

public class DanishLessonTests
{
    private readonly EmbeddedLessonContentProvider provider = new();

    [Fact]
    public void Danish_notes_have_the_same_steps_and_checks_as_the_English_ones()
    {
        Assert.All(provider.Danish, entry =>
        {
            Assert.True(provider.All.TryGetValue(entry.Key, out var english), $"{entry.Key}.da.md has no English lesson next to it.");
            Assert.Equal(english.Steps.Count, entry.Value.Steps.Count);
            Assert.All(entry.Value.Steps.Zip(english.Steps), pair =>
            {
                Assert.Equal(pair.Second.Check?.Options.Count, pair.First.Check?.Options.Count);
                Assert.Equal(pair.Second.Check?.CorrectIndex, pair.First.Check?.CorrectIndex);
                Assert.Equal(pair.Second.Check?.Pieces?.Answers.Count, pair.First.Check?.Pieces?.Answers.Count);
            });
        });
    }

    [Fact]
    public void Lessons_come_in_the_chosen_language_and_fall_back_to_English()
    {
        foreach (var (key, english) in provider.All)
        {
            var (track, lesson) = (key.Split('/')[0], key.Split('/')[1]);

            using (new UseLanguage("en")) { Assert.Same(english, provider.Find(track, lesson)); }
            using (new UseLanguage("da")) { Assert.Same(provider.Danish.GetValueOrDefault(key) ?? english, provider.Find(track, lesson)); }
        }
    }
}
