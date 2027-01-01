using Bunit;
using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Tracks;
using CodeQuest.Web.Components.Shared;

namespace CodeQuest.Tests.Web;

public class ComponentTests : BunitContext
{
    private static readonly string[] Regions = ["python", "csharp", "blazor", "rest-apis", "cybersecurity", "machine-learning", "algorithms", "networking", "architecture", "git-docker-cloud", "sql", "javascript", "html-css", "react"];
    private static readonly string[] Deep = [.. Regions.Take(7)];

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

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RunConsole_only_offers_the_shortcut_where_it_runs_the_code(bool ctrlEnterRuns)
    {
        var cut = Render<RunConsole>(p => p.Add(c => c.CtrlEnterRuns, ctrlEnterRuns));

        Assert.Equal(ctrlEnterRuns, cut.Find(".run-placeholder").TextContent.Contains("Ctrl", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("mage", "hat,curls,braid", "robe,cloak,coat")]
    [InlineData("knight", "helmet,crop,knot", "plate,surcoat,quilt")]
    [InlineData("smith", "bun,moustache,wrap", "apron,overalls,jacket")]
    [InlineData("ranger", "hood,cap,locs", "cape,poncho,jacket")]
    public void The_art_sheet_has_every_part_of_the_wardrobe(string figure, string hair, string clothes)
    {
        var sheet = Render<ArtSheet>().FindAll("symbol").Select(s => s.Id).ToHashSet();

        string[] parts = ["base", "armour-covers", "armour-scales", .. hair.Split(',').Select(h => $"hair-{h}"), .. clothes.Split(',').Select(c => $"clothes-{c}")];
        Assert.All(parts, part => Assert.Contains($"{figure}-{part}", sheet));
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
            "crest", "chest", "flame", "coin", "gem", "star", "flag", "lock", "skull", "hero-none",
            "lint", "lint-point", "lint-hint", "lint-cheer", "lint-think", "lint-brave", "lint-rest", "lint-head",
            .. Enum.GetValues<CodeQuest.Core.Entities.HeroClass>().Select(Sprite.ForClass),
            .. Regions.Select(Sprite.ForBoss),
            .. Deep.Select(Sprite.ForDeepBoss),
            .. Deep.Select(r => $"folk-{r}"),
        ];
        Assert.All(names, name => Assert.True(Sprite.Exists(name), name));
        Assert.All(names, name => Assert.Contains(Sprite.Find(name).Symbol, sheet));
        Assert.All(Regions, region => Assert.Contains($"land-{region}", sheet));
        Assert.All(Regions, region => Assert.Contains($"soil-{region}", sheet));
        Assert.All(Deep, region => Assert.Contains($"eyes-{region}-2", sheet));
        Assert.All(Regions, region => Assert.Contains(Sprite.Find(Sprite.ForBoss(region)).Symbol.Replace("fig-", "eyes-", StringComparison.Ordinal), sheet));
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
            .Add(c => c.Boss, boss));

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

        Assert.Equal("Same rank, bigger number.", Assert.Single(service.Toasts).Message);
    }

    [Fact]
    public void Adds_quick_xp_rewards_together_in_one_toast()
    {
        var service = new CodeQuest.Web.Game.ToastService();
        service.Show(Outcome(new CodeQuest.Core.Game.RewardGained(3, 0, "Reviewed a card")));
        var first = Assert.Single(service.Toasts);
        service.Show(Outcome(new CodeQuest.Core.Game.RewardGained(3, 0, "Reviewed a card")));
        service.Show(Outcome(new CodeQuest.Core.Game.RewardGained(3, 0, "Reviewed a card")));

        var sum = Assert.Single(service.Toasts);
        Assert.Equal("+9 XP", sum.Title);
        Assert.Equal("Reviewed a card", sum.Message);

        // The first toast's timer must not take the sum away early.
        service.Dismiss(first.Id);
        Assert.Single(service.Toasts);

        service.Show(Outcome(new CodeQuest.Core.Game.RewardGained(20, 10, "Quest")));
        Assert.Equal(["+9 XP", "+20 XP · +10 gold"], service.Toasts.Select(t => t.Title));
    }

    [Fact]
    public void Shows_three_toasts_at_a_time_and_keeps_the_rest_waiting()
    {
        var service = new CodeQuest.Web.Game.ToastService();
        service.Show(Outcome([.. Enumerable.Range(2, 5).Select(level => new CodeQuest.Core.Game.LeveledUp(level, "Novice"))]));

        var seen = new List<string>();
        while (service.Toasts.Count > 0)
        {
            Assert.InRange(service.Toasts.Count, 1, 3);
            seen.Add(service.Toasts[0].Title);
            service.Dismiss(service.Toasts[0].Id);
        }

        Assert.Equal(["Level 2!", "Level 3!", "Level 4!", "Level 5!", "Level 6!"], seen);
    }

    private static CodeQuest.Core.Game.GameOutcome Outcome(params CodeQuest.Core.Game.GameEvent[] events)
    {
        var outcome = new CodeQuest.Core.Game.GameOutcome();
        foreach (var gameEvent in events) { outcome.Add(gameEvent); }
        return outcome;
    }
}
