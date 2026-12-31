using CodeQuest.Core.Coding;

namespace CodeQuest.Core.Entities;

/// <summary>A program the learner saved under a name in the Forge.</summary>
public class CodeSnippet : IChangeTracked
{
    public int Id { get; set; }
    public int LearnerId { get; set; }
    public required string Name { get; set; }
    public CodeLanguage Language { get; set; }
    public required string Code { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
