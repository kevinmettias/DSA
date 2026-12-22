using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Algorithms.Search.GameSearch;

// The depth-limited game-tree search as a public strategy surface (program S, S6; rung 2 of ARCHITECTURE
// 21.10's frontier): every dimension of the search is a type argument - the game, the static evaluation,
// the move ordering, the cutoff rule (ICutoffRule: alpha-beta or none) and the transposition table
// (ITranspositionTable: none, a dictionary, or any property map) - so any combination can be searched. The
// engine, DepthLimitedSearch, already composed all five; only three configurations were public, as
// Negamax.ValueToDepth (no cutoff, no table), AlphaBeta.Value and BestMove (alpha-beta, no table) and
// AlphaBeta.BestMoveByDeepening (alpha-beta, a dictionary table). Those stay as the closed configurations
// they are; this reaches the rest - plain negamax with a table, deepening without one, a table on a stamped
// map reused across searches.
//
// Every configuration finds the value plain negamax finds at the same depth: alpha-beta prunes only moves
// that cannot change it (Knuth and Moore, 1975), and a remembered value answers only a search to the depth
// it was found at. The tests hold each combination to that.
/// <summary>The depth-limited game-tree search with its cutoff rule and transposition table chosen by the caller.</summary>
public static class GameTreeSearch
{
    private const string GameOver = "The game is over: no move can be chosen.";

    /// <summary>A position's value with a number of plies left, under the chosen cutoff and table.</summary>
    /// <param name="game">The game's rules.</param>
    /// <param name="evaluation">The estimate of a position at the depth limit.</param>
    /// <param name="ordering">The order moves are tried in.</param>
    /// <param name="table">The transposition table, which the search fills.</param>
    /// <param name="start">The position.</param>
    /// <param name="depth">The plies to search, at least 0.</param>
    /// <returns>The position's value to that depth for the side to move.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The depth is negative.</exception>
    public static TScore Value<TGame, TEvaluation, TOrdering, TCutoff, TTable, TState, TScore>(
        TGame game, TEvaluation evaluation, TOrdering ordering, TTable table, TState start, int depth)
        where TGame : struct, IAlternatingGame<TState, TScore>
        where TEvaluation : struct, IStaticEvaluation<TState, TScore>
        where TOrdering : struct, IMoveOrdering<TState>
        where TCutoff : struct, ICutoffRule<TScore>
        where TTable : struct, ITranspositionTable<TState, TScore>
        where TScore : INumber<TScore>, IMinMaxValue<TScore>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(depth);

        return new DepthLimitedSearch<TGame, TEvaluation, TOrdering, TCutoff, TTable, TState, TScore>(game, evaluation, ordering, table)
            .ValueOf(start, depth);
    }

    /// <summary>The best move from a position and its value, by iterative deepening to a depth under the chosen cutoff and table.</summary>
    /// <param name="game">The game's rules.</param>
    /// <param name="evaluation">The estimate of a position at the depth limit.</param>
    /// <param name="ordering">The order moves are tried in.</param>
    /// <param name="table">The transposition table, which every pass fills and the next reads.</param>
    /// <param name="start">The position, with at least one move.</param>
    /// <param name="depth">The deepest pass, at least 1.</param>
    /// <returns>The best move at the last pass and its value; on a tie the move tried first.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The depth is below 1.</exception>
    /// <exception cref="ArgumentException">The game is over at the start.</exception>
    public static (int Move, TScore Value) BestMoveByDeepening<TGame, TEvaluation, TOrdering, TCutoff, TTable, TState, TScore>(
        TGame game, TEvaluation evaluation, TOrdering ordering, TTable table, TState start, int depth)
        where TGame : struct, IAlternatingGame<TState, TScore>
        where TEvaluation : struct, IStaticEvaluation<TState, TScore>
        where TOrdering : struct, IMoveOrdering<TState>
        where TCutoff : struct, ICutoffRule<TScore>
        where TTable : struct, ITranspositionTable<TState, TScore>
        where TScore : INumber<TScore>, IMinMaxValue<TScore>
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(depth, 1);

        if (game.MoveCount(start) == 0)
        {
            throw new ArgumentException(GameOver, nameof(start));
        }

        var search = new DepthLimitedSearch<TGame, TEvaluation, TOrdering, TCutoff, TTable, TState, TScore>(game, evaluation, ordering, table);
        (int Move, TScore Value) best = default;

        for (var pass = 1; pass <= depth; pass++)
        {
            best = search.BestMove(start, pass);
        }

        return best;
    }
}
