namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;

// The second decision of a walk over two slots. The first is that there are two, and which is left: SlotsRecursion has made
// it. What is left open is when a vertex is entered, and the three answers are the three orders a binary tree is known by.
//
// Which subtree comes first is no part of this. It is a choice of the slots (MirroredSlots), so the two choices give six
// orders and are written as five types.
/// <summary>When a walk over a binary tree enters a vertex, beside its two subtrees.</summary>
public interface IEntryMoment
{
    /// <summary>Gets how many of the two subtrees the walk goes through before it enters the vertex: 0, 1 or 2.</summary>
    static abstract int SubtreesBefore { get; }
}
