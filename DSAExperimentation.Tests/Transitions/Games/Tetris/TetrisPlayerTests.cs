using DSAExperimentation.Domain.Games.Tetris;
using DSAExperimentation.Relations.Spaces.Lattices;
using DSAExperimentation.Relations.Spaces.Lattices.Polyforms;
using DSAExperimentation.Transitions.Games.Tetris;

namespace DSAExperimentation.Tests.Transitions.Games.Tetris;

// The player clears rows for as long as it is asked to where one that likes every place alike is soon
// buried; it takes four rows at once when it can, and says when a piece cannot enter.
public sealed partial class TetrisPlayerTests
{
    private const int Seed = 1984;
    private const int Pieces = 400;

    [Fact]
    public void Play_TheWellShapeRating_OutlastsHavingNone()
    {
        var well = TetrisWell.Standard();
        var (placed, rows) = new TetrisPlayer<SuperRotation, WellShapeRating>(default).Play(well, Shuffled(Pieces));
        var (buried, _) = new TetrisPlayer<SuperRotation, NoRating>(default).Play(TetrisWell.Standard(), Shuffled(Pieces));

        Assert.Equal(Pieces, placed);

        // Four cells a piece and ten a row: what is not cleared is still in the well.
        Assert.Equal((4 * Pieces) - (10 * rows), Enumerable.Range(0, well.Rows).Sum(row => System.Numerics.BitOperations.PopCount(well.FilledColumns(row))));
        Assert.InRange(rows, 150, 160);
        Assert.InRange(buried, 1, 60);
    }

    [Fact]
    public void TryChoose_AnIOverAFourDeepWell_TakesIt()
    {
        var well = WellDrawing.Of("......", "......", "......", "......", "#####.", "#####.", "#####.", "#####.");
        var player = new TetrisPlayer<SuperRotation, WellShapeRating>(default);

        Assert.True(player.TryChoose(well, Tetrominoes.I, out var best));
        Assert.Equal((4, 5), (best.Row, best.Column));
        Assert.Equal((1, 4), player.Play(well, [Tetrominoes.I]));
    }

    [Fact]
    public void TryChoose_NoRoomToEnter_IsNoChoice()
    {
        var player = new TetrisPlayer<SuperRotation, WellShapeRating>(default);
        var well = WellDrawing.Of(".##.", "....", "....");

        Assert.False(player.TryChoose(well, Tetrominoes.O, out _));
        Assert.Equal((0, 0), player.Play(well, [Tetrominoes.O, Tetrominoes.I]));
    }

    // Pieces dealt as the Guideline deals them, each seven a shuffled set of all seven.
    private static IEnumerable<Polyform<GridStep, SquareCells>> Shuffled(int count)
    {
        var random = new Random(Seed);

        return Enumerable.Range(0, (count / 7) + 1)
            .SelectMany(_ =>
            {
                var bag = Tetrominoes.OneSided.ToArray();
                random.Shuffle(bag);
                return bag;
            })
            .Take(count);
    }

    private readonly struct NoRating : IPlacementRating
    {
        public double Rate(TetrisWell after, PieceLanding landing) => 0;
    }
}
