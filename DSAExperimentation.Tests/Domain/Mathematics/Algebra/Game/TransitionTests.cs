using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Game;

// The review's Domain discussion asks for shared state-transition capabilities at the weakest
// meaningful contract. These tests pin that the three richer game contracts refine it and that an
// algorithm written against it walks an impartial game without naming the game.
public sealed partial class TransitionTests
{
    [Fact]
    public void GameContracts_RefineTheTransitionContract()
    {
        Assert.True(typeof(ITransition<int>).IsAssignableFrom(typeof(IImpartialGame<int>)));
        Assert.True(typeof(ITransition<int>).IsAssignableFrom(typeof(IAlternatingGame<int, int>)));
        Assert.True(typeof(ITransition<int>).IsAssignableFrom(typeof(IGameGraph<int>)));
    }

    [Fact]
    public void MoveCount_ThroughTheWeakestContract_AnswersTheGame()
    {
        Assert.Equal(2, CountMoves(new Countdown(), 5));
        Assert.Equal(1, CountMoves(new Countdown(), 1));
        Assert.Equal(0, CountMoves(new Countdown(), 0));
    }

    [Fact]
    public void Next_ThroughTheWeakestContract_NamesTheMovedStates()
    {
        Assert.Equal(7, SumSuccessors(new Countdown(), 5));
        Assert.Equal(0, SumSuccessors(new Countdown(), 0));
    }

    private static int CountMoves<TTransition>(TTransition transition, int state)
        where TTransition : struct, ITransition<int>
        => transition.MoveCount(state);

    private static int SumSuccessors<TTransition>(TTransition transition, int state)
        where TTransition : struct, ITransition<int>
    {
        var sum = 0;
        for (var move = 0; move < transition.MoveCount(state); move++)
        {
            sum += transition.Next(state, move);
        }

        return sum;
    }

    private readonly struct Countdown : IImpartialGame<int>
    {
        public int MoveCount(int state) => Math.Min(2, state);

        public int Next(int state, int move) => state - (move + 1);
    }
}
