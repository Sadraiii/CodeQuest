using CodeQuest.Core.Entities;

namespace CodeQuest.Core.Game;

/// <summary>What a dressed hero is drawn from. The ids are the ones in tools/art/wardrobe.py.</summary>
public sealed record HeroLook(
    HeroClass Class, string Hair, string Clothes, string Armour, string Cloth, string Skin, string LintHead = "none", string LintNeck = "none")
{
    public HeroLook With(EquipmentSlot slot, string id) => slot switch
    {
        EquipmentSlot.Hair => this with { Hair = id },
        EquipmentSlot.Clothes => this with { Clothes = id },
        EquipmentSlot.Armour => this with { Armour = id },
        EquipmentSlot.Cloth => this with { Cloth = id },
        EquipmentSlot.Skin => this with { Skin = id },
        EquipmentSlot.LintHead => this with { LintHead = id },
        EquipmentSlot.LintNeck => this with { LintNeck = id },
        _ => this,
    };

    public string Get(EquipmentSlot slot) => slot switch
    {
        EquipmentSlot.Hair => Hair,
        EquipmentSlot.Clothes => Clothes,
        EquipmentSlot.Armour => Armour,
        EquipmentSlot.Cloth => Cloth,
        EquipmentSlot.Skin => Skin,
        EquipmentSlot.LintHead => LintHead,
        EquipmentSlot.LintNeck => LintNeck,
        _ => Wardrobe.Nothing,
    };
}

/// <summary>How something in the wardrobe is earned. Never with money.</summary>
public abstract record Unlock
{
    public sealed record Free : Unlock;
    public sealed record Gold(int Price) : Unlock;
    public sealed record Achievement(string Slug) : Unlock;
    public sealed record Boss(string Slug) : Unlock;
    /// <summary>A seasonal goal reached, in any year. The id is one of <see cref="Seasons.All"/>.</summary>
    public sealed record Season(string Id) : Unlock;
}

public sealed record WardrobePart(EquipmentSlot Slot, string Id, string Name, Unlock Unlock);

/// <summary>Everything a hero of each class, and Lint, can wear. Looks only: nothing here changes a number.</summary>
public static class Wardrobe
{
    public const string Nothing = "none";
    public const string Lamp = "lamp";
    public const string Scarf = "scarf";
    public const string Flower = "flower";
    public const string SunHat = "sunhat";
    public const string Leaves = "leaves";
    public const string Bobble = "bobble";

    private static readonly Unlock Free = new Unlock.Free();
    private const int SecondClothes = 250;
    private const int ThirdClothes = 450;

    /// <summary>The first of each is the hero as drawn before there was a wardrobe.</summary>
    private sealed record ClassParts(
        string Figure, string Skin, (string Id, string Name)[] Hair, (string Id, string Name)[] Clothes, string[] Cloth);

    private static readonly Dictionary<HeroClass, ClassParts> Classes = new()
    {
        [HeroClass.CodeMage] = new("mage", "a",
            [("hat", "Hat and long beard"), ("curls", "Curls"), ("braid", "Braid")],
            [("robe", "Robe"), ("cloak", "Travel cloak"), ("coat", "Workshop coat")],
            ["violet", "moss", "brick", "night"]),
        [HeroClass.SharpKnight] = new("knight", "b",
            [("helmet", "Helmet"), ("crop", "Short crop"), ("knot", "Top knot")],
            [("plate", "Plate"), ("surcoat", "Surcoat"), ("quilt", "Quilted coat")],
            ["royal", "moss", "brick", "violet"]),
        [HeroClass.WebWeaver] = new("smith", "c",
            [("bun", "Bun"), ("moustache", "Moustache"), ("wrap", "Head wrap")],
            [("apron", "Apron"), ("overalls", "Overalls"), ("jacket", "Work jacket")],
            ["ember", "moss", "night", "violet"]),
        [HeroClass.ApiRanger] = new("ranger", "b",
            [("hood", "Hood"), ("cap", "Cap"), ("locs", "Locs")],
            [("cape", "Cape"), ("poncho", "Poncho"), ("jacket", "Field jacket")],
            ["teal", "brick", "night", "violet"]),
    };

    private static readonly Dictionary<string, string> ClothNames = new()
    {
        ["violet"] = "Violet", ["moss"] = "Moss", ["brick"] = "Brick", ["night"] = "Night blue",
        ["royal"] = "Royal blue", ["ember"] = "Ember", ["teal"] = "Teal",
    };

    /// <summary>The name of the class in the art sheet's symbols, or null when there is no hero yet.</summary>
    public static string? Figure(HeroClass heroClass) => Classes.TryGetValue(heroClass, out var c) ? c.Figure : null;

    /// <summary>Slots whose choice is the same whichever class the hero is.</summary>
    public static bool IsShared(EquipmentSlot slot) =>
        slot is EquipmentSlot.Skin or EquipmentSlot.LintHead or EquipmentSlot.LintNeck;

    public static HeroLook Default(HeroClass heroClass) => Classes.TryGetValue(heroClass, out var c)
        ? new(heroClass, c.Hair[0].Id, c.Clothes[0].Id, Nothing, c.Cloth[0], c.Skin)
        : new(HeroClass.None, "", "", Nothing, "", "");

    /// <summary>Everything this class can choose from, with English names. Empty when there is no hero yet.</summary>
    public static IReadOnlyList<WardrobePart> For(HeroClass heroClass)
    {
        if (!Classes.TryGetValue(heroClass, out var c)) { return []; }

        return
        [
            .. c.Cloth.Select(id => new WardrobePart(EquipmentSlot.Cloth, id, ClothNames[id], Free)),
            .. c.Hair.Select(h => new WardrobePart(EquipmentSlot.Hair, h.Id, h.Name, Free)),
            .. c.Clothes.Select((x, i) => new WardrobePart(EquipmentSlot.Clothes, x.Id, x.Name,
                i == 0 ? Free : new Unlock.Gold(i == 1 ? SecondClothes : ThirdClothes))),
            new(EquipmentSlot.Armour, Nothing, "No armour", Free),
            new(EquipmentSlot.Armour, "covers", "Book covers", new Unlock.Achievement("sage")),
            new(EquipmentSlot.Armour, "scales", "Snake scales", new Unlock.Boss("indentation-hydra")),
            .. "abcd".Select((s, i) => new WardrobePart(EquipmentSlot.Skin, s.ToString(), SkinNames[i], Free)),
            new(EquipmentSlot.LintHead, Nothing, "Bare head", Free),
            new(EquipmentSlot.LintHead, Lamp, "Headlamp", new Unlock.Achievement("apprentice-scholar")),
            new(EquipmentSlot.LintHead, Flower, "Flower", new Unlock.Season("spring")),
            new(EquipmentSlot.LintHead, SunHat, "Sun hat", new Unlock.Season("summer")),
            new(EquipmentSlot.LintHead, Bobble, "Bobble hat", new Unlock.Season("winter")),
            new(EquipmentSlot.LintNeck, Nothing, "Bare neck", Free),
            new(EquipmentSlot.LintNeck, Scarf, "Scarf", new Unlock.Achievement("unbroken")),
            new(EquipmentSlot.LintNeck, Leaves, "Leaf collar", new Unlock.Season("autumn")),
        ];
    }

    private static readonly string[] SkinNames = ["Skin tone 1", "Skin tone 2", "Skin tone 3", "Skin tone 4"];

    /// <summary>The hero as drawn: the defaults, changed by what has been put on.</summary>
    public static HeroLook Look(HeroClass heroClass, IEnumerable<Equipment> worn)
    {
        var look = Default(heroClass);
        var parts = For(heroClass);
        foreach (var e in worn)
        {
            var wearer = IsShared(e.Slot) ? HeroClass.None : heroClass;
            if (e.HeroClass == wearer && e.Key is { } id && parts.Any(p => p.Slot == e.Slot && p.Id == id))
            {
                look = look.With(e.Slot, id);
            }
        }

        return look;
    }
}
