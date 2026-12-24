using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Algorithms.Search.GameSearch;

// The whole game's ordering with the moves that are no candidates left out and the rest renumbered as
// CandidateGame numbers them. Candidates are numbered in move order, so a move's candidate number is
// found by binary search.
/// <summary>Orders a candidate game's moves as an ordering of the whole game does.</summary>
/// <typeparam name="TGame">The whole game's rules.</typeparam>
/// <typeparam name="TOrdering">The ordering of every move.</typeparam>
/// <typeparam name="TCandidates">Which moves the candidate game keeps.</typeparam>
/// <typeparam name="TState">A position, with the player to move implied.</typeparam>
/// <param name="game">The whole game's rules, which count a position's moves.</param>
/// <param name="ordering">The ordering of every move.</param>
/// <param name="candidates">Which moves the candidate game keeps.</param>
public readonly struct CandidateOrdering<TGame, TOrdering, TCandidates, TState>(
    TGame game, TOrdering ordering, TCandidates candidates) : IMoveOrdering<TState>
    where TGame : struct, ITransition<TState>
    where TOrdering : struct, IMoveOrdering<TState>
    where TCandidates : struct, ICandidateMoves<TState>
{
    // Positions with this many moves or fewer are ordered on the stack.
    private const int StackMoveLimit = 256;

    /// <inheritdoc/>
    public void Order(TState state, Span<int> moves)
    {
        var moveCount = game.MoveCount(state);
        var all = moveCount <= StackMoveLimit ? stackalloc int[moveCount] : new int[moveCount];
        ordering.Order(state, all);
        var written = 0;

        foreach (var move in all)
        {
            var candidate = CandidateOf(state, move, moves.Length);

            if (candidate >= 0)
            {
                moves[written++] = candidate;
            }
        }
    }

    // The candidate that is a move, or -1 when none is.
    private int CandidateOf(TState state, int move, int count)
    {
        var (low, high) = (0, count - 1);

        while (low <= high)
        {
            var middle = low + ((high - low) >> 1);
            var found = candidates.MoveOf(state, middle);

            if (found == move)
            {
                return middle;
            }

            (low, high) = found < move ? (middle + 1, high) : (low, middle - 1);
        }

        return -1;
    }
}
