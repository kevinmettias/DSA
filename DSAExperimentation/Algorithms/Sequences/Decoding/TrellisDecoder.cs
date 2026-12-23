namespace DSAExperimentation.Algorithms.Sequences.Decoding;

// Viterbi's algorithm: the best path through a trellis, kept as the best score of reaching each state at
// the current step and the state each was reached from. SemiringPathSearch finds a best path in any graph;
// a trellis is already in topological order, a step at a time, so no frontier is needed and a score may
// have either sign. Equal scores keep the lowest state, at every step and at the end.
//
// Complexity law: O(steps * states^2) time and O(steps * states) space for the way back.
/// <summary>The best path through a trellis.</summary>
public static class TrellisDecoder
{
    private const string SizeRequirement = "A trellis needs at least one step and one state.";

    /// <summary>Finds a highest-scoring path, one state a step.</summary>
    /// <typeparam name="TTrellis">The trellis.</typeparam>
    /// <param name="trellis">The trellis, with at least one step and one state.</param>
    /// <returns>The path's score and its state at each step.</returns>
    /// <exception cref="ArgumentException">The trellis has no step or no state.</exception>
    public static (double Score, int[] Path) BestPath<TTrellis>(TTrellis trellis)
        where TTrellis : struct, ITrellis
    {
        if (trellis.StepCount <= 0 || trellis.StateCount <= 0)
        {
            throw new ArgumentException(SizeRequirement, nameof(trellis));
        }

        var scores = new double[trellis.StateCount];
        var reachedFrom = new int[trellis.StepCount, trellis.StateCount];

        for (var state = 0; state < scores.Length; state++)
        {
            scores[state] = trellis.Enter(0, state);
        }

        for (var step = 1; step < trellis.StepCount; step++)
        {
            scores = Advance(trellis, step, scores, reachedFrom);
        }

        var last = IndexOfBest(scores);

        return (scores[last], PathTo(last, reachedFrom));
    }

    // Each state's best score at this step, recording the state it was reached from.
    private static double[] Advance<TTrellis>(TTrellis trellis, int step, double[] scores, int[,] reachedFrom)
        where TTrellis : struct, ITrellis
    {
        var next = new double[scores.Length];
        var candidates = new double[scores.Length];

        for (var state = 0; state < next.Length; state++)
        {
            for (var previous = 0; previous < scores.Length; previous++)
            {
                candidates[previous] = scores[previous] + trellis.Move(previous, state);
            }

            var from = IndexOfBest(candidates);
            reachedFrom[step, state] = from;
            next[state] = candidates[from] + trellis.Enter(step, state);
        }

        return next;
    }

    private static int[] PathTo(int last, int[,] reachedFrom)
    {
        var path = new int[reachedFrom.GetLength(0)];
        path[^1] = last;

        for (var step = path.Length - 1; step > 0; step--)
        {
            path[step - 1] = reachedFrom[step, path[step]];
        }

        return path;
    }

    // The first index holding the largest score.
    private static int IndexOfBest(double[] scores)
    {
        var best = 0;

        for (var index = 1; index < scores.Length; index++)
        {
            if (scores[index] > scores[best])
            {
                best = index;
            }
        }

        return best;
    }
}
