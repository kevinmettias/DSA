using DSAExperimentation.DataStructures.Capabilities.Frontiers;

namespace DSAExperimentation.Algorithms.Associative;

// The consumer the frontier contract is written for (program S): a skyline maintained over a stream of candidates,
// its size after each arrival - written once against IParetoFrontier and run unchanged over the scanned list under any
// partial order and the staircase.
/// <summary>Readings of a candidate stream that rely on the Pareto-frontier contract alone.</summary>
public static class ParetoReadings
{
    /// <summary>The frontier's size after each candidate is offered.</summary>
    /// <typeparam name="TFrontier">The frontier, empty, which the candidates are offered to.</typeparam>
    /// <typeparam name="TCandidate">The candidate type.</typeparam>
    /// <param name="frontier">The frontier.</param>
    /// <param name="candidates">The candidates, in arrival order.</param>
    /// <returns>One size per candidate.</returns>
    public static int[] SizesAfterEach<TFrontier, TCandidate>(TFrontier frontier, IReadOnlyList<TCandidate> candidates)
        where TFrontier : IParetoFrontier<TCandidate>
    {
        ArgumentNullException.ThrowIfNull(candidates);
        var sizes = new int[candidates.Count];

        for (var position = 0; position < candidates.Count; position++)
        {
            frontier.TryAdd(candidates[position]);
            sizes[position] = frontier.Count;
        }

        return sizes;
    }
}
