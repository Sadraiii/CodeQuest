using Bunit;
using CodeQuest.Web.Components.Shared;

namespace CodeQuest.Tests.Web;

public class ComponentTests : BunitContext
{
    [Theory]
    [InlineData(0.5, "50")]
    [InlineData(1.7, "100")]
    [InlineData(-1, "0")]
    public void ProgressBar_clamps_and_reports_percent(double value, string expected)
    {
        var cut = Render<ProgressBar>(p => p.Add(c => c.Value, value).Add(c => c.Label, "XP"));

        var bar = cut.Find("[role=progressbar]");
        Assert.Equal(expected, bar.GetAttribute("aria-valuenow"));
        Assert.Contains($"--progress: {expected}%", bar.GetAttribute("style"), StringComparison.Ordinal);
    }

    [Fact]
    public void Icon_falls_back_for_unknown_names()
    {
        var cut = Render<Icon>(p => p.Add(c => c.Name, "does-not-exist"));

        Assert.Single(cut.FindAll("path"));
        Assert.Equal("true", cut.Find("svg").GetAttribute("aria-hidden"));
    }

    [Theory]
    [InlineData("python", "Py")]
    [InlineData("csharp", "C#")]
    [InlineData("rest-apis", "{ }")]
    public void TrackBadge_shows_monogram(string slug, string monogram)
    {
        var cut = Render<TrackBadge>(p => p.Add(c => c.Slug, slug).Add(c => c.AccentColor, "#fff"));

        Assert.Equal(monogram, cut.Find(".track-badge").TextContent);
    }
}

public class ToastServiceTests
{
    [Fact]
    public void Turns_game_events_into_toasts()
    {
        var service = new CodeQuest.Web.Game.ToastService();
        var outcome = new CodeQuest.Core.Game.GameOutcome();
        outcome.Add(new CodeQuest.Core.Game.RewardGained(55, 16, "Cleared Loops"));
        outcome.Add(new CodeQuest.Core.Game.LeveledUp(6, "Adept"));
        outcome.Add(new CodeQuest.Core.Game.LootDropped("Hydra Tamer", CodeQuest.Core.Entities.ItemKind.Title, CodeQuest.Core.Entities.Rarity.Epic));

        service.Show(outcome);

        Assert.Collection(service.Toasts,
            t => Assert.Equal("+55 XP · +16 gold", t.Title),
            t => Assert.Equal("You are now an Adept.", t.Message),
            t => Assert.Equal("New title: Hydra Tamer", t.Title));

        service.Dismiss(service.Toasts[0].Id);
        Assert.Equal(2, service.Toasts.Count);
    }
}
