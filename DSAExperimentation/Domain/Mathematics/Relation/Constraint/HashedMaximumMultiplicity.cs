namespace DSAExperimentation.Domain.Mathematics.Relation.Constraint;

// The hashing strategy: count each value in a dictionary and stop as soon as one passes the limit -
// O(n) expected work and one table, what a long run of values without a useful order should pay. It
// requires a hash consistent with the element's equality and no ordering; a dictionary key cannot be
// null, so the element type is non-nullable.
/// <summary>Checks the multiplicity limit by counting each value in a hash table.</summary>
/// <typeparam name="TElement">The value type, compared by its own equality and hash.</typeparam>
public readonly struct HashedMaximumMultiplicity<TElement> : IMaximumMultiplicity<TElement>
    where TElement : notnull, IEquatable<TElement>
{
    /// <summary>Decides whether no value of the run occurs more often than the limit.</summary>
    /// <param name="values">The run to check.</param>
    /// <param name="limit">The most times any one value may occur, at least 0.</param>
    /// <returns>true when every value occurs at most <paramref name="limit"/> times; otherwise false.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="limit"/> is negative.</exception>
    public static bool Holds(ReadOnlySpan<TElement> values, int limit)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(limit);

        var occurrences = new Dictionary<TElement, int>(values.Length);

        foreach (var value in values)
        {
            var count = occurrences.GetValueOrDefault(value) + 1;

            if (count > limit)
            {
                return false;
            }

            occurrences[value] = count;
        }

        return true;
    }
}
