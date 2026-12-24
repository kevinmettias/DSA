using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch;

// Counting down by one or three to exactly zero, where n needs n / 3 threes and the rest in ones: every
// solution is as short as that and ends at zero, whether the bound is close or only tells zero from the
// rest, and a limit one short of it finds none.
public sealed partial class FewestMovesTests
{
    public static TheoryData<int> Starts => [.. Enumerable.Range(0, 20)];

    [Theory]
    [MemberData(nameof(Starts))]
    public void TryFind_ACountdown_IsAShortestOne(int start)
    {
        var fewest = (start / 3) + (start % 3);

        Assert.True(FewestMoves.TryFind<Countdown, Thirds, int>(default, default, start, fewest, out var moves));
        Assert.Equal(fewest, moves.Length);
        Assert.Equal(0, moves.Aggregate(start, default(Countdown).Next));
        Assert.True(FewestMoves.TryFind<Countdown, OnlyTheGoal, int>(default, default, start, 20, out var blind));
        Assert.Equal(moves.Length, blind.Length);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(11)]
    public void TryFind_OneMoveTooFew_FindsNone(int start)
    {
        Assert.False(FewestMoves.TryFind<Countdown, Thirds, int>(default, default, start, (start / 3) + (start % 3) - 1, out var moves));
        Assert.Empty(moves);
    }

    [Fact]
    public void TryFind_ALimitBelowNone_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => FewestMoves.TryFind<Countdown, Thirds, int>(default, default, 1, -1, out _));

    // Move 0 takes one and move 1, when it can, takes three.
    private readonly struct Countdown : ITransition<int>
    {
        public int MoveCount(int state) => state >= 3 ? 2 : Math.Min(state, 1);

        public int Next(int state, int move) => state - (move == 0 ? 1 : 3);
    }

    private readonly struct Thirds : IMovesLeft<int>
    {
        public int AtLeast(int state) => (state + 2) / 3;
    }

    private readonly struct OnlyTheGoal : IMovesLeft<int>
    {
        public int AtLeast(int state) => state == 0 ? 0 : 1;
    }
}
