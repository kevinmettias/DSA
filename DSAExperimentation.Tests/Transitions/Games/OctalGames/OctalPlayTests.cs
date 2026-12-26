using DSAExperimentation.Domain.Games.OctalGames;
using DSAExperimentation.Tests.Transitions.Games.OctalGames.Fixtures;
using DSAExperimentation.Transitions.Games;
using DSAExperimentation.Transitions.Games.OctalGames;

namespace DSAExperimentation.Tests.Transitions.Games.OctalGames;

// Strong play checked against the definition for every small position of every code: a winning move
// is found exactly when SpragueGrundy values the whole position above zero, the move is legal, and the
// position it leaves is worth zero to the opponent by the same whole-position search.
public sealed partial class OctalPlayTests
{
    private const int MostHeaps = 3;
    private const int LargestHeap = 5;

    [Fact]
    public void TryFindWinningMove_Kayles_LeavesALostPositionExactlyWhenOneExists() => AssertPlaysToZero<Kayles>();

    [Fact]
    public void TryFindWinningMove_DawsonsKayles_LeavesALostPositionExactlyWhenOneExists() => AssertPlaysToZero<DawsonsKayles>();

    [Fact]
    public void TryFindWinningMove_Nim_LeavesALostPositionExactlyWhenOneExists() => AssertPlaysToZero<Nim>();

    [Fact]
    public void TryFindWinningMove_DawsonsChess_LeavesALostPositionExactlyWhenOneExists() => AssertPlaysToZero<DawsonsChess>();

    [Fact]
    public void TryFindWinningMove_SplitOnly_LeavesALostPositionExactlyWhenOneExists() => AssertPlaysToZero<SplitOnly>();

    [Fact]
    public void TryFindWinningMove_NeverEmpty_LeavesALostPositionExactlyWhenOneExists() => AssertPlaysToZero<NeverEmpty>();

    [Fact]
    public void TryFindWinningMove_Kayles_SplitsTheRowSymmetrically()
    {
        // A row of five: knocking down the middle pin leaves two rows of two, a mirror the opponent
        // cannot escape, and it is the first option worth zero.
        var table = new HeapGrundyTable<OctalHeapMoves<Kayles>>(LargestHeap);

        Assert.True(OctalPlay<Kayles>.TryFindWinningMove([5], table, out var move));
        Assert.Equal(new OctalMove(0, new OctalOption(1, 2, 2)), move);
    }

    [Fact]
    public void TryFindWinningMove_LostPosition_ReturnsFalseAndTheDefaultMove()
    {
        var table = new HeapGrundyTable<OctalHeapMoves<Nim>>(LargestHeap);

        Assert.False(OctalPlay<Nim>.TryFindWinningMove([1, 2, 3], table, out var move));
        Assert.Equal(default, move);
    }

    private static void AssertPlaysToZero<TCode>()
        where TCode : struct, IOctalCode
    {
        var table = new HeapGrundyTable<OctalHeapMoves<TCode>>(LargestHeap);
        var game = new OctalPosition<TCode>(misere: false);

        foreach (var heaps in HeapPositions.UpTo(MostHeaps, LargestHeap))
        {
            var won = SpragueGrundy.Number(game, OctalPosition<TCode>.Pack(heaps)) != 0;

            Assert.Equal(won, OctalPlay<TCode>.TryFindWinningMove(heaps, table, out var move));

            if (won)
            {
                Assert.True(HeapPositions.IsLegal<TCode>(heaps, move));
                Assert.Equal(0, SpragueGrundy.Number(game, OctalPosition<TCode>.Pack(HeapPositions.After(heaps, move))));
            }
        }
    }
}
