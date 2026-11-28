namespace CodeQuest.Core.Entities;

public enum ItemKind
{
    /// <summary>Text shown after the hero's name, e.g. "the Curious".</summary>
    Title = 1,

    /// <summary>A decorative frame around the hero's emblem.</summary>
    Frame = 2,
}

public enum Rarity
{
    Common = 1,
    Rare = 2,
    Epic = 3,
    Legendary = 4,
}

/// <summary>Cosmetic loot. Items never give a gameplay advantage, so learning stays the only way to progress.</summary>
public class Item
{
    public int Id { get; set; }
    public required string Slug { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public ItemKind Kind { get; set; }
    public Rarity Rarity { get; set; }

    /// <summary>Gold price in the shop, or null for items that only drop from bosses.</summary>
    public int? Price { get; set; }

    /// <summary>For titles, the title text. For frames, the frame's style key.</summary>
    public required string Value { get; set; }
}

public class InventoryItem
{
    public int Id { get; set; }
    public int LearnerId { get; set; }
    public int ItemId { get; set; }
    public Item? Item { get; set; }
    public DateTime AcquiredAtUtc { get; set; }
}
