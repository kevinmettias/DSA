using DSAExperimentation.Algorithms.Search.GameSearch.Hex;
using DSAExperimentation.Domain.Games.Hex;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Hex;

// A connection found is one the player can hold: from positions of 3x3 and 4x4 reached by random play,
// sides said to be joined are won even with the opponent to move, and a cell said to join them wins when
// played, both by a search that knows nothing of connections. The bridge and its cut are the rules'
// smallest cases, and the first move in the middle of 5x5 is a win no search of the rules reaches here.
public sealed partial class VirtualConnectionsTests
{
    private const int Seed = 1942;
    private const int Kept = 10;
    private const int Trials = 300;

    [Theory]
    [InlineData(3, 1)]
    [InlineData(3, 3)]
    [InlineData(4, 5)]
    [InlineData(4, 8)]
    public void Of_PositionsFromRandomPlay_FindsOnlyConnectionsThatHold(int side, int stones)
    {
        var positions = new HexPositions(side);
        var cells = new HexCells(side);
        var random = new Random(Seed);
        var (found, won) = (0, 0);

        for (var trial = 0; trial < Trials; trial++)
        {
            var state = positions.Played(stones, random);
            var moverWins = positions.MoverWins(state);
            var movers = VirtualConnections.Of(cells, state, state.ToMove, Kept);
            var others = VirtualConnections.Of(cells, state, HexCells.OpponentOf(state.ToMove), Kept);
            won += moverWins ? 1 : 0;

            Assert.False(others.SidesAreJoined && moverWins, $"{state}");
            Assert.False(movers.SidesAreJoined && !moverWins, $"{state}");

            if (movers.TryJoinSides(out var cell))
            {
                found++;
                Assert.Equal(0UL, state.Occupied & (1UL << cell));
                Assert.False(positions.MoverWins(After(state, cell)), $"{state} at {cell}");
            }
        }

        // The rules miss some wins, but on boards this small they find most.
        Assert.InRange(found, won * 3 / 4, won);
    }

    // 2x2: the vertical player holds a cell of the top row whose two neighbors below are both open.
    [Fact]
    public void SidesAreJoined_ABridgeToTheEdge_HoldsUntilOneOfItsCellsIsTaken()
    {
        var cells = new HexCells(2);

        Assert.True(VirtualConnections.Of(cells, new(1UL << 1, 0), HexPlayer.Vertical, Kept).SidesAreJoined);

        var cut = VirtualConnections.Of(cells, new(1UL << 1, 1UL << 2), HexPlayer.Vertical, Kept);
        Assert.False(cut.SidesAreJoined);
        Assert.True(cut.TryJoinSides(out var cell));
        Assert.Equal(3, cell);
    }

    [Fact]
    public void TryJoinSides_SidesJoinedByStones_HasNothingToPlay()
    {
        var joined = VirtualConnections.Of(new(2), new(0b0101, 0b0010), HexPlayer.Vertical, Kept);

        Assert.True(joined.SidesAreJoined);
        Assert.False(joined.TryJoinSides(out var cell));
        Assert.Equal(-1, cell);
    }

    [Fact]
    public void SidesAreJoined_TheMiddleOf5x5_IsAWinningOpening() =>
        Assert.True(VirtualConnections.Of(new(5), new(1UL << 12, 0), HexPlayer.Vertical, Kept).SidesAreJoined);

    [Fact]
    public void Of_KeepingNoCarrier_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => VirtualConnections.Of(new(2), default, HexPlayer.Vertical, 0));

    private static HexPosition After(HexPosition state, int cell) => state.ToMove == HexPlayer.Vertical
        ? state with { Vertical = state.Vertical | (1UL << cell) }
        : state with { Horizontal = state.Horizontal | (1UL << cell) };
}
