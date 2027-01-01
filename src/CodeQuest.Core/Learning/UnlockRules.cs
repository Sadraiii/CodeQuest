namespace CodeQuest.Core.Learning;

/// <summary>Which lessons of a region can be taken.</summary>
public static class UnlockRules
{
    /// <summary>
    /// Lessons unlock in order: one is open once every earlier lesson in its track is cleared. After a level
    /// check everything up to <paramref name="startOrder"/> is open too, and the order counts from there.
    /// </summary>
    /// <param name="startOrder">The order of the lesson the level check started the learner on, or 0 without one.</param>
    public static bool IsLocked(int order, IEnumerable<(int Order, bool Completed)> track, int startOrder) =>
        order > startOrder && track.Any(l => l.Order < order && l.Order >= startOrder && !l.Completed);
}
