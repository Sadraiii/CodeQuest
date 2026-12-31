using Bunit;
using CodeQuest.Core.Coding;
using CodeQuest.Tests.TestSupport;
using Microsoft.Extensions.DependencyInjection;
using CodeQuest.Web.Components.Shared;

namespace CodeQuest.Tests.Web;

public class PieceBoardTests : BunitContext
{
    private readonly FakeCodeLibrary library = new();

    public PieceBoardTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddSingleton<ICodeLibraryService>(library);
    }

    private static readonly CodePieces Loop = new("for i in range(«n», «0»):\n    «print(i)»", "1");

    private static void Tap(IRenderedComponent<PieceBoard> cut, string piece) =>
        cut.FindAll(".piece").Single(p => p.TextContent == piece).Click();

    [Fact]
    public void Placed_pieces_are_saved_and_come_back()
    {
        var first = Render<PieceBoard>(p => p.Add(c => c.Pieces, Loop).Add(c => c.DraftKey, "loop"));
        Tap(first, "n");
        first.WaitForAssertion(() => Assert.True(library.Drafts.ContainsKey("pieces-loop")));

        var again = Render<PieceBoard>(p => p.Add(c => c.Pieces, Loop).Add(c => c.DraftKey, "loop"));
        again.WaitForAssertion(() => Assert.Equal(2, again.Instance.EmptyGaps));
    }

    [Fact]
    public void Tapped_pieces_fill_the_gaps_in_order_and_keep_the_indentation()
    {
        var cut = Render<PieceBoard>(p => p.Add(c => c.Pieces, Loop));
        Assert.Equal(3, cut.Instance.EmptyGaps);

        Tap(cut, "n");
        Tap(cut, "0");
        Tap(cut, "print(i)");

        Assert.Equal(0, cut.Instance.EmptyGaps);
        Assert.Equal("for i in range(n, 0):\n    print(i)", cut.Instance.Code);

        Tap(cut, "1"); // nowhere to go
        Assert.Equal("for i in range(n, 0):\n    print(i)", cut.Instance.Code);
    }

    [Fact]
    public void Taking_a_piece_back_marks_its_gap_for_the_next_one()
    {
        var cut = Render<PieceBoard>(p => p.Add(c => c.Pieces, Loop));
        Tap(cut, "n");
        Tap(cut, "1");
        Tap(cut, "print(i)");

        cut.FindAll(".gap")[1].Click();
        Assert.Contains("active", cut.FindAll(".gap")[1].ClassName, StringComparison.Ordinal);
        Tap(cut, "0");
        Assert.Equal("for i in range(n, 0):\n    print(i)", cut.Instance.Code);

        Assert.Equal(["1"], cut.FindAll(".piece").Select(p => p.TextContent)); // only the leftover is still in the tray
    }

    [Fact]
    public void A_learner_can_fill_any_gap_first()
    {
        var cut = Render<PieceBoard>(p => p.Add(c => c.Pieces, Loop));
        cut.FindAll(".gap")[2].Click();
        Tap(cut, "print(i)");

        Assert.Equal("for i in range(, ):\n    print(i)", cut.Instance.Code);
        Assert.Contains("active", cut.FindAll(".gap")[0].ClassName, StringComparison.Ordinal);
    }

    [Fact]
    public void A_gap_that_is_never_closed_is_refused() =>
        Assert.Throws<ArgumentException>(() => new CodePieces("print(«n)"));
}
