using System.Collections.Immutable;
using DSAExperimentation.Relations.Spaces.Lattices;
using DSAExperimentation.Relations.Spaces.Lattices.Polyforms;

namespace DSAExperimentation.Domain.Games.Tetris;

// The Super Rotation System of the Tetris Guideline. Each piece turns about one of its cells, and when
// the turned piece does not fit there it is tried at four more places, the kicks. The published tables
// list the kicks for each of the eight turns from one orientation to the next, for I and for the rest
// apart; behind them lies less: each orientation has five offsets, and the i-th place of a turn is the
// i-th offset of the orientation left less that of the one entered. The offsets are what is stated here,
// as (x to the right, y up) as the tables give them, and the tests hold the turns they make to the
// published tables. O has one offset an orientation, which undoes the turn: it does not move.
/// <summary>The Tetris Guideline's Super Rotation System: a turn about a piece's center, then four kicks.</summary>
public readonly struct SuperRotation : IRotationSystem
{
    private const int QuarterTurns = 4;
    private const int OrientationsOfOffsets = QuarterTurns;

    private static readonly (int X, int Y)[][] BarOffsets =
    [
        [(0, 0), (-1, 0), (2, 0), (-1, 0), (2, 0)],
        [(-1, 0), (0, 0), (0, 0), (0, 1), (0, -2)],
        [(-1, 1), (1, 1), (-2, 1), (1, 0), (-2, 0)],
        [(0, 1), (0, 1), (0, 1), (0, -1), (0, 2)],
    ];

    private static readonly (int X, int Y)[][] SquareOffsets = [[(0, 0)], [(0, -1)], [(-1, -1)], [(-1, 0)]];

    private static readonly (int X, int Y)[][] OtherOffsets =
    [
        [(0, 0), (0, 0), (0, 0), (0, 0), (0, 0)],
        [(0, 0), (1, 0), (1, -1), (0, 2), (1, 2)],
        [(0, 0), (0, 0), (0, 0), (0, 0), (0, 0)],
        [(0, 0), (-1, 0), (-1, -1), (0, 2), (-1, 2)],
    ];

    // The turn's places for each piece, orientation and direction, found once.
    private static readonly Dictionary<Polyform<GridStep, SquareCells>, ImmutableArray<GridStep>[]> AllPlaces =
        Tetrominoes.OneSided.ToDictionary(piece => piece, PlacesOf);

    /// <inheritdoc/>
    /// <exception cref="ArgumentException">The piece is not one of the seven tetrominoes as it enters the well.</exception>
    public static ImmutableArray<GridStep> Places(Polyform<GridStep, SquareCells> piece, int turns, bool clockwise) =>
        AllPlaces.TryGetValue(piece, out var places)
            ? places[IndexOf(turns, clockwise)]
            : throw new ArgumentException("The system states turns for the seven tetrominoes, as they enter the well.", nameof(piece));

    private static int IndexOf(int turns, bool clockwise) => turns + (clockwise ? 0 : OrientationsOfOffsets);

    private static ImmutableArray<GridStep>[] PlacesOf(Polyform<GridStep, SquareCells> piece)
    {
        // The cell each piece turns about, from its box's top-left corner.
        var (centerInBox, offsets) = piece == Tetrominoes.I ? (new GridStep(0, 1), BarOffsets)
            : piece == Tetrominoes.O ? (new GridStep(1, 0), SquareOffsets)
            : (new GridStep(1, 1), OtherOffsets);
        var center = CornerFrom(piece, GridStep.AdditiveIdentity, 0) + centerInBox;
        var places = new ImmutableArray<GridStep>[2 * OrientationsOfOffsets];

        for (var turns = 0; turns < QuarterTurns; turns++)
        {
            foreach (var clockwise in (ReadOnlySpan<bool>)[true, false])
            {
                var next = (turns + (clockwise ? 1 : QuarterTurns - 1)) % QuarterTurns;
                var turned = CornerFrom(piece, center, next) + -CornerFrom(piece, center, turns);
                places[IndexOf(turns, clockwise)] =
                [
                    .. offsets[turns].Zip(offsets[next], (left, entered) =>
                        turned + new GridStep(entered.Y - left.Y, left.X - entered.X)),
                ];
            }
        }

        return places;
    }

    // The step from the center to the top-left corner of the box of the piece turned about it.
    private static GridStep CornerFrom(Polyform<GridStep, SquareCells> piece, GridStep center, int turns)
    {
        var cells = piece.Cells.Select(cell =>
        {
            var step = cell + -center;

            for (var turn = 0; turn < turns; turn++)
            {
                step = GridStep.Rotate(step);
            }

            return step;
        }).ToArray();

        return new(cells.Min(cell => cell.DeltaRow), cells.Min(cell => cell.DeltaCol));
    }
}
