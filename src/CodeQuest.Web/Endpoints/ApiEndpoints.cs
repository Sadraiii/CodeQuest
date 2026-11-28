using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Tracks;

namespace CodeQuest.Web.Endpoints;

/// <summary>
/// A small read-only JSON API over the same services the UI uses. Later phases (and the planned
/// REST API projects) build on this.
/// </summary>
public static class ApiEndpoints
{
    public static IEndpointRouteBuilder MapCodeQuestApi(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api").WithTags("CodeQuest");

        api.MapGet("/dashboard", (IDashboardService dashboard, CancellationToken ct) => dashboard.GetSnapshotAsync(ct))
            .WithName("GetDashboard")
            .WithSummary("The learner's level, streak, quests and progress.");

        api.MapGet("/tracks", (ITrackService tracks, CancellationToken ct) => tracks.GetTracksAsync(ct))
            .WithName("GetTracks")
            .WithSummary("All tracks with their lessons and the learner's progress.");

        api.MapGet("/quests", (ITrackService tracks, CancellationToken ct) => tracks.GetQuestsAsync(ct))
            .WithName("GetQuests")
            .WithSummary("All quests.");

        return app;
    }
}
