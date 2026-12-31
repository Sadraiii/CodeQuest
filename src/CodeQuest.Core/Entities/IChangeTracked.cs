namespace CodeQuest.Core.Entities;

/// <summary>A row that changes over time and records when it last did, so two copies can be compared.</summary>
public interface IChangeTracked
{
    /// <summary>Set on every save. Null for rows last written before this was recorded.</summary>
    DateTime? UpdatedAtUtc { get; set; }
}
