using System.Text.RegularExpressions;
using CodeQuest.Web.Components.Shared;

namespace CodeQuest.Tests.Web;

public partial class MapLayoutTests
{
    [Theory]
    [InlineData("w")]
    [InlineData("m")]
    [InlineData("n")]
    public void Every_stop_has_its_own_place_and_follows_the_road(string width)
    {
        for (var lessons = 1; lessons <= 20; lessons++)
        {
            var stops = MapLayout.Styles(lessons).Select(s => Read(s, width)).ToList();
            Assert.Equal(lessons + 1, stops.Count);

            var cells = stops.SelectMany(s => Enumerable.Range(s.Column, s.Span).Select(c => (s.Row, c))).ToList();
            Assert.Equal(cells.Count, cells.Distinct().Count());
            Assert.All(cells, c => Assert.True(c.c >= 1));

            foreach (var (stop, next) in stops.Zip(stops.Skip(1)))
            {
                // The road bends exactly where the next stop is one row down, on the same side.
                Assert.Equal(stop.Bends ? stop.Row + 1 : stop.Row, next.Row);
                if (stop.Bends)
                {
                    Assert.True(next.Forward ? stop.Column == next.Column : stop.Column + stop.Span == next.Column + next.Span);
                }
            }
            Assert.False(stops[^1].Bends);
            Assert.Equal(2, stops[^1].Span);
        }
    }

    private static (int Row, int Column, int Span, bool Forward, bool Bends) Read(string style, string width)
    {
        var values = Variable().Matches(style).Where(m => m.Groups[1].Value == width).ToDictionary(m => m.Groups[2].Value, m => m.Groups[3].Value);
        return (Number("row"), Number("col"), Number("span"), Number("dir") == 1, Number("bend") == 1);

        int Number(string name) => int.Parse(values[name], System.Globalization.CultureInfo.InvariantCulture);
    }

    [GeneratedRegex(@"--(\w)-(\w+):([^;]+);")]
    private static partial Regex Variable();
}
