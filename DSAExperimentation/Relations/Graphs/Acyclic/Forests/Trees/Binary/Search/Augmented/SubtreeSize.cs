namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The size augmentation (program S, R6): every value counts one and subtrees add, the monoid of the integers under
// addition, so a node's summary is its subtree's size - OrderStatisticTreap's field as a witness. Its laws hold
// while a tree holds fewer than int.MaxValue values, which an int count already bounds.
/// <summary>The augmentation that keeps each subtree's size, for rank and selection.</summary>
/// <typeparam name="TValue">The value type.</typeparam>
public readonly struct SubtreeSize<TValue> : ICountingAugmentation<TValue, int>
{
    /// <inheritdoc/>
    public static int Identity => 0;

    /// <inheritdoc/>
    public static int Combine(int left, int right) => left + right;

    /// <inheritdoc/>
    public static int Lift(TValue value) => 1;

    /// <inheritdoc/>
    public static int CountOf(int summary) => summary;
}
