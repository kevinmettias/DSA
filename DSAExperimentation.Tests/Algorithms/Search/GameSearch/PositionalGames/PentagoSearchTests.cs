using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Algorithms.Search.GameSearch.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames.InARow;
using DSAExperimentation.Domain.Games.PositionalGames.InARow.Pentago;
using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.PositionalGames;

using Pentago = ScaledGame<PentagoGame<ClassicPentago>, BitboardPosition, int>;

// Pentago needs no evaluation of its own: the open lines of its board, under a win scaled past any sum of
// them, steer the common search. Two moves deep it takes a fifth marble, and stops the opponent's.
public sealed partial class PentagoSearchTests
{
    private const int Win = 1000;
    private const int Side = 6;

    private static readonly Pentago Game = new(default, Win);

    [Fact]
    public void BestMove_AFifthMarble_IsPlaced()
    {
        var state = new BitboardPosition(Row(0, 0, 4), Row(5, 1, 3), IsLost: false);

        Assert.Equal(Win, Search(state).Value);
    }

    [Fact]
    public void BestMove_TheOpponentsFifthMarble_IsStopped()
    {
        var state = new BitboardPosition(Row(5, 0, 2), Row(0, 0, 4), IsLost: false);
        var replies = Enumerable.Range(0, Game.MoveCount(state)).Select(move => Game.Next(state, move)).ToList();

        // Most moves lose to a fifth marble at once; the move chosen leaves none.
        Assert.Contains(replies, LosesAtOnce);
        Assert.False(LosesAtOnce(Game.Next(state, Search(state).Move)));

        static bool LosesAtOnce(BitboardPosition reply) =>
            Enumerable.Range(0, Game.MoveCount(reply)).Any(move => Game.ValueWhenOver(Game.Next(reply, move)) == -Win && Game.MoveCount(Game.Next(reply, move)) == 0);
    }

    private static (int Move, int Value) Search(BitboardPosition state) =>
        AlphaBeta.BestMove<Pentago, OpenLinesEvaluation, MoveNumberOrder<BitboardPosition>, BitboardPosition, int>(
            Game, new OpenLinesEvaluation(MnkGame<ClassicPentago>.Lines), default, state, 2);

    // A run of marbles along a row.
    private static ulong Row(int row, int column, int length) => BitboardPosition.MaskOf([.. Enumerable.Range((row * Side) + column, length)]);
}
