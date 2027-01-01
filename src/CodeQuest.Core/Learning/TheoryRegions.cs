namespace CodeQuest.Core.Learning;

/// <summary>
/// Regions taught as theory: notes, quick checks, trials and a boss, but no code tasks, because neither
/// the PC nor the iPhone can run the real tools and CodeQuest doesn't fake them. Their map and certificate say so.
/// </summary>
public static class TheoryRegions
{
    public const string GitDockerCloud = "git-docker-cloud";

    public static bool Contains(string trackSlug) => trackSlug == GitDockerCloud;
}
