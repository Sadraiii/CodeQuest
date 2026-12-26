namespace CodeQuest.Core.Entities;

/// <summary>A technology learners can master, e.g. Python or REST APIs. Each track has its own skill tree.</summary>
public class Track
{
    public int Id { get; set; }
    public required string Slug { get; set; }
    public required string Name { get; set; }
    public required string Tagline { get; set; }
    public required string Description { get; set; }

    /// <summary>CSS color used to theme the track. Built-in tracks name a variable from app.css, e.g. "var(--python)", so each theme can use its own shade.</summary>
    public required string AccentColor { get; set; }

    /// <summary>Name of the icon in the web app's icon set.</summary>
    public required string Icon { get; set; }

    public int SortOrder { get; set; }

    /// <summary>The region of the game world this track lives in, e.g. "Serpent Woods".</summary>
    public required string Region { get; set; }

    /// <summary>A line of flavour text about the region.</summary>
    public required string RegionLore { get; set; }

    public ICollection<Lesson> Lessons { get; } = [];
}
