namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The summary that makes a search tree over starts answer an overlap question: the largest end in each subtree, the
// monoid of the integers under the maximum. IntervalSearchTree's MaxEnd field as a witness.
/// <summary>The augmentation that keeps the largest end below each node.</summary>
public readonly struct LargestEnd : ISubtreeAugmentation<KeptInterval, int>
{
    /// <inheritdoc/>
    public static int Identity => int.MinValue;

    /// <inheritdoc/>
    public static int Combine(int left, int right) => Math.Max(left, right);

    /// <inheritdoc/>
    public static int Lift(KeptInterval value) => value.End;
}
