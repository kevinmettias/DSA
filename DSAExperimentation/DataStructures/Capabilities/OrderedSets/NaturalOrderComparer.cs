using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.DataStructures.Capabilities.OrderedSets;

// The order dimension bound statically (program S, S12): a comparer that is a struct, so a search tree
// taking it as a type argument gets its own instantiation, where the comparison inlines to the value's
// own CompareTo rather than an interface call through a stored IComparer. It is the BCL's IComparer
// contract, not a new interface: the trees' order dimension is exactly what IComparer already names, so
// binding it statically needs only a struct implementation of it. Nulls order as Comparer<TValue>.Default
// orders them, first, so the two agree on every value.
/// <summary>The value's own ordering as a struct comparer, for search trees that take their order as a type argument.</summary>
/// <typeparam name="TValue">The value type, which orders itself.</typeparam>
public readonly struct NaturalOrderComparer<TValue> : IComparer<TValue>, ITotalOrder<TValue>
    where TValue : IComparable<TValue>
{
    /// <inheritdoc/>
    public static bool LessThanOrEqual(TValue left, TValue right) => left.CompareTo(right) <= 0;

    /// <inheritdoc/>
    public int Compare(TValue? left, TValue? right)
    {
        if (left is null)
        {
            return right is null ? 0 : -1;
        }

        return right is null ? 1 : left.CompareTo(right);
    }
}
