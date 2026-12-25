namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;

/// <summary>Enters a vertex between its two subtrees: in-order.</summary>
public readonly struct EnteredBetween : IEntryMoment
{
    /// <inheritdoc/>
    public static int SubtreesBefore => 1;
}
