using System.Numerics;
using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Algorithms.Search.GameSearch.Hex;
using DSAExperimentation.Algorithms.Search.GameSearch.Threats;
using DSAExperimentation.Domain.Games.Hex;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Hex;

// The stones a player still needs against every set of open cells they could fill, the smallest that
// makes HexBoard say their sides are joined; the estimate as the two players' difference; and what the
// estimate and the connection search make possible together, 4x4 solved: the openings that win are the
// four cells of the short diagonal, as a separate Python program found by plain search, and the acute
// corner loses, as Beck proved it does on every board.
public sealed partial class ConnectionLeadTests
{
    private const int Seed = 1948;
    private const int Side = 3;
    private const int Cells = Side * Side;
    private const int Kept = 10;
    private const int ToTheEnd = 16;

    [Fact]
    public void StonesNeeded_PositionsFromRandomPlay_IsTheSmallestFillingThatJoins()
    {
        var positions = new HexPositions(Side);
        var random = new Random(Seed);
        var lead = new ConnectionLead(Side);

        for (var trial = 0; trial < 60; trial++)
        {
            var state = positions.Played(random.Next(6), random);

            Assert.Equal(FewestByTrying(state, HexPlayer.Vertical), lead.StonesNeeded(state, HexPlayer.Vertical));
            Assert.Equal(FewestByTrying(state, HexPlayer.Horizontal), lead.StonesNeeded(state, HexPlayer.Horizontal));
        }
    }

    [Fact]
    public void Evaluate_IsTheOpponentsNeedLessTheMovers()
    {
        var lead = new ConnectionLead(Side);
        var center = new HexPosition(1UL << 4, 0);

        Assert.Equal(0, lead.Evaluate(default));

        // One stone in the middle leaves its player two to play; the other must go round it.
        Assert.Equal(2 - 3, lead.Evaluate(center));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(5, 1)]
    [InlineData(6, -1)]
    [InlineData(9, -1)]
    [InlineData(12, -1)]
    [InlineData(15, 1)]
    public void Value_AnOpeningOn4x4_WinsOnlyOnTheShortDiagonal(int cell, int sign)
    {
        const int side = 4;
        var game = new ScaledGame<HexGame, HexPosition, int>(new(new HexBoard(side)), ConnectionLead.WinStakes);
        var proved = new ProvedGame<ScaledGame<HexGame, HexPosition, int>, WinByConnection, HexPosition, int>(
            game, new(side, Kept), ConnectionLead.WinStakes);
        var value = AlphaBeta.Value<
            ProvedGame<ScaledGame<HexGame, HexPosition, int>, WinByConnection, HexPosition, int>,
            ConnectionLead, MoveNumberOrder<HexPosition>, HexPosition, int>(
            proved, new(side), default, new HexPosition(1UL << cell, 0), ToTheEnd);

        Assert.Equal(sign * ConnectionLead.WinStakes, value);
    }

    private static int FewestByTrying(HexPosition state, HexPlayer player)
    {
        var board = new HexBoard(Side);
        var fewest = Cells + 1;

        for (var added = 0UL; added < 1UL << Cells; added++)
        {
            if ((added & state.Occupied) != 0 || BitOperations.PopCount(added) >= fewest)
            {
                continue;
            }

            var cells = new HexPlayer[Cells];
            state.Fill(cells);

            for (var cell = 0; cell < Cells; cell++)
            {
                cells[cell] = (added >> cell & 1) != 0 ? player : cells[cell];
            }

            fewest = board.Joins(cells, player) ? BitOperations.PopCount(added) : fewest;
        }

        return fewest;
    }
}
