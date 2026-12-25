namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;

/// <summary>Enters a vertex after both of its subtrees: post-order.</summary>
public readonly struct EnteredLast : IEntryMoment
{
    /// <inheritdoc/>
    public static int SubtreesBefore => 2;
}
