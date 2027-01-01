namespace CodeQuest.Core.Coding;

/// <summary>A program built in steps. Each step is a code task whose code carries over to the next.</summary>
public sealed record CodeProject(string Slug, string TrackSlug, string Title, string Description, IReadOnlyList<Challenge> Steps)
{
    /// <summary>Prefix of every step's task slug, which is how a step is told from other code tasks.</summary>
    public const string Prefix = "project.";

    public static string StepSlug(string project, int number) => $"{Prefix}{project}.{number}";
}

/// <param name="Passed">Whether this step's tests have passed.</param>
/// <param name="Open">False while the step before it hasn't been passed.</param>
public sealed record ProjectStepView(int Number, string Slug, string Title, bool Passed, bool Open);

public sealed record ProjectView(
    string Slug, string Title, string Description, CodeLanguage Language, string TrackSlug, string TrackName, IReadOnlyList<ProjectStepView> Steps)
{
    public int Passed => Steps.Count(s => s.Passed);

    public bool IsFinished => Passed == Steps.Count;
}
