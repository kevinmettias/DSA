namespace DSAExperimentation.Domain.Mathematics.Relation.Constraint;

// The sort-adjacent checking strategy: copy the run, sort it, and compare neighbours - O(n log n)
// comparisons and one array, which is what a long run should pay. It is the second strategy the
// contract is earned by, and the tests hold it to the pairwise one on every input shape. Sorting
// puts equal values side by side only when the element's ordering agrees with its equality (CompareTo
// is zero exactly when Equals holds); that consistency is this strategy's requirement, not the rule's.
/// <summary>Checks all-different by sorting a copy and comparing each value with its neighbour.</summary>
/// <typeparam name="TElement">The element type, ordered by its own comparison.</typeparam>
public readonly struct SortedAllDifferent<TElement> : IAllDifferent<TElement>
    where TElement : IComparable<TElement>
{
    /// <summary>Tells whether every value differs from its neighbour after sorting.</summary>
    /// <param name="values">The run to check; a run shorter than two always holds.</param>
    /// <returns>true when no two values compare equal; false when any pair does.</returns>
    public static bool Holds(ReadOnlySpan<TElement> values)
    {
        if (values.Length < 2)
        {
            return true;
        }

        var sorted = values.ToArray();
        Array.Sort(sorted);

        for (var index = 1; index < sorted.Length; index++)
        {
            if (sorted[index].CompareTo(sorted[index - 1]) == 0)
            {
                return false;
            }
        }

        return true;
    }
}
