using CodeQuest.Core.Tracks;
using static CodeQuest.Core.Localization.Lang;

namespace CodeQuest.Web.Components.Shared;

/// <summary>Where a region's stops sit on the road drawn in its landscape (1200 by 520 units).</summary>
internal static class TrailRoad
{
    public const double BossX = 1096;
    private const double First = 64;
    private const double Last = 960;

    /// <summary>The road in the artwork is a sine wave; this is the same one.</summary>
    public static double Y(double x) => 418 + (24 * Math.Sin((x / 1200 * 2 * Math.PI * 1.4) + 0.6));

    public static double X(int index, int count) => count < 2 ? First : First + ((Last - First) * index / (count - 1));

    /// <summary>Where the hero stands: the next lesson, or the last one when every lesson is cleared.</summary>
    public static int Current(IReadOnlyList<LessonStatusView> lessons)
    {
        var next = lessons.ToList().FindIndex(l => l.IsNext);
        return next >= 0 ? next : Math.Max(0, lessons.Count - 1);
    }

    public static string State(LessonStatusView lesson) => lesson.IsCompleted ? "done" : lesson.IsNext ? "current" : "locked";

    public static string Describe(LessonStatusView lesson)
    {
        var (order, title) = (lesson.Lesson.Order, lesson.Lesson.Title);
        return lesson.IsCompleted ? T("Lesson {0}: {1}. Cleared", order, title)
            : lesson.IsNext ? T("Lesson {0}: {1}. You are here", order, title)
            : T("Lesson {0}: {1}. Locked", order, title);
    }
}
