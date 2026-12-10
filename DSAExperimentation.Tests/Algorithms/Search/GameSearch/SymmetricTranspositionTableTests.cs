using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames.InARow;
using DSAExperimentation.Domain.Games.PositionalGames.InARow.TicTacToe;
using DSAExperimentation.Tests.Algorithms.Search.GameSearch.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch;

// The symmetric transposition table's own behaviour (program S, R7): an entry remembered at a position is recalled at
// every image of it, depth, value and bound unchanged and the best move mapped into the image's numbering, no move kept
// as none; and every image remembered is stored under the orbit's one canonical position. SymmetricTableSearchTests
// holds the searches run with it.
public sealed partial class SymmetricTranspositionTableTests
{
    private const int RememberedDepth = 3;
    private const int RememberedValue = 17;
    private const int NoMove = -1;

    private static readonly BitboardGame<FreePlacement> TicTacToe = new(MnkGame<TicTacToeBoard>.Board, MnkGame<TicTacToeBoard>.Lines);

    // A position with a stabilizer - the centre and a corner, fixed by the diagonal through that corner - reaches its
    // canonical position by two symmetries, so the recalled move is the remembered move's image under one of the
    // symmetries taking the remembered position to the asking one: equally good, the position being the same under
    // both. Depth, value and bound come back unchanged.
    [Fact]
    public void TryRecall_AtEveryImage_GivesTheEntryWithItsMoveMapped()
    {
        var position = TicTacToe.Replay([4, 0]);
        var table = new SymmetricTranspositionTable<BitboardPosition, int, CountingTable, BoardSymmetries<TicTacToeBoard>>(new());
        table.Remember(position, new(RememberedDepth, RememberedValue, ScoreBound.Exact, 1));

        foreach (var image in Images(position))
        {
            Assert.True(table.TryRecall(image, out var entry));
            Assert.Equal((RememberedDepth, RememberedValue, ScoreBound.Exact), (entry.Depth, entry.Value, entry.Bound));
            Assert.Contains(entry.Move, MovesTakingTo(position, 1, image));
        }
    }

    [Fact]
    public void TryRecall_AnEntryWithoutAMove_KeepsNoMove()
    {
        var position = TicTacToe.Replay([0]);
        var table = new SymmetricTranspositionTable<BitboardPosition, int, CountingTable, BoardSymmetries<TicTacToeBoard>>(new());
        table.Remember(position, new(RememberedDepth, RememberedValue, ScoreBound.AtLeast, NoMove));

        Assert.True(table.TryRecall(BoardSymmetries<TicTacToeBoard>.Apply(position, 1), out var entry));
        Assert.Equal(NoMove, entry.Move);
    }

    [Fact]
    public void Remember_EveryImage_StoresOneCanonicalPosition()
    {
        var position = TicTacToe.Replay([1, 0, 5]);
        var counting = new CountingTable();
        var table = new SymmetricTranspositionTable<BitboardPosition, int, CountingTable, BoardSymmetries<TicTacToeBoard>>(counting);

        foreach (var image in Images(position))
        {
            table.Remember(image, new(RememberedDepth, RememberedValue, ScoreBound.Exact, 0));
        }

        Assert.Equal(BoardSymmetries<TicTacToeBoard>.Canonicalize(position).Canonical, Assert.Single(counting.Positions));
    }

    // Every image of a position under the board's group.
    private static IEnumerable<BitboardPosition> Images(BitboardPosition position) =>
        Enumerable.Range(0, BoardSymmetries<TicTacToeBoard>.Order).Select(symmetry => BoardSymmetries<TicTacToeBoard>.Apply(position, symmetry));

    // The images of a move under every symmetry that takes its position to a given image.
    private static IEnumerable<int> MovesTakingTo(BitboardPosition position, int move, BitboardPosition image) =>
        Enumerable.Range(0, BoardSymmetries<TicTacToeBoard>.Order)
            .Where(symmetry => BoardSymmetries<TicTacToeBoard>.Apply(position, symmetry) == image)
            .Select(symmetry => BoardSymmetries<TicTacToeBoard>.MapMove(position, move, symmetry));
}
