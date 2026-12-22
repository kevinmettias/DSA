namespace DSAExperimentation.Domain.Mathematics.Relation.Constraint;

// The direct checking strategy: for every value, count how many others equal it - O(n^2) comparisons
// and no allocation, what a short run should pay. A limit of one is exactly all-different's pairwise
// strategy, which is the constraint's base case. It needs only equality.
/// <summary>Checks the cardinality limit by comparing every pair and counting occurrences.</summary>
/// <typeparam name="TElement">The element type, compared by its own equality.</typeparam>
public readonly struct PairwiseMaximumMultiplicity<TElement> : IMaximumMultiplicity<TElement>
    where TElement : IEquatable<TElement>
{
    /// <summary>Tells whether every value occurs at most the limit.</summary>
    /// <param name="values">The run to check; an empty run always holds.</param>
    /// <param name="limit">The most times any one value may occur, at least 0.</param>
    /// <returns>true when no value occurs more than <paramref name="limit"/> times; false otherwise.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="limit"/> is below 0.</exception>
    public static bool Holds(ReadOnlySpan<TElement> values, int limit)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(limit);

        for (var first = 0; first < values.Length; first++)
        {
            var occurrences = 1;

            for (var second = first + 1; second < values.Length; second++)
            {
                if (values[first].Equals(values[second]))
                {
                    occurrences++;

                    if (occurrences > limit)
                    {
                        return false;
                    }
                }
            }

            if (occurrences > limit)
            {
                return false;
            }
        }

        return true;
    }
}
