namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The order of the composed interval tree. The arrival number decides between equal starts, so no two kept intervals
// are equal, and of two that start together the later one is to the right, as in IntervalSearchTree.
/// <summary>Kept intervals ordered by where they start, then by when they arrived.</summary>
public readonly struct ByStart : IComparer<KeptInterval>
{
    /// <inheritdoc/>
    public int Compare(KeptInterval x, KeptInterval y)
    {
        var starts = x.Start.CompareTo(y.Start);

        return starts != 0 ? starts : x.Arrival.CompareTo(y.Arrival);
    }
}
