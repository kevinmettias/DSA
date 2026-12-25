namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;

/// <summary>Enters a vertex before both of its subtrees: pre-order.</summary>
public readonly struct EnteredFirst : IEntryMoment
{
    /// <inheritdoc/>
    public static int SubtreesBefore => 0;
}
