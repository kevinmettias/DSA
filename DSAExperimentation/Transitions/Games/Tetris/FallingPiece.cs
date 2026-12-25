using System.Numerics;
using DSAExperimentation.Domain.Games.Tetris;
using DSAExperimentation.Relations.Spaces.Lattices;
using DSAExperimentation.Relations.Spaces.Lattices.Polyforms;

namespace DSAExperimentation.Transitions.Games.Tetris;

// One piece on its way down a well, as a puzzle with numbered moves: left, right, down, and a quarter
// turn each way under a rotation system. Places a piece can be steered to are then what any walk over
// moves reaches, slides under an overhang and turns into a gap among them, which dropping straight down
// never finds. Each orientation is held as a bit mask a row, so whether it fits is a few ands.
/// <summary>A falling piece's moves in a well: left, right, down and the two quarter turns.</summary>
/// <typeparam name="TRotation">The rotation system.</typeparam>
public readonly struct FallingPiece<TRotation> : ITransition<PiecePlacement>
    where TRotation : struct, IRotationSystem
{
    private const int QuarterTurns = 4;
    private const int Moves = 5;

    private static readonly GridStep[] Slides = [GridStep.Left, GridStep.Right, GridStep.Down];

    private readonly TetrisWell _well;

    // [t][r]: the columns row r of the piece's box fills after t quarter turns.
    private readonly ulong[][] _rows;

    /// <summary>Sets a piece at the top of a well.</summary>
    /// <param name="well">The well, which must not change while the piece falls.</param>
    /// <param name="piece">The piece as it enters.</param>
    public FallingPiece(TetrisWell well, Polyform<GridStep, SquareCells> piece)
    {
        _well = well;
        Piece = piece;
        _rows = [.. Enumerable.Range(0, QuarterTurns).Select(turns => RowsOf(piece.Turned(turns)))];
    }

    /// <summary>The piece as it enters.</summary>
    public Polyform<GridStep, SquareCells> Piece { get; }

    /// <summary>Where the piece enters: the top row, in the middle or a half cell to the left of it.</summary>
    public PiecePlacement Entry => new(0, 0, (_well.Columns - BitOperations.PopCount(_rows[0].Aggregate((all, row) => all | row))) / 2);

    /// <summary>Finds whether the piece fits at a place.</summary>
    /// <param name="placement">The place.</param>
    /// <returns>Whether each of its cells is inside the well and empty.</returns>
    public bool Fits(PiecePlacement placement)
    {
        var rows = _rows[placement.Turns];

        if (placement.Row < 0 || placement.Column < 0 || placement.Row + rows.Length > _well.Rows)
        {
            return false;
        }

        for (var row = 0; row < rows.Length; row++)
        {
            var isPastTheRight = placement.Column + BitOperations.Log2(rows[row]) >= _well.Columns;

            if (isPastTheRight || (_well.FilledColumns(placement.Row + row) & (rows[row] << placement.Column)) != 0)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Finds whether the piece rests at a place, with no room to move down.</summary>
    /// <param name="placement">A place it fits.</param>
    /// <returns>Whether it would lock there.</returns>
    public bool Rests(PiecePlacement placement) => !Fits(placement with { Row = placement.Row + 1 });

    /// <summary>Counts the moves open to the piece.</summary>
    /// <param name="state">Where it stands.</param>
    /// <returns>How many of the five it can make.</returns>
    public int MoveCount(PiecePlacement state)
    {
        var count = 0;

        for (var kind = 0; kind < Moves; kind++)
        {
            count += TryMove(state, kind, out _) ? 1 : 0;
        }

        return count;
    }

    /// <summary>Makes a move.</summary>
    /// <param name="state">Where the piece stands.</param>
    /// <param name="move">The move's number among those open: left, right, down, clockwise, anticlockwise.</param>
    /// <returns>Where it stands afterwards.</returns>
    public PiecePlacement Next(PiecePlacement state, int move)
    {
        for (var kind = 0; kind < Moves; kind++)
        {
            if (TryMove(state, kind, out var after) && move-- == 0)
            {
                return after;
            }
        }

        throw new ArgumentOutOfRangeException(nameof(move));
    }

    private bool TryMove(PiecePlacement state, int kind, out PiecePlacement after)
    {
        if (kind < Slides.Length)
        {
            after = state with { Row = state.Row + Slides[kind].DeltaRow, Column = state.Column + Slides[kind].DeltaCol };
            return Fits(after);
        }

        var clockwise = kind == Slides.Length;
        var turns = (state.Turns + (clockwise ? 1 : QuarterTurns - 1)) % QuarterTurns;

        foreach (var place in TRotation.Places(Piece, state.Turns, clockwise))
        {
            after = new(turns, state.Row + place.DeltaRow, state.Column + place.DeltaCol);

            if (Fits(after))
            {
                return true;
            }
        }

        after = state;
        return false;
    }

    private static ulong[] RowsOf(Polyform<GridStep, SquareCells> piece)
    {
        var top = piece.Cells.Min(cell => cell.DeltaRow);
        var left = piece.Cells.Min(cell => cell.DeltaCol);
        var rows = new ulong[piece.Cells.Max(cell => cell.DeltaRow) - top + 1];

        foreach (var cell in piece.Cells)
        {
            rows[cell.DeltaRow - top] |= 1UL << (cell.DeltaCol - left);
        }

        return rows;
    }
}
