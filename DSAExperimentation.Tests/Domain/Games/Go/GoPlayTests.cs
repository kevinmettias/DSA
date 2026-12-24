using DSAExperimentation.Domain.Games.Go;
using AreaGo = DSAExperimentation.Domain.Games.Go.GoPlay<DSAExperimentation.Domain.Games.Go.TrompTaylorRules>;

namespace DSAExperimentation.Tests.Domain.Games.Go;

// The moves are the legal points in order and then the pass; two passes end the game, scored for the
// player to move; and handing the turn over counts no pass.
public sealed partial class GoPlayTests
{
    [Fact]
    public void MoveCount_AnEmptyBoard_IsEveryPointAndThePass()
    {
        var start = GoGame<TrompTaylorRules>.Start(3);

        Assert.Equal(10, default(AreaGo).MoveCount(start));
        Assert.Equal([0, 1, 2, 3, 4, 5, 6, 7, 8, AreaGo.PassPoint], Enumerable.Range(0, 10).Select(move => AreaGo.PointOf(start, move)));
    }

    [Fact]
    public void Next_AMoveAfterAStone_SkipsThePointTaken()
    {
        var game = default(AreaGo);
        var first = game.Next(GoGame<TrompTaylorRules>.Start(3), 1);
        var second = game.Next(first, 1);

        Assert.Equal(GoStone.Black, second.Board.StoneAt(1));
        Assert.Equal(GoStone.White, second.Board.StoneAt(2));
        Assert.Equal(GoStone.Black, second.ToMove);
    }

    [Fact]
    public void ValueWhenOver_AfterTwoPasses_IsTheAreaOfThePlayerToMove()
    {
        // Black on the middle of 3x3, then two passes: Black holds all nine points.
        var game = default(AreaGo);
        var opened = game.Next(GoGame<TrompTaylorRules>.Start(3), 4);
        var passed = game.Next(opened, game.MoveCount(opened) - 1);
        var over = game.Next(passed, game.MoveCount(passed) - 1);

        Assert.True(over.IsOver);
        Assert.Equal(0, game.MoveCount(over));
        Assert.Equal(GoStone.White, over.ToMove);
        Assert.Equal(-9, game.ValueWhenOver(over));
        Assert.Equal(9, game.ValueWhenOver(over with { ToMove = GoStone.Black }));
    }

    [Fact]
    public void Pass_HandsTheTurnOverAndEndsNothing()
    {
        var game = default(AreaGo);
        var start = GoGame<TrompTaylorRules>.Start(2);
        var handed = game.Pass(game.Pass(game.Pass(start)));

        Assert.False(handed.IsOver);
        Assert.Equal((GoStone.White, 5), (handed.ToMove, game.MoveCount(handed)));
        Assert.Equal(0, game.Gain(start, 0));
    }
}
