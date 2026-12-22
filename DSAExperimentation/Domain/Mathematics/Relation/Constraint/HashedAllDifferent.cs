namespace DSAExperimentation.Domain.Mathematics.Relation.Constraint;

// The hashing strategy: insert each value into a set and stop at the first that is already present -
// O(n) expected work and one set, what a long run of values without a useful order should pay. It
// requires a hash consistent with the element's equality (the contract every .NET IEquatable states),
// and no ordering at all.
/// <summary>Checks all-different by recording each value in a hash set and stopping at the first repeat.</summary>
/// <typeparam name="TElement">The value type, compared by its own equality and hash.</typeparam>
public readonly struct HashedAllDifferent<TElement> : IAllDifferent<TElement>
    where TElement : IEquatable<TElement>
{
    /// <summary>Decides whether no two values of the run are equal.</summary>
    /// <param name="values">The run to check.</param>
    /// <returns>true when every value occurs once; false when some value repeats.</returns>
    public static bool Holds(ReadOnlySpan<TElement> values)
    {
        var seen = new HashSet<TElement>(values.Length);

        foreach (var value in values)
        {
            if (!seen.Add(value))
            {
                return false;
            }
        }

        return true;
    }
}
