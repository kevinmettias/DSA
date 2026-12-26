using System.Numerics;
using DSAExperimentation.Domain.Computing.Binary;

namespace DSAExperimentation.Domain.Games.PositionalGames.InARow;

// The symmetries of an m,n,k board as permutations of its cells (program S, R7), shared by the board's witnesses. The
// cells are numbered row by row from the top left (MnkGame, Gravity), so a symmetry is a map of (row, column) pairs
// written once as a table per symmetry, and a bit-mask position maps both masks through it. The square's dihedral group
// has eight symmetries - four turns and four reflections - and the rectangle's four: the identity, the half turn and
// the two reflections across its middle lines; gravity keeps only the reflection across the vertical one. Inverses are
// found by composing the tables rather than written by hand, and the canonical position is the least image, ordered by
// the mover's mask and then the opponent's. For the whole board only: a board with holes keeps the symmetries its holes
// keep, which nothing here computes.
internal sealed class BoardCellPermutations
{
    private const int MaskBits = 64;
    private const int SquareGroup = 8;
    private const int RectangleGroup = 4;
    private const string TooManyCells = "A bit-mask board holds at most 64 cells.";

    private readonly int[][] _images;
    private readonly int[] _inverses;

    internal int Order => _images.Length;

    // Every cell of the board, one bit each.
    internal ulong Board { get; }

    private BoardCellPermutations(int rows, int columns, IEnumerable<CellMap> maps)
    {
        if (rows * columns > MaskBits)
        {
            throw new ArgumentException(TooManyCells, nameof(rows));
        }

        _images = [.. maps.Select(map => Images(rows, columns, map))];
        _inverses = [.. Enumerable.Range(0, _images.Length).Select(InverseOf)];
        Board = FullBoard(rows * columns);
    }

    // The ways a symmetry of the board moves a cell; the first four are the rectangle's, all eight the square's.
    private enum CellMap
    {
        Identity,
        HalfTurn,
        AcrossVerticalLine,
        AcrossHorizontalLine,
        QuarterTurn,
        ThreeQuarterTurn,
        AcrossMainDiagonal,
        AcrossAntiDiagonal,
    }

    // The dihedral group of the board: all eight symmetries of a square, the four of a rectangle.
    internal static BoardCellPermutations Dihedral(int rows, int columns) =>
        new(rows, columns, Enum.GetValues<CellMap>().Take(rows == columns ? SquareGroup : RectangleGroup));

    // The reflection across the vertical middle line and the identity: what gravity leaves of the board's symmetries.
    internal static BoardCellPermutations Mirror(int rows, int columns) =>
        new(rows, columns, [CellMap.Identity, CellMap.AcrossVerticalLine]);

    internal int Inverse(int symmetry) => _inverses[symmetry];

    internal BitboardPosition Apply(BitboardPosition position, int symmetry) =>
        new(Permute(position.Mover, symmetry), Permute(position.Opponent, symmetry), position.IsLost);

    internal (BitboardPosition Canonical, int Symmetry) Canonicalize(BitboardPosition position)
    {
        var best = (Canonical: position, Symmetry: 0);

        for (var symmetry = 1; symmetry < Order; symmetry++)
        {
            var image = Apply(position, symmetry);

            if (IsBefore(image, best.Canonical))
            {
                best = (image, symmetry);
            }
        }

        return best;
    }

    private static bool IsBefore(BitboardPosition first, BitboardPosition second) =>
        first.Mover < second.Mover || (first.Mover == second.Mover && first.Opponent < second.Opponent);

    // The move's choice, mapped to the image cell, ranked among the image position's choices - the game numbers a
    // position's moves by its choices' bits, lowest first.
    internal int MapMove<TPlacement>(BitboardPosition position, int move, int symmetry)
        where TPlacement : struct, IBitboardPlacement
    {
        var choice = RankSelect.Select(TPlacement.Choices(Board & ~position.Claimed), move);
        var imageChoice = _images[symmetry][choice];
        var imageChoices = TPlacement.Choices(Board & ~Permute(position.Claimed, symmetry));
        return BitOperations.PopCount(imageChoices & ((1UL << imageChoice) - 1));
    }

    private static ulong FullBoard(int cells)
    {
        if (cells == MaskBits)
        {
            return ulong.MaxValue;
        }

        return (1UL << cells) - 1;
    }

    private static int[] Images(int rows, int columns, CellMap map)
    {
        var images = new int[rows * columns];

        for (var cell = 0; cell < images.Length; cell++)
        {
            var (row, column) = Image(map, cell / columns, cell % columns, (rows - 1, columns - 1));
            images[cell] = (row * columns) + column;
        }

        return images;
    }

    // Where a map sends the cell at (row, column) on a board whose last row and column are given.
    private static (int Row, int Column) Image(CellMap map, int row, int column, (int Row, int Column) last) => map switch
    {
        CellMap.Identity => (row, column),
        CellMap.HalfTurn => (last.Row - row, last.Column - column),
        CellMap.AcrossVerticalLine => (row, last.Column - column),
        CellMap.AcrossHorizontalLine => (last.Row - row, column),
        CellMap.QuarterTurn => (column, last.Row - row),
        CellMap.ThreeQuarterTurn => (last.Column - column, row),
        CellMap.AcrossMainDiagonal => (column, row),
        _ => (last.Column - column, last.Row - row),
    };

    private int InverseOf(int symmetry) =>
        Enumerable.Range(0, _images.Length)
            .First(candidate => Enumerable.Range(0, _images[symmetry].Length).All(cell => _images[candidate][_images[symmetry][cell]] == cell));

    private ulong Permute(ulong mask, int symmetry) => Moved(mask, _images[symmetry]);

    /// <summary>Moves every cell of a mask to its image.</summary>
    /// <param name="mask">The cells.</param>
    /// <param name="images">Where each cell of the board goes.</param>
    /// <returns>The images of the mask's cells.</returns>
    internal static ulong Moved(ulong mask, ReadOnlySpan<int> images)
    {
        var moved = 0UL;

        for (var rest = mask; rest != 0; rest &= rest - 1)
        {
            moved |= 1UL << images[BitOperations.TrailingZeroCount(rest)];
        }

        return moved;
    }
}
