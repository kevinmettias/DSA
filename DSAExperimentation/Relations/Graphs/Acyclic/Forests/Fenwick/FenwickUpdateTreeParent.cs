using DSAExperimentation.DataStructures;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;

// The update tree's parent step over a Fenwick array's 1-based positions: FenwickIndex's step, and a
// position whose step passes the end is a root. It is the relation FenwickUpdateTreeSuccessors states
// the other way round - a position's children are the positions whose parent it is - and that layout
// is built from this step, so the two cannot disagree. The tree's Add walks it (ParentChain).
//
// It holds only the size, so it is as cheap to pass as the bound the hand-written loop compared with.
// Realization (ARCHITECTURE.md §21.7): construction-preserved for this step - every update step strictly
// raises the position until it passes the size, so no chain from a vertex in the forest can cycle. The
// IParentStep contract leaves that law to the caller; this concrete step realizes it by arithmetic.
/// <summary>The update tree a Fenwick array holds, as each 1-based position's parent.</summary>
/// <param name="size">The number of elements the array covers.</param>
[Represents(typeof(FenwickTree<,>), "update forest")]
[Represents(typeof(PrefixFenwickTree<,>), "update forest")]
public readonly struct FenwickUpdateTreeParent(int size) : IParentStep<int>
{
    /// <inheritdoc/>
    public bool TryNext(int vertex, out int next)
    {
        next = FenwickIndex.UpdateTreeParent(vertex);

        return next <= size;
    }
}
