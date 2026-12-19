namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees;

// The tree tier's answer to IPredecessors. In a forest every vertex has at most one predecessor, its
// parent, so the reverse question has one answer or none and needs no view to iterate. A walk toward
// a root follows it with no visited set and no stack: the chain from any vertex is a path, and it ends
// at a root within the forest's height. That is the walk a Fenwick tree's update and prefix query
// make, each up one of the two forests its array holds (Graph/Dags/Trees/Arrays/).
//
// Acyclicity is the law, unenforced, the same shape as BinarySearch's sortedness: a step that leads
// back to a vertex already on the chain never reaches a root, and a walk over it never ends. A vertex
// whose parent is itself is a cycle of one, so a root answers false rather than naming itself.
//
// TryParent rather than a parent and a separate root test: a structure's step usually computes the
// candidate parent and then asks whether it is still a vertex, as a Fenwick array asks whether
// i + (i & -i) is still at most its size, and one call answers both from that one computation.
// The concrete Fenwick steps realize the acyclicity law construction-preserved by arithmetic
// (ARCHITECTURE.md §21.7); this interface itself states only the caller's precondition.
/// <summary>Says, for any vertex of a forest, which vertex is its parent.</summary>
/// <typeparam name="TVertex">A vertex of the forest.</typeparam>
public interface IParentStep<TVertex>
    where TVertex : notnull
{
    /// <summary>Finds a vertex's parent.</summary>
    /// <param name="vertex">A vertex of the forest.</param>
    /// <param name="parent">The vertex's parent when it has one; unspecified when it is a root.</param>
    /// <returns>True when the vertex has a parent, false when it is a root.</returns>
    bool TryParent(TVertex vertex, out TVertex parent);
}
