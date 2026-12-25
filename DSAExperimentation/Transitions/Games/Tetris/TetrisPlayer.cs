using DSAExperimentation.Domain.Games.Tetris;
using DSAExperimentation.Relations.Spaces.Lattices;
using DSAExperimentation.Relations.Spaces.Lattices.Polyforms;

namespace DSAExperimentation.Transitions.Games.Tetris;

/// <summary>Plays Tetris a piece at a time, each to the resting place a rating likes best.</summary>
/// <typeparam name="TRotation">The rotation system.</typeparam>
/// <typeparam name="TRating">How placements are rated.</typeparam>
/// <param name="rating">How placements are rated.</param>
public readonly struct TetrisPlayer<TRotation, TRating>(TRating rating)
    where TRotation : struct, IRotationSystem
    where TRating : struct, IPlacementRating
{
    /// <summary>Finds the best place for a piece.</summary>
    /// <param name="well">The well, which is left as it is.</param>
    /// <param name="piece">The piece as it enters.</param>
    /// <param name="best">The place rated highest, the first found on a tie.</param>
    /// <returns>Whether there is one: false when the piece cannot enter, and the game is over.</returns>
    public bool TryChoose(TetrisWell well, Polyform<GridStep, SquareCells> piece, out PiecePlacement best)
    {
        best = default;
        var highest = double.NegativeInfinity;

        foreach (var placement in RestingPlacements.Of<TRotation>(well, piece))
        {
            var after = well.Copy();
            var landing = Land(after, piece.Turned(placement.Turns), placement);
            var rated = rating.Rate(after, landing);

            if (rated > highest)
            {
                (best, highest) = (placement, rated);
            }
        }

        return highest > double.NegativeInfinity;
    }

    /// <summary>Plays pieces until one cannot enter or none is left.</summary>
    /// <param name="well">The well, which holds the pieces played afterwards.</param>
    /// <param name="pieces">The pieces, in the order they come.</param>
    /// <returns>How many pieces were placed and how many rows they cleared.</returns>
    public (int Pieces, int Rows) Play(TetrisWell well, IEnumerable<Polyform<GridStep, SquareCells>> pieces)
    {
        var (placed, rows) = (0, 0);

        foreach (var piece in pieces)
        {
            if (!TryChoose(well, piece, out var placement))
            {
                break;
            }

            rows += well.Lock(piece.Turned(placement.Turns), placement.Row, placement.Column);
            placed++;
        }

        return (placed, rows);
    }

    private static PieceLanding Land(TetrisWell well, Polyform<GridStep, SquareCells> turned, PiecePlacement placement)
    {
        var top = turned.Cells.Min(cell => cell.DeltaRow);
        var depth = turned.Cells.Max(cell => cell.DeltaRow) - top + 1;
        var full = ulong.MaxValue >> (64 - well.Columns);
        var height = well.Rows - placement.Row - (depth / 2.0);
        var ownCells = 0;

        // The rows are read with the piece in and before they clear, so each of its rows is checked with
        // the piece's own cells added.
        for (var row = 0; row < depth; row++)
        {
            var cells = turned.Cells.Where(cell => cell.DeltaRow - top == row).ToArray();
            var left = turned.Cells.Min(cell => cell.DeltaCol);
            var own = cells.Aggregate(0UL, (mask, cell) => mask | (1UL << (placement.Column + cell.DeltaCol - left)));
            ownCells += (well.FilledColumns(placement.Row + row) | own) == full ? cells.Length : 0;
        }

        return new(height, well.Lock(turned, placement.Row, placement.Column), ownCells);
    }
}
