namespace CodeQuest.Core.Entities;

/// <summary>The learner's unfinished code for one editor, such as a forge task or the Python scratchpad.</summary>
public class CodeDraft : IChangeTracked
{
    public int Id { get; set; }
    public int LearnerId { get; set; }
    public required string Key { get; set; }
    public required string Content { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
