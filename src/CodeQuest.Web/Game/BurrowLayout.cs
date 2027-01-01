namespace CodeQuest.Web.Game;

/// <summary>
/// Places every region as a room in one burrow. The tunnel runs through them in order, left to right and back again,
/// so a new region only has to be in the list to get its place.
/// </summary>
public sealed class BurrowLayout
{
    /// <summary>A room is 200 wide and 174 high in its own coordinates, with the floor at <see cref="Floor"/>.</summary>
    public const string Dome = "M-100 74V-6C-100-62-56-100 0-100S100-62 100-6V74z";
    public const int Floor = 74;

    public sealed record Room(double X, double Y);

    public int Width { get; }
    public int Height { get; }
    public double Scale { get; }
    public bool Wide { get; }
    public IReadOnlyList<Room> Rooms { get; }

    public BurrowLayout(int regions, bool wide)
    {
        Wide = wide;
        var columns = !wide ? 2 : regions <= 6 || regions == 9 ? 3 : 4;
        Width = wide ? 1240 : 390;
        Scale = !wide ? 0.74 : columns == 3 ? 1.12 : 0.98;
        var rowHeight = wide ? columns == 3 ? 304 : 280 : 216;
        var top = wide ? columns == 3 ? 166 : 146 : 104;
        Rooms = [.. Enumerable.Range(0, regions).Select(i =>
        {
            var (row, place) = (i / columns, i % columns);
            var column = row % 2 == 0 ? place : columns - 1 - place;
            var x = wide ? Width * ((2 * column) + 1) / (2.0 * columns) : column == 0 ? 104 : 286;
            return new Room(x, top + (row * rowHeight) + (wide ? column % 2 == 1 ? -12 : 10 : column * 36));
        })];
        Height = (int)((Rooms.Count == 0 ? 0 : Rooms.Max(r => r.Y)) + (Floor * Scale) + (wide ? 92 : 66));
    }

    /// <summary>The tunnel from a room to the next one. Between two rooms above each other it goes round the outside.</summary>
    public string Way(int from)
    {
        var drop = (Floor - 17) * Scale;
        var (x1, y1, x2, y2) = (Rooms[from].X, Rooms[from].Y + drop, Rooms[from + 1].X, Rooms[from + 1].Y + drop);
        if (Math.Abs(x1 - x2) > 5)
        {
            return string.Create(System.Globalization.CultureInfo.InvariantCulture, $"M{x1:0.#} {y1:0.#}C{(x1 + x2) / 2:0.#} {y1:0.#} {(x1 + x2) / 2:0.#} {y2:0.#} {x2:0.#} {y2:0.#}");
        }

        var side = x1 > Width / 2.0 ? 1 : -1;
        var edge = x1 + (side * (Wide ? 128 * Scale : 92));
        return string.Create(System.Globalization.CultureInfo.InvariantCulture,
            $"M{x1:0.#} {y1:0.#}H{edge - (side * 26):0.#}Q{edge:0.#} {y1:0.#} {edge:0.#} {y1 + 26:0.#}V{y2 - 26:0.#}Q{edge:0.#} {y2:0.#} {edge - (side * 26):0.#} {y2:0.#}H{x2:0.#}");
    }

    /// <summary>Which part of a region's landscape shows in its room: the left and top edge, and the width.</summary>
    public static (int X, int Y, int Width) View(string trackSlug) => trackSlug switch
    {
        "python" => (846, 96, 354),
        "csharp" => (706, 26, 420),
        "blazor" => (716, 0, 440),
        "rest-apis" => (800, 60, 380),
        "cybersecurity" => (836, 24, 360),
        "machine-learning" => (740, 90, 330),
        "sql" => (836, 84, 360),
        _ => (720, 20, 430),
    };
}
