using DSAExperimentation.Algorithms.Search.GameSearch.Hex;
using DSAExperimentation.Domain.Games.Hex;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Hex;

// The move is numbered as HexGame numbers it, by the empty cells in order.
public sealed partial class WinByConnectionTests
{
    [Fact]
    public void TryFind_ACutBridge_IsTheMoveOntoItsOtherCell()
    {
        // 2x2, vertical to move, holding cell 1 against cell 2: of the empty cells 0 and 3 only 3 joins.
        var state = new HexPosition(1UL << 1, 1UL << 2);

        Assert.True(new WinByConnection(2, 4).TryFind(state, out var move));
        Assert.Equal(1, move);
        Assert.Equal(new HexPosition(0b1010, 0b0100), new HexGame(new HexBoard(2)).Next(state, move));
    }

    [Fact]
    public void TryFind_AfterTheOpponentHasTheMiddle_FindsNone()
    {
        Assert.False(new WinByConnection(3, 8).TryFind(new HexPosition(1UL << 4, 0), out var move));
        Assert.Equal(-1, move);
    }
}
