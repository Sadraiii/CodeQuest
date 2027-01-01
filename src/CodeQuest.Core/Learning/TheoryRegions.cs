namespace CodeQuest.Core.Learning;

/// <summary>
/// Regions taught as theory: notes, quick checks, trials and a boss, but no code tasks in the lessons, because neither
/// the PC nor the iPhone can run the real tools and CodeQuest doesn't fake them. Their map and certificate say so.
/// Side quests there are small Python puzzles about the ideas, and never pretend to be the tools.
/// </summary>
public static class TheoryRegions
{
    public const string GitDockerCloud = "git-docker-cloud";

    public static bool Contains(string trackSlug) => trackSlug == GitDockerCloud;
}
