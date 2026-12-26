using Bunit;
using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Tracks;
using CodeQuest.Web.Components.Shared;

namespace CodeQuest.Tests.Web;

public class ComponentTests : BunitContext
{
    private static readonly string[] Regions = ["python", "csharp", "blazor", "rest-apis"];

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

    [Fact]
    public void Sprite_draws_from_the_art_sheet_and_can_be_labelled()
    {
        var cut = Render<Sprite>(p => p.Add(c => c.Name, "coin").Add(c => c.Height, 28).Add(c => c.Label, "Gold"));

        var svg = cut.Find("svg");
        Assert.Equal("28", svg.GetAttribute("height"));
        Assert.Equal("img", svg.GetAttribute("role"));
        Assert.Equal("Gold", svg.GetAttribute("aria-label"));
        Assert.Equal("#prop-coin", cut.Find("use").GetAttribute("href"));
    }

    [Fact]
    public void Every_drawing_and_landscape_is_on_the_art_sheet()
    {
        var sheet = Render<ArtSheet>().FindAll("symbol").Select(s => s.Id).ToHashSet();

        string[] names =
        [
            "crest", "chest", "flame", "coin", "gem", "star", "flag", "lock", "skull", "sage", "hero-none",
            .. Enum.GetValues<CodeQuest.Core.Entities.HeroClass>().Select(Sprite.ForClass),
            .. Regions.Select(Sprite.ForBoss),
        ];
        Assert.All(names, name => Assert.True(Sprite.Exists(name), name));
        Assert.All(names, name => Assert.Contains(Sprite.Find(name).Symbol, sheet));
        Assert.All(Regions, region => Assert.Contains($"land-{region}", sheet));
    }

    [Fact]
    public void PathTrail_marks_cleared_current_locked_and_boss_stops()
    {
        LessonStatusView Lesson(int order, bool done, bool next) => new(
            new LessonView(order, $"l{order}", $"Lesson {order}", "", "Python", "python", "#facc15", "python", 50, 8, CodeQuest.Core.Entities.Difficulty.Beginner, order),
            done, next);
        var boss = new BossView(1, "hydra", "The Indentation Hydra", "", "", "Python", "python", "Serpent Woods", "#facc15",
            100, 3, 1, 200, 50, null, null, BossStatus.Locked, 0);

        var cut = Render<PathTrail>(p => p
            .Add(c => c.Region, "python")
            .Add(c => c.Lessons, [Lesson(1, true, false), Lesson(2, false, true), Lesson(3, false, false)])
            .Add(c => c.Boss, boss)
            .Add(c => c.HeroClass, CodeQuest.Core.Entities.HeroClass.CodeMage));

        var stops = cut.FindAll(".trail-wide .stop");
        Assert.Equal(["stop stop-done", "stop stop-current", "stop stop-locked", "stop stop-boss locked"], stops.Select(s => s.GetAttribute("class")));
        Assert.Equal("/learn/python/l1", stops[0].GetAttribute("href"));
        Assert.Equal("Lesson 2: Lesson 2. You are here", stops[1].GetAttribute("aria-label"));
        Assert.Null(stops[2].GetAttribute("href")); // locked lessons aren't links
        Assert.Equal("Boss: The Indentation Hydra. Locked", stops[3].GetAttribute("aria-label"));
        Assert.Empty(cut.FindAll(".trail-near a")); // the phone close-up is decorative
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

    [Fact]
    public void A_level_up_without_a_new_rank_does_not_claim_one()
    {
        var service = new CodeQuest.Web.Game.ToastService();
        var outcome = new CodeQuest.Core.Game.GameOutcome();
        outcome.Add(new CodeQuest.Core.Game.LeveledUp(2, "Novice"));

        service.Show(outcome);

        Assert.Equal("Your power grows.", Assert.Single(service.Toasts).Message);
    }
}
