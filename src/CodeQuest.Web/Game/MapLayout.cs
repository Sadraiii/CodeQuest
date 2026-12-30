namespace CodeQuest.Web.Game;

/// <summary>
/// Places a region's stops on a road that winds back and forth: left to right, a bend, right to left, and so on.
/// The boss, if the map has one, comes last and is two columns wide. The result is a set of CSS variables that app.css (Skill trees) reads,
/// one set for each window width, so the browser can switch between them without a round trip.
/// </summary>
public static class MapLayout
{
    private const int BossSpan = 2;

    /// <summary>The style of every stop: the lessons in order, then the boss.</summary>
    public static IReadOnlyList<string> Styles(int lessons, bool boss = true)
    {
        // Columns are chosen so that the road fills its rows and the boss stands at the end of the last one.
        var wide = Place(lessons, Columns(lessons, boss, rows: 2), "w", boss);
        var medium = Place(lessons, Columns(lessons, boss, rows: 3), "m", boss);
        var narrow = Place(lessons, 2, "n", boss);
        return [.. wide.Zip(medium, narrow).Select(s => $"{s.First} {s.Second} {s.Third}")];
    }

    private static int Columns(int lessons, bool boss, int rows) => Math.Max(3, (lessons + (boss ? BossSpan : 0) + rows - 1) / rows);

    private static List<string> Place(int lessons, int columns, string prefix, bool boss)
    {
        var styles = new List<string>();
        var (row, position, previousSpan) = (0, 0, 1);
        for (var i = 0; i < lessons + (boss ? 1 : 0); i++)
        {
            var isBoss = i == lessons;
            var isEnd = !boss && i == lessons - 1;
            // A last lesson that leaves too little room for the boss takes the rest of its row.
            var span = isBoss ? BossSpan : boss && i == lessons - 1 && columns - position <= BossSpan ? columns - position : 1;
            var forward = row % 2 == 0;
            var column = forward ? position + 1 : columns - position - span + 1;
            var turns = !isBoss && !isEnd && position + span == columns;

            // Where the straight road starts and ends in the cell, in the direction of travel. The bend draws the rest.
            var from = i == 0 ? "-50vw" : position == 0 ? $"{50 * previousSpan / span}%" : "0%";
            var to = isBoss ? "60%" : turns || isEnd ? "50%" : "0%"; // the boss stands in front of the end
            styles.Add($"--{prefix}-row:{row + 1};--{prefix}-col:{column};--{prefix}-span:{span};--{prefix}-dir:{(forward ? 1 : -1)};--{prefix}-from:{from};--{prefix}-to:{to};--{prefix}-bend:{(turns ? 1 : 0)};");

            previousSpan = span;
            position += span;
            if (position >= columns) { (row, position) = (row + 1, 0); }
        }
        return styles;
    }
}
