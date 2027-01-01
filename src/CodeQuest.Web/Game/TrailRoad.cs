using CodeQuest.Core.Tracks;
using static CodeQuest.Core.Localization.Lang;

namespace CodeQuest.Web.Game;

/// <summary>
/// Lays out the tunnel under a region (1200 by 560 units): up to five finished lessons, the room where Lint waits
/// with the next one, up to two lessons that aren't dug yet, and the boss's den.
/// </summary>
public sealed class TrailRoad
{
    public const int Width = 1200;
    public const int Height = 560;

    /// <summary>How far the region's landscape is moved up, and where that puts the ground.</summary>
    public const int LandTop = -98;
    public const int Ground = 232;

    public const double RoomX = 715;
    public const double Floor = 506;
    public const double DenX = 1108;

    // Counted outwards from the room.
    private static readonly (double X, double Y)[] Before = [(538, 336), (438, 432), (330, 336), (222, 432), (110, 344)];
    private static readonly (double X, double Y)[] After = [(906, 440), (984, 344)];

    public sealed record Spot(LessonStatusView Lesson, double X, double Y)
    {
        /// <summary>Names go above the upper stops and below the lower ones.</summary>
        public double NameY => Y < 400 ? Y - 46 : Y + 56;
    }

    /// <param name="lessons">One map's lessons, in order.</param>
    /// <param name="hasDen">Whether a boss waits at the end of this map.</param>
    public TrailRoad(IReadOnlyList<LessonStatusView> lessons, bool hasDen)
    {
        var next = lessons.ToList().FindIndex(l => l.IsNext);
        var here = next >= 0 ? next : lessons.Count;
        Here = next >= 0 ? lessons[next] : null;

        var first = Math.Max(0, here - Before.Length);
        Done = [.. Enumerable.Range(first, here - first).Select(i => new Spot(lessons[i], Before[here - 1 - i].X, Before[here - 1 - i].Y))];
        Ahead = [.. lessons.Skip(here + 1).Take(After.Length).Select((l, i) => new Spot(l, After[i].X, After[i].Y))];

        var open = first > 0;
        var entrance = Done.Count == 0 ? RoomX - 200 : Math.Max(26, Done[0].X - 74);
        var way = Done.Select(s => (s.X, s.Y)).ToList();
        way.Insert(0, open ? (-30, 300) : (entrance, Ground + 2));
        way.Add((RoomX - 60, 440));
        DugPath = Curve(way, fromTheTop: !open);

        // The way on is only drawn when something is left along it.
        var ahead = new List<(double X, double Y)> { (RoomX + 60, 440) };
        ahead.AddRange(Ahead.Select(s => (s.X, s.Y)));
        if (hasDen) { ahead.Add((DenX - 20, 460)); }
        else if (lessons.Count > here + 1 + Ahead.Count) { ahead.Add((Width + 30, 380)); }
        AheadPath = ahead.Count > 1 ? Curve(ahead, fromTheTop: false) : null;
    }

    /// <summary>The lesson in Lint's room, or null when every lesson on this map is cleared.</summary>
    public LessonStatusView? Here { get; }
    public IReadOnlyList<Spot> Done { get; }
    public IReadOnlyList<Spot> Ahead { get; }
    public string DugPath { get; }
    public string? AheadPath { get; }

    private static string Curve(List<(double X, double Y)> points, bool fromTheTop)
    {
        var d = $"M{Formatting.Css(points[0].X)} {Formatting.Css(points[0].Y)}";
        for (var i = 1; i < points.Count; i++)
        {
            var (a, b) = (points[i - 1], points[i]);
            var half = (b.X - a.X) / 2;
            var start = i == 1 && fromTheTop ? (a.X, a.Y + 60) : (a.X + half, a.Y);
            d += $"C{Formatting.Css(start.Item1)} {Formatting.Css(start.Item2)} {Formatting.Css(b.X - half)} {Formatting.Css(b.Y)} {Formatting.Css(b.X)} {Formatting.Css(b.Y)}";
        }
        return d;
    }

    /// <summary>One map's lessons at a time: the deeper map takes over once the region's own lessons are cleared.</summary>
    public static bool OnDeeper(IReadOnlyList<LessonStatusView> region, IReadOnlyList<LessonStatusView> deeper) =>
        deeper.Count > 0 && region.All(l => l.IsCompleted);

    public static string Describe(LessonStatusView lesson)
    {
        var (order, title) = (lesson.Lesson.Order, lesson.Lesson.Title);
        return lesson.IsCompleted ? T("Lesson {0}: {1}. Cleared", order, title)
            : lesson.IsNext ? T("Lesson {0}: {1}. You are here", order, title)
            : lesson.IsSkipped ? T("Lesson {0}: {1}. Open", order, title)
            : T("Lesson {0}: {1}. Locked", order, title);
    }
}
