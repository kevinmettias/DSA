using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Fixtures;

// The moves that keep a position's value, by negamax to the end: what any search that chooses a move is
// held to on a game small enough to solve.
internal static class BestMoves
{
    public static List<int> Of<TGame, TState>(TGame game, TState state)
        where TGame : struct, IAlternatingGame<TState, int>
        where TState : notnull
    {
        var value = Negamax.Value<TGame, TState, int>(game, state);

        return
        [
            .. Enumerable.Range(0, game.MoveCount(state)).Where(move =>
                game.Gain(state, move) - Negamax.Value<TGame, TState, int>(game, game.Next(state, move)) == value),
        ];
    }
}
