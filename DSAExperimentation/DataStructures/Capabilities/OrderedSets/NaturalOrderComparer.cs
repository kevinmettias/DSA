namespace DSAExperimentation.DataStructures.Capabilities.OrderedSets;

// The order dimension bound statically (program S, S12): a comparer that is a struct, so a search tree
// taking it as a type argument gets its own instantiation, where the comparison inlines to the value's
// own CompareTo rather than an interface call through a stored IComparer. It is the BCL's IComparer
// contract, not a new interface: the trees' order dimension is exactly what IComparer already names, so
// binding it statically needs only a struct implementation of it. Nulls order as Comparer<T>.Default
// orders them, first, so the two agree on every value.
/// <summary>The value's own ordering as a struct comparer, for search trees that take their order as a type argument.</summary>
/// <typeparam name="T">The value type, which orders itself.</typeparam>
public readonly struct NaturalOrderComparer<T> : IComparer<T>
    where T : IComparable<T>
{
    /// <inheritdoc/>
    public int Compare(T? x, T? y)
    {
        if (x is null)
        {
            return y is null ? 0 : -1;
        }

        return y is null ? 1 : x.CompareTo(y);
    }
}
