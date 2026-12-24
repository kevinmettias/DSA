using DSAExperimentation.Algorithms.Search.GameSearch.Go;
using DSAExperimentation.Domain.Games.Go;
using AreaGo = DSAExperimentation.Domain.Games.Go.GoPlay<DSAExperimentation.Domain.Games.Go.TrompTaylorRules>;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Go;

// 3x3 with Black on every point but two corners: both are Black's eyes, so Black's policy passes, while
// White, who may play there only by capturing, has no legal point. With one stone fewer the point beside
// it is no eye, and the policy plays it every time and the eye never.
public sealed partial class KeepOwnEyesTests
{
    private const int Draws = 40;

    [Fact]
    public void Pick_OnlyOwnEyesLeft_Passes()
    {
        var state = Black(0, 8);
        var game = default(AreaGo);

        Assert.Equal(3, game.MoveCount(state));
        Assert.Equal([AreaGo.PassPoint], Picks(state));
    }

    [Fact]
    public void Pick_AnEyeAndAnotherPoint_NeverFillsTheEye()
    {
        // Points 0 and 8 are eyes no more once 7 is open: 8 touches it, and 0 does not.
        var state = Black(0, 7, 8);

        Assert.Equal([7, 8], Picks(state));
    }

    [Fact]
    public void Pick_AnEmptyBoard_ReachesEveryPointAndNeverThePass() =>
        Assert.Equal(Enumerable.Range(0, 4), Picks(GoGame<TrompTaylorRules>.Start(2)));

    private static IEnumerable<int> Picks(GoGameState state)
    {
        var random = new Random(9);
        var moveCount = default(AreaGo).MoveCount(state);

        return Enumerable.Range(0, Draws)
            .Select(_ => AreaGo.PointOf(state, default(KeepOwnEyes<TrompTaylorRules>).Pick(state, moveCount, random)))
            .Distinct()
            .Order();
    }

    // 3x3, Black on every point but those named, Black to move.
    private static GoGameState Black(params int[] open)
    {
        var board = Enumerable.Range(0, 9).Except(open).Aggregate(new GoBoard(3), (made, point) => made.With(point, GoStone.Black));

        return new GoGameState(board, GoStone.Black, null, [board], 0);
    }
}
