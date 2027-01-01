using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Data.Deep;

/// <summary>A lesson on a region's deeper map, with its trial question.</summary>
internal sealed record DeepLesson(string Slug, string Title, string Summary, Difficulty Difficulty, Question Question)
{
    public static IReadOnlyList<DeepLesson> For(string trackSlug) => trackSlug switch
    {
        "python" => PythonDeep.Lessons,
        "csharp" => CSharpDeep.Lessons,
        "blazor" => BlazorDeep.Lessons,
        "rest-apis" => RestApisDeep.Lessons,
        "cybersecurity" => CybersecurityDeep.Lessons,
        "machine-learning" => MachineLearningDeep.Lessons,
        _ => [],
    };
}
