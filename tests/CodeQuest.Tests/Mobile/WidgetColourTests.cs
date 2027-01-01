using System.Text.RegularExpressions;
using CodeQuest.Core.Tracks;
using CodeQuest.Tests.TestSupport;

namespace CodeQuest.Tests.Mobile;

/// <summary>
/// The widgets are Swift, so nothing else notices a region without colours. After adding one, add its case
/// in Theme.swift and run tools/mobile/render_widget_assets.py.
/// </summary>
public class WidgetColourTests
{
    [Fact]
    public async Task Every_region_has_a_widget_colour_case_and_both_colour_sets()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "CodeQuest.slnx")))
        {
            root = root.Parent;
        }

        Assert.NotNull(root);
        var widgets = Path.Combine(root.FullName, "src", "CodeQuest.Widgets");
        var theme = await File.ReadAllTextAsync(Path.Combine(widgets, "Shared", "Theme.swift"), TestContext.Current.CancellationToken);
        var cases = Regex.Matches(theme, """case "([a-z-]+)": return "(\w+)" """.TrimEnd()).ToDictionary(m => m.Groups[1].Value, m => m.Groups[2].Value);
        var fallback = Regex.Match(theme, """default: return "(\w+)" """.TrimEnd()).Groups[1].Value;

        await using var db = await TestDatabase.CreateAsync(demoProgress: false, TimeProvider.System);
        var tracks = await db.Get<ITrackService>().GetTracksAsync(TestContext.Current.CancellationToken);

        Assert.All(tracks, track =>
        {
            var slug = track.Lessons[0].Lesson.TrackSlug;
            // Python is the Swift switch's default, so it alone has no case of its own.
            var name = slug == "python" ? fallback : cases.GetValueOrDefault(slug);
            Assert.True(name is not null, $"Theme.swift has no case for {slug}");
            foreach (var set in new[] { $"Sky{name}", $"SkyInk{name}" })
            {
                var file = Path.Combine(widgets, "Resources", "Assets.xcassets", $"{set}.colorset", "Contents.json");
                Assert.True(File.Exists(file), $"{slug} is missing {set}.colorset");
            }
        });
    }
}
