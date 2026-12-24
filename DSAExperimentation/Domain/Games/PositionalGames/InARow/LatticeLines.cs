using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Domain.Games.PositionalGames.InARow;

// In a row on any board of a lattice: the runs of k cells one step apart, for the steps a game calls lines.
// The square board's four directions make the m,n,k games, the thirteen of three dimensions make cubic
// tic-tac-toe, a cube of side n in d dimensions having ((n + 2)^d - n^d) / 2 rows of n (Golomb and Hales,
// "Hypercube Tic-Tac-Toe", 2002), and three in axial coordinates make rows of hexagons. On a board whose
// edges meet, runs go round, and one that comes back to a cell of its own is no run. MnkGame keeps its own
// generator, whose shape the compiler folds; the two agree there.
/// <summary>The rows of a board of any dimensions, as the winning sets of a positional game.</summary>
public static class LatticeLines
{
    /// <summary>Lists every row of a length on a board.</summary>
    /// <param name="board">The board, bounded or with its edges joined.</param>
    /// <param name="steps">The steps along which cells are in a row; a step and its opposite make the same rows.</param>
    /// <param name="length">How many cells win, at least 1.</param>
    /// <returns>The rows, each once.</returns>
    public static WinningSets Along(LatticeBox board, IReadOnlyList<LatticeVector> steps, int length)
    {
        ArgumentNullException.ThrowIfNull(steps);
        ArgumentOutOfRangeException.ThrowIfLessThan(length, 1);

        var rows = from cell in Enumerable.Range(0, board.CellCount)
                   from step in steps
                   let row = RowFrom(board, cell, step, length)
                   where row.Length == length
                   select row;

        return new(board.CellCount, [.. rows.DistinctBy(row => string.Join(' ', row.Order()))]);
    }

    /// <summary>Lists every row along a board's lines and diagonals of all dimensions.</summary>
    /// <param name="board">The board.</param>
    /// <param name="length">How many cells win, at least 1.</param>
    /// <returns>The rows, each once.</returns>
    public static WinningSets OfEveryDirection(LatticeBox board, int length) =>
        Along(board, LatticeNeighborhoods.Moore(board.Dimensions, 1), length);

    // The cells from one on, as far as they go up to the length without a cell twice.
    private static int[] RowFrom(LatticeBox board, int cell, LatticeVector step, int length)
    {
        var row = new List<int>(length) { cell };

        while (row.Count < length && board.TryStep(row[^1], step, out var next) && !row.Contains(next))
        {
            row.Add(next);
        }

        return [.. row];
    }
}
