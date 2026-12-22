namespace DSAExperimentation.Domain.Mathematics.Relation.Constraint;

// The direct checking strategy: every pair compared once, O(n^2) comparisons and no allocation, which
// is what a short run - a Sudoku region of at most nine cells, a window of a few values - should pay.
// It needs only equality, the weakest requirement any strategy can have.
/// <summary>Checks all-different by comparing every pair of values.</summary>
/// <typeparam name="TElement">The element type, compared by its own equality.</typeparam>
public readonly struct PairwiseAllDifferent<TElement> : IAllDifferent<TElement>
    where TElement : IEquatable<TElement>
{
    /// <summary>Tells whether every pair of values differs.</summary>
    /// <param name="values">The run to check; a run shorter than two always holds.</param>
    /// <returns>true when no two values compare equal; false when any pair does.</returns>
    public static bool Holds(ReadOnlySpan<TElement> values)
    {
        for (var first = 0; first < values.Length; first++)
        {
            for (var second = first + 1; second < values.Length; second++)
            {
                if (values[first].Equals(values[second]))
                {
                    return false;
                }
            }
        }

        return true;
    }
}
