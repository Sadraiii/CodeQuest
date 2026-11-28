using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Game;
using CodeQuest.Core.Tracks;

namespace CodeQuest.Web.Endpoints;

/// <summary>
/// A small read-only JSON API over the same services the UI uses. Game actions (answering trials,
/// battles, purchases) go through the UI for now; the REST API projects in later phases build on this.
/// </summary>
public static class ApiEndpoints
{
    public static IEndpointRouteBuilder MapCodeQuestApi(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api").WithTags("CodeQuest");

        api.MapGet("/dashboard", (IDashboardService dashboard, CancellationToken ct) => dashboard.GetSnapshotAsync(ct))
            .WithName("GetDashboard")
            .WithSummary("The hero, daily quests, progress and what to do next.");

        api.MapGet("/hero", (IHeroService heroes, CancellationToken ct) => heroes.GetCharacterAsync(ct))
            .WithName("GetCharacter")
            .WithSummary("The hero's character sheet: level, attributes, stats and equipment.");

        api.MapGet("/tracks", (ITrackService tracks, CancellationToken ct) => tracks.GetTracksAsync(ct))
            .WithName("GetTracks")
            .WithSummary("All tracks (regions) with their lessons and the learner's progress.");

        api.MapGet("/quests", (IGameService game, CancellationToken ct) => game.GetQuestBoardAsync(ct))
            .WithName("GetQuests")
            .WithSummary("The quest log with progress and claim status.");

        api.MapGet("/bosses", (IGameService game, CancellationToken ct) => game.GetBossesAsync(ct))
            .WithName("GetBosses")
            .WithSummary("Region bosses and whether each is locked, ready or defeated.");

        api.MapGet("/achievements", (IHeroService heroes, CancellationToken ct) => heroes.GetAchievementsAsync(ct))
            .WithName("GetAchievements")
            .WithSummary("All achievements with unlock status and progress.");

        api.MapGet("/armory", (IHeroService heroes, CancellationToken ct) => heroes.GetArmoryAsync(ct))
            .WithName("GetArmory")
            .WithSummary("Every item, whether it's owned or equipped, and its price.");

        return app;
    }
}
