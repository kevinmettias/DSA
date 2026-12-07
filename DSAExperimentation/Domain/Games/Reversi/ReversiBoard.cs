using System.Collections.Immutable;
using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Domain.Games.Reversi;

// Reversi on a square board of even side, at most eight so the board fits a 64-bit mask: a disc is
// placed on an empty cell and turns over every straight run of the opponent's discs it closes off
// with one of the mover's own, along any of the eight directions (GridDirections.Octilinear); a move
// must turn at least one. The game starts with four discs crossed at the center, the first player's
// on the diagonal running up and right. Othello is the eight by eight board (Othello). A cell is
// numbered row by row, bit c of a mask standing for cell c.
/// <summary>Reversi's board: legal moves and the discs a move turns over, on bit masks of up to 64 cells.</summary>
/// <param name="side">The board's side: even, from 2 to 8.</param>
public readonly struct ReversiBoard(int side)
{
    private const int OthelloSide = 8;

    private readonly int _side = side;

    private static readonly ImmutableArray<GridStep> Directions = GridDirections.Octilinear;

    /// <summary>Othello's board: eight by eight.</summary>
    public static ReversiBoard Othello { get; } = new(OthelloSide);

    /// <summary>The board's side.</summary>
    public int Side => _side;

    /// <summary>How many cells the board has: the side squared.</summary>
    public int CellCount => _side * _side;

    /// <summary>The opening position: the first player's two discs on the center's rising diagonal, the second's on its falling one.</summary>
    public (ulong First, ulong Second) Start
    {
        get
        {
            var low = (_side / 2) - 1;
            var high = _side / 2;
            var first = Bit((low * _side) + high) | Bit((high * _side) + low);
            var second = Bit((low * _side) + low) | Bit((high * _side) + high);
            return (first, second);
        }
    }

    /// <summary>Finds the opponent's discs a disc placed on a cell would turn over.</summary>
    /// <param name="mover">The mover's discs.</param>
    /// <param name="opponent">The opponent's discs.</param>
    /// <param name="cell">The cell the disc goes on.</param>
    /// <returns>The discs turned over: every run of the opponent's closed off by one of the mover's; none when the cell is taken or the move turns nothing, so it is illegal.</returns>
    public ulong Flips(ulong mover, ulong opponent, int cell)
    {
        if (((mover | opponent) & Bit(cell)) != 0)
        {
            return 0;
        }

        var flips = 0UL;

        foreach (var direction in Directions)
        {
            flips |= RunClosedOff(mover, opponent, cell, direction);
        }

        return flips;
    }

    /// <summary>Finds every cell the mover may play.</summary>
    /// <param name="mover">The mover's discs.</param>
    /// <param name="opponent">The opponent's discs.</param>
    /// <returns>A mask of the empty cells where a disc would turn at least one over.</returns>
    public ulong Moves(ulong mover, ulong opponent)
    {
        var moves = 0UL;

        for (var cell = 0; cell < CellCount; cell++)
        {
            if (Flips(mover, opponent, cell) != 0)
            {
                moves |= Bit(cell);
            }
        }

        return moves;
    }

    private static ulong Bit(int cell) => 1UL << cell;

    // The opponent's discs from the cell outward along one direction, when one of the mover's closes
    // the run; nothing when the run reaches an empty cell or the edge first.
    private ulong RunClosedOff(ulong mover, ulong opponent, int cell, GridStep direction)
    {
        var row = (cell / _side) + direction.DeltaRow;
        var column = (cell % _side) + direction.DeltaCol;
        var run = 0UL;

        while ((uint)row < (uint)_side && (uint)column < (uint)_side)
        {
            var bit = Bit((row * _side) + column);

            if ((mover & bit) != 0)
            {
                return run;
            }

            if ((opponent & bit) == 0)
            {
                return 0;
            }

            run |= bit;
            row += direction.DeltaRow;
            column += direction.DeltaCol;
        }

        return 0;
    }
}
