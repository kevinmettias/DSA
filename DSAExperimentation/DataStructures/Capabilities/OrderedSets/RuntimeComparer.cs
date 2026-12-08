namespace DSAExperimentation.DataStructures.Capabilities.OrderedSets;

// The order dimension left to run time (program S, S12): any IComparer object - a reversed comparer, a
// culture's string order - carried in a struct, so a search tree generic over its comparer takes it as
// one configuration among the static ones. Each comparison is the interface call through the object it
// always was; the struct only lets the runtime choice and the static choices share one tree.
/// <summary>A comparer object carried as a struct comparer, the run-time configuration of a search tree's order.</summary>
/// <typeparam name="TValue">The value type.</typeparam>
public readonly struct RuntimeComparer<TValue> : IComparer<TValue>
{
    private readonly IComparer<TValue> _comparer;

    /// <summary>Carries a comparer object.</summary>
    /// <param name="comparer">The order to compare by.</param>
    /// <exception cref="ArgumentNullException"><paramref name="comparer"/> is null.</exception>
    public RuntimeComparer(IComparer<TValue> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);
        _comparer = comparer;
    }

    /// <inheritdoc/>
    public int Compare(TValue? left, TValue? right) => _comparer.Compare(left, right);
}
