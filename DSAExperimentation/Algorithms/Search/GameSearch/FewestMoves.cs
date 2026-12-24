using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Algorithms.Search.GameSearch;

// Solves a one-player puzzle in the fewest moves without holding its positions (Korf's IDA*, 1985). It
// tries every line of at most d moves for d = the bound at the start, then one more and so on, dropping
// a line as soon as the moves made and the bound on those left pass d. The first solution found is
// therefore a shortest one, and the memory is the line itself; IdaStar is the same search over a graph
// given by its weighted edges. A state may carry the move that led to it, and a puzzle can then leave
// out moves that undo or repeat it, which only cuts the lines tried.
/// <summary>Finds a shortest solution of a puzzle by iterative deepening under a bound on the moves left.</summary>
public static class FewestMoves
{
    /// <summary>Finds a shortest solution of at most a number of moves.</summary>
    /// <typeparam name="TPuzzle">The puzzle's moves.</typeparam>
    /// <typeparam name="TBound">The bound on the moves left.</typeparam>
    /// <typeparam name="TState">A position.</typeparam>
    /// <param name="puzzle">The puzzle's moves.</param>
    /// <param name="bound">The bound on the moves left, which also tells the solved positions.</param>
    /// <param name="start">The position to solve.</param>
    /// <param name="atMost">The most moves allowed, 0 or more.</param>
    /// <param name="moves">The moves' numbers, first to last, when there is a solution; otherwise empty.</param>
    /// <returns>Whether the position can be solved in that many moves.</returns>
    public static bool TryFind<TPuzzle, TBound, TState>(TPuzzle puzzle, TBound bound, TState start, int atMost, out int[] moves)
        where TPuzzle : struct, ITransition<TState>
        where TBound : struct, IMovesLeft<TState>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(atMost);
        var line = new Stack<int>();

        for (var length = bound.AtLeast(start); length <= atMost; length++)
        {
            if (Solves<TPuzzle, TBound, TState>(puzzle, bound, start, length, line))
            {
                moves = [.. line.Reverse()];
                return true;
            }
        }

        moves = [];
        return false;
    }

    private static bool Solves<TPuzzle, TBound, TState>(TPuzzle puzzle, TBound bound, TState state, int left, Stack<int> line)
        where TPuzzle : struct, ITransition<TState>
        where TBound : struct, IMovesLeft<TState>
    {
        var needed = bound.AtLeast(state);

        if (needed == 0 || needed > left)
        {
            return needed == 0;
        }

        var moveCount = puzzle.MoveCount(state);

        for (var move = 0; move < moveCount; move++)
        {
            line.Push(move);

            if (Solves<TPuzzle, TBound, TState>(puzzle, bound, puzzle.Next(state, move), left - 1, line))
            {
                return true;
            }

            line.Pop();
        }

        return false;
    }
}
