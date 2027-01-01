namespace CodeQuest.Core.Entities;

/// <summary>A place on the hero, or on Lint, that holds one thing. The numbers are stored.</summary>
public enum EquipmentSlot
{
    Title = 1,
    Frame = 2,
    Hair = 3,
    Clothes = 4,
    Armour = 5,
    Cloth = 6,
    Skin = 7,
    LintHead = 8,
    LintNeck = 9,
}

/// <summary>
/// What the learner has put in one slot. No row means the slot is as it was to begin with.
/// Titles and frames point at an <see cref="Item"/>; drawn parts are named by <see cref="Key"/>.
/// </summary>
public class Equipment : IChangeTracked
{
    public int Id { get; set; }
    public int LearnerId { get; set; }

    /// <summary>Each class keeps its own clothes. <see cref="HeroClass.None"/> for slots every class shares.</summary>
    public HeroClass HeroClass { get; set; }

    public EquipmentSlot Slot { get; set; }
    public int? ItemId { get; set; }
    public Item? Item { get; set; }
    public string? Key { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
