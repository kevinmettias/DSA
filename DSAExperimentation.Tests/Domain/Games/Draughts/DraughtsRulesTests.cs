using DSAExperimentation.Domain.Games.Draughts;

namespace DSAExperimentation.Tests.Domain.Games.Draughts;

// Perft, every move sequence counted to a depth from the opening, as the literature tabulates it and a
// separate Python program found again: English draughts 7, 49, 302, 1469, 7361 and 36768 to depth six,
// international draughts 9, 81, 658, 4265 and 27117 to depth five. Squares are the dark squares row by
// row from the first player's side (on 8x8, four a row; on 10x10, five). Hand-set positions show the
// rules each rule set decides: a compulsory capture, a double jump, men capturing backward only in
// international draughts, the longest capture required there and not in English, a flying king's
// slide and long capture, crowning, and a player left without a move; and a rule set whose board a
// position cannot hold is refused, one for each way it can fail.
public sealed partial class DraughtsRulesTests
{
    [Fact]
    public void Perft_English_IsTheTabulatedCounts() =>
        Assert.Equal(new long[] { 7, 49, 302, 1469, 7361, 36768 }, Enumerable.Range(1, 6).Select(depth => Perft<EnglishDraughts>(DraughtsRules<EnglishDraughts>.Start, depth)));

    [Fact]
    public void Perft_International_IsTheTabulatedCounts() =>
        Assert.Equal(new long[] { 9, 81, 658, 4265, 27117 }, Enumerable.Range(1, 5).Select(depth => Perft<InternationalDraughts>(DraughtsRules<InternationalDraughts>.Start, depth)));

    [Fact]
    public void Start_HasEachSidesMenOnItsOwnRows()
    {
        var english = DraughtsRules<EnglishDraughts>.Start;

        Assert.Equal((0xFFFUL, 0xFFFUL << 20), (english.FirstMen, english.SecondMen));
        Assert.Equal(32, DraughtsRules<EnglishDraughts>.SquareCount);
        Assert.Equal(50, DraughtsRules<InternationalDraughts>.SquareCount);
    }

    [Fact]
    public void Moves_AnOpenCapture_IsCompulsoryAndJumpsAgainWhenItCan()
    {
        // 8x8: the first player's man on square 1 (row 0) faces men on 5 and 13 with 9 and 17 empty
        // behind them, so it must jump twice, ending on 17 with both taken.
        var position = new DraughtsPosition(Bit(1), 0, Bit(5) | Bit(13) | Bit(31), 0, FirstToMove: true);
        var moves = DraughtsRules<EnglishDraughts>.Moves(position);

        Assert.Equal([new DraughtsPosition(Bit(17), 0, Bit(31), 0, FirstToMove: false)], moves);
    }

    [Fact]
    public void Moves_ABackwardCapture_IsAManMoveOnlyInInternationalDraughts()
    {
        // 10x10: the first player's man on 27 (row 5) has an opposing man behind it on 22 (row 4), and
        // 18 (row 3) empty beyond; English men could not take it, international men must.
        var position = new DraughtsPosition(Bit(27), 0, Bit(22) | Bit(49), 0, FirstToMove: true);

        Assert.Equal([new DraughtsPosition(Bit(18), 0, Bit(49), 0, FirstToMove: false)], DraughtsRules<InternationalDraughts>.Moves(position));
    }

    [Fact]
    public void Moves_TwoCaptures_OnlyTheLongestIsLegalInInternationalDraughts()
    {
        // 10x10: the man on 11 can take 16 alone, or take 17 and then 27 by way of 22.
        var position = new DraughtsPosition(Bit(11), 0, Bit(17) | Bit(16) | Bit(27) | Bit(49), 0, FirstToMove: true);
        var moves = DraughtsRules<InternationalDraughts>.Moves(position);

        Assert.All(moves, move => Assert.Equal(2, CountBits(position.SecondMen & ~move.SecondMen)));
        Assert.NotEmpty(moves);
    }

    [Fact]
    public void Moves_ACaptureAroundADiamond_LandsBackOnTheSquareItLeft()
    {
        // 10x10: the man on 22 (row 4) takes the four men around it, 17, 7, 8 and 18, by way of 11, 2
        // and 13, and lands on 22 again, which its own departure emptied; it can go round either way.
        var position = new DraughtsPosition(Bit(22), 0, Bit(17) | Bit(7) | Bit(8) | Bit(18) | Bit(49), 0, FirstToMove: true);
        var moves = DraughtsRules<InternationalDraughts>.Moves(position);

        Assert.Equal(2, moves.Count);
        Assert.All(moves, move => Assert.Equal(new DraughtsPosition(Bit(22), 0, Bit(49), 0, FirstToMove: false), move));
    }

    [Fact]
    public void Moves_AFlyingKingOnAnEmptyBoard_SlidesAnyDistance()
    {
        // A first-player king on 10x10 square 22 (row 4, column 5) with only a far opposing man: its
        // four diagonals hold 4 + 5 + 4 + 4 empty squares.
        var position = new DraughtsPosition(0, Bit(22), Bit(49), 0, FirstToMove: true);

        Assert.Equal(17, DraughtsRules<InternationalDraughts>.Moves(position).Count);
        Assert.Equal(4, DraughtsRules<EnglishDraughts>.Moves(new DraughtsPosition(0, Bit(13), Bit(31), 0, FirstToMove: true)).Count);
    }

    [Fact]
    public void Moves_AFlyingKing_TakesAtADistanceAndLandsAnywhereBeyond()
    {
        // 10x10: the king on 0 sees an opposing man on 33 down its long diagonal, then 39, 44 empty,
        // and may land on either.
        var position = new DraughtsPosition(0, Bit(0), Bit(33), 0, FirstToMove: true);
        DraughtsPosition[] expected =
        [
            new DraughtsPosition(0, Bit(39), 0, 0, FirstToMove: false),
            new DraughtsPosition(0, Bit(44), 0, 0, FirstToMove: false),
        ];

        Assert.Equal(expected, DraughtsRules<InternationalDraughts>.Moves(position));
    }

    [Fact]
    public void Moves_AManReachingTheFarRow_IsCrowned()
    {
        var position = new DraughtsPosition(Bit(25), 0, Bit(0), 0, FirstToMove: true);

        Assert.All(DraughtsRules<EnglishDraughts>.Moves(position), move => Assert.Equal((0UL, true), (move.FirstMen, move.FirstKings != 0)));
    }

    [Fact]
    public void MoveCount_APlayerWithoutMoves_HasLost()
    {
        // The second player's only man on 28 (row 7) is blocked by the first player's men on 24 and 25,
        // which it cannot take because 20 and 21 behind them are occupied.
        var position = new DraughtsPosition(Bit(24) | Bit(25) | Bit(20) | Bit(21), 0, Bit(28), 0, FirstToMove: false);
        var game = default(DraughtsGame<EnglishDraughts>);

        Assert.Equal(0, game.MoveCount(position));
        Assert.Equal(-1, game.ValueWhenOver(position));
    }

    [Fact]
    public void ARuleSetAPositionCannotHold_IsRefused()
    {
        AssertRefused<CanadianDraughts>();
        AssertRefused<OddSidedDraughts>();
        AssertRefused<CrowdedDraughts>();
        AssertRefused<MenlessDraughts>();
    }

    private static void AssertRefused<TRules>()
        where TRules : struct, IDraughtsRules
    {
        Assert.Throws<NotSupportedException>(() => DraughtsRules<TRules>.Start);
        Assert.Throws<NotSupportedException>(() => DraughtsRules<TRules>.Moves(default));
    }

    private static long Perft<TRules>(DraughtsPosition position, int depth)
        where TRules : struct, IDraughtsRules =>
        depth == 0 ? 1 : DraughtsRules<TRules>.Moves(position).Sum(next => Perft<TRules>(next, depth - 1));

    private static ulong Bit(int square) => 1UL << square;

    private static int CountBits(ulong mask) => System.Numerics.BitOperations.PopCount(mask);

    // Canadian draughts: international rules on 12x12, whose 72 dark squares a 64-bit mask cannot hold.
    private readonly struct CanadianDraughts : IDraughtsRules
    {
        public static int Side => 12;

        public static int RowsOfMen => 5;

        public static bool MenCaptureBackward => true;

        public static bool FlyingKings => true;

        public static bool LongestCaptureRequired => true;
    }

    // A 9x9 board: its rows do not halve into dark squares.
    private readonly struct OddSidedDraughts : IDraughtsRules
    {
        public static int Side => 9;

        public static int RowsOfMen => 3;

        public static bool MenCaptureBackward => false;

        public static bool FlyingKings => false;

        public static bool LongestCaptureRequired => false;
    }

    // Five rows of men each on eight rows: the two armies would overlap.
    private readonly struct CrowdedDraughts : IDraughtsRules
    {
        public static int Side => 8;

        public static int RowsOfMen => 5;

        public static bool MenCaptureBackward => false;

        public static bool FlyingKings => false;

        public static bool LongestCaptureRequired => false;
    }

    // No men at all: nothing to play.
    private readonly struct MenlessDraughts : IDraughtsRules
    {
        public static int Side => 8;

        public static int RowsOfMen => 0;

        public static bool MenCaptureBackward => false;

        public static bool FlyingKings => false;

        public static bool LongestCaptureRequired => false;
    }
}
