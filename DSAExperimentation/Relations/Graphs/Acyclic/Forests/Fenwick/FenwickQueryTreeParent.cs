using DSAExperimentation.DataStructures;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;

// The query tree's parent step over a Fenwick array's 1-based positions: FenwickIndex's step, and a
// position whose step lands on 0 is a root - 0 holds nothing and is never a vertex. It is the relation
// FenwickQueryTreeSuccessors states the other way round, and that layout is built from this step. The
// tree's prefix query walks it (ParentChain).
//
// The step only ever lowers a position, so whether a parent exists needs no size: the struct is empty.
// Realization (ARCHITECTURE.md §21.7): construction-preserved for this step - every query step strictly
// lowers the position until it reaches 0, so no chain from a vertex in the forest can cycle. The
// IParentStep contract leaves that law to the caller; this concrete step realizes it by arithmetic.
/// <summary>The query tree a Fenwick array holds, as each 1-based position's parent.</summary>
[Represents(typeof(FenwickTree<,>), "query forest")]
[Represents(typeof(PrefixFenwickTree<,>), "query forest")]
public readonly struct FenwickQueryTreeParent : IParentStep<int>
{
    /// <inheritdoc/>
    public bool TryNext(int vertex, out int next)
    {
        next = FenwickIndex.QueryTreeParent(vertex);

        return next > 0;
    }
}
