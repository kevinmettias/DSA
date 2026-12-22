namespace DSAExperimentation.Domain.Mathematics.Relation.Constraint;

// The sort-adjacent checking strategy: copy the run, sort it, and measure each equal run - O(n log n)
// comparisons and one array, what a long run should pay. It is the second of the contract's three
// checking strategies, and the tests hold it to the pairwise one on every input shape. It needs an
// ordering (IComparable), the strongest requirement of the three, and one that agrees with the
// element's equality, as SortedAllDifferent's does.
/// <summary>Checks the cardinality limit by sorting a copy and measuring each run of equal values.</summary>
/// <typeparam name="TElement">The element type, ordered by its own comparison.</typeparam>
public readonly struct SortedMaximumMultiplicity<TElement> : IMaximumMultiplicity<TElement>
    where TElement : IComparable<TElement>
{
    /// <summary>Tells whether every value occurs at most the limit.</summary>
    /// <param name="values">The run to check; an empty run always holds.</param>
    /// <param name="limit">The most times any one value may occur, at least 0.</param>
    /// <returns>true when no value occurs more than <paramref name="limit"/> times; false otherwise.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="limit"/> is below 0.</exception>
    public static bool Holds(ReadOnlySpan<TElement> values, int limit)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(limit);

        // A limit of zero admits only an empty run; every value, however rare, exceeds it. Checked
        // up front because a lone value's run never reaches the comparison below.
        if (limit == 0)
        {
            return values.Length == 0;
        }

        if (limit >= values.Length)
        {
            return true;
        }

        var sorted = values.ToArray();
        Array.Sort(sorted);

        var occurrences = 1;

        for (var index = 1; index < sorted.Length; index++)
        {
            if (sorted[index].CompareTo(sorted[index - 1]) == 0)
            {
                occurrences++;

                if (occurrences > limit)
                {
                    return false;
                }
            }
            else
            {
                occurrences = 1;
            }
        }

        return true;
    }
}
