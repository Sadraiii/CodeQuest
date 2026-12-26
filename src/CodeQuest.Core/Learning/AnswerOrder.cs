namespace CodeQuest.Core.Learning;

/// <summary>
/// Spreads the right answer over A, B, C and D. Authors tend to write it in the same place, and a
/// learner who notices can pass by position instead of by knowing. The place depends only on the
/// key, so a question looks the same on every visit and in every language.
/// </summary>
public static class AnswerOrder
{
    /// <summary>Moves the correct option to the place the key picks. The other options keep their order.</summary>
    public static (List<string> Options, int CorrectIndex) Arrange(string key, IReadOnlyList<string> options, int correctIndex)
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(options);

        var target = (int)(Hash(key) % (uint)options.Count);
        var arranged = options.ToList();
        arranged.RemoveAt(correctIndex);
        arranged.Insert(target, options[correctIndex]);
        return (arranged, target);
    }

    /// <summary>FNV-1a with a final mix. string.GetHashCode changes on every start, so it can't be used here.</summary>
    private static uint Hash(string key)
    {
        var hash = 2166136261u;
        foreach (var c in key)
        {
            hash = unchecked((hash ^ c) * 16777619u);
        }

        hash ^= hash >> 15;
        hash = unchecked(hash * 2246822519u);
        return hash ^ (hash >> 13);
    }
}
