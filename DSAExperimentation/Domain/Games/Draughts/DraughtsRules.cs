using System.Numerics;
using DSAExperimentation.Relations.Spaces.Lattices;

namespace DSAExperimentation.Domain.Games.Draughts;

// The moves of a draughts position under a rule set. Dark squares are numbered row by row, and each
// square's four diagonal neighbors are found once in a table, so a step or a jump is a lookup. A man
// steps one square diagonally forward; a king steps one square any way, or with flying kings slides any
// distance. Captures are compulsory: a capture jumps an adjacent opposing piece to the empty square
// beyond (a flying king may jump a piece any distance along an open diagonal and land on any empty
// square past it), and continues while it can, every sequence that cannot continue a move. The pieces
// taken stay on the board until the move ends, so they still block, and none may be jumped twice. When
// the rules require it, only the sequences taking the most pieces may be played. A man crowns when its
// move ends on the far row. Each capture sequence is its own move, so two that end alike are both
// counted, as perft counts them. Positions are 64-bit masks, so a rule set whose board has more dark
// squares, as Canadian draughts' 12x12 has 72, is refused when its rules are first used rather than
// played wrong.
/// <summary>A draughts rule set's moves: steps, slides and compulsory capture sequences.</summary>
/// <typeparam name="TRules">The rule set, such as <see cref="EnglishDraughts"/>.</typeparam>
public static class DraughtsRules<TRules>
    where TRules : struct, IDraughtsRules
{
    private const int Directions = 4;
    private const int NoSquare = -1;
    private const int MaskSquares = 64;

    // Sets of directions as four-bit masks, bit d standing for direction d.
    private const int TowardHigherRows = 0b1100;
    private const int TowardLowerRows = 0b0011;
    private const int EveryDirection = 0b1111;

    // Steps[d][s]: the dark square one diagonal step from s in direction d, or -1 off the board.
    // Directions 0 and 1 go toward lower rows (left, right), 2 and 3 toward higher rows.
    private static readonly int[][] Steps = BuildSteps();

    /// <summary>How many dark squares the board has: half its squares.</summary>
    public static int SquareCount => TRules.Side * TRules.Side / 2;

    /// <summary>The opening: each player's men on their own rows, the first player to move.</summary>
    public static DraughtsPosition Start
    {
        get
        {
            RequireAPositionFits();
            var rowSquares = TRules.RowsOfMen * SquaresPerRow;
            var first = (1UL << rowSquares) - 1;
            var second = first << (SquareCount - rowSquares);
            return new DraughtsPosition(first, 0, second, 0, FirstToMove: true);
        }
    }

    private static int SquaresPerRow => TRules.Side / 2;

    // A position holds each kind of piece as a 64-bit mask over the dark squares, half of each row,
    // so a rule set's board needs an even side and at most 64 dark squares; and each player starts
    // with at least one row of men, all on their own half.
    private static bool FitsAPosition =>
        TRules.Side % 2 == 0 && SquareCount <= MaskSquares && TRules.RowsOfMen >= 1 && 2 * TRules.RowsOfMen <= TRules.Side;

    /// <summary>Lists every move's resulting position: the capture sequences when any capture is open, else every step and slide.</summary>
    /// <param name="position">The position.</param>
    /// <returns>A new list of the positions the moves reach, the opponent to move in each.</returns>
    public static List<DraughtsPosition> Moves(DraughtsPosition position)
    {
        RequireAPositionFits();
        var side = Side.Of(position);
        var captures = new CaptureSearch(side).All();

        if (captures.Count > 0)
        {
            var most = TRules.LongestCaptureRequired ? captures.Max(capture => BitOperations.PopCount(capture.Taken)) : 0;
            return
            [
                .. captures
                    .Where(capture => BitOperations.PopCount(capture.Taken) >= most)
                    .Select(capture => side.After(capture.From, capture.To, capture.Taken)),
            ];
        }

        return QuietMoves(side);
    }

    private static List<DraughtsPosition> QuietMoves(Side side)
    {
        var moves = new List<DraughtsPosition>();

        for (var rest = side.Men; rest != 0; rest &= rest - 1)
        {
            var from = BitOperations.TrailingZeroCount(rest);

            for (var direction = 0; direction < Directions; direction++)
            {
                var to = Includes(side.Forward, direction) ? Steps[direction][from] : NoSquare;

                if (to != NoSquare && side.IsEmpty(to))
                {
                    moves.Add(side.After(from, to, 0));
                }
            }
        }

        for (var rest = side.Kings; rest != 0; rest &= rest - 1)
        {
            var from = BitOperations.TrailingZeroCount(rest);

            for (var direction = 0; direction < Directions; direction++)
            {
                for (var to = Steps[direction][from]; to != NoSquare && side.IsEmpty(to); to = TRules.FlyingKings ? Steps[direction][to] : NoSquare)
                {
                    moves.Add(side.After(from, to, 0));
                }
            }
        }

        return moves;
    }

    private static bool Includes(int directions, int direction) => ((directions >> direction) & 1) != 0;

    private static void RequireAPositionFits()
    {
        if (!FitsAPosition)
        {
            throw new NotSupportedException(
                $"{typeof(TRules).Name}: a position holds an even-sided board of at most {MaskSquares} dark squares, each player's men on their own half.");
        }
    }

    private static int[][] BuildSteps()
    {
        var steps = new int[Directions][];
        GridStep[] deltas = [GridStep.UpLeft, GridStep.UpRight, GridStep.DownLeft, GridStep.DownRight];

        for (var direction = 0; direction < Directions; direction++)
        {
            steps[direction] = new int[SquareCount];

            for (var square = 0; square < SquareCount; square++)
            {
                var row = square / SquaresPerRow;
                var column = (2 * (square % SquaresPerRow)) + (row % 2 == 0 ? 1 : 0);
                var toRow = row + deltas[direction].DeltaRow;
                var toColumn = column + deltas[direction].DeltaCol;
                var inside = (uint)toRow < (uint)TRules.Side && (uint)toColumn < (uint)TRules.Side;
                steps[direction][square] = inside ? (toRow * SquaresPerRow) + (toColumn / 2) : NoSquare;
            }
        }

        return steps;
    }

    // One capture sequence: where the piece starts and ends, and what it takes.
    private readonly record struct Capture(int From, int To, ulong Taken);

    // The player to move's pieces and the opponent's, seen from the mover's side.
    private readonly record struct Side(ulong Men, ulong Kings, ulong TheirMen, ulong TheirKings, bool First)
    {
        public int Forward => First ? TowardHigherRows : TowardLowerRows;

        public int ManCaptures => TRules.MenCaptureBackward ? EveryDirection : Forward;

        public ulong Theirs => TheirMen | TheirKings;

        public ulong Occupied => Men | Kings | TheirMen | TheirKings;

        public static Side Of(DraughtsPosition position) => position.FirstToMove
            ? new Side(position.FirstMen, position.FirstKings, position.SecondMen, position.SecondKings, First: true)
            : new Side(position.SecondMen, position.SecondKings, position.FirstMen, position.FirstKings, First: false);

        public bool IsEmpty(int square) => ((Occupied >> square) & 1) == 0;

        // The position after a piece moves from one square to another taking some pieces, the man
        // crowned when it ends on the far row, the opponent to move.
        public DraughtsPosition After(int from, int to, ulong taken)
        {
            var fromBit = 1UL << from;
            var toBit = 1UL << to;
            var wasKing = (Kings & fromBit) != 0;
            var farRow = First ? TRules.Side - 1 : 0;
            var crowned = wasKing || to / SquaresPerRow == farRow;
            var men = (Men & ~fromBit) | (crowned ? 0 : toBit);
            var kings = (Kings & ~fromBit) | (crowned ? toBit : 0);
            var theirMen = TheirMen & ~taken;
            var theirKings = TheirKings & ~taken;

            return First
                ? new DraughtsPosition(men, kings, theirMen, theirKings, FirstToMove: false)
                : new DraughtsPosition(theirMen, theirKings, men, kings, FirstToMove: true);
        }
    }

    // Every capture sequence of the side to move, by depth-first search from each of its pieces.
    private sealed class CaptureSearch(Side side)
    {
        private readonly Side _side = side;
        private readonly List<Capture> _captures = [];
        private int _origin;
        private ulong _board;

        public List<Capture> All()
        {
            for (var rest = _side.Men | _side.Kings; rest != 0; rest &= rest - 1)
            {
                _origin = BitOperations.TrailingZeroCount(rest);
                _board = _side.Occupied & ~(1UL << _origin);
                var isKing = (_side.Kings & (1UL << _origin)) != 0;

                if (isKing && TRules.FlyingKings)
                {
                    ExtendFlying(_origin, 0);
                }
                else
                {
                    ExtendStepping(_origin, 0, isKing ? EveryDirection : _side.ManCaptures);
                }
            }

            return _captures;
        }

        private bool IsEmpty(int square) => ((_board >> square) & 1) == 0;

        private bool CanTake(int square, ulong taken) => ((_side.Theirs >> square) & 1) != 0 && ((taken >> square) & 1) == 0;

        // A stepping jump: the landing square on the board and empty, the square jumped an opposing
        // piece this move has not taken yet.
        private bool CanJump(int victim, int landing, ulong taken) => landing != NoSquare && CanTake(victim, taken) && IsEmpty(landing);

        private void ExtendStepping(int square, ulong taken, int directions)
        {
            var extended = false;

            for (var direction = 0; direction < Directions; direction++)
            {
                var victim = Includes(directions, direction) ? Steps[direction][square] : NoSquare;
                var landing = victim == NoSquare ? NoSquare : Steps[direction][victim];

                if (CanJump(victim, landing, taken))
                {
                    extended = true;
                    ExtendStepping(landing, taken | (1UL << victim), directions);
                }
            }

            Record(square, taken, extended);
        }

        private void ExtendFlying(int square, ulong taken)
        {
            var extended = false;

            for (var direction = 0; direction < Directions; direction++)
            {
                var victim = Steps[direction][square];

                while (victim != NoSquare && IsEmpty(victim))
                {
                    victim = Steps[direction][victim];
                }

                if (victim == NoSquare || !CanTake(victim, taken))
                {
                    continue;
                }

                for (var landing = Steps[direction][victim]; landing != NoSquare && IsEmpty(landing); landing = Steps[direction][landing])
                {
                    extended = true;
                    ExtendFlying(landing, taken | (1UL << victim));
                }
            }

            Record(square, taken, extended);
        }

        private void Record(int square, ulong taken, bool extended)
        {
            if (!extended && taken != 0)
            {
                _captures.Add(new Capture(_origin, square, taken));
            }
        }
    }
}
